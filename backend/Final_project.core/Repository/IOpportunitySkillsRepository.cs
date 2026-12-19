using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface IOpportunitySkillsRepository
    {
  
            List<OpportunitySkill> GetAllOpportunitySkill();

            void CreateOpportunitySkill(OpportunitySkill opportunitySkill);

            void UpdateOpportunitySkill(OpportunitySkill opportunitySkill);

            void DeleteOpportunitySkill(int id);

            OpportunitySkill GetOpportunitySkillById(int id);
        }
    }




