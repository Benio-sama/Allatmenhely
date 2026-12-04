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
        public List<AdoptionApplication> adoptionApplications { get; set; } = new List<AdoptionApplication>();
        public List<Adopter> adopters { get; set; } = new List<Adopter>();
        public List<HealthRecord> healthRecords { get; set; } = new List<HealthRecord>();
        public List<Caretaker> caretakers { get; set; } = new List<Caretaker>();
        public List<Admin> admins { get; set; } = new List<Admin>();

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

        public int NextAdoptionApplicationId()
        {
            return adoptionApplications.Select(a => a.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextAdopterId()
        {
            return adopters.Select(a => a.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextHealthRecordId()
        {
            return healthRecords.Select(hr => hr.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextCaretakerId()
        {
            return caretakers.Select(c => c.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public int NextAdminId()
        {
            return admins.Select(a => a.Id).DefaultIfEmpty(0).Max() + 1;
        }

        public void AddAnimal(Animal animal) => animals.Add(animal);

        public void AddSector(Sector sector) => sectors.Add(sector);

        public void AddKennel(Kennel kennel) => kennels.Add(kennel);

        public void AddAdoptionApplication(AdoptionApplication application) => adoptionApplications.Add(application);

        public void AddAdopter(Adopter adopter) => adopters.Add(adopter);

        public void AddHealthRecord(HealthRecord healthRecord) => healthRecords.Add(healthRecord);

        public void AddCaretaker(Caretaker caretaker) => caretakers.Add(caretaker);

        public void AddAdmin(Admin admin) => admins.Add(admin);
    }
}

