using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using Final_project.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Service
{
    public class OpportunityService: IOpportunityService
    {
        private IOpportunityRepository opportunityRepository;

        public OpportunityService(IOpportunityRepository _opportunityRepository)
        { 
        opportunityRepository= _opportunityRepository;
        }
        public List<Opportunity> GetAllOpportunity()
        { 
            return opportunityRepository.GetAllOpportunity();
        }
        public int CreateOpportunity(Opportunity opportunity)
        {
            return opportunityRepository.CreateOpportunity(opportunity);
        }

        public void ReplaceSkills(int opportunityId, List<string> skills)
        {
            opportunityRepository.ReplaceSkills(opportunityId, skills);
        }

        public void UpdateOpportunity(Opportunity opportunity)
        {
            opportunityRepository.UpdateOpportunity(opportunity);


        }

        public void DeleteOpportunity(int id) {
            opportunityRepository.DeleteOpportunity(id);


        }


        public Opportunity GetOpportunityById(int id)
        {
         return   opportunityRepository.GetOpportunityById(id);


        }

     
    }
}
