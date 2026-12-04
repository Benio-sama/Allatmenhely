using System.Collections.Generic;
using Allatmenhely.Model.Classes;

namespace Allatmenhely.DAL.Repository
{
    public class KennelRepository
    {
        public static List<Kennel> LoadAnimalsFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.kennels == null)
            {
                return new List<Kennel>();
            }
            else
            {
                return data.kennels;
            }
        }
    }
}
