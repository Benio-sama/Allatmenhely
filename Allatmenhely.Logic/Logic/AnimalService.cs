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

        public AnimalService(ShelterData data)
        {
            _data = data;
        }

        public string GetAllAnimals()
        {
            if (_data.animals.Count == 0)
            {
                throw new InvalidOperationException("No animals found in the shelter.");
                return "";
            }
            return string.Join(Environment.NewLine, _data.animals.Select(a => a.ToString()));
        }

        public string GetAnimalById(int id)
        {
            return _data.animals.FirstOrDefault(a => a.Id == id)?.ToString() ?? $"Animal with ID {id} not found.";
        }

        public Animal FindAnimalById(int id)
        {
            Animal animal = _data.animals.FirstOrDefault(a => a.Id == id);
            if (animal == null)
            {
                throw new KeyNotFoundException($"No animal found with ID {id}.");
            }
            return animal;
        }

        public AnimalType GetAnimalType(int id)
        {
            return FindAnimalById(id).AnimalType;
        }

        public Animal AddAnimal(Role currentRole, string name, AnimalType animalType, string breed, int age, AnimalGender animalGender, DateTime arrivalDate, AnimalStatus status, DateTime? adoptionDate, List<HealthRecord> healthRecords)
        {
            if (!PersonService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }

            var animal = new Animal(_data.NextAnimalId(), name, animalType, breed, age, animalGender, arrivalDate, status, adoptionDate, healthRecords);
            _data.AddAnimal(animal);

            return animal;
        }

        public void Rename(Role currentRole, int id, string newName)
        {
            FindAnimalById(id).Rename(currentRole, newName);
        }

        public void SetBreed(Role currentRole, int id, string newBreed)
        {
            FindAnimalById(id).SetBreed(currentRole, newBreed);
        }

        public void SetAge(Role currentRole, int id, int newAge)
        {
            FindAnimalById(id).SetAge(currentRole, newAge);
        }

        public void ChangeStatus(Role currentRole, int id, AnimalStatus newStatus)
        {
            FindAnimalById(id).ChangeStatus(currentRole, newStatus);
        }
    }
}