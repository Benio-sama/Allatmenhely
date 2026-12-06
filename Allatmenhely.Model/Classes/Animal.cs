using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Allatmenhely.Model.Classes
{
    public class Animal
    {
        private int id;
        private string name;
        private AnimalType animaltype;
        private string breed;
        private int age;
        private AnimalGender gender;
        private DateTime arrivalDate;
        private AnimalStatus status;
        private int? kennelId;
        private DateTime? adoptionDate;
        private List<HealthRecord> healthRecords = new List<HealthRecord>();

        public Animal() { }

        public Animal(int id, string name, AnimalType animalType, string breed, int age, AnimalGender animalGender, DateTime arrivalDate, AnimalStatus status, List<HealthRecord> healthRecords)
        {
            this.id = id;
            this.name = name;
            this.animaltype = animalType;
            this.breed = breed;
            this.age = age;
            this.gender = animalGender;
            this.arrivalDate = arrivalDate;
            this.status = status;
            this.kennelId = null;
            this.adoptionDate = null;
            this.healthRecords = healthRecords;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public string Breed { get => breed; set => breed = value; }
        public int Age { get => age; set => age = value; }
        [JsonPropertyName("intakeDate")]
        public DateTime ArrivalDate { get => arrivalDate; set => arrivalDate = value; }
        public DateTime? AdoptionDate { get => adoptionDate; set => adoptionDate = value; }
        [JsonPropertyName("species")]
        public AnimalType Animaltype { get => animaltype; set => animaltype = value; }
        public AnimalGender Gender { get => gender; set => gender = value; }
        public int? KennelId { get => kennelId; set => kennelId = value; }  
        public AnimalStatus Status { get => status; set => status = value; }
        public List<HealthRecord> HealthRecords { get => healthRecords; set => healthRecords = value; }

        public string toString()
        {
            return $"ID: {id}, Name: {name}, Type: {Animaltype}, Breed: {breed}, Age: {age}, Gender: {gender}, Arrival Date: {arrivalDate.ToShortDateString()}, Status: {status}, Kennel ID: {kennelId}, Adoption Date: {(adoptionDate == DateTime.MinValue ? "N/A" : adoptionDate?.ToShortDateString())}, Health Records: {healthRecords.Count}";
        }
    }
}
