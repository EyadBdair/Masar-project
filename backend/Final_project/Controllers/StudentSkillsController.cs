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
    public class StudentSkillsController : ControllerBase
    {
        private readonly IStudentSkillsService studentSkillsService;

        public StudentSkillsController(IStudentSkillsService _studentSkillsService)
        {
            studentSkillsService = _studentSkillsService;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // An admin may touch any record; a student only their own.
        private bool CanAccess(decimal? ownerId) =>
            User.IsInRole("Admin") || ownerId == CurrentUserId;

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public List<StudentSkill> GetAllStudentSkill()
        {
            return studentSkillsService.GetAllStudentSkill();
        }

        [HttpPost]
        [Authorize]
        public IActionResult CreateStudentSkill(StudentSkill studentSkill)
        {
            if (!User.IsInRole("Admin"))
                studentSkill.UserId = CurrentUserId;

            studentSkillsService.CreateStudentSkill(studentSkill);
            return Ok();
        }

        [HttpPut]
        [Authorize]
        public IActionResult UpdateStudentSkill(StudentSkill studentSkill)
        {
            var existing = studentSkillsService.GetStudentSkillById((int)studentSkill.StudentSkillid);
            if (existing == null)
                return NotFound();
            if (!CanAccess(existing.UserId))
                return Forbid();

            studentSkill.UserId = existing.UserId;
            studentSkillsService.UpdateStudentSkill(studentSkill);
            return Ok();
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize]
        public IActionResult DeleteStudentSkill(int id)
        {
            var existing = studentSkillsService.GetStudentSkillById(id);
            if (existing == null)
                return NotFound();
            if (!CanAccess(existing.UserId))
                return Forbid();

            studentSkillsService.DeleteStudentSkill(id);
            return Ok();
        }

        [HttpGet]
        [Route("GetById/{id}")]
        [Authorize]
        public IActionResult GetStudentSkillById(int id)
        {
            var existing = studentSkillsService.GetStudentSkillById(id);
            if (existing == null)
                return NotFound();
            return CanAccess(existing.UserId) ? Ok(existing) : Forbid();
        }

        [HttpGet]
        [Route("GetByUser/{userId}")]
        [Authorize]
        public IActionResult GetSkillsByUser(int userId)
        {
            return CanAccess(userId) ? Ok(studentSkillsService.GetSkillsByUser(userId)) : Forbid();
        }
    }
}