using Final_project.Core.Models;
using Final_project.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpportunityTypesController : ControllerBase
    {
        private readonly IOpportunityTypesService opportunityTypesService;

        public OpportunityTypesController(IOpportunityTypesService _opportunityTypesService)
        {
            opportunityTypesService = _opportunityTypesService;
        }

        [HttpGet]
        public List<OpportunityType> GetAllOpportunityType()
        {
            return opportunityTypesService.GetAllOpportunityType();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public void CreateOpportunityType(OpportunityType opportunityType)
        {
            opportunityTypesService.CreateOpportunityType(opportunityType);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateOpportunityType(OpportunityType opportunityType)
        {
            opportunityTypesService.UpdateOpportunityType(opportunityType);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteOpportunityType(int id)
        {
            opportunityTypesService.DeleteOpportunityType(id);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        public OpportunityType GetOpportunityTypeById(int id)
        {
            return opportunityTypesService.GetOpportunityTypeById(id);
        }
    }
}