using System.Collections.Generic;
using Allatmenhely.Model.Classes;

namespace Allatmenhely.DAL.Repository
{
    public class AnimalRepository
    {
        public static List<Animal> LoadAnimalsFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.Animals == null)
            {
                return new List<Animal>();
            }
            else
            {
                return data.Animals;
            }
        }
    }
}
