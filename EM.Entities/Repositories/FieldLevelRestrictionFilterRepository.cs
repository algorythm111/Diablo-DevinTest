
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Users;
using EM.Entities.Enums;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Serilog;
using Superpower.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Runtime.Remoting.Contexts;

namespace EM.Entities.Repositories
{
    public class FieldLevelRestrictionFilterRepository : SessionInfoRepository, IFieldLevelRestrictionFilterRepository
    {

        public FieldLevelRestrictionFilterRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
        [Transaction]
        public ParentAttributeCategory GetAttributeCategory(int companyId)
        {

            ParentAttributeCategory parentattrCategory = new ParentAttributeCategory();
            decimal decCompanyId = Convert.ToDecimal(companyId);
            var lstAttributeCategory = context.EMS_PARTICIPANT_ATTRIBUTE.Where(a => a.COMPANYID == decCompanyId).Select(a => new PartciapantAttributeCategory
            {
                AttributeCategoryId = a.ID,
                AttributeCategoryName = a.ATTRIBUTENAME

            }).ToList();
            var lststaticAttributeCategory = context.EMS_PARTICIPANT_FILTER_FIELDS.Select(a => new StatictAttributeCategory
            {
                Id = a.ID,
                FieldName = a.FIELDNAME,
                FieldSourceId = a.FIELDTSOURCEID,
                FieldType = a.FIELDTYPE
            }).ToList();
            parentattrCategory.attrCategory = lstAttributeCategory;
            parentattrCategory.staticattrCategory = lststaticAttributeCategory;
            return parentattrCategory;
        }
        [Transaction]
        public IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId)
        {
            var lstParticipantAttributeValue = context.EMS_PARTICIPANT_ATTRIBUTE_MAPPING.Where(a => a.COMPANYID == companyId && a.PARTICIPANTATTRIBUTEID == attributeId).Select(a => new ParticipantAttributeValues
            {
                ParticpantAttributeId = a.PARTICIPANTATTRIBUTEID,
                ParticpantAttributeName = a.PARTICIPANTATTRIBUTEVALUE,
                Source = a.SOURCE
            }).ToList();
            return lstParticipantAttributeValue;
        }
        [Transaction]
        public IList<StaticAttributeValues> GeStaticAttributeValues(int companyId, int sourceId)
        {
            var lststaticAttributeValue = context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == sourceId).Select(a => new StaticAttributeValues
            {
                FieldId = sourceId,
                FieldValue = a.LOOKUPID,
                FieldName = a.VALUE
            }).ToList();
            return lststaticAttributeValue;
        }
        [Transaction]
        public EquityHolderOptions GetEquityHolderOptions(int companyId)
        {
            var options = new EquityHolderOptions();
            options.AddressCountries = GetAddressCountries(companyId);
            options.Branches = GetBranches(companyId);
            options.Departments = GetDepartments(companyId);
            options.ExperienceGroups = GetExperienceGroups(companyId);
            options.HomeCountries = options.Citizenship;
            options.HostCountries = options.Citizenship;
            options.Sections = GetSections(companyId);
            options.Subsidiaries = GetSubsidiaries(companyId);
            options.TaxEntities = GetTaxEntityCodes(companyId);
            options.Titles = GetTitles(companyId);
            return options;
        }

        [Trace]
        private Dictionary<int, string> GetAddressCountries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }
        [Trace]
        private Dictionary<int, string> GetExpatriateTaxStatus()
        {
            var lookup = (int)LookupCategory.ExpatriateTaxStatus;
            var data =
                context.BS__LOOKUP_VALUES.Where(
                    x =>
                        x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = x.DESCRIPTION // not value
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetHomeCountries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetHostCountries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetTitles(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.JobTitle, true, companyId);
            return data;
        }


        [Trace]
        private Dictionary<int, string> GetDepartments(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Department, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetBranches(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Branch, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetSections(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Section, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetSubsidiaries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.SubsidiaryCode, true, companyId);
            return data;
        }
        [Trace]
        private Dictionary<int, string> RetrieveLookup(LookupCategory category, bool useValue, int companyId)
        {
            int lookup = (int)category;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = useValue ? x.VALUE : x.DESCRIPTION
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }
        [Trace]
        private Dictionary<int, string> GetTaxEntityCodes(int companyId)
        {
            var raw = context.EMS_TAX_ENTITIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                Id = (int)x.TAXENTITYID,
                Description = x.TAXENTITYDESCRIPTION
            }).ToDictionary(x => x.Id, x => x.Description);

            return raw;
        }
        private Dictionary<string, string> GetCountryCurrency(int companyId)
        {
            var data = (from co in context.BS__LOOKUP_VALUES
                        join curr in context.BS__LOOKUP_VALUES
                            on new { cid = co.COMPANYID, val = co.VALUE } equals new { cid = curr.COMPANYID, val = curr.VALUE }
                        where co.COMPANYID == companyId
                              && curr.LOOKUPCATEGORYID == 21 // 21 = CountryCurrency
                              && co.LOOKUPCATEGORYID == 6 // 6 = Country
                              && curr.DESCRIPTION != null
                        orderby co.DESCRIPTION
                        select new
                        {
                            Value = co.VALUE,
                            Description = co.DESCRIPTION,
                            CurrencyDescription = curr.DESCRIPTION
                        }).AsEnumerable().Distinct();

            var currencies = data.Select(x =>
            {
                var parts = x.CurrencyDescription.Split('|');
                return new
                {
                    Key = x.Description.ToLower(),
                    Value = parts.Length > 1 ? parts[1] : null,
                };
            });

            var dict = currencies.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));

            return dict;
        }

        [Trace]
        private Dictionary<int, string> GetExperienceGroups(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.ExperienceGroup, true, companyId);
            return data;
        }
        [Transaction]
        public ISaveResult Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter)
        {

            using (var trans = context.Database.BeginTransaction())
            {
                return PersistFieldLevelFilter(compnayId, entityFieldFilter, entityFieldFilter.Id == 0);


            }
        }
        [Transaction]
        private ISaveResult PersistFieldLevelFilter(int companyId, FieldLevelRestrictionFilter entityFieldFilter, bool createNew)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                var key = context.Database.SqlQuery<int>("SELECT SEQ_EMS_PARTICIPANT_FILTER.nextval FROM DUAL").FirstOrDefault();
                EMS_PARTICIPANT_FILTERS entity;
                entity = new EMS_PARTICIPANT_FILTERS();
                entity.ID = key;
                entity.COMPANYID = companyId;
                entity.FILTERNAME = entityFieldFilter.FilterName;
                entity.ISDELETED = entityFieldFilter.IsDeleted;
                entity.CREATEDBYUSERID = entityFieldFilter.CreatedUserId;
                entity.LASTMODUSERID = entityFieldFilter.LastModUserId;
                if (createNew)
                {
                    try
                    {
                        context.EMS_PARTICIPANT_FILTERS.Add(entity);
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        result.Errors.Add("There was an issue saving the  Field Level restrcition Filter.");
                        Log.Error(ex, "There was an error saving the  Field Level restrcition Filter");
                        return result;
                    }
                }
                try
                {

                    CreateOrUpdateParticipantFilterValues(entityFieldFilter.lstpartcipantattributeval);
                    CreateOrUpdateFilterFieldvalues(entityFieldFilter.lstfiledvalues);

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();

                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("Database error while saving Plan related records.");
                    Log.Error(ex, "There was an error saving the Field Level restrcition Filter related records");
                    return result;
                }
            }
            return result;
        }

        private void CreateOrUpdateParticipantFilterValues(List<FieldLevelRestrictionFilterParticipantAttributes> lstFilterPartcipant)
        {

            foreach (var participantFilter in lstFilterPartcipant)
            {
                var entity = new EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUE();
                entity.PARTICIPANTATTRIBUTEID = participantFilter.PARTICIPANTATTRIBUTEID;
                entity.PARTICIPANTATTRIBUTEVALUE = participantFilter.PARTICIPANYATTRIBUTEVALUE;
                entity.FILTERID = participantFilter.FILTERID;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = participantFilter.LASTMODUSERID;
                entity.CREATEDBYUSERID = participantFilter.CREATEDBYUSERID;
                entity.CREATIONDATE = participantFilter.CREATIONDATE;
                context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Add(entity);
            }
        }

        private void CreateOrUpdateFilterFieldvalues(List<FieldLevelRestrictionFilterFiledValues> lstFilterFiledValues)
        {
            foreach (var filterFieldValue in lstFilterFiledValues)
            {
                var entity = new EMS_PARTICIPANT_FILTER_FIELD_VALUE();
                entity.FILTERID = filterFieldValue.FILTERID;
                entity.FIELDVALUEID = filterFieldValue.FIELDVALUEID;
                entity.FIELDID = filterFieldValue.FIELDID;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = filterFieldValue.LASTMODUSERID;
                entity.CREATEDBYUSERID = filterFieldValue.CREATEDBYUSERID;
                entity.CREATIONDATE = filterFieldValue.CREATIONDATE;
                context.EMS_PARTICIPANT_FILTER_FIELD_VALUES.Add(entity);
            }
        }
    }
}


