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
                Console.WriteLine("5. Szektor aktiválása");
                Console.WriteLine("6. Új kennel létrehozása és hozzárendelése szektorhoz");
                Console.WriteLine("7. Meglévő kennel hozzárendelése szektorhoz");
                Console.WriteLine("8. Kennel adatainak módosítása");
                Console.WriteLine("9. Kennel inaktiválása");
                Console.WriteLine("10. Kennel aktiválása");
                Console.WriteLine("11. Statisztikák lekérdezése (bekerülések és örökbefogadások)");
                Console.WriteLine("0. Kijelentkezés");

                int choice = ConsoleHelper.ReadInt("Választás: ");
                try
                {
                    switch (choice)
                    {
                        case 1:
                            ListSectorsAndKennels(_context.SectorService.GetAllSectors(_context.CurrentRole));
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
                            ActivateSector();
                            break;
                        case 6:
                            CreateAndAssignKennel();
                            break;
                        case 7:
                            AssignExistingKennelToSector();
                            break;
                        case 8:
                            UpdateKennel();
                            break;
                        case 9:
                            DeactivateKennel();
                            break;
                        case 10:
                            ActivateKennel();
                            break;
                        case 11:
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

        private void ListSectorsAndKennels(List<Sector> sectors)
        {
            Console.WriteLine("\n--- SZEKTOROK ÉS KENNELEK ---");
            if (sectors.Count == 0)
            {
                Console.WriteLine("Nincs rögzített szektor a rendszerben.");
                return;
            }
            foreach (var sector in sectors)
            {
                Console.WriteLine($"\nSzektor [{sector.Id}] - {sector.Name} | Aktív: {(sector.IsActive ? "Igen" : "Nem")} | Kennelek száma: {sector.Kennels.Count}/10");
                if (sector.Kennels.Count == 0)
                {
                    Console.WriteLine("  (Nincs hozzárendelt kennel)");
                }
                else
                {
                    foreach (var kennel in sector.Kennels)
                    {
                        Console.WriteLine($"  - Kennel [{kennel.Id}] | Faj: {kennel.Animaltype} | Telítettség: {kennel.Animals.Count}/{kennel.Capacity} | Aktív: {(kennel.IsActive ? "Igen" : "Nem")}");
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
            ListSectorsAndKennels(_context.SectorService.GetAllSectors(_context.CurrentRole));
            int id = ConsoleHelper.ReadInt("\nMódosítandó szektor ID: ");
            var sector = _context.SectorService.FindSectorById(id);
            string newName = ConsoleHelper.ReadNonEmptyString("Új név: ");
            _context.SectorService.UpdateSector(_context.CurrentRole, id, newName);
            Console.WriteLine("Szektor neve sikeresen frissítve!");
        }

        private void DeactivateSector()
        {
            ListSectorsAndKennels(_context.SectorService.GetActiveSectors(_context.CurrentRole));
            int id = ConsoleHelper.ReadInt("\nInaktiválandó szektor ID: ");
            _context.SectorService.DeactivateSector(_context.CurrentRole, id);
            Console.WriteLine("Szektor sikeresen inaktiválva!");
        }

        private void ActivateSector()
        {
            ListSectorsAndKennels(_context.SectorService.GetInactiveSectors(_context.CurrentRole));
            int id = ConsoleHelper.ReadInt("\nAktiválandó szektor ID: ");
            _context.SectorService.ActivateSector(_context.CurrentRole, id);
            Console.WriteLine("Szektor sikeresen aktiválva!");
        }

        private void CreateAndAssignKennel()
        {
            ListSectorsAndKennels(_context.SectorService.GetAllAvailableSectors(_context.CurrentRole));
            int sectorId = ConsoleHelper.ReadInt("\nMelyik szektorhoz adjuk hozzá (Szektor ID)? ");
            var sector = _context.SectorService.FindSectorById(sectorId);
            AnimalType type = ConsoleHelper.ReadEnum<AnimalType>("Milyen faj számára készül a kennel?");
            int capacity = ConsoleHelper.ReadInt("Maximális férőhely (kapacitás): ");
            var kennel = _context.KennelService.CreateKennel(_context.CurrentRole, type, capacity, true, new List<Animal>());
            _context.SectorService.AddKennelToSector(_context.CurrentRole, sectorId, kennel);
            Console.WriteLine($"Kennel sikeresen létrehozva (ID: {kennel.Id}) és hozzárendelve a(z) {sectorId} azonosítójú szektorhoz!");
        }

        private void AssignExistingKennelToSector()
        {
            ListSectorsAndKennels(_context.SectorService.GetAllAvailableSectors(_context.CurrentRole));
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            foreach (var k in _context.KennelService.GetAllKennels(_context.CurrentRole))
            {
                Console.WriteLine($"[{k.Id}] Faj: {k.Animaltype} | Kapacitás: {k.Capacity} | Szektor ID: {k.SectorId} | Aktív: {(k.IsActive ? "Igen" : "Nem")}");
            }
            int sectorId = ConsoleHelper.ReadInt("\nCél szektor ID: ");
            var sector = _context.SectorService.FindSectorById(sectorId);
            int kennelId = ConsoleHelper.ReadInt("Kennel ID: ");
            var kennel = _context.KennelService.FindKennelById(kennelId);
            _context.SectorService.AddKennelToSector(_context.CurrentRole, sectorId, kennel);
            Console.WriteLine("Kennel sikeresen hozzárendelve a szektorhoz!");
        }

        private void UpdateKennel()
        {
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            foreach (var kennel in _context.KennelService.GetAllKennels(_context.CurrentRole))
            {
                Console.WriteLine($"[{kennel.Id}] Faj: {kennel.Animaltype} | Telítettség: {kennel.Animals.Count}/{kennel.Capacity} | Aktív: {(kennel.IsActive ? "Igen" : "Nem")}");
            }
            int id = ConsoleHelper.ReadInt("\nMódosítandó kennel ID: ");
            var changekennel = _context.KennelService.FindKennelById(id);
            AnimalType type = changekennel.Animaltype;
            if (changekennel.Animals.Count == 0)
            {
                type = ConsoleHelper.ReadEnum<AnimalType>("Új állatfaj:");
            }
            int capacity = ConsoleHelper.ReadInt("Új maximális kapacitás: ");
            _context.KennelService.UpdateKennel(_context.CurrentRole, id, type, capacity);
            Console.WriteLine("Kennel adatai sikeresen frissítve!");
        }

        private void DeactivateKennel()
        {
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            var kennels = _context.KennelService.GetActiveKennels(_context.CurrentRole);
            if (kennels.Count == 0)
            {
                Console.WriteLine("Nincs aktív kennel a rendszerben.");
                return;
            }
            foreach (var kennel in kennels)
            {
                Console.WriteLine($"[{kennel.Id}] Faj: {kennel.Animaltype} | Telítettség: {kennel.Animals.Count}/{kennel.Capacity} | Aktív: {(kennel.IsActive ? "Igen" : "Nem")}");
            }
            int id = ConsoleHelper.ReadInt("\nInaktiválandó kennel ID: ");
            _context.KennelService.DeactivateKennel(_context.CurrentRole, id);
            Console.WriteLine("Kennel sikeresen inaktiválva!");
        }

        private void ActivateKennel()
        {
            Console.WriteLine("\n--- ÖSSZES KENNEL ---");
            var kennels = _context.KennelService.GetInactiveKennels(_context.CurrentRole);
            if (kennels.Count == 0)
            {
                Console.WriteLine("Nincs inaktív kennel a rendszerben.");
                return;
            }
            foreach (var kennel in kennels)
            {
                Console.WriteLine($"[{kennel.Id}] Faj: {kennel.Animaltype} | Telítettség: {kennel.Animals.Count}/{kennel.Capacity} | Aktív: {(kennel.IsActive ? "Igen" : "Nem")}");
            }
            int id = ConsoleHelper.ReadInt("\nAktiválandó kennel ID: ");
            _context.KennelService.ActivateKennel(_context.CurrentRole, id);
            Console.WriteLine("Kennel sikeresen aktiválva!");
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
            foreach (var item in intakes)
            {
                Console.WriteLine($"  - {item.Key}: {item.Value} db");
            }
            Console.WriteLine("\nÖrökbe fogadott állatok száma fajonként:");
            foreach (var item in adoptions)
            {
                Console.WriteLine($"  - {item.Key}: {item.Value} db");
            }
        }
    }
}
