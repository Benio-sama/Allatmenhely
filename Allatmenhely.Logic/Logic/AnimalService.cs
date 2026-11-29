using System;

namespace Allatmenhely.Logic.Logic
{
    public class AnimalService
    {
        public string GetAllAnimals()
        {
            if (animals.Count == 0)
            {
                return "No animals found.";
            }
            return string.Join(Environment.NewLine, animals.ConvertAll(a => a.toString()));
        }

        public string GetAnimalById(int id)
        {
            var animal = animals.Find(a => a.Id == id);
            if (animal != null)
            {
                return animal.toString();
            }
            else
            {
                return $"Animal with ID {id} not found.";
            }
        }
    }

}