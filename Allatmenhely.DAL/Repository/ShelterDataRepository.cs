using System;
using System.Text.Json;
using Allatmenhely.Model.Classes;

namespace Allatmenhely.DAL.Repository
{
    public class ShelterDataRepository
    {
        private static readonly string path = "allatmenhely.json";

        public static ShelterData LoadShelterDataFromFile()
        {
            string json = File.ReadAllText(path);

            ShelterData data = JsonSerializer.Deserialize<ShelterData>(json);

            return data;
        }

        public static void SaveShelterDataToFile(ShelterData data)
        {
            string json = JsonSerializer.Serialize(data);
            File.WriteAllText(path, json);
        }
    }
}