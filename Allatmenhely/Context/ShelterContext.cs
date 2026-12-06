using Allatmenhely.DAL.Repository;
using Allatmenhely.Logic.Logic;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Context
{
    public class ShelterContext
    {
        public ShelterData Data { get; }
        public PersonService PersonService { get; }
        public SectorService SectorService { get; }
        public KennelService KennelService { get; }
        public AnimalService AnimalService { get; }
        public AdopterService AdopterService { get; }
        public HealthRecordService HealthRecordService { get; }
        public AdoptionApplicationService AdoptionApplicationService { get; }
        public CaretakerService CaretakerService { get; }
        public StatisticsService StatisticsService { get; }
        public AdminService AdminService { get; } 

        public Role CurrentRole { get; set; }
        public int CurrentUserId { get; set; }

        public ShelterContext()
        {
            Data = ShelterDataRepository.LoadShelterDataFromFile();
            PersonService = new PersonService();
            SectorService = new SectorService(Data, PersonService);
            KennelService = new KennelService(Data, PersonService);
            AnimalService = new AnimalService(Data, PersonService);
            AdopterService = new AdopterService(Data);
            HealthRecordService = new HealthRecordService(Data, PersonService, AnimalService);
            AdoptionApplicationService = new AdoptionApplicationService(Data, PersonService, AnimalService, AdopterService, KennelService);
            CaretakerService = new CaretakerService(Data);
            StatisticsService = new StatisticsService(Data);
            AdminService = new AdminService(Data);
        }

    }
}
