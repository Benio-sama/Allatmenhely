using Allatmenhely.Model.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.DAL.Repository
{
    public class AdopterRepository
    {
        public static List<Adopter> LoadAnimalsFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.adopters == null)
            {
                return new List<Adopter>();
            }
            else
            {
                return data.adopters;
            }
        }
    }
}
