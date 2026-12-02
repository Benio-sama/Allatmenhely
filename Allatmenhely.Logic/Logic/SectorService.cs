using System;
using System.Collections.Generic;
using System;
using System.Linq;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System.Linq;


namespace Allatmenhely.Logic.Logic
{
    public class SectorService
    {
        private readonly ShelterData _data;
        private readonly Kennel _kennel;
        private readonly Sector _sector;
        private readonly PersonService _personService;

        public SectorService(ShelterData data, Kennel kennel, Sector sector, PersonService personService)
        {
            _data = data;
            _kennel = kennel;
            _sector = sector;
            _personService = personService;
        }

        private Sector FindSectorByKennelId(int id)
        {
            Sector sector = _data.sectors.FirstOrDefault(s => s.kennels.Any(k => k.Id == id));
            if (sector == null)
            {
                throw new InvalidOperationException($"Sector with ID {id} not found");
            }
            return sector;
        }

        private Sector FindSectorById(int id)
        {
            return _data.sectors.FirstOrDefault(s => s.Id == id) ?? throw new InvalidOperationException($"Sector with ID {id} not found");
        }

        public Sector CreateSector(Role currentRole, string name, bool isActive, List<Kennel> kennels)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }
            int id = _data.NextSectorId();
            Sector sector = new Sector(id, name, isActive, kennels);
            _data.AddSector(sector);
            return sector;
        }
        
        public void AddKennelToSector(int secId, Kennel kennel, Role currentRole, Sector sector)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }
            sector = FindSectorById(secId);
            if (sector == null)
            {
                throw new InvalidOperationException($"Sector with ID {secId} not found");
            }
            if (kennel.Animals.Count > kennel.Capacity)
            {
                throw new InvalidOperationException($"Kennel with ID {kennel.Id} is full");
            }
            if (sector.Kennels.Count >= 10)
            {
                throw new InvalidOperationException($"Sector with ID {sector.Id} has reached its maximum capacity of 10 kennels");
            }
            sector.Kennels.Add(kennel);
        }
    }
}
    
