using System;
using System.Collections.Generic;
using System.Linq;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Logic.Logic
{
    public class HealthRecordService
    {
        private readonly ShelterData _data;
        private readonly PersonService _personService;
        private readonly AnimalService _animalService;

        public HealthRecordService(ShelterData data, PersonService personService, AnimalService animalService)
        {
            _data = data;
            _personService = personService;
            _animalService = animalService;
        }

        public void AddHealthRecordToAnimal(Role currentRole, int animalId, HealthRecord healthRecord)
        {
            RequireCaregiver(currentRole);
            Animal animal = _animalService.FindAnimalById(animalId);
            animal.HealthRecords.Add(healthRecord);
            healthRecord.AnimalId = animalId;
        }
        
        public HealthRecord GetHealthRecordById(Role currentRole, int animalId, int healthRecordId)
        {
            RequireCaregiver(currentRole);
            Animal animal = _animalService.FindAnimalById(animalId);
            HealthRecord healthRecord = animal.HealthRecords.FirstOrDefault(hr => hr.Id == healthRecordId);
            if (healthRecord == null)
            {
                throw new ArgumentNullException($"Health record with ID {healthRecordId} not found for animal with ID {animalId}.");
            }
            return healthRecord;
        }

        public List<HealthRecord> GetAllHealthRecords(Role currentRole)
        {
            RequireCaregiver(currentRole);
            return _data.healthRecords;
        }

        public void CreateHealthRecord(Role currentRole, int animalId, string type, DateTime date, string performedBy)
        {
            RequireCaregiver(currentRole);
            Animal animal = _animalService.FindAnimalById(animalId);
            if (string.IsNullOrWhiteSpace(type))
            {
                throw new ArgumentNullException("Health record type cannot be empty.");
            }
            if (date > DateTime.Now)
            {
                throw new ArgumentException("Health record date cannot be in the future.");
            }
            if (string.IsNullOrWhiteSpace(performedBy))
            {
                throw new ArgumentNullException("Health record performed by cannot be empty.");
            }
            HealthRecord healthRecord = new HealthRecord(_data.NextHealthRecordId(), animalId, date, type, performedBy);
            animal.HealthRecords.Add(healthRecord);
            _data.AddHealthRecord(healthRecord);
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
