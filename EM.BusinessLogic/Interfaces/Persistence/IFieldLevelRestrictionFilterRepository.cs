using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFieldLevelRestrictionFilterRepository
    {
        ParentAttributeCategory GetAttributeCategory(int companyId);
        IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId,decimal filterId);
        ISaveResult Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter, int userId);
        IList<StaticAttributeValues> GetStaticAttributeValues(int companyId, int sourceId, decimal filterId);
        FieldLevelRestrictionFilter GetFilterValuesByFilterId(int FilterId);
        ISaveResult SaveFieldLevelFilter(string filterName, int companyId, int userId, decimal filterId);
        ISaveResult DeleteParticipantFilter(int userId, List<int> filterIds);
        Task<IList<string>> GetFilterValuesByParticipantAttributeId(decimal ParticipantAttributeId);
        Expression<Func<T, bool>> GetFilterPredicate<T>(long userId, long companyId) where T : class;
    }
}
