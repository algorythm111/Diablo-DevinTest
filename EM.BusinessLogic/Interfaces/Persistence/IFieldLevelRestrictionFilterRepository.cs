using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFieldLevelRestrictionFilterRepository
    {
        ParentAttributeCategory GetAttributeCategory(int companyId);
        IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId);
        EquityHolderOptions GetEquityHolderOptions(int companyId);
        ISaveResult Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter);
        public IList<StaticAttributeValues> GeStaticAttributeValues(int sourceId, int companyId);
    }
}
