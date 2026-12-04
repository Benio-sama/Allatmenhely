using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Model.Classes
{
    public class AdoptionApplication
    {
        private int id;
        private DateTime applicationDate;
        private ApplicationStatus status;
        private int adopterId;
        private int animalId;

        public AdoptionApplication(int id, DateTime applicationDate, ApplicationStatus status, int adopterId, int animalId)
        {
            this.id = id;
            this.applicationDate = applicationDate;
            this.status = status;
            this.adopterId = adopterId;
            this.animalId = animalId;
        }

        public int Id { get => id; set => id = value; }
        public DateTime ApplicationDate { get => applicationDate; set => applicationDate = value; }
        public ApplicationStatus Status { get => status; set => status = value; }
        public int AdopterId { get => adopterId; set => adopterId = value; }
        public int AnimalId { get => animalId; set => animalId = value; }

        public string toString()
        {
            return $"ID: {id}, Application Date: {applicationDate.ToShortDateString()}, Status: {status}, Adopter: {adopterId}, Animal: {animalId}";
        }
    }
}
