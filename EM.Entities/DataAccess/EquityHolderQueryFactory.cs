using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using System;
using System.Linq;
using NewRelic.Api.Agent;
using System.Linq.Expressions;
using EM.Entities.Functions;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Translators;
using LinqKit;

namespace EM.Entities.DataAccess
{
    public class EquityHolderQueryFactory : IEquityHolderQueryFactory
    {
        private readonly IOracleContext _oracleContext;
        private readonly IEquityHolderEnumTranslator _equityHolderEnumTranslator;

        public EquityHolderQueryFactory(IOracleContext oracleContext,
            IEquityHolderEnumTranslator equityHolderEnumTranslator)
        {
            _oracleContext = oracleContext;
            _equityHolderEnumTranslator = equityHolderEnumTranslator;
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

        [Transaction]
        public Expression<Func<EMS_EQUITYHOLDER, LookupCategory, DateTime, string>> LookupCategoryValueSelector()
        {
            return (eqh, lc, dt) => eqh.EMS_EQUITYHOLDER_LOOKUP_CATEG
                .Where(x1 => x1.LOOKUPCATEGORYID == (decimal)lc)
                .Where(x => x.ASOFDATE <= dt)
                .OrderByDescending(x => x.ASOFDATE)
                .Select(x1 => x1.BS__LOOKUP_VALUE.VALUE)
                .FirstOrDefault();
        }

        [Transaction]
        public Expression<Func<EMS_EQUITYHOLDER, string>> DisplayNameSelector()
        {

            return eqh => OracleFunctions.F_CONCAT(eqh.LASTNAME,
                 OracleFunctions.F_CONCAT(", ",
                 OracleFunctions.F_CONCAT(eqh.FIRSTNAME,
                 OracleFunctions.F_CONCAT(" ", eqh.MIDDLENAME))))
                 .Trim();
        }

        [Transaction]
        public Expression<Func<EMS_EQUITYHOLDER, string>> StatusTranslator()
        {
            return this.GetDbTranslation<EMS_EQUITYHOLDER, EquityHolderStatus>(x => _equityHolderEnumTranslator.TranslateEquityHolderStatus(x),
                x => x.EMS_EQUITYHOLDER_DATA.Where(x1 => x1.ASOFDATE <= DateTime.Now).OrderByDescending(x1 => x1.ASOFDATE).Select(x1 => x1.STATUSCODE).FirstOrDefault());
        }

        [Transaction]
        public Expression<Func<EMS_EQUITYHOLDER, string>> RelationshipTranslator()
        {
            return this.GetDbTranslation<EMS_EQUITYHOLDER, EquityHolderRelationship>(x => _equityHolderEnumTranslator.TranslateEquityHolderRelationship(x),
                x => x.EMS_EQUITYHOLDER_DATA.Where(x1 => x1.ASOFDATE <= DateTime.Now).OrderByDescending(x1 => x1.ASOFDATE).Select(x1 => x1.RELATIONSHIPTOCOMPANYCODE).FirstOrDefault(),
                x => x != EquityHolderRelationship.Unknown);
        }

        [Transaction]
        public Expression<Func<EMS_EQUITYHOLDER, string, DateTime, EMS_EQUITYHOLDER_LOCATION>> GetEquityHolderLocationSelector()
        {
            return (eqh, locationType, asOfDate) => eqh.EMS_EQUITYHOLDER_LOCATION.Where(x => x.ASOFDATE <= asOfDate)
                .Where(x => x.LOCATIONTYPECODE == locationType)
                .OrderByDescending(x => x.ASOFDATE)
                .FirstOrDefault();
        }

        [Trace]
        private Expression<Func<T1, string>> GetDbTranslation<T1, T2>(Func<T2, string> dbValueSelector,
            Expression<Func<T1, string>> valueSelector,
            Func<T2, bool> filter = null)
            where T2 : Enum
        {
            return Enum.GetValues(typeof(T2))
                .OfType<T2>()
                .Where(x => filter == null || filter(x))
                .Select(x =>
                {
                    string dbValue = dbValueSelector(x);
                    string enumValue = x.ToString();
                    Expression<Func<T1, string>> selector = x1 => valueSelector.Invoke(x1) == dbValue ? enumValue : null;
                    return selector;
                })
                 .Aggregate((x1, x2) => (x3 => x2.Invoke(x3) ?? x1.Invoke(x3)))
                 .Expand();
        }

        public Expression<Func<EMS_EQUITYHOLDER, DateTime, DateTime?>> F_WRAP_PKG_EQH_TERM_DATE()
        {
            return (x1, x2) => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x1.EQUITYHOLDERID, x2);
        }

        public Expression<Func<EMS_EQUITYHOLDER, string, DateTime, DateTime?>> F_EMS_EQH_MOST_RECENT_STAT_CHG()
        {
            return (x1, x2, x3) => OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(x1.EQUITYHOLDERID, x2, x3);
        }
    }
}
