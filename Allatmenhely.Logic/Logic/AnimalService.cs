using System;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
namespace Allatmenhely.Logic.Logic
{
    public class AnimalService
    {
        private readonly ShelterData data;

        public AnimalService(ShelterData data)
        {
            this.data = data ?? throw new ArgumentNullException(nameof(data));
        }

        public string GetAllAnimals()
        {
            if (data.Animals.Count == 0)
            {
                return "No animals found.";
            }
            return string.Join(Environment.NewLine, data.Animals.Select(a => a.ToString()));
        }

        public Animal FindAnimalById(int id)
        {
            Animal animal = data.Animals.FirstOrDefault(a => a.Id == id);
            if (animal == null)
            {
                throw new KeyNotFoundException($"No animal found with ID {id}.");
            }
            return animal;
        }

        public string GetAnimalById(int id)
        {
            Animal animal = data.Animals.FirstOrDefault(a => a.Id == id);
            return animal != null ? animal.ToString() : $"Animal with ID {id} not found.";
        }

        public AnimalType GetAnimalType(int id)
        {
            return FindAnimalById(id).AnimalType;
        }

        public Animal AddAnimal(Role currentRole, string name, AnimalType animalType, string breed, int age,
                                AnimalGender animalGender, DateTime arrivalDate, AnimalStatus status,
                                DateTime? adoptionDate, List<HealthRecord> healthRecords)
        {
            if (!PersonService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }

            var animal = new Animal(data.NextAnimalId(), name, animalType, breed, age, animalGender,
                                    arrivalDate, status, adoptionDate, healthRecords);
            data.AddAnimal(animal);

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