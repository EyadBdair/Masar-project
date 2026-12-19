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
    public class OpportunitySkillsRepository: IOpportunitySkillsRepository
    {

        private IDbContext dbContext;
        public OpportunitySkillsRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }


        public List<OpportunitySkill> GetAllOpportunitySkill()
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
            IEnumerable<OpportunitySkill> result = dbContext.Connection.Query<OpportunitySkill>("OPPORTUNITY_SKILLS_PACKAGE.P_OPPORTUNITY_SKILL",
                commandType: CommandType.StoredProcedure);
            return result.ToList();
        }

        public void CreateOpportunitySkill(OpportunitySkill opportunitySkill)
        {
            var parameter = new DynamicParameters();

            parameter.Add("INS_OPPORTUNITY_SKILL_NAME", opportunitySkill.OpportunitySkillName, dbType: DbType.String, direction: ParameterDirection.Input);

            // "OPPORTUNITIY" is how the parameter is spelled in the Oracle package.
            parameter.Add("INS_OPPORTUNITIY_ID", opportunitySkill.OpportunityId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("OPPORTUNITY_SKILLS_PACKAGE.INS_OPPORTUNITY_SKILL", parameter, commandType: CommandType.StoredProcedure);
        }

        public void UpdateOpportunitySkill(OpportunitySkill opportunitySkill)
        {
            var parameter = new DynamicParameters();

            parameter.Add("UPD_OPPORTUNITY_SKILL_ID", opportunitySkill.OpportunitySkillId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITY_SKILL_NAME", opportunitySkill.OpportunitySkillName, dbType: DbType.String, direction: ParameterDirection.Input);

            parameter.Add("UPD_OPPORTUNITIY_ID", opportunitySkill.OpportunityId, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("OPPORTUNITY_SKILLS_PACKAGE.UPD_OPPORTUNITY_SKILL", parameter, commandType: CommandType.StoredProcedure);
        }

        public void DeleteOpportunitySkill(int id)
        {
            var parameter = new DynamicParameters();

            parameter.Add("DEL_OPPORTUNITY_SKILL_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            dbContext.Connection.Execute("OPPORTUNITY_SKILLS_PACKAGE.DEL_OPPORTUNITY_SKILL", parameter, commandType: CommandType.StoredProcedure);
        }

        public OpportunitySkill GetOpportunitySkillById(int id)
        {
            Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

            var parameter = new DynamicParameters();

            parameter.Add("GET_OPPORTUNITY_SKILL_ID", id, dbType: DbType.Int32, direction: ParameterDirection.Input);

            IEnumerable<OpportunitySkill> result = dbContext.Connection.Query<OpportunitySkill>("OPPORTUNITY_SKILLS_PACKAGE.GET_OPPORTUNITY_SKILL_BY_ID", parameter, commandType: CommandType.StoredProcedure);

            return result.FirstOrDefault();
        }



    }
}
