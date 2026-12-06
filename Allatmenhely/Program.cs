using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using Allatmenhely.Logic.Logic;
using Allatmenhely.DAL.Repository;
using System.Runtime.CompilerServices;
using Allatmenhely.Context;
using Allatmenhely.Menus;

namespace Allatmenhely
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Animal Shelter Management System!");

            ShelterContext shelterContext = new ShelterContext();

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("1. Belépés Adminisztrátorként");
                Console.WriteLine("2. Belépés Gondozóként");
                Console.WriteLine("3. Belépés Örökbefogadóként");
                Console.WriteLine("0. Kilépés");

                int choice = int.Parse(Console.ReadLine());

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
                }
            }

            Console.ReadKey();

        }
        private static void LoginAsAdopter(ShelterContext shelterContext)
        {
            foreach (var a in shelterContext.Data.adopters)
            {
                Console.WriteLine(a.toString());
            }

            Console.WriteLine("Válassz id-t:");
            int choice = int.Parse(Console.ReadLine());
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

            Console.WriteLine("Válassz id-t:");
            int choice = int.Parse(Console.ReadLine());
            shelterContext.CurrentRole = Role.GONDOZO;
            var caretaker = shelterContext.CaretakerService.FindCaretakerById(choice);
            shelterContext.CurrentUserId = caretaker.Id;
            new CaretakerMenu(shelterContext).Show();
        }
    }
}

