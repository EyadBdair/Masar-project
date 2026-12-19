using System.Security.Claims;
using System.Text;
using Final_project.Core.Models;
using Final_project.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationsService applicationsService;
        private readonly IOpportunityService opportunityService;
        private readonly IApplicationStatusesService statusesService;

        // The id of "Submitted" in APPLICATION_STATUSES.
        private const decimal SubmittedStatusId = 1;

        // COVER_LETTER is VARCHAR2(1000) and counts bytes, so Arabic letters take two each.
        private const int MaxCoverLetterBytes = 1000;

        public ApplicationsController(
            IApplicationsService _applicationsService,
            IOpportunityService _opportunityService,
            IApplicationStatusesService _statusesService)
        {
            applicationsService = _applicationsService;
            opportunityService = _opportunityService;
            statusesService = _statusesService;
        }

        // Id of the logged-in user, read from the JWT.
        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public List<Application> GetAllApplication()
        {
            return applicationsService.GetAllApplication();
        }

        [HttpGet]
        [Route("My")]
        [Authorize(Roles = "Student")]
        public List<Application> GetMyApplications()
        {
            var userId = CurrentUserId;
            return applicationsService.GetAllApplication()
                .Where(a => a.UserId == userId)
                .ToList();
        }

        [HttpPost]
        [Authorize(Roles = "Student")]
        public IActionResult CreateApplication(Application application)
        {
            var userId = CurrentUserId;

            if (string.IsNullOrWhiteSpace(application.CoverLetter) ||
                application.CoverLetter.Trim().Length < 30)
                return BadRequest("Cover letter must be at least 30 characters.");

            application.CoverLetter = application.CoverLetter.Trim();
            if (Encoding.UTF8.GetByteCount(application.CoverLetter) > MaxCoverLetterBytes)
                return BadRequest("Cover letter is too long.");

            var opportunity = opportunityService.GetOpportunityById((int)(application.OpportunityId ?? 0));
            if (opportunity == null || opportunity.OpportunityStatus == "Draft")
                return NotFound("This opportunity does not exist.");
            if (opportunity.OpportunityStatus != "Published")
                return BadRequest("This opportunity is closed and no longer accepts applications.");
            if (opportunity.ApplicationDeadline?.Date < DateTime.Today)
                return BadRequest("The application deadline for this opportunity has passed.");

            if (applicationsService.GetAllApplication().Any(a =>
                    a.UserId == userId && a.OpportunityId == application.OpportunityId))
                return Conflict("You have already applied to this opportunity.");

            // Never trust these from the request body:
            application.UserId = userId;
            application.StatusId = SubmittedStatusId;
            application.ApplicationDate = DateTime.Now;

            applicationsService.CreateApplication(application);

            // One application per student and opportunity, so this finds the new row.
            var created = applicationsService.GetAllApplication().First(a =>
                a.UserId == userId && a.OpportunityId == application.OpportunityId);
            return Ok(created);
        }

        [HttpPut]
        [Route("{id}/Status/{statusId}")]
        [Authorize(Roles = "Admin")]
        public IActionResult ChangeStatus(int id, int statusId)
        {
            var application = applicationsService.GetApplicationById(id);
            if (application == null)
                return NotFound("Application not found.");
            if (statusesService.GetApplicationStatusById(statusId) == null)
                return BadRequest("Unknown application status.");

            application.StatusId = statusId;
            applicationsService.UpdateApplication(application);
            return Ok();
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateApplication(Application application)
        {
            applicationsService.UpdateApplication(application);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteApplication(int id)
        {
            applicationsService.DeleteApplication(id);
        }

        [HttpGet]
        [Route("GetById/{id}")]
        [Authorize]
        public IActionResult GetApplicationById(int id)
        {
            var application = applicationsService.GetApplicationById(id);
            if (application == null)
                return NotFound();

            // An admin can read any application; a student only their own.
            if (!User.IsInRole("Admin") && application.UserId != CurrentUserId)
                return Forbid();

            return Ok(application);
        }
    }
}