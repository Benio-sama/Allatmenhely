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
            var options = new JsonSerializerOptions{ PropertyNameCaseInsensitive = true, IncludeFields = true };
            ShelterData data = JsonSerializer.Deserialize<ShelterData>(json, options);
            return data;
        }

        public static void SaveShelterDataToFile(ShelterData data)
        {
            var options = new JsonSerializerOptions{ PropertyNameCaseInsensitive = true, IncludeFields = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }
    }
}