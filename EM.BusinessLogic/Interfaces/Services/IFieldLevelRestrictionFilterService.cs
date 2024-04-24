using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IFieldLevelRestrictionFilterService
    {
        ParentAttributeCategory GetAttributeCategory(int companyId);
        IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId);
       
        ISaveResult Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter);
        IList<StaticAttributeValues> GeStaticAttributeValues(int companyId, int sourceId);
       
        FieldLevelRestrictionFilter GetFilter(int FilterId);
        ISaveResult SaveFieldLevelFilter(string filterName, int companyId, int userId);
        ISaveResult DeleteFilter(int filterId, int companyId);
    }
}
