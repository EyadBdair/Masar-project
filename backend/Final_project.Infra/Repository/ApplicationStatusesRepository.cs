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
    public class ApplicationStatusesRepository : IApplicationStatusesRepository
    {
        private IDbContext dbContext;
        public ApplicationStatusesRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<ApplicationStatus> GetAllApplicationStatus()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<ApplicationStatus> result = dbContext.Connection.Query<ApplicationStatus>("PKG_APPLICATION_STATUSES.SP_GET_ALL_APPLICATION_STATUSES",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateApplicationStatus(ApplicationStatus applicationStatus)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_STATUS_NAME", applicationStatus.StatusName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_STATUS_DESCRIPTION", applicationStatus.StatusDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_APPLICATION_STATUSES.SP_INSERT_APPLICATION_STATUS", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateApplicationStatus(ApplicationStatus applicationStatus)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_STATUS_ID", applicationStatus.StatusId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_STATUS_NAME", applicationStatus.StatusName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_STATUS_DESCRIPTION", applicationStatus.StatusDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_APPLICATION_STATUSES.SP_UPDATE_APPLICATION_STATUS", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteApplicationStatus(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_STATUS_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_APPLICATION_STATUSES.SP_DELETE_APPLICATION_STATUS", parameter, commandType: CommandType.StoredProcedure);
        }

        public ApplicationStatus GetApplicationStatusById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_STATUS_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<ApplicationStatus> result = dbContext.Connection.Query<ApplicationStatus>("PKG_APPLICATION_STATUSES.SP_GET_APPLICATION_STATUS_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }
}
