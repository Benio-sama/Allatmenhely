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

        public Kennel FindKennelById(int id)
        {
            return _data.kennels.FirstOrDefault(k => k.Id == id) ?? throw new ArgumentException($"Kennel with ID {id} not found");
        }

        public Kennel FindKennelByAnimalId(int animalId)
        {
            return _data.kennels.FirstOrDefault(k => k.Animals.Any(a => a.Id == animalId)) ?? throw new ArgumentException($"No kennel found for animal with ID {animalId}");
        }

        public void AddAnimalToKennel(Role currentRole, int id, Animal animal)
        {
            RequireCaregiver(currentRole);
            Kennel kennel = FindKennelById(id);
            if (kennel.Animals.Count >= kennel.Capacity)
            {
                throw new InvalidOperationException($"Kennel with ID {id} has reached its maximum capacity of {kennel.Capacity} animals");
            }
            if (kennel.Animaltype != animal.Animaltype)
            {
                throw new InvalidOperationException($"Animal type {animal.Animaltype} does not match kennel type {kennel.Animaltype}");
            }
            if (!kennel.IsActive)
            {
                throw new InvalidOperationException($"Kennel with ID {id} is not active");
            }
            if (_data.kennels.Any(k => k.Animals.Contains(animal)))
            {
                throw new InvalidOperationException($"Animal with ID {animal.Id} is already in a Kennel");
            }
            kennel.Animals.Add(animal);
        }

        public void RemoveAnimalFromKennel(Role currentRole, int id, Animal animal)
        {
            RequireCaregiver(currentRole);
            Kennel kennel = FindKennelById(id);
            if (!kennel.Animals.Contains(animal))
            {
                throw new InvalidOperationException($"Animal not found in Kennel with ID {id}");
            }
            kennel.Animals.Remove(animal);
        }

        public List<Kennel> GetAllKennels(Role currentRole)
        {
            RequireCaregiver(currentRole);
            return _data.kennels;
        }

        public List<Kennel> GetAllAvailableKennels(Role currentRole, AnimalType animalType)
        {
            RequireCaregiver(currentRole);
            return _data.kennels.Where(k => k.IsActive && k.Animals.Count < k.Capacity && k.Animaltype == animalType).ToList();
        }

        private void RequireCaregiver(Role currentRole)
        {
            if (!_personService.IsCareGiver(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be a GONDOZO!");
            }
        }

        private void RequireAdministrator(Role currentRole)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }
        }
    }
}
