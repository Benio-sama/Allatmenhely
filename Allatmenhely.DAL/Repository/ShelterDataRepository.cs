using System;
using System.Text.Json;
using Allatmenhely.Model.Classes;
using System.Text.Json.Serialization;

namespace Allatmenhely.DAL.Repository
{
    public class ShelterDataRepository
    {
        private static readonly string path = "allatmenhely.json";

        public static ShelterData LoadShelterDataFromFile()
        {
            string json = File.ReadAllText(path);
            var options = new JsonSerializerOptions{ PropertyNameCaseInsensitive = true, IncludeFields = true, Converters = { new JsonStringEnumConverter() } };
            ShelterData data = JsonSerializer.Deserialize<ShelterData>(json, options) ?? new ShelterData();
            data.sectors ??= new List<Sector>();
            data.kennels ??= new List<Kennel>();
            data.animals ??= new List<Animal>();
            data.adopters ??= new List<Adopter>();
            data.adoptionApplications ??= new List<AdoptionApplication>();
            data.healthRecords ??= new List<HealthRecord>();
            foreach (var sector in data.sectors)
            {
                sector.Kennels = data.kennels
                    .Where(k => k.SectorId == sector.Id)
                    .ToList();
            }
            foreach (var animal in data.animals)
            {
                animal.HealthRecords ??= new List<HealthRecord>();
                if (data.healthRecords.Any())
                {
                    animal.HealthRecords = data.healthRecords
                        .Where(hr => hr.AnimalId == animal.Id)
                        .ToList();
                }
            }
            foreach (var kennel in data.kennels)
            {
                kennel.Animals = data.animals
                    .Where(a => a.KennelId == kennel.Id)
                    .ToList();
            }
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