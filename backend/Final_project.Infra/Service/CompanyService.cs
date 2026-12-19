using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository companyRepository;

        public CompanyService(ICompanyRepository _companyRepository)
        {
            companyRepository = _companyRepository;
        }

        public List<Company> GetAllCompany()
        {
            return companyRepository.GetAllCompany();
        }

        public void CreateCompany(Company company)
        {
            companyRepository.CreateCompany(company);
        }

        public void UpdateCompany(Company company)
        {
            companyRepository.UpdateCompany(company);
        }

        public void DeleteCompany(int id)
        {
            companyRepository.DeleteCompany(id);
        }

        public Company GetCompanyById(int id)
        {
            return companyRepository.GetCompanyById(id);
        }
    }
}