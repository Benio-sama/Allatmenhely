using Allatmenhely.Logic.Logic;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Allatmenhely.Tests
{
    public class LoadTests : TestBase
    {
        [Fact]
        public void LoadTest_CreateAndSearch_5000Animals_CompletesWithinTimeLimit()
        {
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 0; i < 5000; i++)
            {
                AnimalType type = (i % 2 == 0) ? AnimalType.KUTYA : AnimalType.MACSKA;
                AnimalGender gender = (i % 3 == 0) ? AnimalGender.NOSTENY : AnimalGender.KAN;
                _animalService.CreateAnimal(Role.GONDOZO, $"Allat_{i}", type, "Keverék", i % 15, gender, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            }

            for (int i = 0; i < 100; i++)
            {
                var result = _animalService.SearchAnimals(animalType: AnimalType.KUTYA, maxAge: 5, gender: AnimalGender.NOSTENY, status: AnimalStatus.OROKBEFOGADHATO);
                Assert.NotEmpty(result);
            }
            sw.Stop();
            Assert.Equal(5000, _data.animals.Count);
            Assert.True(sw.ElapsedMilliseconds < 2000, $"A terheléses teszt túl lassú volt: {sw.ElapsedMilliseconds} ms");
        }

        [Fact]
        public void LoadTest_1000SectorsAndKennels_AndStatisticsCalculation()
        {
            Stopwatch sw = Stopwatch.StartNew();

            for (int s = 0; s < 100; s++)
            {
                Sector sector = _sectorService.CreateSector(Role.ADMIN, $"Szektor_{s}", true, new List<Kennel>());
                for (int k = 0; k < 10; k++)
                {
                    Kennel kennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, true, new List<Animal>());
                    _sectorService.AddKennelToSector(Role.ADMIN, sector.Id, kennel);
                    Animal animal = _animalService.CreateAnimal(Role.GONDOZO, $"Kutya_{s}_{k}", AnimalType.KUTYA, "Vizsla", 2, AnimalGender.KAN, DateTime.Now.AddDays(-10), AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
                    _kennelService.AddAnimalToKennel(Role.GONDOZO, kennel.Id, animal);
                }
            }

            var stats = _statsService.GetIntakeStatistics(Role.ADMIN, DateTime.Now.AddDays(-30), DateTime.Now);

            sw.Stop();
            Assert.Equal(100, _data.sectors.Count);
            Assert.Equal(1000, _data.kennels.Count);
            Assert.Equal(1000, stats[AnimalType.KUTYA]);
            Assert.True(sw.ElapsedMilliseconds < 2000, $"A szektor/kennel terheléses teszt túl lassú volt: {sw.ElapsedMilliseconds} ms");
        }

        [Fact]
        public void LoadTest_2000AdoptionApplications_CreationAndLookup()
        {
            Animal animal = _animalService.CreateAnimal(Role.GONDOZO, "Népszerű", AnimalType.KUTYA, "Golden", 2, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            var sw = Stopwatch.StartNew();

            for (int i = 1; i <= 2000; i++)
            {
                Adopter adopter = new Adopter(i, $"Jelentkezo_{i}", $"user{i}@test.hu", "06300000000");
                _data.adopters.Add(adopter);
                _adoptionApplicationService.CreateAdoptionApplication(Role.JELENTKEZO, animal.Id, adopter.Id, DateTime.Now);
            }

            var appsForAnimal = _adoptionApplicationService.FindAdoptionApplicationByAnimalId(animal.Id);

            sw.Stop();
            Assert.Equal(2000, appsForAnimal.Count);
            Assert.True(sw.ElapsedMilliseconds < 2000, $"A jelentkezések terheléses tesztje túl lassú volt: {sw.ElapsedMilliseconds} ms");
        }
    }
}
