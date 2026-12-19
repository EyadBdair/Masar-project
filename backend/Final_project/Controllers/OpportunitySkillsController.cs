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
    public class OpportunitySkillsController : ControllerBase
    {
        private readonly IOpportunitySkillsService opportunitySkillsService;

        public OpportunitySkillsController(IOpportunitySkillsService _opportunitySkillsService)
        {
            opportunitySkillsService = _opportunitySkillsService;
        }


        [HttpGet]
        [AllowAnonymous]
        public List<OpportunitySkill> GetAllOpportunitySkill()
        {
            return opportunitySkillsService.GetAllOpportunitySkill();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public void CreateOpportunitySkill(OpportunitySkill opportunitySkill)
        {
            opportunitySkillsService.CreateOpportunitySkill(opportunitySkill);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateOpportunitySkill(OpportunitySkill opportunitySkill)
        {
            opportunitySkillsService.UpdateOpportunitySkill(opportunitySkill);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteOpportunitySkill(int id)
        {
            opportunitySkillsService.DeleteOpportunitySkill(id);
        }


        [HttpGet]
        [Route("GetById/{id}")]
        [AllowAnonymous]
        public OpportunitySkill GetOpportunitySkillById(int id)
        {
            return opportunitySkillsService.GetOpportunitySkillById(id);
        }
    }

}



