using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using System.Text;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Logic.Logic
{
    public class StatisticsService
    {
        private readonly ShelterData _data;

        public StatisticsService(ShelterData data)
        {
            _data = data;
        }

        public Dictionary<AnimalType, int> GetIntakeStatistics(Role currentRole, DateTime startDate, DateTime endDate)
        {
            RequireAdministrator(currentRole);
            ValidateTimeRange(startDate, endDate);
            Dictionary<AnimalType, int> intakeStatistics = new Dictionary<AnimalType, int> 
            {
                { AnimalType.MACSKA, 0 },
                { AnimalType.KUTYA, 0 }
            };
            foreach (var animal in _data.animals)
            {
                if (animal.ArrivalDate.Date >= startDate.Date && animal.ArrivalDate.Date <= endDate.Date)
                {
                    if (intakeStatistics.ContainsKey(animal.Animaltype))
                    {
                        intakeStatistics[animal.Animaltype]++;
                    }
                    else
                    {
                        intakeStatistics[animal.Animaltype] = 1;
                    }
                }
            }
            return intakeStatistics;
        }

        public Dictionary<AnimalType, int> GetAdoptionStatistics(Role currentRole, DateTime startDate, DateTime endDate)
        {
            RequireAdministrator(currentRole);
            ValidateTimeRange(startDate, endDate);
            Dictionary<AnimalType, int> adoptionStatistics = new Dictionary<AnimalType, int>
            {
                { AnimalType.MACSKA, 0 },
                { AnimalType.KUTYA, 0 }
            };
            foreach (var animal in _data.animals)
            {
                if (animal.AdoptionDate.HasValue && animal.AdoptionDate.Value.Date >= startDate.Date && animal.AdoptionDate.Value.Date <= endDate.Date && animal.Status == AnimalStatus.OROKBEFOGADOTT)
                {
                    if (adoptionStatistics.ContainsKey(animal.Animaltype))
                    {
                        adoptionStatistics[animal.Animaltype]++;
                    }
                    else
                    {
                        adoptionStatistics[animal.Animaltype] = 1;
                    }
                }
            }
            return adoptionStatistics;
        }   

        private void ValidateTimeRange(DateTime startDate, DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException("Start date must be earlier than or equal to end date.");
            }
        }

        private void RequireAdministrator(Role currentRole)
        {
            if (currentRole != Role.ADMIN)
            {
                throw new UnauthorizedAccessException("To use this, you need to be an ADMIN!");
            }
        }
    }
}
