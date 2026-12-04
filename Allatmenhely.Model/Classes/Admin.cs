using System;
using Allatmenhely.Model.Enums;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Model.Classes
{
    public class Admin : Person
    {
        private Role role = Role.ADMIN;
        public Admin(int id, string name) : base(id, name)
        {
        }
    }
}
