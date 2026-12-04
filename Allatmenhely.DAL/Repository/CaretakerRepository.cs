using Allatmenhely.Model.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.DAL.Repository
{
    public class CaretakerRepository
    {
        public static List<Caretaker> LoadAnimalsFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.caretakers == null)
            {
                return new List<Caretaker>();
            }
            else
            {
                return data.caretakers;
            }
        }
    }
}
