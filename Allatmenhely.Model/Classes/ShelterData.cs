using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;


namespace Allatmenhely.Model.Classes
{
    public class ShelterData
    {
        public List<Animal> animals { get; set; }

        public int NextAnimalId()
        {
            animals.Select(a => a.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public void AddAnimal(Animal animal) => animals.Add(animal);
    }
}

