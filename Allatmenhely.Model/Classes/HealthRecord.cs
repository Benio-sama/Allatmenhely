using System;
using System.Collections.Generic;
using System.Text;

namespace Allatmenhely.Model.Classes
{
    public class HealthRecord
    {
        private int id;
        private int animalId;
        private DateTime date;
        private string type;
        private string performedBy;

        public HealthRecord(int id, int animalId, DateTime date, string type, string performedBy)
        {
            this.id = id;
            this.animalId = animalId;
            this.date = date;
            this.type = type;
            this.performedBy = performedBy;
        }

        public int Id { get => id; set => id = value; }
        public int AnimalId { get => animalId; set => animalId = value; }
        public DateTime Date { get => date; set => date = value; }
        public string Type { get => type; set => type = value; }
        public string PerformedBy { get => performedBy; set => performedBy = value; }

        public string toString()
        {
            return $"ID: {id}, Animal ID: {animalId}, Date: {date.ToShortDateString()}, Type: {type}, Performed By: {performedBy}";
        }
    }
}
