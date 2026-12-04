using Allatmenhely.Model.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.DAL.Repository
{
    public class AdoptionApplicationRepository
    {
        public static List<AdoptionApplication> LoadAdoptionApplicationFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.adoptionApplications == null)
            {
                return new List<AdoptionApplication>();
            }
            else
            {
                return data.adoptionApplications;
            }
        }
    }
}
