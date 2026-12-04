using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using Allatmenhely.Logic.Logic;
using System.Text;

namespace Allatmenhely.Tests
{
    public abstract class TestBase
    {
        protected readonly ShelterData _data;
        protected readonly PersonService _personService;
        protected readonly SectorService _sectorService;
        protected readonly KennelService _kennelService;
        protected readonly AnimalService _animalService;
        protected readonly AdopterService _adopterService;
        protected readonly AdoptionApplicationService _adoptionApplicationService;
        protected readonly StatisticsService _statsService;
        protected readonly HealthRecordService _healthRecordService;
        public TestBase()
        {
            _data = new ShelterData();
            _personService = new PersonService();
            _sectorService = new SectorService(_data, _personService);
            _kennelService = new KennelService(_data, _personService);
            _animalService = new AnimalService(_data, _personService);
            _adopterService = new AdopterService(_data);
            _adoptionApplicationService = new AdoptionApplicationService(_data, _personService, _animalService, _adopterService, _kennelService);
            _statsService = new StatisticsService(_data);
            _healthRecordService = new HealthRecordService(_data, _personService, _animalService);
        }
    }
}
