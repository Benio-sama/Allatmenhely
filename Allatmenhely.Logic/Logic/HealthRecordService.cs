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
            if (!_personService.IsCareGiver(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be a GONDOZO!");
            }
            Animal animal = _animalService.FindAnimalById(animalId);
            animal.HealthRecords.Add(healthRecord);
        }
        
        public HealthRecord GetHealthRecordById(Role currentRole, int animalId, int healthRecordId)
        {
            if (!_personService.IsCareGiver(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be a GONDOZO!");
            }
            Animal animal = _animalService.FindAnimalById(animalId);
            HealthRecord healthRecord = animal.HealthRecords.FirstOrDefault(hr => hr.Id == healthRecordId);
            if (healthRecord == null)
            {
                throw new InvalidOperationException($"Health record with ID {healthRecordId} not found for animal with ID {animalId}.");
            }
            return healthRecord;
        }
    }    
}
