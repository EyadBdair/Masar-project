using System.Security.Claims;
using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using Final_project.Infra.Repository;
using Final_project.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OpportunityController : ControllerBase
    {
        private readonly IOpportunityService opportunityService;
        public OpportunityController(IOpportunityService _opportunityService)
        {
            opportunityService = _opportunityService;

        }

        [HttpGet]
        [AllowAnonymous]
        public List<Opportunity> GetAllOpportunity()
        {
            var opportunities = opportunityService.GetAllOpportunity();

            // Drafts are only for the admin.
            return User.IsInRole("Admin")
                ? opportunities
                : opportunities.Where(o => o.OpportunityStatus != "Draft").ToList();
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateOpportunity(Opportunity opportunity)
        {
            opportunity.UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var id = opportunityService.CreateOpportunity(opportunity);
            return Ok(new { opportunityId = id });
        }

        [HttpPut]
        [Route("{id}/Skills")]
        [Authorize(Roles = "Admin")]
        public IActionResult ReplaceSkills(int id, List<string> skills)
        {
            if (opportunityService.GetOpportunityById(id) == null)
                return NotFound("Opportunity not found.");

            opportunityService.ReplaceSkills(id, skills
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList());
            return Ok();
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateOpportunity(Opportunity opportunity)
        {
            var existing = opportunityService.GetOpportunityById((int)opportunity.OpportunityId);
            if (existing == null)
                return NotFound("Opportunity not found.");

            // Keep what the form does not send.
            opportunity.UserId ??= existing.UserId;
            opportunity.IsFeatured ??= existing.IsFeatured;
            opportunityService.UpdateOpportunity(opportunity);
            return Ok();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteOpportunity(int id)
        {
            opportunityService.DeleteOpportunity(id);
        }



        [HttpGet]
        [Route("GetById/{id}")]
        [AllowAnonymous]
        public ActionResult<Opportunity> GetOpportunityById(int id)
        {
            var opportunity = opportunityService.GetOpportunityById(id);
            if (opportunity == null || (opportunity.OpportunityStatus == "Draft" && !User.IsInRole("Admin")))
                return NotFound("Opportunity not found.");
            return opportunity;
        }
    }
}



