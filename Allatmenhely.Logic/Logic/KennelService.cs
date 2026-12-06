using System;
using System.Collections.Generic;
using System.Linq;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Logic.Logic
{
    public class KennelService
    {
        private readonly ShelterData _data;
        private readonly PersonService _personService;

        public KennelService(ShelterData data, PersonService personService)
        {
            _data = data;
            _personService = personService;
        }

        public Kennel CreateKennel(Role currentRole, AnimalType animalType, int capacity, bool isActive, List<Animal> animals)
        {
            RequireAdministrator(currentRole);
            int id = _data.NextKennelId();
            if (capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            Kennel kennel = new Kennel(id, animalType, capacity, isActive, animals ?? new List<Animal>());
            _data.AddKennel(kennel);
            return kennel;
        }

        public void UpdateKennel(Role currentRole, int kennelId, AnimalType newAnimalType, int newCapacity)
        {
            RequireAdministrator(currentRole);
            Kennel kennel = FindKennelById(kennelId);
            if (newCapacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            if (newCapacity < kennel.Animals.Count)
            {
                throw new InvalidOperationException($"Cannot reduce capacity to {newCapacity}, because the kennel currently holds {kennel.Animals.Count} animals.");
            }
            if (kennel.Animals.Count > 0 && kennel.Animaltype != newAnimalType)
            {
                throw new InvalidOperationException("Cannot change kennel animal type while there are animals inside.");
            }
            kennel.Animaltype = newAnimalType;
            kennel.Capacity = newCapacity;
        }

        public List<Kennel> GetActiveKennels(Role currentRole)
        {
            RequireAdministrator(currentRole);
            return _data.kennels.Where(k => k.IsActive).ToList();
        }

        public List<Kennel> GetInactiveKennels(Role currentRole)
        {
            RequireAdministrator(currentRole);
            return _data.kennels.Where(k => !k.IsActive).ToList();
        }

        public void DeactivateKennel(Role currentRole, int kennelId)
        {
            RequireAdministrator(currentRole);
            Kennel kennel = FindKennelById(kennelId);
            if (!kennel.IsActive)
            {
                throw new InvalidOperationException($"Kennel with ID {kennelId} is already inactive.");
            }
            if (kennel.Animals.Count > 0)
            {
                throw new InvalidOperationException($"Cannot deactivate kennel with ID {kennelId} while it still contains {kennel.Animals.Count} animals.");
            }
            kennel.IsActive = false;
        }

        public void ActivateKennel(Role currentRole, int kennelId)
        {
            RequireAdministrator(currentRole);
            Kennel kennel = FindKennelById(kennelId);
            if (kennel.IsActive)
            {
                throw new InvalidOperationException($"Kennel with ID {kennelId} is already active.");
            }
            kennel.IsActive = true;
        }

        public Kennel FindKennelById(int kennelId)
        {
            Kennel kennel = _data.kennels.FirstOrDefault(k => k.Id == kennelId);
            if (kennel == null)
            {
                throw new InvalidOperationException($"Kennel with ID {kennelId} not found");
            }
            return kennel;
        }

        public void AddAnimalToKennel(Role currentRole, int kennelId, Animal animal)
        {
            RequireCaregiver(currentRole);
            Kennel kennel = FindKennelById(kennelId);
            if (kennel.Animals.Count >= kennel.Capacity)
            {
                throw new InvalidOperationException($"Kennel with ID {kennelId} has reached its maximum capacity of {kennel.Capacity} animals");
            }
            if (kennel.Animaltype != animal.Animaltype)
            {
                throw new InvalidOperationException($"Animal type {animal.Animaltype} does not match kennel type {kennel.Animaltype}");
            }
            if (!kennel.IsActive)
            {
                throw new InvalidOperationException($"Kennel with ID {kennelId} is not active");
            }
            if (_data.kennels.Any(k => k.Animals.Contains(animal)))
            {
                throw new InvalidOperationException($"Animal with ID {animal.Id} is already in a Kennel");
            }
            kennel.Animals.Add(animal);
            animal.KennelId = kennelId;
        }

        public void RemoveAnimalFromKennel(Role currentRole, int kennelId, Animal animal)
        {
            RequireCaregiver(currentRole);
            Kennel kennel = FindKennelById(kennelId);
            if (!kennel.Animals.Contains(animal))
            {
                throw new InvalidOperationException($"Animal not found in Kennel with ID {kennelId}");
            }
            kennel.Animals.Remove(animal);
            animal.KennelId = null;
        }

        public List<Kennel> GetAllKennels(Role currentRole)
        {
            RequireAdministratorOrCaregiver(currentRole);
            return _data.kennels;
        }

        public List<Kennel> GetAllAvailableKennels(Role currentRole, AnimalType animalType)
        {
            RequireAdministratorOrCaregiver(currentRole);
            return _data.kennels.Where(k => k.IsActive && k.Animals.Count < k.Capacity && k.Animaltype == animalType).ToList();
        }

        private void RequireCaregiver(Role currentRole)
        {
            if (!_personService.IsCareGiver(currentRole))
            {
                throw new UnauthorizedAccessException("To use this, you need to be a GONDOZO!");
            }
        }

        private void RequireAdministrator(Role currentRole)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new UnauthorizedAccessException("To use this, you need to be an ADMIN!");
            }
        }

        private void RequireAdministratorOrCaregiver(Role currentRole)
        {
            if (!_personService.IsAdmin(currentRole) && !_personService.IsCareGiver(currentRole))
            {
                throw new UnauthorizedAccessException("To use this, you need to be an ADMIN or GONDOZO!");
            }
        }
    }
}
