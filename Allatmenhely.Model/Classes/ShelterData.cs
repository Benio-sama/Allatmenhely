using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using System.Linq;


namespace Allatmenhely.Model.Classes
{
    public class ShelterData
    {
        public List<Animal> animals { get; set; } = new List<Animal>();
        public List<Sector> sectors { get; set; } = new List<Sector>();
        public List<Kennel> kennels { get; set; } = new List<Kennel>();

        public int NextAnimalId()
        {
            return animals.Select(a => a.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextSectorId()
        {
            return sectors.Select(s => s.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextKennelId()
        {
            return sectors.SelectMany(s => s.Kennels).Select(k => k.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public void AddAnimal(Animal animal) => animals.Add(animal);

        public void AddSector(Sector sector) => sectors.Add(sector);

        public void AddKennel(Kennel kennel) => kennels.Add(kennel);
    }
}

