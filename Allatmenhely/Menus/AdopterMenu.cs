using Allatmenhely.Context;
using Allatmenhely.Helper;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Menus
{
    public class AdopterMenu
    {
        private readonly ShelterContext _context;

        public AdopterMenu(ShelterContext shelterContext)
        {
            _context = shelterContext;
        }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== ÖRÖKBEFOGADÓI MENÜ ===");
                Console.WriteLine("1. Örökbefogadható állatok listázása");
                Console.WriteLine("2. Állatok keresése (szűrés fajra, korra, nemre)");
                Console.WriteLine("3. Örökbefogadási jelentkezés leadása");
                Console.WriteLine("4. Saját jelentkezéseim megtekintése");
                Console.WriteLine("0. Kijelentkezés");

                int choice = ConsoleHelper.ReadInt("Választás: ");
                try
                {
                    switch (choice)
                    {
                        case 1:
                            var available = _context.AnimalService.GetAllAdoptableAnimals();
                            if (available.Count == 0)
                            {
                                Console.WriteLine("Nincs elérhető örökbefogadható állat.");
                                break;
                            }
                            foreach (var a in available)
                            {
                                Console.WriteLine($"[{a.Id}] {a.Name} ({a.Animaltype}, {a.Breed}, {a.Age} éves, {a.Gender}, {a.ArrivalDate.ToString("yyyy-MM-dd")})");
                                foreach (var h in a.HealthRecords)
                                {
                                    Console.WriteLine($"  - [{h.Id}] {h.Type} ({h.PerformedBy} {h.Date.ToString("yyyy-MM-dd")})");
                                }
                            }
                            break;

                        case 2:
                            Console.WriteLine("Szűrés fajra? (1 = Igen, 0 = Mindegy)");
                            AnimalType? type;
                            if (ConsoleHelper.ReadInt("Választás: ") == 1)
                            {
                                type = ConsoleHelper.ReadEnum<AnimalType>("Faj:");
                            }
                            else
                            {
                                type = null;
                            }
                            int? maxAge = ConsoleHelper.ReadOptionalInt("Maximum életkor (Enter = mindegy): ");
                            Console.WriteLine("Szűrés nemre? (1 = Igen, 0 = Mindegy)");
                            AnimalGender? gender;
                            if (ConsoleHelper.ReadInt("Választás: ") == 1)
                            {
                                gender = ConsoleHelper.ReadEnum<AnimalGender>("Nem:");
                            }
                            else
                            {
                                gender = null;
                            }
                            var filtered = _context.AnimalService.SearchAnimals(animalType: type, maxAge: maxAge, gender: gender, status: AnimalStatus.OROKBEFOGADHATO);
                            if (filtered.Count == 0)
                            {
                                Console.WriteLine("Nincs találat a megadott szűrési feltételeknek megfelelően.");
                                break;
                            }
                            foreach (var a in filtered)
                                Console.WriteLine($"[{a.Id}] {a.Name} - {a.Animaltype}, {a.Age} éves");
                            break;

                        case 3:
                            foreach (var a in _context.AnimalService.GetAllAdoptableAnimals())
                            {
                                Console.WriteLine($"[{a.Id}] {a.Name} ({a.Animaltype}, {a.Breed}, {a.Age} éves, {a.Gender}, {a.ArrivalDate.ToString("yyyy-MM-dd")})");
                            }
                            int animalId = ConsoleHelper.ReadInt("Melyik állatra jelentkezel (Állat ID)? ");
                            var animal = _context.AnimalService.FindAnimalById(animalId);
                            var app = _context.AdoptionApplicationService.CreateAdoptionApplication(_context.CurrentRole, animalId, _context.CurrentUserId, DateTime.Now);
                            Console.WriteLine($"Sikeres jelentkezés! Jelentkezés ID: {app.Id}");
                            break;

                        case 4:
                            var myApps = _context.AdoptionApplicationService.FindAdoptionApplicationByAdopterId(_context.CurrentUserId);
                            if (myApps.Count == 0)
                            {
                                Console.WriteLine("Nincsenek jelenkezések.");
                            }
                            foreach (var item in myApps)
                            {
                                var a = _context.AnimalService.FindAnimalById(item.AnimalId);
                                Console.WriteLine($"[{item.Id}] Dátum: {item.ApplicationDate:yyyy-MM-dd} | Állat: {a.Name} ({a.Animaltype}, {a.Breed}, {a.Age} éves, {a.Gender}) (Állat ID: {item.AnimalId}) | Státusz: {item.Status}");
                            }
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
    }
}
