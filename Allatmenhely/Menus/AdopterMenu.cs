using Allatmenhely.Context;
using Allatmenhely.Helper;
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
                            var available = _context.AnimalService.SearchAnimals(status: AnimalStatus.OROKBEFOGADHATO);
                            foreach (var a in available)
                                Console.WriteLine($"[{a.Id}] {a.Name} ({a.Animaltype}, {a.Breed}, {a.Age} éves, {a.Gender})");
                            break;

                        case 2:
                            Console.WriteLine("Szűrés fajra? (1 = Igen, 0 = Mindegy)");
                            AnimalType? type = ConsoleHelper.ReadInt("Választás: ") == 1
                                ? ConsoleHelper.ReadEnum<AnimalType>("Faj:")
                                : null;
                            int? maxAge = ConsoleHelper.ReadOptionalInt("Maximum életkor (Enter = mindegy): ");

                            var filtered = _context.AnimalService.SearchAnimals(animalType: type, maxAge: maxAge, status: AnimalStatus.OROKBEFOGADHATO);
                            foreach (var a in filtered)
                                Console.WriteLine($"[{a.Id}] {a.Name} - {a.Animaltype}, {a.Age} éves");
                            break;

                        case 3:
                            foreach (var a in _context.AnimalService.GetAllAdoptableAnimals())
                            {
                                Console.WriteLine($"{a.Id} {a.Name} {a.Age} {a.Breed} {a.Gender} {a.Animaltype} {a.ArrivalDate}");
                            }
                                
                            int animalId = ConsoleHelper.ReadInt("Melyik állatra jelentkezel (Állat ID)? ");
                            var app = _context.AdoptionApplicationService.CreateAdoptionApplication(_context.CurrentRole, animalId, _context.CurrentUserId, DateTime.Now);
                            Console.WriteLine($"Sikeres jelentkezés! Jelentkezés ID: {app.Id}");
                            break;

                        case 4:
                            var myApps = _context.AdoptionApplicationService.FindAdoptionApplicationByAdopterId(_context.CurrentUserId);
                            foreach (var item in myApps)
                                Console.WriteLine(item.toString());
                            break;

                        case 0:
                            back = true;
                            continue;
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
