using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Model.Classes
{
    internal abstract class Person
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

        string json = File.ReadAllText("allatmenyhely.json");

        List<Person> persons = JsonSerializer.Deserialize<List<Person>>(json);

        public string toString()
        {
            return $"ID: {id}, Name: {name}";
        }
    }
}
