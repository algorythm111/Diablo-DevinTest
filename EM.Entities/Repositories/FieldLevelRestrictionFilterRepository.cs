using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Enums;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using Serilog;
using Syncfusion.DocIO.DLS;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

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
            var lstFilters = context.EMS_PARTICIPANT_FILTERS.Where(x => x.COMPANYID == companyId).Select(x => new FieldLevelFilters { FilterId = x.ID, FilterName = x.FILTERNAME }).OrderBy(f => f.FilterName).ToList();

            var lstAttributeCategory = context.EMS_PARTICIPANT_ATTRIBUTE.Where(a => a.COMPANYID == decCompanyId && a.SECURITYMATRIXENABLED == "Y").Select(a => new PartciapantAttributeCategory
            {
                AttributeCategoryId = a.ID,
                AttributeCategoryName = a.ATTRIBUTENAME,

            }).ToList();
            var lststaticAttributeCategory = context.EMS_PARTICIPANT_FILTER_FIELDS.Select(a => new StatictAttributeCategory
            {
                Id = a.ID,
                FieldName = a.FIELDNAME,
                FieldSourceId = a.FIELDSOURCEID,
                FieldType = a.FIELDTYPE
            }).ToList();
            parentattrCategory.Filters = lstFilters;
            parentattrCategory.AttrCategory = lstAttributeCategory;
            parentattrCategory.StaticAttrCategory = lststaticAttributeCategory;
            return parentattrCategory;
        }
        [Transaction]
        public IList<ParticipantAttributeValues> GetParticipantAttributeValues(int companyId, int attributeId, decimal filterId)
        {


            var lstParticipantAttributeValue = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.Where(x => x.PARTICIPANTATTRIBUTEID == attributeId && x.COMPANYID == companyId).Select(x => new { x.PARTICIPANTATTRIBUTEID, x.PARTICIPANTATTRIBUTEVALUE }).ToList();
            var lstParticipantFieldAttributeValue = context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Where(x => x.PARTICIPANTATTRIBUTEID == attributeId && x.FILTERID == filterId).Select(x => new { x.PARTICIPANTATTRIBUTEID, x.PARTICIPANYATTRIBUTEVALUE }).ToList();

            var matchedItems = (from item1 in lstParticipantAttributeValue
                                join item2 in lstParticipantFieldAttributeValue on new { parid = item1.PARTICIPANTATTRIBUTEID, parval = item1.PARTICIPANTATTRIBUTEVALUE } equals new { parid = item2.PARTICIPANTATTRIBUTEID, parval = item2.PARTICIPANYATTRIBUTEVALUE } into matchingItems
                                from matchingItem in matchingItems.DefaultIfEmpty()
                                select new ParticipantAttributeValues
                                {
                                    ParticpantAttributeId = item1.PARTICIPANTATTRIBUTEID,
                                    ParticpantAttributeName = item1.PARTICIPANTATTRIBUTEVALUE,
                                    IsSelecetd = matchingItem != null,

                                }).ToList();


            return matchedItems;
        }
        [Transaction]
        public IList<StaticAttributeValues> GetStaticAttributeValues(int companyId, int sourceId, decimal filterId)
        {
            var fieldValues = context.EMS_PARTICIPANT_FILTER_FIELD_VALUES.Where(x => x.FILTERID == filterId).ToList();
            var fieldId = context.EMS_PARTICIPANT_FILTER_FIELDS.Where(x => x.FIELDSOURCEID == sourceId).Select(x => x.ID).FirstOrDefault();
            IList<StaticAttributeValues> entityValues = null;

            if (sourceId == -1)
            {
                entityValues = context.EMS_TAX_ENTITIES.Where(x => x.COMPANYID == companyId).Select(x => new StaticAttributeValues
                {
                    FieldId = fieldId,
                    FieldValue = x.TAXENTITYID,
                    FieldName = x.TAXENTITYDESCRIPTION
                }).ToList();
            }
            else if (sourceId != 6)
            {
                entityValues = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == sourceId && a.COMPANYID == companyId).Select(a => new StaticAttributeValues
                {
                    FieldId = fieldId,
                    FieldValue = a.LOOKUPID,
                    FieldName = a.VALUE
                }).ToList();
            }
            else
            {
                entityValues = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == sourceId && a.COMPANYID == companyId).Select(a => new StaticAttributeValues
                {
                    FieldId = fieldId,
                    FieldValue = a.LOOKUPID,
                    FieldName = a.DESCRIPTION
                }).ToList();
            }

            var matchedItems = (from item1 in entityValues
                                join item2 in fieldValues on new { catId = item1.FieldId, lookupId = item1.FieldValue } equals new { catId = item2.FIELDID, lookupId = item2.FIELDVALUEID } into matchingItems
                                from matchingItem in matchingItems.DefaultIfEmpty()
                                select new StaticAttributeValues
                                {
                                    FieldId = item1.FieldId,
                                    FieldValue = item1.FieldValue,
                                    IsSelecetd = matchingItem != null,
                                    FieldName = item1.FieldName
                                }).ToList();
            return matchedItems;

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
        [Transaction]
        public ISaveResult Save(int compnayId, FieldLevelRestrictionFilter entityFieldFilter, int userId)
        {
            return PersistFieldLevelFilter(compnayId, entityFieldFilter, userId);
        }
        [Transaction]
        private ISaveResult PersistFieldLevelFilter(int companyId, FieldLevelRestrictionFilter entityFieldFilter, int userId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                decimal filterId = entityFieldFilter.FilterId;

                try
                {
                    var createParEntities = entityFieldFilter.LstPartcipantattributeval.Where(x => x.Id == 0 && x.IsSelected == true).ToList();
                    if (createParEntities.Any())
                        CreateParticipantFilterValues(createParEntities, filterId, userId);
                    var removepParEntities = entityFieldFilter.LstPartcipantattributeval.Where(x => x.Id > 0 && x.IsSelected == false).ToList();
                    if (removepParEntities.Any())
                        DeleteParticipantFilterAttribute(removepParEntities);

                    var createFieldEntities = entityFieldFilter.LstFieldValues.Where(x => x.Id == 0 && x.ISSelected == true).ToList();
                    if (createFieldEntities.Any())
                        CreateFilterFieldvalues(createFieldEntities, filterId, userId);
                    var removeFieldEntities = entityFieldFilter.LstFieldValues.Where(x => x.Id > 0 && x.ISSelected == false).ToList();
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
        private void CreateParticipantFilterValues(List<FieldLevelRestrictionFilterParticipantAttributes> lstFilterPartcipant, decimal id, int userId)
        {

            foreach (var participantFilter in lstFilterPartcipant)
            {
                var entity = new EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUE();
                entity.PARTICIPANTATTRIBUTEID = participantFilter.ParticipantAttributeId;
                entity.PARTICIPANYATTRIBUTEVALUE = participantFilter.ParticipantAttributeValue;
                entity.FILTERID = id;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.CREATEDBYUSERID = userId;
                entity.CREATIONDATE = DateTime.Now; ;
                context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Add(entity);
            }
        }
        [Trace]
        private void CreateFilterFieldvalues(List<FieldLevelRestrictionFilterFieldValues> lstFilterFiledValues, decimal id, int userId)
        {
            foreach (var filterFieldValue in lstFilterFiledValues)
            {
                var entity = new EMS_PARTICIPANT_FILTER_FIELD_VALUE();
                entity.FILTERID = id;
                entity.FIELDVALUEID = filterFieldValue.FieldValueId;
                entity.FIELDID = filterFieldValue.FieldId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.CREATEDBYUSERID = userId;
                entity.CREATIONDATE = DateTime.Now;
                context.EMS_PARTICIPANT_FILTER_FIELD_VALUES.Add(entity);
            }
        }
        [Transaction]
        public FieldLevelRestrictionFilter GetFilterValuesByFilterId(int FilterId)
        {
            FieldLevelRestrictionFilter filterValues = new FieldLevelRestrictionFilter();
            var filter = context.EMS_PARTICIPANT_FILTERS.Where(x => x.ID == FilterId).FirstOrDefault();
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
            var entities = context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Where(x => x.FILTERID == filterId).Select(x => new
            {
                id = x.ID,
                PartcipantAttributeId = x.PARTICIPANTATTRIBUTEID,
                ParticipantAttributeValue = x.PARTICIPANYATTRIBUTEVALUE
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
            var entities = context.EMS_PARTICIPANT_FILTER_FIELD_VALUES.Where(x => x.FILTERID == filterId).Select(x => new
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
                filterFieldValues.ISSelected = true;
                filterFieldDefitions.Add(filterFieldValues);
            }
            return filterFieldDefitions;
        }
        [Transaction]
        public ISaveResult DeleteParticipantFilter(int filterId, int companyId)
        {
            var result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {

                    var existingIds = context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Where(c => c.ID == filterId).Select(x => x.ID).ToList();
                    var lstParticipantAtrrVals = context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Where(x => existingIds.Contains(x.ID)).ToList();
                    context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.RemoveRange(lstParticipantAtrrVals);

                    var existingFieldIds = context.EMS_PARTICIPANT_FILTER_FIELDS.Where(c => c.ID == filterId).Select(x => x.ID).ToList();
                    var lstfidldAtrrVals = context.EMS_PARTICIPANT_FILTER_FIELDS.Where(x => existingFieldIds.Contains(x.ID)).ToList();
                    context.EMS_PARTICIPANT_FILTER_FIELDS.RemoveRange(lstfidldAtrrVals);
                    context.SaveChanges();

                    var filterEntity = context.EMS_PARTICIPANT_FILTERS.Where(c => c.ID == filterId && c.COMPANYID == companyId).FirstOrDefault();
                    var lstfieldvals = context.EMS_PARTICIPANT_FILTER_FIELDS.Where(c => c.ID == filterId).ToList();
                    //deleting master records
                    context.EMS_PARTICIPANT_FILTERS.Remove(filterEntity);
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }

                catch (Exception ex)
                {
                    trans.Rollback();
                    Log.Error(ex, "There was an error deleting Participant filter values");
                    result.Errors.Add("There was an error deleting Participant filter values.");
                    return result;
                }
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeleteParticipantFilterAttribute(List<FieldLevelRestrictionFilterParticipantAttributes> lstFilterPartcipant)
        {
            var result = new SaveResult();
            try
            {
                var existingIds = lstFilterPartcipant.Select(x => x.Id).ToList();
                var lstParticipantAtrrVals = context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.Where(x => existingIds.Contains(x.ID)).ToList();
                context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.RemoveRange(lstParticipantAtrrVals);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting Participant attribute values");
                result.Errors.Add("There was an error deleting Participant attribute values.");
                return result;
            }
            return result;
        }
        [Transaction]
        public ISaveResult DeletetFilterFieldValues(List<FieldLevelRestrictionFilterFieldValues> lstFilterFieldValues)
        {
            var result = new SaveResult();
            try
            {
                var existingIds = lstFilterFieldValues.Select(x => x.Id).ToList();
                var lstFieldVals = context.EMS_PARTICIPANT_FILTER_FIELD_VALUES.Where(x => existingIds.Contains(x.ID)).ToList();
                context.EMS_PARTICIPANT_FILTER_FIELD_VALUES.RemoveRange(lstFieldVals);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting  Field values");
                result.Errors.Add("There was an error Field values.");
                return result;
            }
            return result;
        }
        [Transaction]
        public ISaveResult SaveFieldLevelFilter(string filterName, int companyId, int userId, decimal filterId)
        {
            var result = new SaveResult();
            var filterLists = context.EMS_PARTICIPANT_FILTERS.Where(p => p.FILTERNAME.ToLower().Trim().Contains(filterName.ToLower().Trim()) && p.COMPANYID == companyId).ToList();
            var lenFilterName = filterName.Length;
            int id = (int)filterId;
            if (filterLists.Any())
            {
                Log.Error("Filter Name already Exists.");
                result.Errors.Add("Filter Name already Exists.");
            }
            if (string.IsNullOrEmpty(filterName))
            {
                Log.Error("Filter Name should not be empty.");
                result.Errors.Add("Filter Name should not be empty..");
            }
            if (lenFilterName > 50)
            {
                Log.Error("Filter Name length should not exceed 50 characters.");
                result.Errors.Add("Filter Name length should not exceed 50 characters.");
            }
            if (result.Errors.Count() == 0 && id == 0)
            {

                EMS_PARTICIPANT_FILTERS entity;
                entity = new EMS_PARTICIPANT_FILTERS();
                entity.COMPANYID = companyId;
                entity.FILTERNAME = filterName;
                entity.ISDELETED = "N";
                entity.CREATEDBYUSERID = userId;
                entity.LASTMODUSERID = userId;
                entity.CREATIONDATE = DateTime.Now;
                entity.LASTMODDATETIME = DateTime.Now;
                context.EMS_PARTICIPANT_FILTERS.Add(entity);
                result.RecordsChanged += context.SaveChanges();
                int createdid = entity.ID.ToInt();
                result.CreatedIds.Add(createdid);
                return result;
            }
            else if (result.Errors.Count() == 0 && id > 0)
            {
                var filterEntity = context.EMS_PARTICIPANT_FILTERS.Where(p => p.ID == filterId ).FirstOrDefault();
                filterEntity.FILTERNAME = filterName;                         
                filterEntity.LASTMODUSERID = userId;              
                filterEntity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add((int)filterId);
                return result;
            }
            else
            {
                return result;
            }
        }

        [Transaction]
        public async Task<IList<string>> GetFilterValuesByParticipantAttributeId(decimal ParticipantAttributeId)
        {
            var filtersValue = await context.EMS_PARTICIPANT_FILTER_ATTRIBUTE_VALUES.AsExpandable()
                .Where(x=>x.PARTICIPANTATTRIBUTEID == ParticipantAttributeId).Select(x=>x.EMS_PARTICIPANT_FILTERS.FILTERNAME)
                .ToListAsync();
            return filtersValue;
        }
    }
}


