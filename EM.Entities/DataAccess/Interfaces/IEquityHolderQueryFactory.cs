using EM.BusinessLogic.Equityholders.Enums;
using EM.Entities.CompanyContacts;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public class EquityHolderDataContainer
    {
        public EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public EMS_EQUITYHOLDER_DATA EMS_EQUITYHOLDER_DATA { get; set; }
        public EMS_EQUITYHOLDER_LOCATION EMS_EQUITYHOLDER_LOCATION_R { get; set; }
        public EMS_EQUITYHOLDER_LOOKUP_CATEG JobTitle { get; set; }
        public EMS_EQUITYHOLDER_LOOKUP_CATEG Department { get; set; }
        public EMS_EQUITYHOLDER_LOOKUP_CATEG ExperienceGroup { get; set; }
        public EMS_EQUITYHOLDER_LOOKUP_CATEG SubsidiaryCode { get; set; }
        public COMPANY_CONTACT COMPANY_CONTACT { get; set; }
    }


    public interface IEquityHolderQueryFactory
    {
        IQueryable<EquityHolderDataContainer> GetEquityHolderDataContainers(int companyId);
        IQueryable<EMS_EQUITYHOLDER_LOOKUP_CATEG> GetEquityHolderLookupCategoryQuery(int companyId, LookupCategory lookupCategory);
        IQueryable<EMS_EQUITYHOLDER_LOCATION> GetEquityHolderLocations(int companyId, string locationType);
        IQueryable<EMS_EQUITYHOLDER_DATA> GetEquityHolderData(int companyId);
        Expression<Func<EMS_EQUITYHOLDER, LookupCategory, DateTime, string>> LookupCategoryValueSelector();
        Expression<Func<EMS_EQUITYHOLDER, string>> DisplayNameSelector();
        Expression<Func<EMS_EQUITYHOLDER, string>> StatusTranslator();
        Expression<Func<EMS_EQUITYHOLDER, string>> RelationshipTranslator();
        Expression<Func<EMS_EQUITYHOLDER, string, DateTime, EMS_EQUITYHOLDER_LOCATION>> GetEquityHolderLocationSelector();
        Expression<Func<EMS_EQUITYHOLDER, DateTime, DateTime?>> F_WRAP_PKG_EQH_TERM_DATE();
        Expression<Func<EMS_EQUITYHOLDER, string, DateTime, DateTime?>> F_EMS_EQH_MOST_RECENT_STAT_CHG();
    }
}
