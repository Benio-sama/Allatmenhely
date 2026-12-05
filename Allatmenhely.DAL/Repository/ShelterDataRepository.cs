using System;
using System.Text.Json;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System.Text.Json.Serialization;

namespace Allatmenhely.DAL.Repository
{
    public class ShelterDataRepository
    {
        private static readonly string path = "allatmenhely.json";

        public static ShelterData LoadShelterDataFromFile()
        {
            List<string> errorlist = new List<string>();
            string json = File.ReadAllText(path);

            var options = new JsonSerializerOptions{ PropertyNameCaseInsensitive = true, IncludeFields = true, Converters = { new JsonStringEnumConverter() } };
            ShelterData data = JsonSerializer.Deserialize<ShelterData>(json, options) ?? new ShelterData();
            data.sectors ??= new List<Sector>();
            data.kennels ??= new List<Kennel>();
            data.animals ??= new List<Animal>();
            data.adopters ??= new List<Adopter>();
            data.adoptionApplications ??= new List<AdoptionApplication>();
            data.healthRecords ??= new List<HealthRecord>();
            data.admins ??= new List<Admin>();
            data.caretakers ??= new List<Caretaker>();

            CheckAllDuplicateIds(data, errorlist);

            foreach(var sector in data.sectors)
            {
                sector.Kennels = data.kennels
                    .Where(k => k.SectorId == sector.Id)
                    .ToList();
            }
            foreach(var animal in data.animals)
            {
                animal.HealthRecords ??= new List<HealthRecord>();
                if (data.healthRecords.Any())
                {
                    animal.HealthRecords = data.healthRecords
                        .Where(hr => hr.AnimalId == animal.Id)
                        .ToList();
                }
            }
            foreach(var kennel in data.kennels)
            {
                kennel.Animals = data.animals
                    .Where(a => a.KennelId == kennel.Id)
                    .ToList();
            }

            ConnectionChecks(data, errorlist);
            SectorChecks(data.sectors, errorlist);
            KennelChecks(data.kennels, errorlist);
            AnimalChecks(data.animals, data.kennels, data.adoptionApplications, errorlist);
            HealthRecordChecks(data.healthRecords, data.animals, errorlist);
            AdopterChecks(data.adopters, errorlist);
            CaretakerChecks(data.caretakers, errorlist);
            AdminChecks(data.admins, errorlist);
            AdoptionApplicationChecks(data.adoptionApplications, data.adopters, data.animals, errorlist);

            if (errorlist.Count > 0)
            {
                string errorMessage = string.Join(Environment.NewLine, errorlist);
                throw new InvalidOperationException($"Data validation failed with the following errors:{Environment.NewLine}{errorMessage}");
            }
            return data;
        }

        private static void DuplicateIdCheck<T>(List<T> list, Func<T, int> getId, string entityName, List<string> errorlist)
        {
            var idGroups = list.GroupBy(getId);
            foreach (var group in idGroups)
            {
                if (group.Count() > 1)
                {
                    errorlist.Add($"Duplicate ID {group.Key} found in {entityName}.");
                }
            }
        }
        private static void CheckAllDuplicateIds(ShelterData data, List<string> errorlist)
        {
            DuplicateIdCheck(data.sectors, s => s.Id, "Sectors", errorlist);
            DuplicateIdCheck(data.kennels, k => k.Id, "Kennels", errorlist);
            DuplicateIdCheck(data.animals, a => a.Id, "Animals", errorlist);
            DuplicateIdCheck(data.adopters, ad => ad.Id, "Adopters", errorlist);
            DuplicateIdCheck(data.adoptionApplications, app => app.Id, "Adoption Applications", errorlist);
            DuplicateIdCheck(data.healthRecords, hr => hr.Id, "Health Records", errorlist);
            DuplicateIdCheck(data.admins, ad => ad.Id, "Admins", errorlist);
            DuplicateIdCheck(data.caretakers, c => c.Id, "Caretakers", errorlist);
        }
        private static void ConnectionChecks(ShelterData data, List<string> errorlist)
        {
            foreach (var animal in data.animals)
            {
                if (animal.KennelId.HasValue && !data.kennels.Any(k => k.Id == animal.KennelId.Value))
                {
                    errorlist.Add($"Animal with ID {animal.Id} has a KennelId {animal.KennelId} that does not exist.");
                }
            }
            foreach (var kennel in data.kennels)
            {
                if (kennel.SectorId == null)
                {
                    errorlist.Add($"Kennel with ID {kennel.Id} has no sector assigned.");
                }
                else if (!data.sectors.Any(s => s.Id == kennel.SectorId))
                {
                    errorlist.Add($"Kennel with ID {kennel.Id} has a SectorId {kennel.SectorId} that does not exist.");
                }
            }
            foreach (var record in data.healthRecords)
            {
                if (!data.animals.Any(a => a.Id == record.AnimalId))
                {
                    errorlist.Add($"Health record with ID {record.Id} has an AnimalId {record.AnimalId} that does not exist.");
                }
            }
            foreach (var application in data.adoptionApplications)
            {
                if (!data.animals.Any(a => a.Id == application.AnimalId))
                {
                    errorlist.Add($"Adoption application with ID {application.Id} has an AnimalId {application.AnimalId} that does not exist.");
                }
                if (!data.adopters.Any(ad => ad.Id == application.AdopterId))
                {
                    errorlist.Add($"Adoption application with ID {application.Id} has an AdopterId {application.AdopterId} that does not exist.");
                }
            }
        }
        private static void SectorChecks(List<Sector> sectors, List<string> errorlist)
        {
            foreach (var sector in sectors)
            {
                if (string.IsNullOrWhiteSpace(sector.Name))
                {
                    errorlist.Add($"Sector with ID {sector.Id} has no name.");
                }
                if (sector.Kennels.Count > 10)
                {
                    errorlist.Add($"Sector with ID {sector.Id} has more than 10 kennels.");
                }
                if (!sector.IsActive && sector.Kennels.Any(k => k.IsActive))
                {
                    errorlist.Add($"Sector with ID {sector.Id} is inactive but has active kennels.");
                }
            }

        }
        private static void KennelChecks(List<Kennel> kennels, List<string> errorlist)
        {
            foreach (var kennel in kennels)
            {
                if (kennel.Capacity <= 0)
                {
                    errorlist.Add($"Kennel with ID {kennel.Id} has a non-positive capacity.");
                }
                if (kennel.Capacity < kennel.Animals.Count)
                {
                    errorlist.Add($"Kennel with ID {kennel.Id} has more animals than its capacity.");
                }
                if (!kennel.IsActive && kennel.Animals.Any())
                {
                    errorlist.Add($"Kennel with ID {kennel.Id} is inactive but has animals.");
                }
                if (kennel.SectorId == null)
                {
                    errorlist.Add($"Kennel with ID {kennel.Id} has no sector assigned.");

                }
            }
        }
        private static void AnimalChecks(List<Animal> animals, List<Kennel> kennels, List<AdoptionApplication> adoptionApplications, List<string> errorlist)
        {
            foreach (var animal in animals)
            {
                if (string.IsNullOrWhiteSpace(animal.Name))
                {
                    errorlist.Add($"Animal with ID {animal.Id} has no name.");
                }
                if (string.IsNullOrWhiteSpace(animal.Breed))
                {
                    errorlist.Add($"Animal with ID {animal.Id} has no breed.");
                }
                if (animal.Age < 0)
                {
                    errorlist.Add($"Animal with ID {animal.Id} has a negative age.");
                }
                if (animal.ArrivalDate > DateTime.Now || animal.ArrivalDate == default)
                {
                    errorlist.Add($"Animal with ID {animal.Id} has an arrival date in the future or no arrival date.");
                }
                var kennel = kennels.FirstOrDefault(k => k.Id == animal.KennelId);
                if (kennel != null && kennel.Animaltype != animal.Animaltype)
                {
                    errorlist.Add($"Animal with ID {animal.Id} has a different animal type than its kennel.");
                }
                if (animal.Status == AnimalStatus.OROKBEFOGADOTT && animal.KennelId != null)
                {
                    errorlist.Add($"Animal with ID {animal.Id} is adopted but still has a kennel assigned.");
                }
                if (animal.Status == AnimalStatus.PROBAIDON && animal.KennelId != null)
                {
                    errorlist.Add($"Animal with ID {animal.Id} is on trial but has a kennel assigned.");
                }
                if (animal.Status != AnimalStatus.OROKBEFOGADOTT && animal.AdoptionDate.HasValue)
                {
                    errorlist.Add($"Animal with ID {animal.Id} has an adoption date but is not adopted.");
                }
                if (animal.AdoptionDate.HasValue && animal.AdoptionDate.Value < animal.ArrivalDate)
                {
                    errorlist.Add($"Animal with ID {animal.Id} has an adoption date before its arrival date.");
                }
                if (animal.Status == AnimalStatus.OROKBEFOGADOTT && !animal.AdoptionDate.HasValue)
                {
                    errorlist.Add($"Animal with ID {animal.Id} is adopted but has no adoption date.");
                }
                if (animal.Status == AnimalStatus.OROKBEFOGADOTT)
                {
                    if (!adoptionApplications.Where(app => app.AnimalId == animal.Id && app.Status == ApplicationStatus.ELFOGADOTT).ToList().Any())
                    {
                        errorlist.Add($"Animal with ID {animal.Id} is marked as adopted but has no accepted adoption applications.");
                    }
                }
                if (animal.Status == AnimalStatus.PROBAIDON)
                {
                    if (!adoptionApplications.Where(app => app.AnimalId == animal.Id && app.Status == ApplicationStatus.PROBAIDOS).ToList().Any())
                    {
                        errorlist.Add($"Animal with ID {animal.Id} is marked as on trial but has no active adoption applications.");
                    }
                }
            }
        }
        private static void HealthRecordChecks(List<HealthRecord> healthRecords, List<Animal> animals, List<string> errorlist)
        {
            foreach (var record in healthRecords)
            {
                if (string.IsNullOrWhiteSpace(record.Type))
                {
                    errorlist.Add($"Health record with ID {record.Id} has no type.");
                }
                if (record.Date > DateTime.Now || record.Date == default)
                {
                    errorlist.Add($"Health record with ID {record.Id} has a date in the future or no date.");
                }
                if (string.IsNullOrWhiteSpace(record.PerformedBy))
                {
                    errorlist.Add($"Health record with ID {record.Id} has no 'PerformedBy' information.");
                }
                if (animals.FirstOrDefault(a => a.Id == record.AnimalId)?.ArrivalDate > record.Date)
                {
                    errorlist.Add($"Health record with ID {record.Id} has a date before the animal's arrival date.");
                }
            }
        }
        private static void AdopterChecks(List<Adopter> adopters, List<string> errorlist)
        {
            foreach (var adopter in adopters)
            {
                if (string.IsNullOrWhiteSpace(adopter.Name))
                {
                    errorlist.Add($"Adopter with ID {adopter.Id} has no name.");
                }
                if (string.IsNullOrWhiteSpace(adopter.Email))
                {
                    errorlist.Add($"Adopter with ID {adopter.Id} has no email.");
                }
                if (string.IsNullOrWhiteSpace(adopter.Phone))
                {
                    errorlist.Add($"Adopter with ID {adopter.Id} has no phone number.");
                }
            }
        }
        private static void CaretakerChecks(List<Caretaker> caretakers, List<string> errorlist)
        {
            foreach (var caretaker in caretakers)
            {
                if (string.IsNullOrWhiteSpace(caretaker.Name))
                {
                    errorlist.Add($"Caretaker with ID {caretaker.Id} has no name.");
                }
            }
        }
        private static void AdminChecks(List<Admin> admins, List<string> errorlist)
        {
            foreach (var admin in admins)
            {
                if (string.IsNullOrWhiteSpace(admin.Name))
                {
                    errorlist.Add($"Admin with ID {admin.Id} has no name.");
                }
            }
        }
        private static void AdoptionApplicationChecks(List<AdoptionApplication> applications, List<Adopter> adopters, List<Animal> animals, List<string> errorlist)
        {
            var duplicateapplications = applications.GroupBy(a => (a.AdopterId, a.AnimalId));
            foreach (var group in duplicateapplications)
            {
                if (group.Count() > 1)
                {
                    errorlist.Add($"Duplicate adoption applications found for Adopter ID {group.Key.AdopterId} and Animal ID {group.Key.AnimalId}.");
                }
            }
            foreach (var application in applications)
            {
                if (application.ApplicationDate > DateTime.Now || application.ApplicationDate == default)
                {
                    errorlist.Add($"Adoption application with ID {application.Id} has an application date in the future or no application date.");
                }
                if (applications.Where(a => a.AnimalId == application.AnimalId && (a.Status == ApplicationStatus.PROBAIDOS || a.Status == ApplicationStatus.ELFOGADOTT)).ToList().Count > 1)
                {
                    errorlist.Add($"Animal ID {application.AnimalId} has more than one active applications.");
                }
                if (application.Status == ApplicationStatus.PROBAIDOS && animals.FirstOrDefault(a => a.Id == application.AnimalId)?.Status != AnimalStatus.PROBAIDON)
                {
                    errorlist.Add($"Adoption application with ID {application.Id} is on trial but the animal is not marked on trial.");
                }
                if (application.Status == ApplicationStatus.ELFOGADOTT && animals.FirstOrDefault(a => a.Id == application.AnimalId)?.Status != AnimalStatus.OROKBEFOGADOTT)
                {
                    errorlist.Add($"Adoption application with ID {application.Id} is accepted but the animal is not marked as adopted.");
                }
                if (application.ApplicationDate < animals.FirstOrDefault(a => a.Id == application.AnimalId)?.ArrivalDate)
                {
                    errorlist.Add($"Adoption application with ID {application.Id} has an application date before the animal's arrival date.");
                }
            }
        }
    }
}