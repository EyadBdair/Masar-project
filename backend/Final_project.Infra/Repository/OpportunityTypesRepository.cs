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
    public class OpportunityTypesRepository : IOpportunityTypesRepository
    {
        private IDbContext dbContext;
        public OpportunityTypesRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<OpportunityType> GetAllOpportunityType()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<OpportunityType> result = dbContext.Connection.Query<OpportunityType>("PKG_OPPORTUNITY_TYPES.SP_GET_ALL_OPPORTUNITY_TYPES",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateOpportunityType(OpportunityType opportunityType)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_OPPORTUNITY_TYPE_NAME", opportunityType.OpportunityTypeName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_OPPORTUNITY_TYPE_DESCRIPTION", opportunityType.OpportunityTypeDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_OPPORTUNITY_TYPES.SP_INSERT_OPPORTUNITY_TYPE", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateOpportunityType(OpportunityType opportunityType)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_OPPORTUNITY_TYPE_ID", opportunityType.OpportunityTypeId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("P_OPPORTUNITY_TYPE_NAME", opportunityType.OpportunityTypeName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("P_OPPORTUNITY_TYPE_DESCRIPTION", opportunityType.OpportunityTypeDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_OPPORTUNITY_TYPES.SP_UPDATE_OPPORTUNITY_TYPE", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteOpportunityType(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("P_OPPORTUNITY_TYPE_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("PKG_OPPORTUNITY_TYPES.SP_DELETE_OPPORTUNITY_TYPE", parameter, commandType: CommandType.StoredProcedure);
        }

        public OpportunityType GetOpportunityTypeById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("P_OPPORTUNITY_TYPE_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<OpportunityType> result = dbContext.Connection.Query<OpportunityType>("PKG_OPPORTUNITY_TYPES.SP_GET_OPPORTUNITY_TYPE_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }
    }
}