using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface ICompanyRepository
    {
        List<Company> GetAllCompany();

        void CreateCompany(Company company);

        void UpdateCompany(Company company);

        void DeleteCompany(int id);

        Company GetCompanyById(int id);
    }
}