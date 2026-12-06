using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System.Linq;


namespace Allatmenhely.Logic.Logic
{
    public class SectorService
    {
        private readonly ShelterData _data;
        private readonly PersonService _personService;

        public SectorService(ShelterData data, PersonService personService)
        {
            _data = data;
            _personService = personService;
        }

        public Sector FindSectorById(int id)
        {
            Sector sector = _data.sectors.FirstOrDefault(s => s.Id == id);
            if (sector == null)
            {
                throw new InvalidOperationException($"Sector with ID {id} not found");
            }
            return sector;
        }

        public Sector CreateSector(Role currentRole, string name, bool isActive, List<Kennel> kennels)
        {
            RequireAdministrator(currentRole);
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException("Sector name cannot be empty.");
            }
            if (kennels != null && kennels.Count > 10)
            {
                throw new InvalidOperationException("A sector can have at most 10 kennels.");
            }
            int id = _data.NextSectorId();
            Sector sector = new Sector(id, name, isActive, kennels ?? new List<Kennel>());
            _data.AddSector(sector);
            return sector;
        }

        public List<Sector> GetActiveSectors(Role currentRole)
        {
            RequireAdministrator(currentRole);
            return _data.sectors.Where(s => s.IsActive).ToList();
        }

        public List<Sector> GetInactiveSectors(Role currentRole)
        {
            RequireAdministrator(currentRole);
            return _data.sectors.Where(s => !s.IsActive).ToList();
        }

        public void UpdateSector(Role currentRole, int sectorId, string newName)
        {
            RequireAdministrator(currentRole);
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new ArgumentNullException("Sector name cannot be empty.");
            }
            Sector sector = FindSectorById(sectorId);
            sector.Name = newName;
        }

        public void DeactivateSector(Role currentRole, int sectorId)
        {
            RequireAdministrator(currentRole);
            Sector sector = FindSectorById(sectorId);
            if (!sector.IsActive)
            {
                throw new InvalidOperationException($"Sector with ID {sectorId} is already inactive.");
            }
            if (sector.Kennels.Any(k => k.IsActive))
            {
                throw new InvalidOperationException($"Cannot deactivate sector with ID {sectorId} because it still contains active kennels.");
            }
            sector.IsActive = false;
        }

        public void ActivateSector(Role currentRole, int sectorId)
        {
            RequireAdministrator(currentRole);
            Sector sector = FindSectorById(sectorId);
            sector.IsActive = true;
        }

        public List<Sector> GetAllSectors(Role currentRole)
        {
            RequireAdministrator(currentRole);
            return _data.sectors;
        }

        public List<Sector> GetAllAvailableSectors(Role currentRole)
        {
            RequireAdministrator(currentRole);
            return _data.sectors.Where(s => s.IsActive && s.Kennels.Count < 10).ToList();
        }

        public void AddKennelToSector(Role currentRole, int sectorId, Kennel kennel)
        {
            RequireAdministrator(currentRole);
            Sector sector = FindSectorById(sectorId);
            if (sector == null)
            {
                throw new ArgumentNullException($"Sector with ID {sectorId} not found");
            }
            if (kennel.Animals.Count > kennel.Capacity)
            {
                throw new InvalidOperationException($"Kennel with ID {kennel.Id} is full");
            }
            if (sector.Kennels.Count >= 10)
            {
                throw new InvalidOperationException($"Sector with ID {sector.Id} has reached its maximum capacity of 10 kennels");
            }
            if (sector.Kennels.Any(k => k.Id == kennel.Id))
            {
                throw new InvalidOperationException($"Kennel with ID {kennel.Id} is already in sector with ID {sector.Id}");
            }
            if (!sector.IsActive)
            {
                throw new InvalidOperationException($"Sector with ID {sector.Id} is inactive");
            }
            if (kennel.SectorId != null)
            {
                var currentSector = FindSectorById(kennel.SectorId.Value);
                currentSector.Kennels.Remove(kennel);
            }
            sector.Kennels.Add(kennel);
            kennel.SectorId = sector.Id;
        }

        private void RequireAdministrator(Role currentRole)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new UnauthorizedAccessException("To use this, you need to be an ADMIN!");
            }
        }
    }
}
    
