using Dapper;
using Final_project.Core.Common;
using Final_project.Core.Models;
using Final_project.Core.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Repository
{
    public class CompanyRepository : ICompanyRepository
    {
        private IDbContext dbContext;
        public CompanyRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Company> GetAllCompany()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<Company> result = dbContext.Connection.Query<Company>("PKG_COMPANY.SP_GET_ALL_COMPANIES",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateCompany(Company company)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_COMPANY_NAME", company.CompanyName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_DESCRIPTION", company.CompanyDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_EMAIL", company.CompanyEmail, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_CREATED_AT", company.CompanyCreatedAt, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_WEBSITE", company.CompanyWebsite, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_LOCATION", company.CompanyLocation, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_PHONE", company.CompanyPhone, dbType: DbType.Decimal, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_COMPANY.SP_INSERT_COMPANY", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateCompany(Company company)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_COMPANYID", company.Companyid, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_NAME", company.CompanyName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_DESCRIPTION", company.CompanyDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_EMAIL", company.CompanyEmail, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_CREATED_AT", company.CompanyCreatedAt, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_WEBSITE", company.CompanyWebsite, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_LOCATION", company.CompanyLocation, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_COMPANY_PHONE", company.CompanyPhone, dbType: DbType.Decimal, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_COMPANY.SP_UPDATE_COMPANY", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteCompany(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_COMPANYID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_COMPANY.SP_DELETE_COMPANY", parameter, commandType: CommandType.StoredProcedure);
        }

        public Company GetCompanyById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_COMPANYID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<Company> result = dbContext.Connection.Query<Company>("PKG_COMPANY.SP_GET_COMPANY_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }
}