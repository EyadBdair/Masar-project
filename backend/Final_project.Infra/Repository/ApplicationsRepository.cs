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
    public class ApplicationsRepository : IApplicationsRepository
    {
        private IDbContext dbContext;
        public ApplicationsRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Application> GetAllApplication()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<Application> result = dbContext.Connection.Query<Application>("PKG_APPLICATIONS.SP_GET_ALL_APPLICATIONS",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateApplication(Application application)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_COVER_LETTER", application.CoverLetter, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_APPLICATION_DATE", application.ApplicationDate, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_STATUS_ID", application.StatusId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_USER_ID", application.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_OPPORTUNITY_ID", application.OpportunityId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_APPLICATIONS.SP_INSERT_APPLICATION", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateApplication(Application application)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_APPLICATION_ID", application.ApplicationId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_COVER_LETTER", application.CoverLetter, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_APPLICATION_DATE", application.ApplicationDate, dbType: DbType.DateTime, direction: ParameterDirection.Input);

            parameter.Add("P_STATUS_ID", application.StatusId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_USER_ID", application.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_OPPORTUNITY_ID", application.OpportunityId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_APPLICATIONS.SP_UPDATE_APPLICATION", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteApplication(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_APPLICATION_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_APPLICATIONS.SP_DELETE_APPLICATION", parameter, commandType: CommandType.StoredProcedure);
        }

        public Application GetApplicationById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_APPLICATION_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<Application> result = dbContext.Connection.Query<Application>("PKG_APPLICATIONS.SP_GET_APPLICATION_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }
}