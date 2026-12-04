using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Model.Classes
{
    public class Caretaker : Person
    {
        private Role role = Role.GONDOZO;
        public Caretaker(int id, string name) : base(id, name)
        {
        }
    }
}
