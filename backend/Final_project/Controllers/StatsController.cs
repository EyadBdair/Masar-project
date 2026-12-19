using Final_project.Core.Models;
using Final_project.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Final_project.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatsController : ControllerBase
    {
        private readonly IStudentAccountService accountService;

        public StatsController(IStudentAccountService _accountService)
        {
            accountService = _accountService;
        }

        [HttpGet]
        [AllowAnonymous]
        public PortalStats GetStats()
        {
            return accountService.GetStats();
        }
    }
}
