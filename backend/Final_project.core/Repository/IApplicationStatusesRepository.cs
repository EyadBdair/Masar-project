using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface IApplicationStatusesRepository
    {
        List<ApplicationStatus> GetAllApplicationStatus();

        void CreateApplicationStatus(ApplicationStatus applicationStatus);

        void UpdateApplicationStatus(ApplicationStatus applicationStatus);

        void DeleteApplicationStatus(int id);

        ApplicationStatus GetApplicationStatusById(int id);
    }
}
