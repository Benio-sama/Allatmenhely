using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using Allatmenhely.Logic.Logic;
using Allatmenhely.DAL.Repository;
using System.Runtime.CompilerServices;
using Allatmenhely.Context;
using Allatmenhely.Menus;
using Allatmenhely.Helper;

namespace Allatmenhely
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ShelterContext shelterContext;
            try 
            {
                shelterContext = new ShelterContext();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba az adatok inicializálása közben: {ex.Message}");
                return;
            }

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== ÁLLATMENHELY NYILVÁNTARTÓ RENDSZER ===");
                Console.WriteLine("1. Belépés Adminisztrátorként");
                Console.WriteLine("2. Belépés Gondozóként");
                Console.WriteLine("3. Belépés Örökbefogadóként");
                Console.WriteLine("0. Kilépés");

                int choice = ConsoleHelper.ReadInt("Válassz egy opciót: ");
                try
                {
                    switch (choice)
                    {
                        case 1:
                            shelterContext.CurrentRole = Role.ADMIN;
                            new AdminMenu(shelterContext).Show();
                            break;

                        case 2:
                            LoginAsCaretaker(shelterContext);
                            break;

                        case 3:
                            LoginAsAdopter(shelterContext);
                            break;

                        case 0:
                            Console.WriteLine("Viszlát!");
                            exit = true;
                            break;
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

            Console.ReadKey();

        }
        private static void LoginAsAdopter(ShelterContext shelterContext)
        {
            foreach (var a in shelterContext.Data.adopters)
            {
                Console.WriteLine(a.toString());
            }
            int choice = ConsoleHelper.ReadInt("Válassz id-t: ");
            shelterContext.CurrentRole = Role.JELENTKEZO;
            var adopter = shelterContext.AdopterService.FindAdopterById(choice);
            shelterContext.CurrentUserId = adopter.Id;
            new AdopterMenu(shelterContext).Show();
        }

        private static void LoginAsCaretaker(ShelterContext shelterContext)
        {
            foreach (var a in shelterContext.Data.caretakers)
            {
                Console.WriteLine(a.toString());
            }
            int choice = ConsoleHelper.ReadInt("Válassz id-t: ");
            shelterContext.CurrentRole = Role.GONDOZO;
            var caretaker = shelterContext.CaretakerService.FindCaretakerById(choice);
            shelterContext.CurrentUserId = caretaker.Id;
            new CaretakerMenu(shelterContext).Show();
        }
    }
}

