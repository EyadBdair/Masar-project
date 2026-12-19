using Dapper;
using Final_project.Core.Common;
using Final_project.Core.Models;
using Final_project.Core.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Repository
{
    public class OpportunityRepository: IOpportunityRepository
    {
        private IDbContext dbContext;
        public OpportunityRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<Opportunity> GetAllOpportunity()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            IEnumerable<Opportunity> result = dbContext.Connection.Query<Opportunity>("OPPORTUNITIES_PACKAGE.P_OPPORTUNITY",
                commandType: CommandType.StoredProcedure);
            return result.ToList();

        }
        // Returns the new id, which the INS_OPPORTUNITY procedure does not give back.
        public int CreateOpportunity(Opportunity opportunity)
        {
            var parameter = new DynamicParameters();
            parameter.Add("P_TITLE", opportunity.OpportunityTitle, DbType.String);
            parameter.Add("P_DESCRIPTION", opportunity.OpportunityDescription, DbType.String);
            parameter.Add("P_LOCATION", opportunity.OpportunityLocation, DbType.String);
            parameter.Add("P_IS_FEATURED", opportunity.IsFeatured == true ? 1 : 0, DbType.Int32);
            parameter.Add("P_DURATION", opportunity.OpportunityDuration, DbType.String);
            parameter.Add("P_QUALIFICATIONS", opportunity.Qualifications, DbType.String);
            parameter.Add("P_DEADLINE", opportunity.ApplicationDeadline, DbType.Date);
            parameter.Add("P_STATUS", opportunity.OpportunityStatus, DbType.String);
            parameter.Add("P_CATEGORY_ID", opportunity.CategoryId, DbType.Int32);
            parameter.Add("P_TYPE_ID", opportunity.OpportunityTypeId, DbType.Int32);
            parameter.Add("P_COMPANY_ID", opportunity.Companyid, DbType.Int32);
            parameter.Add("P_USER_ID", opportunity.UserId, DbType.Int32);
            parameter.Add("P_NEW_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);

            dbContext.Connection.Execute(
                @"INSERT INTO OPPORTUNITIES (OPPORTUNITY_TITLE, OPPORTUNITY_DESCRIPTION, OPPORTUNITY_LOCATION, IS_FEATURED,
                      OPPORTUNITY_DURATION, QUALIFICATIONS, APPLICATION_DEADLINE, OPPORTUNITY_STATUS,
                      CATEGORY_ID, OPPORTUNITY_TYPE_ID, COMPANYID, USER_ID)
                  VALUES (:P_TITLE, :P_DESCRIPTION, :P_LOCATION, :P_IS_FEATURED,
                      :P_DURATION, :P_QUALIFICATIONS, :P_DEADLINE, :P_STATUS,
                      :P_CATEGORY_ID, :P_TYPE_ID, :P_COMPANY_ID, :P_USER_ID)
                  RETURNING OPPORTUNITY_ID INTO :P_NEW_ID", parameter);
            return parameter.Get<int>("P_NEW_ID");
        }

        // Replaces the whole skill list of one opportunity.
        public void ReplaceSkills(int opportunityId, List<string> skills)
        {
            using var tx = dbContext.Connection.BeginTransaction();
            dbContext.Connection.Execute(
                "DELETE FROM OPPORTUNITY_SKILLS WHERE OPPORTUNITY_ID = :P_ID", new { P_ID = opportunityId }, tx);
            foreach (var skill in skills)
                dbContext.Connection.Execute(
                    "INSERT INTO OPPORTUNITY_SKILLS (OPPORTUNITY_SKILL_NAME, OPPORTUNITY_ID) VALUES (:P_NAME, :P_ID)",
                    new { P_NAME = skill, P_ID = opportunityId }, tx);
            tx.Commit();
        }

        public void UpdateOpportunity(Opportunity opportunity) {
            var parameter = new DynamicParameters();

            parameter.Add("UPD_OPPORTUNITY_ID", opportunity.OpportunityId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_TITLE", opportunity.OpportunityTitle, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_DESCRIPTION", opportunity.OpportunityDescription, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_LOCATION", opportunity.OpportunityLocation, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_IS_FEATURED", opportunity.IsFeatured, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_DURATION", opportunity.OpportunityDuration, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_QUALIFICATIONS", opportunity.Qualifications, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_APPLICATION_DEADLINE", opportunity.ApplicationDeadline, dbType: DbType.Date, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_STATUS", opportunity.OpportunityStatus, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_CATEGORY_ID", opportunity.CategoryId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_TYPE_ID", opportunity.OpportunityTypeId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_COMPANY_ID", opportunity.Companyid, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_USER_ID", opportunity.UserId, dbType: DbType.Int32, direction: ParameterDirection.Input);
            dbContext.Connection.Execute("OPPORTUNITIES_PACKAGE.UPD_OPPORTUNITY", parameter, commandType: CommandType.StoredProcedure);
       
        
        
       }

        // The foreign keys have no ON DELETE CASCADE, so the skills and applications go first.
        public void DeleteOpportunity(int id)
        {
            using var tx = dbContext.Connection.BeginTransaction();
            var values = new { P_ID = id };
            dbContext.Connection.Execute("DELETE FROM OPPORTUNITY_SKILLS WHERE OPPORTUNITY_ID = :P_ID", values, tx);
            dbContext.Connection.Execute("DELETE FROM APPLICATIONS WHERE OPPORTUNITY_ID = :P_ID", values, tx);
            dbContext.Connection.Execute("DELETE FROM OPPORTUNITIES WHERE OPPORTUNITY_ID = :P_ID", values, tx);
            tx.Commit();
        }
        public Opportunity GetOpportunityById(int id)
        { 
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
                    var parameter = new DynamicParameters();
            parameter.Add("GET_OPPORTUNITY_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);
            IEnumerable<Opportunity> result = dbContext.Connection.Query<Opportunity>("OPPORTUNITIES_PACKAGE.GET_OPPORTUNITY_BY_ID", parameter, commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault();

        }

      
    }
}
