using Allatmenhely.Context;
using Allatmenhely.Helper;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Menus
{
    public class CaretakerMenu
    {
        private readonly ShelterContext _context;

        public CaretakerMenu(ShelterContext shelterContext)
        {
            _context = shelterContext;
        }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== GONDOZÓI MENÜ ===");
                Console.WriteLine("1. Összes állat listázása");
                Console.WriteLine("2. Új állat felvétele és elhelyezése kennelbe");
                Console.WriteLine("3. Állat adatainak módosítása");
                Console.WriteLine("4. Állat áthelyezése kennelbe");
                Console.WriteLine("5. Egészségügyi esemény rögzítése állathoz");
                Console.WriteLine("6. Állat egészségügyi előzményeinek megtekintése");
                Console.WriteLine("7. Örökbefogadási jelentkezések listázása");
                Console.WriteLine("8. Örökbefogadási jelentkezés elbírálása (próbaidő / elfogadás / elutasítás)");
                Console.WriteLine("0. Kijelentkezés");

                int choice = ConsoleHelper.ReadInt("Választás: ");
                try
                {
                    switch (choice)
                    {
                        case 1:
                            ListAllAnimals();
                            break;
                        case 2:
                            CreateNewAnimal();
                            break;
                        case 3:
                            UpdateAnimal();
                            break;
                        case 4:
                            AssignOrMoveAnimalToKennel();
                            break;
                        case 5:
                            AddHealthRecord();
                            break;
                        case 6:
                            ViewAnimalHealthRecords();
                            break;
                        case 7:
                            ListAdoptionApplications();
                            break;
                        case 8:
                            ProcessAdoptionApplication();
                            break;
                        case 0:
                            back = true;
                            continue;
                        default:
                            Console.WriteLine("Érvénytelen menüpont!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nHiba: {ex.Message}");
                }

                ConsoleHelper.Pause();
            }
        }

        private void ListAllAnimals()
        {
            Console.WriteLine("\n--- ÁLLATOK LISTÁJA ---");
            if (_context.AnimalService.GetAllAnimals().Count == 0)
            {
                Console.WriteLine("Nincs rögzített állat az adatbázisban.");
                return;
            }
            foreach (var a in _context.AnimalService.GetAllAnimals())
            {
                string kennelInfo = a.KennelId.HasValue ? $"Kennel ID: {a.KennelId}" : "Nincs kennelbe helyezve";
                Console.WriteLine($"[{a.Id}] {a.Name} | {a.Animaltype} ({a.Breed}), {a.Age} éves, {a.Gender} | {a.ArrivalDate.ToString("yyyy-MM-dd")} | Státusz: {a.Status} | {kennelInfo} {(a.AdoptionDate.HasValue ? " | Örökbefogadási dátum: " + a.AdoptionDate.Value.ToString("yyyy-MM-dd") : "")}");
            }
        }

        private void CreateNewAnimal()
        {
            Console.WriteLine("\n--- ÚJ ÁLLAT FELVÉTELE ---");
            string name = ConsoleHelper.ReadNonEmptyString("Név: ");
            AnimalType type = ConsoleHelper.ReadEnum<AnimalType>("Faj: ");
            string breed = ConsoleHelper.ReadNonEmptyString("Fajta: ");
            int age = ConsoleHelper.ReadInt("Életkor (év): ");
            AnimalGender gender = ConsoleHelper.ReadEnum<AnimalGender>("Nem: ");
            Console.WriteLine("Érkezes megadása? (1 = Igen, 0 = Nem (nem esetén a mai dátum lesz alkalmazva))");
            DateTime? arrivalDate;
            if (ConsoleHelper.ReadInt("Választás: ") == 1)
            {
                arrivalDate = ConsoleHelper.ReadDate("Erkezés dátuma: ");
            }
            else
            {
                arrivalDate = null;
            }
            AnimalStatus status = ConsoleHelper.ReadEnum<AnimalStatus>("Kezdeti státusz: ");
            var animal = _context.AnimalService.CreateAnimal(_context.CurrentRole, name, type, breed, age, gender, arrivalDate, status, new List<HealthRecord>());
            Console.WriteLine($"\nSikeres felvétel! Új állat ID: {animal.Id}");
            if (status != AnimalStatus.OROKBEFOGADOTT && status != AnimalStatus.PROBAIDON)
            {
                Console.WriteLine("\n--- ÁLLAT ELHELYEZÉSE ---");
                int targetKennelId = SelectKennelForAnimal(animal.Id);
                _context.KennelService.AddAnimalToKennel(_context.CurrentRole, targetKennelId, animal);
                Console.WriteLine("Az állat sikeresen elhelyezve a kiválasztott kennelbe!");
            }
        }

        private void UpdateAnimal()
        {
            ListAllAnimals();
            int id = ConsoleHelper.ReadInt("\nMódosítandó állat ID: ");
            var animal = _context.AnimalService.FindAnimalById(id);
            Console.WriteLine($"Jelenlegi adatok: {animal.Name}, {animal.Breed}, {animal.Age} éves, {animal.Status}");
            string name = ConsoleHelper.ReadNonEmptyString("Új név: ");
            AnimalType type = ConsoleHelper.ReadEnum<AnimalType>("Faj: ");
            string breed = ConsoleHelper.ReadNonEmptyString("Új fajta: ");
            int age = ConsoleHelper.ReadInt("Új életkor: ");
            AnimalGender gender = ConsoleHelper.ReadEnum<AnimalGender>("Nem: ");
            AnimalStatus status = ConsoleHelper.ReadEnum<AnimalStatus>("Új státusz: ");
            _context.AnimalService.UpdateAnimal(_context.CurrentRole, id, name, type, breed, age, gender, status);
            Console.WriteLine("Az állat adatai sikeresen frissítve!");
        }

        private void AssignOrMoveAnimalToKennel()
        {
            ListAllAnimals();
            int animalId = ConsoleHelper.ReadInt("\nÁllat ID: ");
            var animal = _context.AnimalService.FindAnimalById(animalId);
            if (animal.Status == AnimalStatus.OROKBEFOGADOTT)
            {
                throw new InvalidOperationException("Az örökbefogadott állatot nem lehet kennelbe helyezni.");
            }
            Console.WriteLine("\n--- ELÉRHETŐ KENNELEK ---");
            int targetKennelId = SelectKennelForAnimal(animalId);
            if (animal.KennelId.HasValue && animal.KennelId.Value != targetKennelId)
            {
                _context.KennelService.RemoveAnimalFromKennel(_context.CurrentRole, animal.KennelId.Value, animal);
            }
            _context.KennelService.AddAnimalToKennel(_context.CurrentRole, targetKennelId, animal);
            Console.WriteLine("Az állat sikeresen elhelyezve a kiválasztott kennelbe!");
        }

        private void AddHealthRecord()
        {
            ListAllAnimals();
            int animalId = ConsoleHelper.ReadInt("\nÁllat ID: ");
            var animal = _context.AnimalService.FindAnimalById(animalId);
            string type = ConsoleHelper.ReadNonEmptyString("Beavatkozás / vizsgálat leírása: ");
            DateTime date = ConsoleHelper.ReadDate("Dátum (pl. 2026-12-04): ");
            string performedBy = ConsoleHelper.ReadNonEmptyString("Állatorvos neve: ");
            _context.HealthRecordService.CreateHealthRecord(_context.CurrentRole, animalId, type, date, performedBy);
            Console.WriteLine("Egészségügyi bejegyzés sikeresen rögzítve!");
        }

        private void ViewAnimalHealthRecords()
        {
            ListAllAnimals();
            int animalId = ConsoleHelper.ReadInt("\nÁllat ID: ");
            var animal = _context.AnimalService.FindAnimalById(animalId);
            Console.WriteLine($"\n--- {animal.Name} EGÉSZSÉGÜGYI NAPLÓJA ---");
            if (animal.HealthRecords == null || animal.HealthRecords.Count == 0)
            {
                Console.WriteLine("Nincs rögzített egészségügyi esemény.");
                return;
            }
            foreach (var hr in animal.HealthRecords)
            {
                Console.WriteLine($"- {hr.Date:yyyy-MM-dd}: {hr.Type} (Orvos: {hr.PerformedBy})");
            }
        }

        private void ListAdoptionApplications()
        {
            Console.WriteLine("\n--- ÖRÖKBEFOGADÁSI JELENTKEZÉSEK ---");
            var apps = _context.AdoptionApplicationService.GetAllAdoptionApplications(_context.CurrentRole);
            if (apps.Count != 0)
            {
                foreach (var app in apps)
                {
                    var animal = _context.AnimalService.FindAnimalById(app.AnimalId);
                    var adopter = _context.AdopterService.FindAdopterById(app.AdopterId);
                    Console.WriteLine($"[{app.Id}] Dátum: {app.ApplicationDate:yyyy-MM-dd} | Állat: {animal.Name} (Állat ID: {app.AnimalId}) | Jelentkező: {adopter.Name} | Státusz: {app.Status}");
                }
                return;
            }
            Console.WriteLine("Nincs rögzített örökbefogadási jelentkezés.");
        }

        private void ProcessAdoptionApplication()
        {
            Console.WriteLine("\n---AKTÍV ÖRÖKBEFOGADÁSI JELENTKEZÉSEK ---");
            var applications = _context.AdoptionApplicationService.GetAllActiveAdoptionApplications(_context.CurrentRole);
            if (applications.Count != 0)
            {
                foreach (var application in applications)
                {
                    var animal = _context.AnimalService.FindAnimalById(application.AnimalId);
                    var adopter = _context.AdopterService.FindAdopterById(application.AdopterId);
                    Console.WriteLine($"[{application.Id}] Dátum: {application.ApplicationDate:yyyy-MM-dd} | Állat: {animal.Name} (Állat ID: {application.AnimalId}) | Jelentkező: {adopter.Name} | Státusz: {application.Status}");
                }
                int appId = ConsoleHelper.ReadInt("\nElbírálandó jelentkezés ID: ");
                var app = _context.AdoptionApplicationService.FindAdoptionApplicationById(_context.CurrentRole, appId);
                Console.WriteLine($"\nJelenlegi státusz: {app.Status}");
                ApplicationStatus newStatus = ConsoleHelper.ReadEnum<ApplicationStatus>("Új státusz kiválasztása:");
                int? returnKennelId = null;
                if (app.Status == ApplicationStatus.PROBAIDOS && newStatus == ApplicationStatus.ELUTASITOTT)
                {
                    Console.WriteLine("\nSikertelen próbaidő miatt válassz egy kennelt, ahová az állat visszakerül:");
                    returnKennelId = SelectKennelForAnimal(app.AnimalId);
                }
                string result = _context.AdoptionApplicationService.UpdateAdoptionApplicationStatus(_context.CurrentRole, appId, newStatus, returnKennelId);
                Console.WriteLine($"\n{result}");
                return;
            }
            Console.WriteLine("Nincs elbírálandó jelentkezés.");
        }

        private int SelectKennelForAnimal(int animalId)
        {
            foreach (var k in _context.KennelService.GetAllAvailableKennels(_context.CurrentRole, _context.AnimalService.GetAllAnimals().Find(a => a.Id == animalId)!.Animaltype))
            {
                Console.WriteLine($"[{k.Id}] Faj: {k.Animaltype} | Telítettség: {k.Animals.Count}/{k.Capacity} | Aktív: {(k.IsActive ? "Igen" : "Nem")}");
            }
            int targetKennelId = ConsoleHelper.ReadInt("Cél kennel ID: ");
            return targetKennelId;
        }
    }
}
