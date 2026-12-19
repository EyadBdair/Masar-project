using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Service
{
    public class ApplicationStatusesService : IApplicationStatusesService
    {
        private readonly IApplicationStatusesRepository applicationStatusesRepository;

        public ApplicationStatusesService(IApplicationStatusesRepository _applicationStatusesRepository)
        {
            applicationStatusesRepository = _applicationStatusesRepository;
        }

        public List<ApplicationStatus> GetAllApplicationStatus()
        {
            return applicationStatusesRepository.GetAllApplicationStatus();
        }

        public void CreateApplicationStatus(ApplicationStatus applicationStatus)
        {
            applicationStatusesRepository.CreateApplicationStatus(applicationStatus);
        }

        public void UpdateApplicationStatus(ApplicationStatus applicationStatus)
        {
            applicationStatusesRepository.UpdateApplicationStatus(applicationStatus);
        }

        public void DeleteApplicationStatus(int id)
        {
            applicationStatusesRepository.DeleteApplicationStatus(id);
        }

        public ApplicationStatus GetApplicationStatusById(int id)
        {
            return applicationStatusesRepository.GetApplicationStatusById(id);
        }
    }
}
