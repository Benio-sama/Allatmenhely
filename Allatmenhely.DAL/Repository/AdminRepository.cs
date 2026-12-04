using Allatmenhely.Model.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.DAL.Repository
{
    public class AdminRepository
    {
        public static List<Admin> LoadAnimalsFromFile()
        {
            ShelterData data = ShelterDataRepository.LoadShelterDataFromFile();

            if (data == null || data.admins == null)
            {
                return new List<Admin>();
            }
            else
            {
                return data.admins;
            }
        }
    }
}
