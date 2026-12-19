using Final_project.Core.Models;
using Final_project.Core.Service;
using Final_project.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationStatusesController : ControllerBase
    {
        private readonly IApplicationStatusesService applicationStatusesService;

        public ApplicationStatusesController(IApplicationStatusesService _applicationStatusesService)
        {
            applicationStatusesService = _applicationStatusesService;
        }
        [HttpGet]
        [Authorize]
        public List<ApplicationStatus> GetAllApplicationStatus()
        {
            return applicationStatusesService.GetAllApplicationStatus();
        }



        [HttpPost]
        [Authorize(Roles = "Admin")]
        public void CreateApplicationStatus(ApplicationStatus applicationStatus)
        {
            applicationStatusesService.CreateApplicationStatus(applicationStatus);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateApplicationStatus(ApplicationStatus applicationStatus)
        {
            applicationStatusesService.UpdateApplicationStatus(applicationStatus);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteApplicationStatus(int id)
        {
            applicationStatusesService.DeleteApplicationStatus(id);
        }


        [HttpGet]
        [Route("GetById/{id}")]
        [Authorize]
        public ApplicationStatus GetApplicationStatusById(int id)
        {
            return applicationStatusesService.GetApplicationStatusById(id);
        }
    }
}

