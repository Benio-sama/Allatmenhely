using System;
using Allatmenhely.Model.Enums;

namespace Allatmenhely.Logic.Logic
{
    public class PersonService
    { 
        public static bool IsAdmin(Role role)
        {
            return role == Role.ADMIN;
        }

        public static bool IsCareGiver(Role role)
        {
            return role == Role.GONDOZO;
        }
    }
}
