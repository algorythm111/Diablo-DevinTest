using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services
{
    public class FieldLevelRestrictionFilterService : IFieldLevelRestrictionFilterService
    {
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionRepo;

        public FieldLevelRestrictionFilterService(IFieldLevelRestrictionFilterRepository fieldLevelRestrictionRepo)
        {
            _fieldLevelRestrictionRepo = fieldLevelRestrictionRepo;
        }
        public ParentAttributeCategory GetAttributeCategory(int companyId)
        {
            var attributes = _fieldLevelRestrictionRepo.GetAttributeCategory(companyId);
            return attributes;
        }
        public IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId,decimal filterId)
        {
            return _fieldLevelRestrictionRepo.GetParticipantAttributeValues(companyId, attributeId, filterId);
        }
        public IList<StaticAttributeValues> GeStaticAttributeValues(int companyId, int sourceId, decimal filterId)
        {
            return _fieldLevelRestrictionRepo.GetStaticAttributeValues(companyId,sourceId, filterId);
        }
        public ISaveResult  Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter,int userId)
        {
            return _fieldLevelRestrictionRepo.Save(compnayId, entityFieldFilter, userId);
        }
        public FieldLevelRestrictionFilter GetFilter(int FilterId)
        {
            return _fieldLevelRestrictionRepo.GetFilterValuesByFilterId(FilterId);
        }
        public ISaveResult SaveFieldLevelFilter(string filterName, int companyId, int userId, decimal filterId)
        {
            return _fieldLevelRestrictionRepo.SaveFieldLevelFilter(filterName, companyId, userId, filterId);
        }
        public ISaveResult DeleteFilter(int userId, List<int> filterIds)
        {           
            return _fieldLevelRestrictionRepo.DeleteParticipantFilter(userId, filterIds);
        }
    }
}

