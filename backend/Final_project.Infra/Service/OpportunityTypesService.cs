using Final_project.Core.Models;
using Final_project.Core.Repository;
using Final_project.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_project.Infra.Service
{
    public class OpportunityTypesService : IOpportunityTypesService
    {
        private readonly IOpportunityTypesRepository opportunityTypesRepository;

        public OpportunityTypesService(IOpportunityTypesRepository _opportunityTypesRepository)
        {
            opportunityTypesRepository = _opportunityTypesRepository;
        }

        public List<OpportunityType> GetAllOpportunityType()
        {
            return opportunityTypesRepository.GetAllOpportunityType();
        }

        public void CreateOpportunityType(OpportunityType opportunityType)
        {
            opportunityTypesRepository.CreateOpportunityType(opportunityType);
        }

        public void UpdateOpportunityType(OpportunityType opportunityType)
        {
            opportunityTypesRepository.UpdateOpportunityType(opportunityType);
        }

        public void DeleteOpportunityType(int id)
        {
            opportunityTypesRepository.DeleteOpportunityType(id);
        }

        public OpportunityType GetOpportunityTypeById(int id)
        {
            return opportunityTypesRepository.GetOpportunityTypeById(id);
        }
    }
}