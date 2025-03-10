using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using Newtonsoft.Json.Linq;
using Serilog;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class FieldLevelRestrictionFilterRepository : SessionInfoRepository, IFieldLevelRestrictionFilterRepository
    {
        private const string FilterEntityNotFound = "Could not find the filter entity to delete.";

        public FieldLevelRestrictionFilterRepository(IOracleContext dbContext) : base(dbContext)
        {
        }
        [Trace]
        public ParentAttributeCategory GetAttributeCategory(int companyId)
        {
            ParentAttributeCategory parentattrCategory = new ParentAttributeCategory();

            decimal decCompanyId = Convert.ToDecimal(companyId);
            var lstFilters = context.EMS_EQUITYHOLDER_FILTERS.Where(x => x.COMPANYID == companyId && x.ISDELETED == "N").Select(x => new FieldLevelFilters { FilterId = x.ID, FilterName = x.FILTERNAME }).OrderBy(f => f.FilterName).ToList();

            var filterIds = lstFilters.Select(f => f.FilterId).ToList();

            var lstAttributeCategory = context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(a => a.COMPANYID == decCompanyId && a.SECURITYMATRIXENABLED.ToUpper().Equals("Y") && a.DISABLE.ToUpper().Equals("N"))
                .Select(a => new PartciapantAttributeCategory
                {
                    AttributeCategoryId = a.ID,
                    AttributeCategoryName = a.ATTRIBUTENAME,
                    AttributeFilterIds = context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.Where(f => f.EQUITYHOLDERATTRIBUTEID == a.ID && filterIds.Contains(f.FILTERID)).Select(f => f.FILTERID).Distinct().ToList()
                }).ToList();
            var lststaticAttributeCategory = context.EMS_EQUITYHOLDER_FILTER_FIELDS.Where(x => x.ISDELETED == "N").Select(a => new StatictAttributeCategory
            {
                Id = a.ID,
                FieldName = a.FIELDNAME,
                FieldSourceId = a.FIELDSOURCEID,
                FieldType = a.FIELDTYPE,
                FieldFilterIds = context.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Where(f => f.FIELDID == a.ID && filterIds.Contains(f.FILTERID)).Select(f => f.FILTERID).Distinct().ToList()
            }).ToList();
            parentattrCategory.Filters = lstFilters;
            parentattrCategory.AttrCategory = lstAttributeCategory;
            parentattrCategory.StaticAttrCategory = lststaticAttributeCategory;
            return parentattrCategory;
        }
        [Trace]
        public IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId, decimal filterId)
        {


            var lstParticipantAttributeValue = context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .Where(x => x.EQUITYHOLDERATTRIBUTEID == attributeId && x.COMPANYID == companyId)
                .Distinct(x => x.EQUITYHOLDERATTRIBUTEVALUE)
                .Select(x => new { x.EQUITYHOLDERATTRIBUTEID, x.EQUITYHOLDERATTRIBUTEVALUE })
                .ToList();

            var futureData = (from future in context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                              join mapping in context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                              on future.EQUITYHOLDERATTRIBUTEMAPPINGID equals mapping.ID
                              where mapping.EQUITYHOLDERATTRIBUTEID == attributeId && mapping.COMPANYID == companyId
                              select new
                              {
                                  mapping.EQUITYHOLDERATTRIBUTEID,
                                  future.EQUITYHOLDERATTRIBUTEVALUE
                              }).ToList();

            var historyData = (from history in context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                               join mapping in context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                               on history.EQUITYHOLDERATTRIBUTEMAPPINGID equals mapping.ID
                               where mapping.EQUITYHOLDERATTRIBUTEID == attributeId && mapping.COMPANYID == companyId
                               select new
                               {
                                   mapping.EQUITYHOLDERATTRIBUTEID,
                                   history.EQUITYHOLDERATTRIBUTEVALUE
                               }).ToList();

            var combinedData = lstParticipantAttributeValue
                .Union(futureData.Select(f => new
                {
                    f.EQUITYHOLDERATTRIBUTEID,
                    f.EQUITYHOLDERATTRIBUTEVALUE
                }))
                .Union(historyData.Select(h => new
                {
                    h.EQUITYHOLDERATTRIBUTEID,
                    h.EQUITYHOLDERATTRIBUTEVALUE
                }))
                .GroupBy(x => x.EQUITYHOLDERATTRIBUTEVALUE)
                .Select(g => g.First())
                .OrderBy(x => x.EQUITYHOLDERATTRIBUTEVALUE)
                .ToList();


            var lstParticipantFieldAttributeValue = context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES
                .Where(x => x.EQUITYHOLDERATTRIBUTEID == attributeId && x.FILTERID == filterId)
                .Select(x => new { x.EQUITYHOLDERATTRIBUTEID, x.EQUITYHOLDERATTRIBUTEVALUE })
                .ToList();

            var matchedItems = (from item1 in combinedData
                                join item2 in lstParticipantFieldAttributeValue on new { parid = item1.EQUITYHOLDERATTRIBUTEID, parval = item1.EQUITYHOLDERATTRIBUTEVALUE } equals new { parid = item2.EQUITYHOLDERATTRIBUTEID, parval = item2.EQUITYHOLDERATTRIBUTEVALUE } into matchingItems
                                from matchingItem in matchingItems.DefaultIfEmpty()
                                select new ParticipantAttributeValues
                                {
                                    ParticpantAttributeId = item1.EQUITYHOLDERATTRIBUTEID,
                                    ParticpantAttributeName = item1.EQUITYHOLDERATTRIBUTEVALUE,
                                    IsSelecetd = matchingItem != null,

                                }).ToList();


            return matchedItems;
        }
        [Trace]
        public IList<StaticAttributeValues> GetStaticAttributeValues(int companyId, int fieldId, decimal filterId)
        {
            var fieldValues = context.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Where(x => x.FILTERID == filterId).ToList();
            var sourceId = context.EMS_EQUITYHOLDER_FILTER_FIELDS.Where(x => x.ID == fieldId && x.ISDELETED == "N").Select(x => x.FIELDSOURCEID).FirstOrDefault();
            IList<StaticAttributeValues> entityValues = null;

            if (sourceId == -1)
            {
                entityValues = context.EMS_TAX_ENTITIES.Where(x => x.COMPANYID == companyId).Select(x => new StaticAttributeValues
                {
                    FieldId = fieldId,
                    FieldValue = (long)x.TAXENTITYID,
                    FieldName = x.TAXENTITYDESCRIPTION
                }).ToList();
            }
            else if (sourceId != 6)
            {
                entityValues = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == sourceId && a.COMPANYID == companyId).Select(a => new StaticAttributeValues
                {
                    FieldId = fieldId,
                    FieldValue = (long)a.LOOKUPID,
                    FieldName = a.VALUE
                }).ToList();
            }
            else
            {
                entityValues = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == sourceId && a.COMPANYID == companyId).Select(a => new StaticAttributeValues
                {
                    FieldId = fieldId,
                    FieldValue = (long)a.LOOKUPID,
                    FieldName = a.DESCRIPTION
                }).ToList();
            }

            return entityValues;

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

        [Trace]
        private Dictionary<int, string> GetExperienceGroups(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.ExperienceGroup, true, companyId);
            return data;
        }
        [Trace]
        public ISaveResult Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter, int userId)
        {
            return PersistFieldLevelFilter(compnayId, entityFieldFilter, userId);
        }
        [Trace]
        private ISaveResult PersistFieldLevelFilter(int companyId, FieldLevelRestrictionFilter entityFieldFilter, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                long filterId = entityFieldFilter.FilterId;

                try
                {
                    var createParEntities = entityFieldFilter.LstPartcipantattributeval.Where(x => x.Id == 0 && x.IsSelected).ToList();
                    if (createParEntities.Any())
                        CreateParticipantFilterValues(createParEntities, filterId, userId);
                    var removepParEntities = entityFieldFilter.LstPartcipantattributeval.Where(x => x.Id > 0 && !x.IsSelected).ToList();
                    if (removepParEntities.Any())
                        DeleteParticipantFilterAttribute(removepParEntities);

                    var createFieldEntities = entityFieldFilter.LstFieldValues.Where(x => x.Id == 0 && x.IsSelected).ToList();
                    if (createFieldEntities.Any())
                        CreateFilterFieldvalues(createFieldEntities, filterId, userId);
                    var removeFieldEntities = entityFieldFilter.LstFieldValues.Where(x => x.Id > 0 && !x.IsSelected).ToList();
                    if (removeFieldEntities.Any())
                        DeletetFilterFieldValues(removeFieldEntities);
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
        [Trace]
        private void CreateParticipantFilterValues(List<FieldLevelRestrictionFilterParticipantAttributes> lstFilterPartcipant, long id, int userId)
        {

            foreach (var participantFilter in lstFilterPartcipant)
            {
                var entity = new EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE();
                entity.EQUITYHOLDERATTRIBUTEID = participantFilter.ParticipantAttributeId;
                entity.EQUITYHOLDERATTRIBUTEVALUE = participantFilter.ParticipantAttributeValue;
                entity.FILTERID = id;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.CREATEDBYUSERID = userId;
                entity.CREATIONDATE = DateTime.Now; ;
                context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.Add(entity);
            }
        }
        [Trace]
        private void CreateFilterFieldvalues(List<FieldLevelRestrictionFilterFieldValues> lstFilterFiledValues, long id, int userId)
        {
            foreach (var filterFieldValue in lstFilterFiledValues)
            {
                var entity = new EMS_EQUITYHOLDER_FILTER_FIELD_VALUE();
                entity.FILTERID = id;
                entity.FIELDVALUEID = filterFieldValue.FieldValueId;
                entity.FIELDID = filterFieldValue.FieldId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.CREATEDBYUSERID = userId;
                entity.CREATIONDATE = DateTime.Now;
                context.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Add(entity);
            }
        }
        [Trace]
        public FieldLevelRestrictionFilter GetFilterValuesByFilterId(int FilterId)
        {
            FieldLevelRestrictionFilter filterValues = new FieldLevelRestrictionFilter();
            var filter = context.EMS_EQUITYHOLDER_FILTERS.Where(x => x.ID == FilterId).FirstOrDefault();
            filterValues.FilterId = FilterId;
            filterValues.FilterName = filter.FILTERNAME;
            filterValues.CompanyId = (int)filter.COMPANYID;
            filterValues.LstFieldValues = QueryFieldValues(FilterId);
            filterValues.LstPartcipantattributeval = QueryParticipantFieldValues(FilterId);
            return filterValues;
        }
        [Trace]
        private List<FieldLevelRestrictionFilterParticipantAttributes> QueryParticipantFieldValues(int filterId)
        {
            var parFilterAttrDefitions = new List<FieldLevelRestrictionFilterParticipantAttributes>();
            var entities = context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.Where(x => x.FILTERID == filterId).Select(x => new
            {
                id = x.ID,
                PartcipantAttributeId = x.EQUITYHOLDERATTRIBUTEID,
                ParticipantAttributeValue = x.EQUITYHOLDERATTRIBUTEVALUE
            });
            foreach (var fieldValues in entities)
            {
                var parFieldValues = new FieldLevelRestrictionFilterParticipantAttributes();
                parFieldValues.Id = fieldValues.id.ToInt();
                parFieldValues.ParticipantAttributeId = fieldValues.PartcipantAttributeId;
                parFieldValues.ParticipantAttributeValue = fieldValues.ParticipantAttributeValue;
                parFieldValues.IsSelected = true;
                parFilterAttrDefitions.Add(parFieldValues);
            }
            return parFilterAttrDefitions;
        }
        [Trace]
        private List<FieldLevelRestrictionFilterFieldValues> QueryFieldValues(int filterId)
        {
            var filterFieldDefitions = new List<FieldLevelRestrictionFilterFieldValues>();
            var entities = context.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Where(x => x.FILTERID == filterId).Select(x => new
            {
                id = x.ID,
                Fieldid = x.FIELDID,
                FieldValueId = x.FIELDVALUEID
            });
            foreach (var fieldValues in entities)
            {
                var filterFieldValues = new FieldLevelRestrictionFilterFieldValues();
                filterFieldValues.Id = fieldValues.id.ToInt();
                filterFieldValues.FieldId = fieldValues.Fieldid;
                filterFieldValues.FieldValueId = fieldValues.FieldValueId;
                filterFieldValues.IsSelected = true;
                filterFieldDefitions.Add(filterFieldValues);
            }
            return filterFieldDefitions;
        }
        [Trace]
        public ISaveResult DeleteParticipantFilter(int userId, List<int> filterIds)
        {
            List<string> failedEntityNames = new List<string>();
            var result = new SaveResult();

            try
            {
                foreach (var entityId in filterIds)
                {
                    var filter = context.EMS_EQUITYHOLDER_FILTERS.Where(x => x.ID == entityId).FirstOrDefault();
                    if (filter is null)
                    {
                        result.Errors.Add(FilterEntityNotFound);
                        return result;
                    }

                    // Check if there are entries in EMS_PARTICIPANT_FILTER_USER_MAPPINGS
                    var mappings = context.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS
                                              .Where(mapping => mapping.FILTERID == entityId)
                                              .Any();

                    if (mappings)
                    {
                        failedEntityNames.Add(filter.FILTERNAME);
                        continue;
                    }

                    filter.ISDELETED = "Y";
                    filter.LASTMODUSERID = userId;
                    filter.LASTMODDATETIME = DateTime.Now;

                }

                if (failedEntityNames.Count > 0)
                {
                    result.Errors.Add($"Cannot delete filter entities {string.Join(", ", failedEntityNames)} due to associated user mappings.");
                }

                context.SaveChanges();
            }

            catch (Exception ex)
            {

                Log.Error(ex, "There was an error deleting Participant filter values");
                result.Errors.Add("There was an error deleting Participant filter values.");
                return result;
            }

            return result;

        }

        [Trace]
        public ISaveResult DeleteParticipantFilterAttribute(List<FieldLevelRestrictionFilterParticipantAttributes> lstFilterPartcipant)
        {
            var result = new SaveResult();
            try
            {
                var existingIds = lstFilterPartcipant.Select(x => x.Id).ToList();
                var lstParticipantAtrrVals = context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.Where(x => existingIds.Contains(x.ID)).ToList();
                context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.RemoveRange(lstParticipantAtrrVals);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting Participant attribute values");
                result.Errors.Add("There was an error deleting Participant attribute values.");
                return result;
            }
            return result;
        }
        [Trace]
        public ISaveResult DeletetFilterFieldValues(List<FieldLevelRestrictionFilterFieldValues> lstFilterFieldValues)
        {
            var result = new SaveResult();
            try
            {
                var existingIds = lstFilterFieldValues.Select(x => x.Id).ToList();
                var lstFieldVals = context.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Where(x => existingIds.Contains(x.ID)).ToList();
                context.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.RemoveRange(lstFieldVals);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting  Field values");
                result.Errors.Add("There was an error Field values.");
                return result;
            }
            return result;
        }
        [Trace]
        public ISaveResult SaveFieldLevelFilter(string filterName, int companyId, int userId, decimal filterId)
        {
            var result = new SaveResult();
            var filterLists = context.EMS_EQUITYHOLDER_FILTERS.Where(p => p.FILTERNAME.ToLower().Trim() == (filterName.ToLower().Trim()) && p.ISDELETED == "N" && p.COMPANYID == companyId).ToList();
            var lenFilterName = filterName.Length;
            int id = (int)filterId;
            if (filterLists.Any())
            {
                Log.Error("Participant Data Filter Name already Exists.");
                result.Errors.Add("Participant Data Filter Name already Exists.");
            }
            if (string.IsNullOrEmpty(filterName))
            {
                Log.Error("Participant Data Filter Name should not be empty.");
                result.Errors.Add("Participant Data Filter Name should not be empty..");
            }
            if (lenFilterName > 50)
            {
                Log.Error("Participant Data Filter Name length should not exceed 50 characters.");
                result.Errors.Add("Participant Data Filter Name length should not exceed 50 characters.");
            }
            if (result.Errors.Count() == 0 && id == 0)
            {

                EMS_EQUITYHOLDER_FILTERS entity;
                entity = new EMS_EQUITYHOLDER_FILTERS();
                entity.COMPANYID = companyId;
                entity.FILTERNAME = filterName;
                entity.ISDELETED = "N";
                entity.CREATEDBYUSERID = userId;
                entity.LASTMODUSERID = userId;
                entity.CREATIONDATE = DateTime.Now;
                entity.LASTMODDATETIME = DateTime.Now;
                context.EMS_EQUITYHOLDER_FILTERS.Add(entity);
                result.RecordsChanged += context.SaveChanges();
                int createdid = entity.ID.ToInt();
                result.CreatedIds.Add(createdid);
                return result;
            }
            else if (result.Errors.Count() == 0 && id > 0)
            {
                var filterEntity = context.EMS_EQUITYHOLDER_FILTERS.Where(p => p.ID == id).FirstOrDefault();
                filterEntity.FILTERNAME = filterName;
                filterEntity.LASTMODUSERID = userId;
                filterEntity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(id);
                return result;
            }
            else
            {
                return result;
            }
        }

        [Trace]
        public async Task<IList<string>> GetFilterValuesByParticipantAttributeId(decimal ParticipantAttributeId)
        {
            var filtersValue = await context.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.AsExpandable()
                .Where(x => x.EQUITYHOLDERATTRIBUTEID == ParticipantAttributeId && x.EMS_EQUITYHOLDER_FILTERS.ISDELETED.ToUpper().Equals("N"))
                .Select(x => x.EMS_EQUITYHOLDER_FILTERS.FILTERNAME)
                .ToListAsync();
            return filtersValue;
        }

        public Expression<Func<T, bool>> GetFilterPredicate<T>(long userId, long companyId) where T : class
        {
            var currentDate = DateTime.Now;
            if (typeof(T) != typeof(EMS_EQUITYHOLDER))
            {
                throw new Exception("Error");
            }

            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();

            var filter = context.EMS_EQUITYHOLDER_FILTERS
                .Include(x => x.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES)
                .Include(x => x.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES)
                .FirstOrDefault(x =>
                    x.COMPANYID == companyId &&
                    x.ISDELETED.ToUpper().Equals("N") &&
                    x.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Any(y => y.USERID == userId)
                    );

            if (filter is null)
            {
                return (Expression<Func<T, bool>>)(object)predicate;
            }

            if (filter.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES != null && filter.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES.Count > 0)
            {
                var equityholderAttributes = filter.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES
                    .GroupBy(x => x.EQUITYHOLDERATTRIBUTEID)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(v => v.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                    });

                foreach (var attr in equityholderAttributes)
                {
                    predicate = predicate.And(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPINGS
                    .Any(y => y.EQUITYHOLDERATTRIBUTEID == attr.Key && y.DISABLE != "Y" && attr.Value.Any(z => z.Equals(y.EQUITYHOLDERATTRIBUTEVALUE, StringComparison.InvariantCultureIgnoreCase))));
                }
            }

            if (filter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES != null && filter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Count > 0)
            {
                var staticFields = context.EMS_EQUITYHOLDER_FILTER_FIELDS
                    .Where(x => x.ISDELETED == "N")
                    .Select(x => new { ID = x.ID, FIELDTYPE = x.FIELDTYPE, FIELDSOURCEID = x.FIELDSOURCEID, FIELDNAME = x.FIELDNAME }).ToList();

                var staticFieldValues = filter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES
                    .GroupBy(x => x.FIELDID)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(v => v.FIELDVALUEID).ToList(),
                        Field = staticFields.First(x => x.ID == g.Key)
                    });

                var countries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId)
                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE }).ToList();

                foreach (var fieldValue in staticFieldValues)
                {
                    var field = staticFields.FirstOrDefault(x => x.ID == fieldValue.Key && x.FIELDSOURCEID == 6);
                    if (field is null)
                    {
                        switch (fieldValue.Field.FIELDTYPE)
                        {
                            case "LKU":
                                predicate = predicate.And(x => x.EMS_EQUITYHOLDER_LOOKUP_CATEG.Any(y => y.LOOKUPCATEGORYID == fieldValue.Field.FIELDSOURCEID &&
                                fieldValue.Value.Any(z => z == y.LOOKUPID) &&
                                y.ASOFDATE == x.EMS_EQUITYHOLDER_LOOKUP_CATEG
                                .Where(c => c.LOOKUPCATEGORYID == fieldValue.Field.FIELDSOURCEID && c.ASOFDATE <= currentDate)
                                .Max(c => c.ASOFDATE)));
                                break;
                            case "TCE":
                                predicate = predicate.And(x => x.EMS_EQUITYHOLDER_TAX_ENTITY
                                .Any(y => fieldValue.Value.Any(z => z == y.TAXENTITYID) && y.ASOFDATE == x.EMS_EQUITYHOLDER_TAX_ENTITY
                                .Where(c => c.TAXENTITYID != null && c.TAXENTITYID != 0 && c.ASOFDATE <= currentDate)
                                .Max(c => c.ASOFDATE)));
                                break;
                        }
                    }
                    else
                    {
                        var selectCountries = countries.Where(c => fieldValue.Value.Exists(v => v == c.Key)).Select(x => x.Value);

                        switch (field.FIELDNAME)
                        {
                            case "Home Country":
                                predicate = predicate.And(e => e.EMS_EQUITYHOLDER_DATA.Any(c => fieldValue.Value.Any(y => y == c.HOMECOUNTRYLOOKUPID) &&
                                c.ASOFDATE == e.EMS_EQUITYHOLDER_DATA.Where(data => data.HOMECOUNTRYLOOKUPID != null && data.HOMECOUNTRYLOOKUPID != 0 && data.ASOFDATE <= currentDate)
                                .Max(x => x.ASOFDATE)));
                                break;
                            case "Host Country":
                                predicate = predicate.And(e => e.EMS_EQUITYHOLDER_DATA.Any(c => fieldValue.Value.Any(y => y == c.HOSTCOUNTRYLOOKUPID) &&
                                c.ASOFDATE == e.EMS_EQUITYHOLDER_DATA.Where(data => data.HOSTCOUNTRYLOOKUPID != null && data.HOSTCOUNTRYLOOKUPID != 0 && data.ASOFDATE <= currentDate)
                                .Max(x => x.ASOFDATE)));
                                break;
                            case "Work":
                                predicate = predicate.And(e => e.EMS_EQUITYHOLDER_LOCATION
                                .Any(loc => selectCountries.Any(c => c == loc.COUNTRYCODE) && loc.LOCATIONTYPECODE == "W" &&
                                loc.ASOFDATE == e.EMS_EQUITYHOLDER_LOCATION.Where(data => data.LOCATIONTYPECODE == "W" && data.ASOFDATE <= currentDate)
                                .Max(c => c.ASOFDATE)));
                                break;
                            case "Residence":
                                predicate = predicate.And(e => e.EMS_EQUITYHOLDER_LOCATION
                                .Any(loc => selectCountries.Any(c => c == loc.COUNTRYCODE) && loc.LOCATIONTYPECODE == "R" &&
                                loc.ASOFDATE == e.EMS_EQUITYHOLDER_LOCATION.Where(data => data.LOCATIONTYPECODE == "R" && data.ASOFDATE <= currentDate)
                                .Max(c => c.ASOFDATE)));
                                break;
                        }
                    }
                }
            }

            return (Expression<Func<T, bool>>)(object)predicate;
        }
    }
}


