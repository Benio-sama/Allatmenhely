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
        private readonly Kennel _kennel;
        private readonly PersonService _personService;

        private KennelService(ShelterData data, PersonService personService)
        {
            _data = data;
            _personService = personService;
        }

        public Kennel FindKennelById(int id)
        {
            return _data.kennels.FirstOrDefault(k => k.Id == id) ?? throw new ArgumentException($"Kennel with ID {id} not found");
        }

        public Kennel CreateKennel(Role currentRole, AnimalType animalType, int capacity, bool isActive, List<Animal> animals)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }
            int id = _data.NextKennelId();
            Kennel kennel = new Kennel(id, animalType, capacity, isActive, animals);
            _data.AddKennel(kennel);
            return kennel;
        }

        public void AddAnimalToKennel(Role currentRole, int id, Animal animal)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }
            Kennel kennel = FindKennelById(id);
            if (kennel.Animals.Count >= kennel.Capacity)
            {
                throw new InvalidOperationException($"Kennel with ID {id} has reached its maximum capacity of {kennel.Capacity} animals");
            }
            kennel.Animals.Add(animal);
        }

        public void RemoveAnimalFromKennel(Role currentRole, int id, Animal animal)
        {
            if (!_personService.IsAdmin(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADMIN!");
            }
            Kennel kennel = FindKennelById(id);
            if (!kennel.Animals.Contains(animal))
            {
                throw new InvalidOperationException($"Animal not found in Kennel with ID {id}");
            }
            kennel.Animals.Remove(animal);
        }
    }
}
