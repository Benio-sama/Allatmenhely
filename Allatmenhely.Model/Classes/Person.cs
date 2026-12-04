using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Model.Classes
{
    public abstract class Person
    {
        protected int id;
        protected string name;
        private Role role;

        protected Person(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public Role Role { get => role; }

        public string toString()
        {
            return $"ID: {id}, Name: {name}";
        }
    }
}
