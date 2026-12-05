using System;
using System.Collections.Generic;
using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System.Text;

namespace Allatmenhely.Logic.Logic
{
    public class AdminService
    {
        private readonly ShelterData _shelterData;

        public AdminService(ShelterData shelterData)
        {
            _shelterData = shelterData;
        }

        public List<Admin> GetAllAdmins(Role currentRole)
        {
            if (currentRole != Role.ADMIN)
            {
                throw new UnauthorizedAccessException("Only administrators can access the list of admins.");
            }
            return _shelterData.admins;
        }
    }
}
