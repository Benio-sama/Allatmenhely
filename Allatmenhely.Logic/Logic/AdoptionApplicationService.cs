using Allatmenhely.Model.Classes;
using Allatmenhely.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Allatmenhely.Logic.Logic
{
    public class AdoptionApplicationService
    {
        private readonly ShelterData _data;
        private readonly PersonService _personService;
        private readonly AnimalService _animalService;
        private readonly AdopterService _adopterService;
        private readonly KennelService _kennelService;

        public AdoptionApplicationService(ShelterData data, PersonService personService, AnimalService animalService, AdopterService adopterService, KennelService kennelService)
        {
            _data = data;
            _personService = personService;
            _animalService = animalService;
            _adopterService = adopterService;
            _kennelService = kennelService;
        }

        public AdoptionApplication CreateAdoptionApplication(Role currentRole, int animalId, int adopterId, DateTime applicationDate)
        {
            if (!_personService.IsAdopter(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be an ADOPTER!");
            }
            Animal animal = _animalService.FindAnimalById(animalId);
            Adopter adopter = _adopterService.FindAdopterById(adopterId);
            if (animal == null)
            {
                throw new InvalidOperationException($"Animal with ID {animalId} not found.");
            }
            if (adopter == null)
            {
                throw new InvalidOperationException($"Adopter with ID {adopterId} not found.");
            }
            if (animal.Status != AnimalStatus.OROKBEFOGADHATO)
            {
                throw new InvalidOperationException($"Animal with ID {animalId} is not available for adoption.");
            }
            if (FindAdoptionApplicationByAdopterId(adopterId).Any(app => app.AnimalId == animalId))
            {
                throw new InvalidOperationException($"Adopter with ID {adopterId} has already applied for this animal.");
            }
            AdoptionApplication application = new AdoptionApplication(_data.NextAdoptionApplicationId(), applicationDate, ApplicationStatus.ELBIRALAS_ALATT, adopterId, animalId);
            _data.AddAdoptionApplication(application);
            return application;
        }

        public List<AdoptionApplication> GetAllAdoptionApplications(Role currentRole)
        {
            RequireCaregiver(currentRole);
            return _data.adoptionApplications;
        }

        public AdoptionApplication FindAdoptionApplicationById(Role currentRole, int applicationId)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = _data.adoptionApplications.Find(app => app.Id == applicationId);
            if (application == null)
            {
                throw new InvalidOperationException($"Adoption application with ID {applicationId} not found.");
            }
            return application;
        }

        public string UpdateAdoptionApplicationStatus(Role currentRole, int applicationId, ApplicationStatus newStatus, int? kennelId = null)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = FindAdoptionApplicationById(currentRole, applicationId);
            Animal animal = _animalService.FindAnimalById(application.AnimalId);
            if (application.Status == ApplicationStatus.ELBIRALAS_ALATT && newStatus == ApplicationStatus.PROBAIDOS && animal.Status == AnimalStatus.OROKBEFOGADHATO)
            {
                TrialAdoptionApplication(currentRole, applicationId);
            }
            else if (application.Status == ApplicationStatus.ELBIRALAS_ALATT && newStatus == ApplicationStatus.ELUTASITOTT)
            {
                RejectAdoptionApplication(currentRole, applicationId);
            }
            else if (application.Status == ApplicationStatus.PROBAIDOS && newStatus == ApplicationStatus.ELFOGADOTT)
            {
                AcceptAdoptionApplication(currentRole, applicationId);
            }
            else if (application.Status == ApplicationStatus.PROBAIDOS && newStatus == ApplicationStatus.ELUTASITOTT)
            {
                if (kennelId == null)
                {
                    throw new InvalidOperationException("Kennel ID must be provided when rejecting a trial adoption application.");
                }
                FailedAdoptionApplication(currentRole, applicationId, (int)kennelId);
            }
            else
            {
                throw new InvalidOperationException($"Invalid status transition from {application.Status} to {newStatus} (Animal Status: {animal.Status}).");
            }
            return $"Adoption application with ID {applicationId} status updated to {newStatus}.";
        }

        public string DeleteAdoptionApplication(Role currentRole, int applicationId)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = FindAdoptionApplicationById(currentRole, applicationId);
            _data.adoptionApplications.Remove(application);
            return $"Adoption application with ID {applicationId} deleted.";
        }

        public List<AdoptionApplication> FindAdoptionApplicationByAnimalId(int animalId)
        {
            if (_animalService.FindAnimalById(animalId) == null)
            {
                throw new InvalidOperationException($"Animal with ID {animalId} not found.");
            }
            List<AdoptionApplication> applications = _data.adoptionApplications.FindAll(application => application.AnimalId == animalId);
            return applications;
        }

        public List<AdoptionApplication> FindAdoptionApplicationByAdopterId(int adopterId)
        {
            if (_adopterService.FindAdopterById(adopterId) == null)
            {
                throw new InvalidOperationException($"Adopter with ID {adopterId} not found.");
            }
            List<AdoptionApplication> applications = _data.adoptionApplications.FindAll(application => application.AdopterId == adopterId);
            return applications;
        }

        private void RejectAdoptionApplication(Role currentRole, int applicationId)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = FindAdoptionApplicationById(currentRole, applicationId);
            application.Status = ApplicationStatus.ELUTASITOTT;
            _animalService.FindAnimalById(application.AnimalId).Status = AnimalStatus.OROKBEFOGADHATO;
        }

        private void TrialAdoptionApplication(Role currentRole, int applicationId)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = FindAdoptionApplicationById(currentRole, applicationId);
            Animal animal = _animalService.FindAnimalById(application.AnimalId);
            Kennel kennel = _kennelService.FindKennelById(animal.KennelId!.Value);
            application.Status = ApplicationStatus.PROBAIDOS;
            animal.Status = AnimalStatus.PROBAIDON;
            _kennelService.RemoveAnimalFromKennel(currentRole, kennel.Id, animal);
        }

        private void FailedAdoptionApplication(Role currentRole, int applicationId, int kennelId)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = FindAdoptionApplicationById(currentRole, applicationId);
            Animal animal = _animalService.FindAnimalById(application.AnimalId);
            application.Status = ApplicationStatus.ELUTASITOTT;
            animal.Status = AnimalStatus.OROKBEFOGADHATO;
            _kennelService.AddAnimalToKennel(currentRole, kennelId, animal);
        }

        private void AcceptAdoptionApplication(Role currentRole, int applicationId)
        {
            RequireCaregiver(currentRole);
            AdoptionApplication application = FindAdoptionApplicationById(currentRole, applicationId);
            Animal animal = _animalService.FindAnimalById(application.AnimalId);
            application.Status = ApplicationStatus.ELFOGADOTT;
            animal.Status = AnimalStatus.OROKBEFOGADOTT;
            animal.AdoptionDate = DateTime.Now;
            animal.KennelId = null;
        }

        private void RequireCaregiver(Role currentRole)
        {
            if (!_personService.IsCareGiver(currentRole))
            {
                throw new InvalidOperationException("To use this, you need to be a GONDOZO!");
            }
        }
    }
}
