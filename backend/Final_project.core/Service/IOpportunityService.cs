using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Service
{
    public interface IOpportunityService
    {
        public List<Opportunity> GetAllOpportunity();
        public int CreateOpportunity(Opportunity opportunity);
        public void ReplaceSkills(int opportunityId, List<string> skills);
        public void UpdateOpportunity(Opportunity opportunity);
        public void DeleteOpportunity(int id);
        public Opportunity GetOpportunityById(int id);





    }
}
