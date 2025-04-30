using EM.BusinessLogic.Enums;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.DTO.Companies;
using EM.DTO.EquityHolderAttribute;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities;
using LinqKit;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with participant attribute database operation.
    /// </summary>
    public class EquityHolderAttributeMappingRepository : SessionInfoRepository, IEquityHolderAttributeMappingRepository
    {
        private const string duplicateAttributeValue = "value is already exist for the date";
        private const string InvalidData = "Invalid Data.";
        private const string InvalidAsOfDate = "Invalid AsOfDate.";
        private const string GrantREDateUpdateException = "Unable to Update Grant Retirement Eligibility or Taxation Retirement Eligibility date.";

        public EquityHolderAttributeMappingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetAllEquityHolderAttributesLabels"/>
        [Trace]
        public IList<EquityHolderAttributeMappingResult> GetAllEquityHolderAttributesLabels(int companyId, int equityHolderId)
        {
            var attributes = context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(a => a.COMPANYID == companyId && a.DISABLE.ToUpper().Equals("N"))
                .SelectMany(
                    a => a.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS.Where(
                        m => m.EQUITYHOLDERID == equityHolderId && m.DISABLE.ToUpper().Equals("N")).DefaultIfEmpty(),
                    (a, m) => new EquityHolderAttributeMappingResult
                    {
                        AttributeId = a.ID,
                        Description = a.DESCRIPTION,
                        IsTracked = a.ISTRACKED.ToUpper().Equals("Y"),
                        Name = a.ATTRIBUTENAME,
                        AsOfDate = m.ASOFDATE,
                        Value = m.EQUITYHOLDERATTRIBUTEVALUE,
                        DisplayOrder = a.DISPLAYORDER
                    })
                .OrderBy(o => o.DisplayOrder);

            return attributes.ToList();
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.UpdateEquityHolderAttribute"/>
        [Trace]
        public ISaveEquityHolderResult UpdateEquityHolderAttribute(EquityHolder equityHolder, int userId, int companyId)
        {
            var equityHolderId = equityHolder.Id;
            var result = new SaveEquityHolderResult();
            var equityHolderAttributeIds = equityHolder.EquityHolderAttributes.Select(x => x.AttributeId).ToList();

            var mappingQuery = context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .Where(x => x.EQUITYHOLDERID == equityHolderId
                                     && x.COMPANYID == companyId
                                     && equityHolderAttributeIds.Contains(x.EQUITYHOLDERATTRIBUTEID));

            var attributes = context.EMS_EQUITYHOLDER_ATTRIBUTE
                             .Where(p => p.COMPANYID == companyId && equityHolderAttributeIds.Contains(p.ID))
                             .ToList();

            var mappingIds = mappingQuery.Select(s => s.ID);
            var mappingValues = mappingQuery.ToList();

            var historicalMappingData = context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .AsExpandable()
                .Where(x => mappingIds.Contains(x.EQUITYHOLDERATTRIBUTEMAPPINGID))
                .ToList();

            var futureMappingData = context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                .AsExpandable()
                .Where(x => mappingIds.Contains(x.EQUITYHOLDERATTRIBUTEMAPPINGID))
                .ToList();
            //list 
            List<EquityHolderAttributeMappingCreate> equityHolderAttributeMappingData = new List<EquityHolderAttributeMappingCreate>();
            foreach (var pa in equityHolder.EquityHolderAttributes)
            {
                result = ValidateMappingData(mappingValues, pa, attributes);
                if (result.Errors.Any()) return result;

                var equityHolderAttributeData = mappingValues
                    .Find(f => f.EQUITYHOLDERATTRIBUTEID == pa.AttributeId);

                if (equityHolderAttributeData == null)
                {
                    //creating new PA mapping when already not exists.
                    equityHolderAttributeData = new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING()
                    {
                        COMPANYID = companyId,
                        EQUITYHOLDERID = equityHolderId,
                        EQUITYHOLDERATTRIBUTEID = pa.AttributeId,
                        DISABLE = "N",
                        EQUITYHOLDERATTRIBUTEVALUE = pa.Value,
                        ASOFDATE = pa.AsOfDate,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };
                    context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.Add(equityHolderAttributeData);
                }

                else if (equityHolderAttributeData.EMS_EQUITYHOLDER_ATTRIBUTE.ISTRACKED.ToUpper().Equals("Y"))
                {
                    TrackedEntityUpdate(userId, pa, historicalMappingData, equityHolderAttributeData, futureMappingData, equityHolderAttributeMappingData);
                }
                else
                {
                    NonTrackedEntityUpdate(userId, equityHolderAttributeData, pa);
                }
            }
            if (equityHolderAttributeMappingData.Count > 0)
            {
                EquityHolderAttributeMappingHistory(userId, companyId, equityHolder.Id, equityHolderAttributeMappingData);
            }
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetEquityHolderAttributeMappingByIdAsync"/>
        [Trace]
        public async Task<IList<EquityHolderAttributeMappingResult>> GetEquityHolderAttributeMappingByIdAsync(decimal equityHolderAttributeId, decimal companyId)
        {
            var equityHolderMapping = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.AsNoTracking().AsExpandable().
                Where(x => x.EQUITYHOLDERATTRIBUTEID == equityHolderAttributeId && x.DISABLE.ToUpper().Equals("N") && x.COMPANYID == companyId)
                .Select(x => new EquityHolderAttributeMappingResult
                {
                    AttributeId = x.EQUITYHOLDERATTRIBUTEID,
                    AsOfDate = x.ASOFDATE
                }).ToListAsync();
            return equityHolderMapping;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetAllEquityHolderAttributeMappingForHistoryAsync"/>
        [Trace]
        public async Task<IList<EquityHolderAttributeHistoryResult>> GetAllEquityHolderAttributeMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var mappingData = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .AsExpandable()
                .FirstOrDefaultAsync(c => c.COMPANYID == companyId
                                      && c.EQUITYHOLDERATTRIBUTEID == attributeId && c.EQUITYHOLDERID == equityHolderId
                                      && c.EMS_EQUITYHOLDER_ATTRIBUTE.DISABLE.ToUpper().Equals("N") && c.EMS_EQUITYHOLDER_ATTRIBUTE.ISTRACKED.ToUpper().Equals("Y"));

            if (mappingData == null)
                return new List<EquityHolderAttributeHistoryResult>();

            var mappingHistoryData = mappingData.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES
                .Select(s => new EquityHolderAttributeHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.EQUITYHOLDERATTRIBUTEMAPPINGID,
                    Value = s.EQUITYHOLDERATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE,
                    ValueType = EquityHolderAttributeValue.Historical
                })
                .ToList();

            var mappingFutureData = mappingData.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                .Select(s => new EquityHolderAttributeHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.EQUITYHOLDERATTRIBUTEMAPPINGID,
                    Value = s.EQUITYHOLDERATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE,
                    ValueType = EquityHolderAttributeValue.Future
                })
                .ToList();
            mappingHistoryData.AddRange(mappingFutureData);

            if (mappingData.DISABLE.ToUpper().Equals("N"))
            {
                var data = new EquityHolderAttributeHistoryResult
                {
                    MappingId = mappingData.ID,
                    Value = mappingData.EQUITYHOLDERATTRIBUTEVALUE,
                    AsOfDate = mappingData.ASOFDATE,
                    ValueType = EquityHolderAttributeValue.Current
                };
                mappingHistoryData.Add(data);
            }


            var materializedData = mappingHistoryData.OrderBy(o => o.AsOfDate);

            return materializedData.ToList();
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.UpdateEquityHolderAttributeMappingHistoricalDataAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateEquityHolderAttributeMappingHistoricalDataAsync(int userId, EquityHolderAttributeHistoryToUpdate historyToUpdate, decimal companyId)
        {
            var result = new SaveResult();
            var systemDate = DateTime.Now;
            EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING mappingDataToUpdate = null;
            var mappingData = historyToUpdate.Histories.FirstOrDefault(c => c.Id == default);
            if (mappingData != null)
            {
                mappingDataToUpdate = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                    .AsExpandable()
                    .FirstOrDefaultAsync(f => f.ID == mappingData.MappingId && f.COMPANYID == companyId);

                if (mappingDataToUpdate != null)
                {
                    mappingDataToUpdate.EQUITYHOLDERATTRIBUTEVALUE = mappingData.Value;
                    mappingDataToUpdate.LASTMODDATETIME = systemDate;
                    mappingDataToUpdate.LASTMODUSERID = userId;
                }
            }
            var historyData = historyToUpdate.Histories.Where(c => c.Id != default && c.ValueType == EquityHolderAttributeValue.Historical).ToList();
            var historyIds = historyData.Select(s => s.Id);

            var historyDataToUpdate = context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .AsExpandable()
                .Where(c => historyIds.Contains(c.ID));

            foreach (var history in historyDataToUpdate)
            {
                history.EQUITYHOLDERATTRIBUTEVALUE = historyData.First(f => f.Id == history.ID).Value;
                history.LASTMODDATETIME = systemDate;
                history.LASTMODUSERID = userId;
            }


            // Update Future Data
            var futureData = historyToUpdate.Histories.Where(c => c.Id != default && c.ValueType == EquityHolderAttributeValue.Future).ToList();
            var futureIds = futureData.Select(s => s.Id);

            var futureDataToUpdate = context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                .AsExpandable()
                .Where(c => futureIds.Contains(c.ID));

            foreach (var future in futureDataToUpdate)
            {
                future.EQUITYHOLDERATTRIBUTEVALUE = futureData.First(f => f.Id == future.ID).Value;
                future.LASTMODDATETIME = systemDate;
                future.LASTMODUSERID = userId;
            }

            result.RecordsChanged = await context.SaveChangesAsync();
            CheckRetirementEligibilityWarnings(companyId, result, mappingDataToUpdate);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.DeleteEquityHolderAttributeMappingHistoryAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteEquityHolderAttributeMappingHistoryAsync(decimal mappingId, IList<EquityHolderAttributeValueType> historyIds, int userId, decimal companyId)
        {
            var result = new SaveResult();

            var isMappingData = historyIds.Any(k => k.ValueType == EquityHolderAttributeValue.Current && k.Id == 0);
            var hisIds = historyIds.Where(k => k.ValueType == EquityHolderAttributeValue.Historical).Select(y => y.Id).ToList();
            var futureIds = historyIds.Where(k => k.ValueType == EquityHolderAttributeValue.Future).Select(y => y.Id).ToList();
            EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING mappingDataToDelete = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .AsExpandable()
                .FirstOrDefaultAsync(f => f.ID == mappingId && isMappingData && f.COMPANYID == companyId);
            if (mappingDataToDelete != null)
            {
                mappingDataToDelete.DISABLE = "N";
                mappingDataToDelete.LASTMODDATETIME = DateTime.Now;
                mappingDataToDelete.LASTMODUSERID = userId;
                // GET LATEST VALUE FROM HISTORY AND SET IN MAPPING IF ANY

                var hisRes = await context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY.AsExpandable().OrderByDescending(x => x.ASOFDATE).FirstOrDefaultAsync(x => x.EQUITYHOLDERATTRIBUTEMAPPINGID == mappingId && !hisIds.Contains(x.ID));
                if (hisRes != null)
                {
                    mappingDataToDelete.EQUITYHOLDERATTRIBUTEVALUE = hisRes.EQUITYHOLDERATTRIBUTEVALUE;
                    mappingDataToDelete.ASOFDATE = hisRes.ASOFDATE;

                    hisIds.Add(hisRes.ID);
                }
                else
                {
                    //GET FUTURE DATA AND SET IT IN MAPPING
                    var futureData = await context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.AsExpandable().OrderBy(x => x.ASOFDATE).FirstOrDefaultAsync(x => x.EQUITYHOLDERATTRIBUTEMAPPINGID == mappingId && !futureIds.Contains(x.ID));
                    if (futureData != null)
                    {
                        mappingDataToDelete.EQUITYHOLDERATTRIBUTEVALUE = futureData.EQUITYHOLDERATTRIBUTEVALUE;
                        mappingDataToDelete.ASOFDATE = futureData.ASOFDATE;

                        futureIds.Add(futureData.ID);
                    }
                    else
                    {
                        mappingDataToDelete.DISABLE = "Y";
                    }
                }

            }

            var historyDataToDelete = context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .AsExpandable()
                .Where(c => hisIds.Contains(c.ID));

            var futureDataToDelete = context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                 .AsExpandable()
                 .Where(c => futureIds.Contains(c.ID));

            context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY.RemoveRange(historyDataToDelete);
            context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.RemoveRange(futureDataToDelete);

            result.RecordsChanged = await context.SaveChangesAsync();
            CheckRetirementEligibilityWarnings(companyId, result, mappingDataToDelete);
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetEquityHolderAttributeForAutocomplete"/>
        [Trace]
        public async Task<IList<EquityHolderAttributeAutoCompleteResult>> GetEquityHolderAttributeForAutocomplete(int companyId)
        {
            var res = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.AsNoTracking()
                      .AsExpandable()
                      .Where(x => x.COMPANYID == companyId)
                      .Select(x => new
                      {
                          AttributeName = x.EMS_EQUITYHOLDER_ATTRIBUTE.ATTRIBUTENAME,
                          AttributeValue = x.EQUITYHOLDERATTRIBUTEVALUE,
                          MappingId = x.ID,
                          Disable = x.DISABLE,
                          History = x.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Select(y => y.EQUITYHOLDERATTRIBUTEVALUE)
                      }).ToListAsync();

            var result = res.GroupBy(p => p.AttributeName).Select(grp => new EquityHolderAttributeAutoCompleteResult
            {
                Name = grp.Key,
                AttributeValues = grp.SelectMany(x => x.History).Union(grp.Where(x => x.Disable.ToUpper().Equals("N")).Select(x => x.AttributeValue).ToList()).ToList()
            }).ToList();
            return result;
        }

        [Trace]
        private void EquityHolderAttributeMappingHistory(int userId, int companyId, int equityHolderId, List<EquityHolderAttributeMappingCreate> equityHolderAttributeMappingData)
        {
            var asOfDates = equityHolderAttributeMappingData.Select(b => b.AsOfDate).ToArray();
            var attributeIds = equityHolderAttributeMappingData.Select(b => b.AttributeId).ToArray();
            var attributeValues = equityHolderAttributeMappingData.Select(b => b.Value).ToArray();
            var inAsOfDate = new OracleParameter("IN_ASOFDATE", OracleDbType.Date)
            {
                Direction = ParameterDirection.Input,
                CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                Value = asOfDates,
                Size = asOfDates.Length,
                ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, asOfDates.Length).ToArray()
            };
            var inAttributeIds = new OracleParameter("IN_ATTRIBUTEID", OracleDbType.Decimal)
            {
                Direction = ParameterDirection.Input,
                CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                Value = attributeIds,
                Size = attributeIds.Length,
                ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, attributeIds.Length).ToArray()
            };
            var inValues = new OracleParameter("IN_ATTRIBUTEVALUE", OracleDbType.Varchar2)
            {
                Direction = ParameterDirection.Input,
                CollectionType = OracleCollectionType.PLSQLAssociativeArray,
                Value = attributeValues,
                Size = attributeValues.Length,
                ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, attributeValues.Length).ToArray()
            };

            var oracleParametersList = new object[]
                {
                    new OracleParameter("IN_EQUITYHOLDERID", OracleDbType.Decimal) { Value = equityHolderId },
                    new OracleParameter("IN_COMPANYID", OracleDbType.Decimal) { Value = companyId },
                    inAttributeIds,
                    inValues,
                    inAsOfDate,
                    new OracleParameter("IN_SOURCE", OracleDbType.Varchar2) { Value = "USER" },
                    new OracleParameter("IN_USERID", OracleDbType.Decimal) { Value = userId }
                };
            context.Database.ExecuteSqlCommand("BEGIN " + "PKG_EQUITYHOLDER_ATTRIBUTE.UPDATE_TRACKED_ENTITY_BULK(" +
                                                                    "IN_EQUITYHOLDERID => :IN_EQUITYHOLDERID," +
                                                                    "IN_COMPANYID => :IN_COMPANYID," +
                                                                    "IN_ATTRIBUTEID => :IN_ATTRIBUTEID," +
                                                                    "IN_ATTRIBUTEVALUE => :IN_ATTRIBUTEVALUE," +
                                                                    "IN_ASOFDATE => :IN_ASOFDATE," +
                                                                    "IN_SOURCE => :IN_SOURCE," +
                                                                    "IN_USERID => :IN_USERID);" +
                                                                    "END;", oracleParametersList);
        }
        [Trace]
        private static void NonTrackedEntityUpdate(int userId, EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING equityHolderData,
            EquityHolderAttributeMappingCreate pa)
        {
            equityHolderData.DISABLE = "N";
            equityHolderData.LASTMODDATETIME = DateTime.Now;
            equityHolderData.LASTMODUSERID = userId;

            //Disabling equity-holder mapping entry when no value is provided in update flow.
            if (!string.IsNullOrWhiteSpace(equityHolderData.EQUITYHOLDERATTRIBUTEVALUE) &&
                string.IsNullOrWhiteSpace(pa.Value))
            {
                equityHolderData.DISABLE = "Y";
            }
            else
            {
                equityHolderData.EQUITYHOLDERATTRIBUTEVALUE = pa.Value;
            }
        }

        [Trace]
        private void TrackedEntityUpdate(int userId, EquityHolderAttributeMappingCreate pa, IEnumerable<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY> historicalMappingData,
            EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING equityHolderData, IEnumerable<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA> futureMappingData, List<EquityHolderAttributeMappingCreate> equityHolderAttributeMappingData)
        {
            if (string.IsNullOrWhiteSpace(pa.Value))
            {
                equityHolderData.DISABLE = "N";
                equityHolderData.LASTMODDATETIME = DateTime.Now;
                equityHolderData.LASTMODUSERID = userId;

                var hisRes = historicalMappingData.OrderByDescending(x => x.ASOFDATE)
                    .FirstOrDefault(x => x.EQUITYHOLDERATTRIBUTEMAPPINGID == equityHolderData.ID);

                if (hisRes != null)
                {
                    equityHolderData.EQUITYHOLDERATTRIBUTEVALUE = hisRes.EQUITYHOLDERATTRIBUTEVALUE;
                    equityHolderData.ASOFDATE = hisRes.ASOFDATE;

                    context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY.Remove(hisRes);
                }
                else
                {
                    //GET FUTURE DATA AND SET IT IN MAPPING
                    var futureData = futureMappingData.OrderBy(x => x.ASOFDATE)
                        .FirstOrDefault(x => x.EQUITYHOLDERATTRIBUTEMAPPINGID == equityHolderData.ID);

                    if (futureData != null)
                    {
                        equityHolderData.EQUITYHOLDERATTRIBUTEVALUE = futureData.EQUITYHOLDERATTRIBUTEVALUE;
                        equityHolderData.ASOFDATE = futureData.ASOFDATE;

                        context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.Remove(futureData);
                    }
                    else
                    {
                        equityHolderData.DISABLE = "Y";
                    }
                }
            }
            else
            {
                equityHolderAttributeMappingData.Add(new EquityHolderAttributeMappingCreate
                {
                    Value = pa.Value,
                    AsOfDate = pa.AsOfDate,
                    AttributeId = pa.AttributeId,
                });
            }
        }

        [Trace]
        private SaveEquityHolderResult ValidateMappingData(IList<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> attributeValues, EquityHolderAttributeMappingCreate equityHolderAttributeMapping, List<EMS_EQUITYHOLDER_ATTRIBUTE> attributes)
        {
            var result = new SaveEquityHolderResult();

            if (attributes.TrueForAll(c => c.ID != equityHolderAttributeMapping.AttributeId))
            {
                result.AddError(InvalidData);
                return result;
            }

            var paData = attributeValues
                .FirstOrDefault(f => f.EQUITYHOLDERATTRIBUTEID == equityHolderAttributeMapping.AttributeId);

            if (paData == null && string.IsNullOrWhiteSpace(equityHolderAttributeMapping.Value))
            {
                result.AddError(InvalidData);
                return result;
            }

            //If track entity then validate if value is available for same date then throw error msg
            if (IsValueAvailableForSameDate(attributeValues, equityHolderAttributeMapping.AttributeId, equityHolderAttributeMapping.AsOfDate, equityHolderAttributeMapping.Value) && equityHolderAttributeMapping.AsOfDate.HasValue)
            {
                result.AddError($"{paData?.EMS_EQUITYHOLDER_ATTRIBUTE.ATTRIBUTENAME}: {duplicateAttributeValue} {equityHolderAttributeMapping.AsOfDate.Value.ToString("MM/dd/yyyy")}");
                return result;
            }

            var trackedAttributes = attributes.Where(p => p.ISTRACKED.ToUpper().Equals("Y")).Select(s => s.ID);
            if (!equityHolderAttributeMapping.AsOfDate.HasValue && !string.IsNullOrWhiteSpace(equityHolderAttributeMapping.Value) && trackedAttributes.Contains(equityHolderAttributeMapping.AttributeId))
            {
                result.AddError(InvalidAsOfDate);
                return result;
            }

            return result;
        }

        [Trace]
        private bool IsValueAvailableForSameDate(IList<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> lstMapping, decimal attributeId, DateTime? asOfDate, string value)
        {
            var res = lstMapping.FirstOrDefault(x => x.EQUITYHOLDERATTRIBUTEID == attributeId
                                    && x.EMS_EQUITYHOLDER_ATTRIBUTE.ISTRACKED.ToUpper().Equals("Y")
                                    && x.DISABLE.ToUpper().Equals("N"));
            if (res == null)
                return false;

            if (asOfDate == null && string.IsNullOrWhiteSpace(value))
                return false;

            if (res.ASOFDATE == asOfDate && res.EQUITYHOLDERATTRIBUTEVALUE.ToUpper() != value.ToUpper()
                || res.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Any(y => y.ASOFDATE == asOfDate && y.EQUITYHOLDERATTRIBUTEVALUE.ToUpper() != value.ToUpper())
                || res.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.Any(y => y.ASOFDATE == asOfDate && y.EQUITYHOLDERATTRIBUTEVALUE.ToUpper() != value.ToUpper()))
                return true;

            return false;
        }

        /// <inheritdoc cref="ParticipantAttributeParticipantMappingResult.GetParticipantAttributeValuesByIdAsync"/>
        [Trace]
        public async Task<IList<EquityHolderAttributeEquityHolderMappingResult>> GetEquityHolderAttributeValuesByIdAsync(decimal equityholderAttributeId, decimal companyId)
        {
            var attributeValues = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId
                            && a.EQUITYHOLDERATTRIBUTEID == equityholderAttributeId && a.DISABLE == "N")
                .Select(x => new EquityHolderAttributeEquityHolderMappingResult
                {
                    CompanyId = x.COMPANYID,
                    EquityHolderAttributeValue = x.EQUITYHOLDERATTRIBUTEVALUE
                })
                .Distinct()
                .OrderBy(x => x.EquityHolderAttributeValue)
                .ToListAsync();
            return attributeValues;
        }
        public string GrantUpdateRETaxREDate(long equityHolderId, decimal companyId)
        {
            var result = new SaveResult();
            var oracleParams = new[]
            {
                new OracleParameter("InEquityHolderId", OracleDbType.Decimal) { Value = equityHolderId },
                new OracleParameter("InCompanyId", OracleDbType.Decimal) { Value = companyId },
                new OracleParameter("OutMessage", OracleDbType.Varchar2, ParameterDirection.Output){ Size = 300 }
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " + "PKG_RETIREMENT_ELIGIBILITY_RULEENGINE_PROCESS.CALCULATE_RE_TAXRE_DATE_AND_UPDATE_GRANTS_BY_PARTICIPANT(" +
                                                                    "InEquityHolderId => :InEquityHolderId," +
                                                                    "InCompanyId => :InCompanyId," +
                                                                    "OutMessage => :OutMessage);" +
                                                                    "END;", oracleParams);

                if (!((Oracle.ManagedDataAccess.Types.OracleString)oracleParams[2].Value).IsNull)
                {
                    return oracleParams[2].Value.ToString();
                }
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Warning(ex, GrantREDateUpdateException);
                result.Warnings.Add(GrantREDateUpdateException);
            }
            return string.Empty;
        }

        [Trace]
        public decimal GetEquityHolderIdFromMappingId(decimal mappingId)
        {
            return context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .AsNoTracking()
                .AsExpandable()
                .Where(x => x.ID == mappingId)
                .Select(x => x.EQUITYHOLDERID)
                .FirstOrDefault();
        }

        [Trace]
        private void CheckRetirementEligibilityWarnings(decimal companyId, SaveResult result, EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING mappingDataToUpdate)
        {
            if (mappingDataToUpdate is null) return;
            string failedGrants = GrantUpdateRETaxREDate((long)mappingDataToUpdate.EQUITYHOLDERID, companyId);
            if (!string.IsNullOrWhiteSpace(failedGrants))
            {
                var failedGrantsArr = failedGrants.Split(',').Distinct().ToArray();
                string warning;
                if (failedGrantsArr.Length > 2)
                {
                    warning = string.Format(ConstantProvider.BlankMultipleReDates, failedGrantsArr[0], failedGrantsArr[1]);
                }
                else
                {
                    warning = string.Format(ConstantProvider.BlankReDate, string.Join(", ", failedGrantsArr));
                }
                result.Warnings.Add(warning);
            }
        }
    }
}
