using System;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
namespace Allatmenhely.Logic.Logic
{
    public class AnimalService
    {
        public string GetAllAnimals()
        {
            if (animals.Count == 0)
            {
                return "No animals found.";
            }
            return string.Join(Environment.NewLine, animals.ConvertAll(a => a.toString()));
        }

        public string GetAnimalById(int id)
        {
            var animal = animals.Find(a => a.Id == id);
            if (animal != null)
            {
                return animal.toString();
            }
            else
            {
                return $"Animal with ID {id} not found.";
            }
        }

        public static Animal AddAnimal(Role currentRole, ShelterData data, string name, AnimalType animalType, string breed, int age, AnimalGender animalGender, DateTime arrivalDate = DateTime.Now, AnimalStatus status, DateTime adoptionDate, List<HealthRecord> healthRecords)
        {
            if (!PersonService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }

            var animal = new Animal(data.NextAnimalId(), name, animalType, breed, age, animalGender, arrivalDate, status, adoptionDate, healthRecords);
            data.AddAnimal(animal);

            return animal;
        }

        public void Rename(Role, currentRole, string newName)
        {
            if (currentRole != Role.GONDOZO)
            {
                throw new InvalidOperationException("To use this, you need to be a Caregiver!");
            }
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new ArgumentException("LAbel can not be empty.");
            }
            nameof = newName;
        }
    }

}