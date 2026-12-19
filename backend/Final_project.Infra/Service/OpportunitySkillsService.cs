using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Final_project.Infra.Service.OpportunitySkillsService;

namespace Final_project.Infra.Service
{
    public class OpportunitySkillsService: IOpportunitySkillsService
    {

       
            private IOpportunitySkillsRepository opportunitySkillsRepository;

            public OpportunitySkillsService(IOpportunitySkillsRepository _opportunitySkillsRepository)
            {
                opportunitySkillsRepository = _opportunitySkillsRepository;
            }

            public List<OpportunitySkill> GetAllOpportunitySkill()
            {
                return opportunitySkillsRepository.GetAllOpportunitySkill();
            }

            public void CreateOpportunitySkill(OpportunitySkill opportunitySkill)
            {
                opportunitySkillsRepository.CreateOpportunitySkill(opportunitySkill);
            }

            public void UpdateOpportunitySkill(OpportunitySkill opportunitySkill)
            {
                opportunitySkillsRepository.UpdateOpportunitySkill(opportunitySkill);
            }

            public void DeleteOpportunitySkill(int id)
            {
                opportunitySkillsRepository.DeleteOpportunitySkill(id);
            }

            public OpportunitySkill GetOpportunitySkillById(int id)
            {
                return opportunitySkillsRepository.GetOpportunitySkillById(id);
            }
        }

    }

