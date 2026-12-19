using System.Security.Claims;
using Final_project.Core.Models;
using Final_project.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentExperiencesController : ControllerBase
    {
        private readonly IStudentExperiencesService studentExperiencesService;

        public StudentExperiencesController(IStudentExperiencesService _studentExperiencesService)
        {
            studentExperiencesService = _studentExperiencesService;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // An admin may touch any record; a student only their own.
        private bool CanAccess(decimal? ownerId) =>
            User.IsInRole("Admin") || ownerId == CurrentUserId;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public List<StudentExperiance> GetAllStudentExperience()
        {
            return studentExperiencesService.GetAllStudentExperience();
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateStudentExperience(StudentExperiance studentExperience)
        {
            if (!User.IsInRole("Admin"))
                studentExperience.UserId = CurrentUserId;

            studentExperiencesService.CreateStudentExperience(studentExperience);
            return Ok();
        }

        [HttpPut]
        [Authorize]
        public IActionResult UpdateStudentExperience(StudentExperiance studentExperience)
        {
            var existing = studentExperiencesService.GetStudentExperienceById((int)studentExperience.ExperienceId);
            if (existing == null)
                return NotFound();
            if (!CanAccess(existing.UserId))
                return Forbid();

            studentExperience.UserId = existing.UserId;
            studentExperiencesService.UpdateStudentExperience(studentExperience);
            return Ok();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize]
        public IActionResult DeleteStudentExperience(int id)
        {
            var existing = studentExperiencesService.GetStudentExperienceById(id);
            if (existing == null)
                return NotFound();
            if (!CanAccess(existing.UserId))
                return Forbid();

            studentExperiencesService.DeleteStudentExperience(id);
            return Ok();
        }

        [HttpGet]
        [Route("GetById/{id}")]
        [Authorize]
        public IActionResult GetStudentExperienceById(int id)
        {
            var existing = studentExperiencesService.GetStudentExperienceById(id);
            if (existing == null)
                return NotFound();
            return CanAccess(existing.UserId) ? Ok(existing) : Forbid();
        }

        [HttpGet]
        [Route("GetByUser/{userId}")]
        [Authorize]
        public IActionResult GetExperiencesByUser(int userId)
        {
            return CanAccess(userId) ? Ok(studentExperiencesService.GetExperiencesByUser(userId)) : Forbid();
        }
    }
}