using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using System.Text;

namespace Allatmenhely.Logic.Logic
{
    public class AdopterService
    {
        private readonly ShelterData _data;

        public AdopterService(ShelterData data)
        {
            _data = data;
        }
        public Adopter CreateAdopter(int id, string name, string address, string phoneNumber, string email)
        {
            Adopter newAdopter = new Adopter(id, name, email, phoneNumber);
            _data.AddAdopter(newAdopter);
            return newAdopter;
        }

        public void AddAdopter(Adopter adopter)
        {
            _data.AddAdopter(adopter);
        }

        public List<Adopter> GetAllAdopters()
        {
            return _data.adopters;
        }

        public Adopter FindAdopterById(int adopterId)
        {
            Adopter adopter = _data.adopters.Find(a => a.Id == adopterId);
            if (adopter == null)
            {
                throw new ArgumentNullException($"No adopter found with ID {adopterId}.");
            }
            return adopter;
        }
    }
}
