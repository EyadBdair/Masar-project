using Final_project.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Core.Repository
{
    public interface IOpportunityTypesRepository
    {
        List<OpportunityType> GetAllOpportunityType();

        void CreateOpportunityType(OpportunityType opportunityType);

        void UpdateOpportunityType(OpportunityType opportunityType);

        void DeleteOpportunityType(int id);

        OpportunityType GetOpportunityTypeById(int id);
    }
}