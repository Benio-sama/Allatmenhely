using Allatmenhely.Context;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using Allatmenhely.Helper;

namespace Allatmenhely.Menus
{
    public class AdminMenu
    {
        private readonly ShelterContext _context;

        public AdminMenu(ShelterContext context)
        {
            this._context = context;
        }

        public void Show()
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine("=== ADMINISZTRÁTORI MENÜ ===");
                Console.WriteLine("1. Szektorok és kennelek listázása");
                Console.WriteLine("2. Új szektor létrehozása");
                Console.WriteLine("3. Szektor adatainak módosítása");
                Console.WriteLine("4. Szektor inaktiválása");
                Console.WriteLine("5. Új kennel létrehozása és hozzárendelése szektorhoz");
                Console.WriteLine("6. Meglévő kennel hozzárendelése szektorhoz");
                Console.WriteLine("7. Kennel adatainak módosítása");
                Console.WriteLine("8. Kennel inaktiválása");
                Console.WriteLine("9. Statisztikák lekérdezése (bekerülések és örökbefogadások)");
                Console.WriteLine("0. Kijelentkezés");

                int choice = ConsoleHelper.ReadInt("Választás: ");
                try
                {
                    switch (choice)
                    {
                        case 1:
                            ListSectorsAndKennels();
                            break;
                        case 2:
                            CreateSector();
                            break;
                        case 3:
                            UpdateSector();
                            break;
                        case 4:
                            DeactivateSector();
                            break;
                        case 5:
                            CreateAndAssignKennel();
                            break;
                        case 6:
                            AssignExistingKennelToSector();
                            break;
                        case 7:
                            UpdateKennel();
                            break;
                        case 8:
                            DeactivateKennel();
                            break;
                        case 9:
                            ShowStatistics();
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

        private void ListSectorsAndKennels()
        {
            Console.WriteLine("\n--- SZEKTOROK ÉS KENNELEK ---");
            if (_context.Data.sectors.Count == 0)
            {
                Console.WriteLine("Nincs rögzített szektor a rendszerben.");
                return;
            }

            foreach (var s in _context.Data.sectors)
            {
                Console.WriteLine($"\nSzektor [{s.Id}] - {s.Name} | Aktív: {(s.IsActive ? "Igen" : "Nem")} | Kennelek száma: {s.Kennels.Count}/10");
                if (s.Kennels.Count == 0)
                {
                    Console.WriteLine("  (Nincs hozzárendelt kennel)");
                }
                else
                {
                    foreach (var k in s.Kennels)
                    {
                        Console.WriteLine($"  -> Kennel [{k.Id}] | Faj: {k.Animaltype} | Telítettség: {k.Animals.Count}/{k.Capacity} | Aktív: {(k.IsActive ? "Igen" : "Nem")}");
                    }
                }
            }
        }

        private void CreateSector()
        {
            Console.WriteLine("\n--- ÚJ SZEKTOR LÉTREHOZÁSA ---");
            string name = ConsoleHelper.ReadNonEmptyString("Szektor neve: ");
            var sector = _context.SectorService.CreateSector(_context.CurrentRole, name, true, new List<Kennel>());
            Console.WriteLine($"Szektor sikeresen létrehozva! ID: {sector.Id}, Név: {sector.Name}");
        }

        private void UpdateSector()
        {
            ListSectorsAndKennels();
            int id = ConsoleHelper.ReadInt("\nMódosítandó szektor ID: ");
            string newName = ConsoleHelper.ReadNonEmptyString("Új név: ");

            _context.SectorService.UpdateSector(_context.CurrentRole, id, newName);
            Console.WriteLine("Szektor neve sikeresen frissítve!");
        }

        private void DeactivateSector()
        {
            ListSectorsAndKennels();
            int id = ConsoleHelper.ReadInt("\nInaktiválandó szektor ID: ");

            _context.SectorService.DeactivateSector(_context.CurrentRole, id);
            Console.WriteLine("Szektor sikeresen inaktiválva!");
        }

        private void CreateAndAssignKennel()
        {
            ListSectorsAndKennels();
            int sectorId = ConsoleHelper.ReadInt("\nMelyik szektorhoz adjuk hozzá (Szektor ID)? ");
            AnimalType type = ConsoleHelper.ReadEnum<AnimalType>("Milyen faj számára készül a kennel?");
            int capacity = ConsoleHelper.ReadInt("Maximális férőhely (kapacitás): ");

            var kennel = _context.KennelService.CreateKennel(_context.CurrentRole, type, capacity, true, new List<Animal>());
            _context.SectorService.AddKennelToSector(_context.CurrentRole, sectorId, kennel);

            Console.WriteLine($"Kennel sikeresen létrehozva (ID: {kennel.Id}) és hozzárendelve a(z) {sectorId} azonosítójú szektorhoz!");
        }

        private void AssignExistingKennelToSector()
        {
            ListSectorsAndKennels();
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            foreach (var k in _context.Data.kennels)
            {
                Console.WriteLine($"[{k.Id}] Faj: {k.Animaltype} | Kapacitás: {k.Capacity} | Szektor ID: {k.SectorId} | Aktív: {(k.IsActive ? "Igen" : "Nem")}");
            }

            int sectorId = ConsoleHelper.ReadInt("\nCél szektor ID: ");
            int kennelId = ConsoleHelper.ReadInt("Kennel ID: ");

            var kennel = _context.KennelService.FindKennelById(kennelId);
            if (kennel == null)
                throw new InvalidOperationException($"Nem található kennel a következő ID-val: {kennelId}");

            _context.SectorService.AddKennelToSector(_context.CurrentRole, sectorId, kennel);
            Console.WriteLine("Kennel sikeresen hozzárendelve a szektorhoz!");
        }

        private void UpdateKennel()
        {
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            foreach (var k in _context.Data.kennels)
            {
                Console.WriteLine($"[{k.Id}] Faj: {k.Animaltype} | Telítettség: {k.Animals.Count}/{k.Capacity} | Aktív: {(k.IsActive ? "Igen" : "Nem")}");
            }

            int id = ConsoleHelper.ReadInt("\nMódosítandó kennel ID: ");
            AnimalType type = ConsoleHelper.ReadEnum<AnimalType>("Új állatfaj:");
            int capacity = ConsoleHelper.ReadInt("Új maximális kapacitás: ");

            _context.KennelService.UpdateKennel(_context.CurrentRole, id, type, capacity);
            Console.WriteLine("Kennel adatai sikeresen frissítve!");
        }

        private void DeactivateKennel()
        {
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            foreach (var k in _context.Data.kennels)
            {
                Console.WriteLine($"[{k.Id}] Faj: {k.Animaltype} | Telítettség: {k.Animals.Count}/{k.Capacity} | Aktív: {(k.IsActive ? "Igen" : "Nem")}");
            }

            int id = ConsoleHelper.ReadInt("\nInaktiválandó kennel ID: ");
            _context.KennelService.DeactivateKennel(_context.CurrentRole, id);
            Console.WriteLine("Kennel sikeresen inaktiválva!");
        }

        private void ShowStatistics()
        {
            Console.WriteLine("\n--- STATISZTIKÁK LEKÉRDEZÉSE ---");
            DateTime startDate = ConsoleHelper.ReadDate("Időszak kezdete (pl. 2026-01-01): ");
            DateTime endDate = ConsoleHelper.ReadDate("Időszak vége (pl. 2026-12-31): ");

            var intakes = _context.StatisticsService.GetIntakeStatistics(_context.CurrentRole, startDate, endDate);
            var adoptions = _context.StatisticsService.GetAdoptionStatistics(_context.CurrentRole, startDate, endDate);

            Console.WriteLine($"\nStatisztika ({startDate:yyyy-MM-dd} - {endDate:yyyy-MM-dd}):");
            Console.WriteLine("\nBekerült állatok száma fajonként:");
            foreach (var kvp in intakes)
            {
                Console.WriteLine($"  - {kvp.Key}: {kvp.Value} db");
            }

            Console.WriteLine("\nÖrökbe fogadott állatok száma fajonként:");
            foreach (var kvp in adoptions)
            {
                Console.WriteLine($"  - {kvp.Key}: {kvp.Value} db");
            }
        }
    }
}
