using System;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System.Collections.Generic;
using System.Linq;
namespace Allatmenhely.Logic.Logic
{
    public class AnimalService
    {
        private readonly ShelterData _data;
        private readonly PersonService _personService;

        public AnimalService(ShelterData data, PersonService personService)
        {
            _data = data;
            _personService = personService;
        }

        public List<Animal> GetAllAnimals()
        {
            return _data.animals;
        }

        public Animal FindAnimalById(int id)
        {
            Animal animal = _data.animals.FirstOrDefault(a => a.Id == id);
            if (animal == null)
            {
                throw new ArgumentNullException($"No animal found with ID {id}.");
            }
            return animal;
        }

        public AnimalType GetAnimalType(int id)
        {
            return FindAnimalById(id).Animaltype;
        }

        public Animal CreateAnimal(Role currentRole, string name, AnimalType animalType, string breed, int age, AnimalGender animalGender, DateTime? arrivalDate, AnimalStatus status, List<HealthRecord> healthRecords)
        {
            RequireCaregiver(currentRole);
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException("Animal name cannot be empty.");
            }
            if (age < 0)
            {
                throw new ArgumentException("Animal age cannot be negative.");
            }
            if (string.IsNullOrWhiteSpace(breed))
            {
                throw new ArgumentNullException("Breed cannot be empty.");
            }
            if (arrivalDate.HasValue && arrivalDate.Value > DateTime.Now)
            {
                throw new ArgumentException("Arrival date cannot be in the future.");
            }
            Animal animal = new Animal(_data.NextAnimalId(), name, animalType, breed, age, animalGender, arrivalDate.HasValue ? arrivalDate.Value : DateTime.Now, status, healthRecords);
            if (status == AnimalStatus.OROKBEFOGADOTT)
            {
                animal.AdoptionDate = DateTime.Now;
            }
            _data.AddAnimal(animal);
            return animal;
        }

        public List<Animal> SearchAnimals(AnimalType? animalType = null, int? minAge = null, int? maxAge = null, AnimalGender? gender = null, AnimalStatus? status = null, string? breed = null)
        {
            IEnumerable<Animal> query = _data.animals;
            if (animalType.HasValue)
            {
                query = query.Where(a => a.Animaltype == animalType.Value);
            }
            if (minAge.HasValue)
            {
                query = query.Where(a => a.Age >= minAge.Value);
            }
            if (maxAge.HasValue)
            {
                query = query.Where(a => a.Age <= maxAge.Value);
            }
            if (gender.HasValue)
            {
                query = query.Where(a => a.Gender == gender.Value);
            }
            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }
            if (!string.IsNullOrWhiteSpace(breed))
            {
                query = query.Where(a => a.Breed.Contains(breed, StringComparison.OrdinalIgnoreCase));
            }
            return query.ToList();
        }

        public void UpdateAnimal(Role currentRole, int id, string? newName = null, AnimalType? newType = null, string? newBreed = null, int? newAge = null, AnimalGender? newGender = null, AnimalStatus? newStatus = null)
        {
            RequireCaregiver(currentRole);
            Animal animal = FindAnimalById(id);
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new ArgumentNullException("Animal name cannot be empty.");
            }
            animal.Name = newName;
            if (string.IsNullOrWhiteSpace(newBreed))
            {
                throw new ArgumentNullException("Breed cannot be empty.");
            }
            animal.Breed = newBreed;
            if (newAge!.Value < 0)
            {
                throw new ArgumentException("Animal age cannot be negative.");
                
            }
            animal.Age = newAge.Value;
            if (newGender.HasValue)
            {
                animal.Gender = newGender.Value;
            }
            if (newStatus.HasValue)
            {
                animal.Status = newStatus.Value;
            }
            if (newType.HasValue)
            {
                animal.Animaltype = newType.Value;
            }
        }

        public List<Animal> GetAllAdoptableAnimals()
        {
            return _data.animals.Where(a => a.Status == AnimalStatus.OROKBEFOGADHATO).ToList();
        } 

        private void RequireCaregiver(Role currentRole)
        {
            if (!_personService.IsCareGiver(currentRole))
            {
                throw new UnauthorizedAccessException("To use this, you need to be a GONDOZO!");
            }
        }
    }
}