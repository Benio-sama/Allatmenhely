using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Allatmenhely.Model.Classes
{
    public class Kennel
    {
        private int id;
        private int? sectorId;
        private AnimalType animaltype;
        private int capacity;
        private bool isActive;
        private List<Animal> animals = new List<Animal>();

        public Kennel(int id, AnimalType animaltype, int capacity, bool isActive, List<Animal> animals)
        {
            this.id = id;
            this.sectorId = null;
            this.animaltype = animaltype;
            this.capacity = capacity;
            this.isActive = isActive;
            this.animals = animals;
        }

        public int Id { get => id; set => id = value; }
        public int? SectorId { get => sectorId; set => sectorId = value; }
        public int Capacity { get => capacity; set => capacity = value; }
        [JsonPropertyName("active")]
        public bool IsActive { get => isActive; set => isActive = value; }
        public AnimalType Animaltype { get => animaltype; set => animaltype = value; }
        public List<Animal> Animals { get => animals; set => animals = value; }

        public string toString()
        {
            return $"ID: {id}, Sector ID: {sectorId}, Type: {animaltype}, Capacity: {capacity}, Active: {isActive}, Animals: {animals.Count}";
        }
    }
}
