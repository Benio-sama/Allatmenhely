using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Model.Classes
{
    public class Adopter : Person
    {
        private string email;
        private string phone;
        private Role role = Role.JELENTKEZO;

        public Adopter(int id, string name, string email, string phone) : base(id, name)
        {
            this.email = email;
            this.phone = phone;
        }

        public string Email { get => email; set => email = value; }
        public string Phone { get => phone; set => phone = value; }
        public Role Role { get => role; }

        public new string toString()
        {
            return $"{base.toString()}, Email: {email}, Phone: {phone}";
        }
    }
}
