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
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService companyService;

        public CompanyController(ICompanyService _companyService)
        {
            companyService = _companyService;
        }



        [HttpGet]
        [AllowAnonymous]
        public List<Company> GetAllCompany()
        {
            return companyService.GetAllCompany();
        }


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public void CreateCompany(Company company)
        {
            companyService.CreateCompany(company);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public void UpdateCompany(Company company)
        {
            companyService.UpdateCompany(company);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public void DeleteCompany(int id)
        {
            companyService.DeleteCompany(id);
        }



        [HttpGet]
        [Route("GetById/{id}")]
        [AllowAnonymous]
        public Company GetCompanyById(int id)
        {
            return companyService.GetCompanyById(id);
        }
    }
}










