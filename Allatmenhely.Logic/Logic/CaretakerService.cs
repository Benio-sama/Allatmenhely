using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using System.Text;

namespace Allatmenhely.Logic.Logic
{
    public class CaretakerService
    {
        private readonly ShelterData _data;

        public CaretakerService(ShelterData data)
        {
            _data = data;
        }

        public Caretaker CreateCaretaker(int id, string name, string address, string phoneNumber, string email)
        {
            Caretaker newCaretaker = new Caretaker(id, name);
            _data.AddCaretaker(newCaretaker);
            return newCaretaker;
        }

        public List<Caretaker> GetAllCaretakers()
        {
            return _data.caretakers;
        }

        public Caretaker FindCaretakerById(int caretakerId)
        {
            return _data.caretakers.Find(c => c.Id == caretakerId);
        }
    }
}
