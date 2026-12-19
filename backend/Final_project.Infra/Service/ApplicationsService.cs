using Final_project.Core.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_project.Core.Models;
using Final_project.Core.Service;


namespace Final_project.Infra.Service
{
    public class ApplicationsService : IApplicationsService
    {
        private readonly IApplicationsRepository applicationsRepository;

        public ApplicationsService(IApplicationsRepository _applicationsRepository)
        {
            applicationsRepository = _applicationsRepository;
        }

        public List<Application> GetAllApplication()
        {
            return applicationsRepository.GetAllApplication();
        }

        public void CreateApplication(Application application)
        {
            applicationsRepository.CreateApplication(application);
        }

        public void UpdateApplication(Application application)
        {
            applicationsRepository.UpdateApplication(application);
        }

        public void DeleteApplication(int id)
        {
            applicationsRepository.DeleteApplication(id);
        }

        public Application GetApplicationById(int id)
        {
            return applicationsRepository.GetApplicationById(id);
        }
    }
}