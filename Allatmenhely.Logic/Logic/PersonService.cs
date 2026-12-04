using System;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Logic.Logic
{
    public class PersonService
    { 
        public bool IsAdmin(Role role)
        {
            return role == Role.ADMIN;
        }

        public bool IsCareGiver(Role role)
        {
            return role == Role.GONDOZO;
        }

        public bool IsAdopter(Role role)
        {
            return role == Role.JELENTKEZO;
        }
    }
}
