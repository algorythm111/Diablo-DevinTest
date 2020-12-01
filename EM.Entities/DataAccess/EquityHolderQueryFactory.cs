using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using System;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.Entities.DataAccess
{
    public class EquityHolderQueryFactory : IEquityHolderQueryFactory
    {
        private readonly IOracleContext _oracleContext;

        public EquityHolderQueryFactory(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        [Transaction]
        public IQueryable<EquityHolderDataContainer> GetEquityHolderDataContainers(int companyId)
        {
            return from e in _oracleContext.EMS_EQUITYHOLDERS.Where(eqh => eqh.COMPANYID == companyId)
                   join ed in this.GetEquityHolderData(companyId) on e.EQUITYHOLDERID equals ed.EQUITYHOLDERID into edGroup
                   from ed in edGroup.DefaultIfEmpty()

                   join jt in this.GetEquityHolderLookupCategoryQuery(companyId, LookupCategory.JobTitle) on e.EQUITYHOLDERID equals jt.EQUITYHOLDERID into jtGroup
                   from jt in jtGroup.DefaultIfEmpty()

                   join dep in this.GetEquityHolderLookupCategoryQuery(companyId, LookupCategory.Department) on e.EQUITYHOLDERID equals dep.EQUITYHOLDERID into depGroup
                   from dep in depGroup.DefaultIfEmpty()

                   join eg in this.GetEquityHolderLookupCategoryQuery(companyId, LookupCategory.ExperienceGroup) on e.EQUITYHOLDERID equals eg.EQUITYHOLDERID into egGroup
                   from eg in egGroup.DefaultIfEmpty()

                   join sub in this.GetEquityHolderLookupCategoryQuery(companyId, LookupCategory.SubsidiaryCode) on e.EQUITYHOLDERID equals sub.EQUITYHOLDERID into subGroup
                   from sub in subGroup.DefaultIfEmpty()

                   join loc in this.GetEquityHolderLocations(companyId, "R") on e.EQUITYHOLDERID equals loc.EQUITYHOLDERID into locGroup
                   from loc in locGroup.DefaultIfEmpty()

                   join cc in _oracleContext.COMPANY_CONTACT.Where(cc1 => cc1.COMPANYID == companyId)
                        on e.EQUITYHOLDERID equals cc.EQUITYHOLDERID into ccGroup
                   from cc in ccGroup.DefaultIfEmpty()

                   select new EquityHolderDataContainer()
                   {
                       COMPANY_CONTACT = cc,
                       EMS_EQUITYHOLDER_DATA = ed,
                       EMS_EQUITYHOLDER_LOCATION_R = loc,
                       Department = dep,
                       EMS_EQUITYHOLDER = e,
                       ExperienceGroup = eg,
                       JobTitle = jt,
                       SubsidiaryCode = sub
                   };
        }

        [Transaction]
        public IQueryable<EMS_EQUITYHOLDER_LOOKUP_CATEG> GetEquityHolderLookupCategoryQuery(int companyId, LookupCategory lookupCategory)
        {
            return _oracleContext.EMS_EQUITYHOLDER_LOOKUP_CATEG
                    .Where(lc => lc.LOOKUPCATEGORYID == (int)lookupCategory)
                    .Where(lc => lc.EMS_EQUITYHOLDER.COMPANYID == companyId)
                    .Where(lc => lc.ASOFDATE == _oracleContext.EMS_EQUITYHOLDER_LOOKUP_CATEG
                        .Where(lc2 => lc2.LOOKUPCATEGORYID == (int)lookupCategory)
                        .Where(lc2 => lc2.EQUITYHOLDERID == lc.EQUITYHOLDERID && lc2.ASOFDATE <= DateTime.Now)
                        .Where(lc2 => lc2.EMS_EQUITYHOLDER.COMPANYID == companyId)
                        .Max(lc2 => lc2.ASOFDATE));
        }

        [Transaction]
        public IQueryable<EMS_EQUITYHOLDER_LOCATION> GetEquityHolderLocations(int companyId, string locationType)

        {
            return _oracleContext.EMS_EQUITYHOLDER_LOCATIONS
                    .Where(loc1 => loc1.EMS_EQUITYHOLDER.COMPANYID == companyId)
                    .Where(loc1 => loc1.LOCATIONTYPECODE == locationType)
                    .Where(loc1 => loc1.ASOFDATE == _oracleContext.EMS_EQUITYHOLDER_LOCATIONS
                        .Where(loc2 => loc2.LOCATIONTYPECODE == locationType)
                        .Where(loc2 => loc2.EQUITYHOLDERID == loc1.EQUITYHOLDERID)
                        .Where(loc2 => loc2.ASOFDATE <= DateTime.Now)
                        .Where(loc2 => loc2.EMS_EQUITYHOLDER.COMPANYID == companyId)
                        .Max(loc2 => loc2.ASOFDATE));
        }

        [Transaction]
        public IQueryable<EMS_EQUITYHOLDER_DATA> GetEquityHolderData(int companyId)
        {
            return _oracleContext.EMS_EQUITYHOLDER_DATA
                    .Where(ed2 => ed2.ASOFDATE == _oracleContext.EMS_EQUITYHOLDER_DATA
                    .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                    .Where(ed3 => ed3.EMS_EQUITYHOLDER.COMPANYID == companyId)
                    .Max(ed3 => ed3.ASOFDATE));
        }
    }
}
