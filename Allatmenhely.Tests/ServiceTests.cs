using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using Allatmenhely.Logic.Logic;
using System.Data;
using System.Text;

namespace Allatmenhely.Tests
{
    public class ServiceTests : TestBase
    {
        #region Sector Service Tests

        [Fact]
        public void Sector_AddKennel_Throws_WhenMax10KennelsReached()
        {
            Sector sector = _sectorService.CreateSector(Role.ADMIN, "A szektor", true, new List<Kennel>());
            for (int i = 0; i < 10; i++)
            {
                Kennel k = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, true, new List<Animal>());
                _sectorService.AddKennelToSector(Role.ADMIN, sector.Id, k);
            }

            Kennel extraKennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, true, new List<Animal>());
            Assert.Throws<InvalidOperationException>(() => _sectorService.AddKennelToSector(Role.ADMIN, sector.Id, extraKennel));
        }

        [Fact]
        public void Sector_AddKennel_Throws_WhenSectorIsInactive()
        {
            Sector sector = _sectorService.CreateSector(Role.ADMIN, "Inaktív szektor", false, new List<Kennel>());
            Kennel kennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.MACSKA, 3, true, new List<Animal>());

            Assert.Throws<InvalidOperationException>(() => _sectorService.AddKennelToSector(Role.ADMIN, sector.Id, kennel));
        }

        [Fact]
        public void Sector_Deactivate_Throws_WhenActiveKennelExists()
        {
            Sector sector = _sectorService.CreateSector(Role.ADMIN, "B szektor", true, new List<Kennel>());
            Kennel kennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, true, new List<Animal>());
            _sectorService.AddKennelToSector(Role.ADMIN, sector.Id, kennel);

            Assert.Throws<InvalidOperationException>(() => _sectorService.DeactivateSector(Role.ADMIN, sector.Id));
        }

        #endregion

        #region Kennel Service Tests

        [Fact]
        public void Kennel_AddAnimal_Throws_OnSpeciesMismatchOrFullCapacity()
        {
            Kennel dogKennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 1, true, new List<Animal>());
            Animal cat = _animalService.CreateAnimal(Role.GONDOZO, "Cirmi", AnimalType.MACSKA, "Házimacska", 2, AnimalGender.NOSTENY, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            Animal dog1 = _animalService.CreateAnimal(Role.GONDOZO, "Rex", AnimalType.KUTYA, "Németjuhász", 4, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            Animal dog2 = _animalService.CreateAnimal(Role.GONDOZO, "Morzsi", AnimalType.KUTYA, "Puli", 1, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            Assert.Throws<InvalidOperationException>(() => _kennelService.AddAnimalToKennel(Role.GONDOZO, dogKennel.Id, cat));

            _kennelService.AddAnimalToKennel(Role.GONDOZO, dogKennel.Id, dog1);
            Assert.Throws<InvalidOperationException>(() => _kennelService.AddAnimalToKennel(Role.GONDOZO, dogKennel.Id, dog2));
        }

        [Fact]
        public void Kennel_AddAnimal_Throws_WhenKennelIsInactive()
        {
            Kennel inactiveKennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, false, new List<Animal>());
            Animal dog = _animalService.CreateAnimal(Role.GONDOZO, "Buksi", AnimalType.KUTYA, "Keverék", 3, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            Assert.Throws<InvalidOperationException>(() => _kennelService.AddAnimalToKennel(Role.GONDOZO, inactiveKennel.Id, dog));
        }

        [Fact]
        public void Kennel_Deactivate_Throws_WhenNotEmpty_AndSucceeds_WhenEmpty()
        {
            Kennel kennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, true, new List<Animal>());
            Animal dog = _animalService.CreateAnimal(Role.GONDOZO, "Buksi", AnimalType.KUTYA, "Keverék", 3, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            _kennelService.AddAnimalToKennel(Role.GONDOZO, kennel.Id, dog);

            Assert.Throws<InvalidOperationException>(() => _kennelService.DeactivateKennel(Role.ADMIN, kennel.Id));

            _kennelService.RemoveAnimalFromKennel(Role.GONDOZO, kennel.Id, dog);
            _kennelService.DeactivateKennel(Role.ADMIN, kennel.Id);
            Assert.False(kennel.IsActive);
        }

        #endregion

        #region Animal Service & Health Record Tests


        [Fact]
        public void Animal_Create_Throws_OnInvalidInputName()
        {
            Assert.Throws<ArgumentNullException>(() => _animalService.CreateAnimal(Role.GONDOZO, "", AnimalType.KUTYA, "Keverék", 4, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>()));
        }

        [Theory]
        [InlineData("Bodri", -3, -1)]
        [InlineData("Bodri", 2, 5)] 
        public void Animal_Create_Throws_OnInvalidInputs(string name, int age, int daysOffset)
        {
            Assert.Throws<ArgumentException>(() => _animalService.CreateAnimal(Role.GONDOZO, name, AnimalType.KUTYA, "Keverék", age, AnimalGender.KAN, DateTime.Now.AddDays(daysOffset), AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>()));
        }

        [Fact]
        public void Animal_SearchAnimals_FiltersCorrectlyByMultipleCriteria()
        {
            _animalService.CreateAnimal(Role.GONDOZO, "Luna", AnimalType.MACSKA, "Sziámi", 2, AnimalGender.NOSTENY, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            _animalService.CreateAnimal(Role.GONDOZO, "Garfield", AnimalType.MACSKA, "Perzsa", 6, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            _animalService.CreateAnimal(Role.GONDOZO, "Max", AnimalType.KUTYA, "Beagle", 2, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            var results = _animalService.SearchAnimals(animalType: AnimalType.MACSKA, maxAge: 3, gender: AnimalGender.NOSTENY);

            Assert.Single(results);
            Assert.Equal("Luna", results[0].Name);
        }

        [Fact]
        public void HealthRecord_Create_AddsRecordForCaregiver_AndThrowsForAdopter()
        {
            Animal dog = _animalService.CreateAnimal(Role.GONDOZO, "Foltos", AnimalType.KUTYA, "Vizsla", 2, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            Assert.Throws<UnauthorizedAccessException>(() => _healthRecordService.CreateHealthRecord(Role.JELENTKEZO, dog.Id, "Oltás", DateTime.Now, "Dr. Kiss"));

            _healthRecordService.CreateHealthRecord(Role.GONDOZO, dog.Id, "Veszettség elleni oltás", DateTime.Now, "Dr. Kiss");
            Assert.Single(dog.HealthRecords);
        }

        #endregion

        #region Adoption Application Tests

        [Fact]
        public void Adoption_Create_Throws_OnDuplicateOrUnavailableAnimal()
        {
            Animal availableDog = _animalService.CreateAnimal(Role.GONDOZO, "Cézár", AnimalType.KUTYA, "Boxer", 3, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            Animal quarantineDog = _animalService.CreateAnimal(Role.GONDOZO, "Zénó", AnimalType.KUTYA, "Tacskó", 1, AnimalGender.KAN, DateTime.Now, AnimalStatus.KARANTENBAN, new List<HealthRecord>());
            Adopter adopter = new Adopter(1, "Kovács Anna", "anna@test.hu", "06201112233");
            _data.adopters.Add(adopter);

            Assert.Throws<InvalidOperationException>(() => _adoptionApplicationService.CreateAdoptionApplication(Role.JELENTKEZO, quarantineDog.Id, adopter.Id, DateTime.Now));

            _adoptionApplicationService.CreateAdoptionApplication(Role.JELENTKEZO, availableDog.Id, adopter.Id, DateTime.Now);
            Assert.Throws<InvalidOperationException>(() => _adoptionApplicationService.CreateAdoptionApplication(Role.JELENTKEZO, availableDog.Id, adopter.Id, DateTime.Now));
        }

        [Fact]
        public void Adoption_FullLifecycle_TrialAndSuccess_UpdatesStatusesAndKennel()
        {
            Kennel kennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.KUTYA, 2, true, new List<Animal>());
            Animal dog = _animalService.CreateAnimal(Role.GONDOZO, "Bobi", AnimalType.KUTYA, "Spániel", 2, AnimalGender.KAN, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            _kennelService.AddAnimalToKennel(Role.GONDOZO, kennel.Id, dog);

            Adopter adopter = new Adopter(1, "Nagy Béla", "bela@test.hu", "06701234567");
            _data.adopters.Add(adopter);

            AdoptionApplication app = _adoptionApplicationService.CreateAdoptionApplication(Role.JELENTKEZO, dog.Id, adopter.Id, DateTime.Now);

            _adoptionApplicationService.UpdateAdoptionApplicationStatus(Role.GONDOZO, app.Id, ApplicationStatus.PROBAIDOS);
            Assert.Equal(ApplicationStatus.PROBAIDOS, app.Status);
            Assert.Equal(AnimalStatus.PROBAIDON, dog.Status);
            Assert.DoesNotContain(dog, kennel.Animals);

            _adoptionApplicationService.UpdateAdoptionApplicationStatus(Role.GONDOZO, app.Id, ApplicationStatus.ELFOGADOTT);
            Assert.Equal(ApplicationStatus.ELFOGADOTT, app.Status);
            Assert.Equal(AnimalStatus.OROKBEFOGADOTT, dog.Status);
            Assert.NotNull(dog.AdoptionDate);
        }

        [Fact]
        public void Adoption_FailedTrial_ReturnsAnimalToTargetKennel()
        {
            Kennel oldKennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.MACSKA, 2, true, new List<Animal>());
            Kennel newKennel = _kennelService.CreateKennel(Role.ADMIN, AnimalType.MACSKA, 2, true, new List<Animal>());
            Animal cat = _animalService.CreateAnimal(Role.GONDOZO, "Mici", AnimalType.MACSKA, "Brit", 1, AnimalGender.NOSTENY, DateTime.Now, AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            _kennelService.AddAnimalToKennel(Role.GONDOZO, oldKennel.Id, cat);

            Adopter adopter = new Adopter(1, "Tóth Éva", "eva@test.hu", "06309876543");
            _data.adopters.Add(adopter);

            AdoptionApplication application = _adoptionApplicationService.CreateAdoptionApplication(Role.JELENTKEZO, cat.Id, adopter.Id, DateTime.Now);
            _adoptionApplicationService.UpdateAdoptionApplicationStatus(Role.GONDOZO, application.Id, ApplicationStatus.PROBAIDOS);

            Assert.Throws<ArgumentNullException>(() => _adoptionApplicationService.UpdateAdoptionApplicationStatus(Role.GONDOZO, application.Id, ApplicationStatus.ELUTASITOTT));

            _adoptionApplicationService.UpdateAdoptionApplicationStatus(Role.GONDOZO, application.Id, ApplicationStatus.ELUTASITOTT, newKennel.Id);
            Assert.Equal(ApplicationStatus.ELUTASITOTT, application.Status);
            Assert.Equal(AnimalStatus.OROKBEFOGADHATO, cat.Status);
            Assert.Contains(cat, newKennel.Animals);
        }

        #endregion

        #region Statistics Service Tests

        [Fact]
        public void Statistics_CalculatesIntakeAndAdoptionsBySpecies_AndValidatesDates()
        {
            DateTime start = new DateTime(2026, 10, 1);
            DateTime end = new DateTime(2026, 10, 31);

            _animalService.CreateAnimal(Role.GONDOZO, "K1", AnimalType.KUTYA, "Keverék", 2, AnimalGender.KAN, new DateTime(2026, 10, 1), AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());
            _animalService.CreateAnimal(Role.GONDOZO, "K2", AnimalType.KUTYA, "Puli", 3, AnimalGender.NOSTENY, new DateTime(2026, 10, 15), AnimalStatus.OROKBEFOGADOTT, new List<HealthRecord>()).AdoptionDate = new DateTime(2026, 10, 25);
            _animalService.CreateAnimal(Role.GONDOZO, "M1", AnimalType.MACSKA, "Sziámi", 1, AnimalGender.NOSTENY, new DateTime(2026, 10, 31), AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            _animalService.CreateAnimal(Role.GONDOZO, "K3", AnimalType.KUTYA, "Beagle", 4, AnimalGender.KAN, new DateTime(2026, 9, 15), AnimalStatus.OROKBEFOGADHATO, new List<HealthRecord>());

            var intakes = _statsService.GetIntakeStatistics(Role.ADMIN, start, end);
            var adoptions = _statsService.GetAdoptionStatistics(Role.ADMIN, start, end);

            Assert.Equal(2, intakes[AnimalType.KUTYA]);
            Assert.Equal(1, intakes[AnimalType.MACSKA]);
            Assert.Equal(1, adoptions[AnimalType.KUTYA]);
            Assert.Equal(0, adoptions[AnimalType.MACSKA]);

            Assert.Throws<ArgumentException>(() => _statsService.GetIntakeStatistics(Role.ADMIN, end, start));
            Assert.Throws<UnauthorizedAccessException>(() => _statsService.GetIntakeStatistics(Role.GONDOZO, start, end));
        }

        #endregion
    }
}