using System.Collections.Generic;
using Allatmenhely.Model.Classes;

namespace Allatmenhely.DAL.Repository
{
    public class SectorRepository
    {
        public static List<Sector> LoadSectorsFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.sectors == null)
            {
                return new List<Sector>();
            }
            else
            {
                return data.sectors;
            }
        }
    }
}
