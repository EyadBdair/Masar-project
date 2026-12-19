using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Final_project.Core.Models;  


namespace Final_project.Core.Repository
{
    public interface IApplicationsRepository
    {
        List<Application> GetAllApplication();

        void CreateApplication(Application application);

        void UpdateApplication(Application application);

        void DeleteApplication(int id);

        Application GetApplicationById(int id);
    }
}