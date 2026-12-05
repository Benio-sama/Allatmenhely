using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using Allatmenhely.Logic.Logic;
using Allatmenhely.DAL.Repository;

namespace Allatmenhely
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Animal Shelter Management System!");

            ShelterContext shelterContext = new ShelterContext();

            shelterContext.AnimalService.GetAllAnimals().ForEach(animal =>
            {
                Console.WriteLine(animal.toString());
            });
            shelterContext.KennelService.GetAllKennels(Role.GONDOZO).ForEach(kennel =>
            {
                Console.WriteLine(kennel.toString());
            });
            shelterContext.AdoptionApplicationService.GetAllAdoptionApplications(Role.GONDOZO).ForEach(application =>
            {
                Console.WriteLine(application.toString());
            });
            shelterContext.AdopterService.GetAllAdopters().ForEach(adopter =>
            {
                Console.WriteLine(adopter.toString());
            });
            shelterContext.HealthRecordService.GetAllHealthRecords(Role.GONDOZO).ForEach(record =>
            {
                Console.WriteLine(record.toString());
            });
            shelterContext.SectorService.GetAllSectors(Role.ADMIN).ForEach(sector =>
            {
                Console.WriteLine(sector.toString());
            });
            shelterContext.CaretakerService.GetAllCaretakers().ForEach(caretaker =>
            {
                Console.WriteLine(caretaker.toString());
            });
            shelterContext.AdminService.GetAllAdmins(Role.ADMIN).ForEach(admin =>
            {
                Console.WriteLine(admin.toString());
            });

            Console.ReadKey();
        }
    }
}

