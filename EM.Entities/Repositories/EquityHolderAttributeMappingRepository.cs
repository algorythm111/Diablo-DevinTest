using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities.Equityholders;
using EM.Entities.Helpers;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with participant attribute database operation.
    /// </summary>
    public class EquityHolderAttributeMappingRepository : SessionInfoRepository, IEquityHolderAttributeMappingRepository
    {
        private const string duplicateAttributeValue = "Value is already present for the date {0}";
        private const string InvalidData = "Invalid Data.";
        private const string InvalidAsOfDate = "Invalid AsOfDate.";
        public EquityHolderAttributeMappingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetAllParticipantAttributesLabels"/>
        [Transaction]
        public IList<ParticipantAttributeMappingResult> GetAllParticipantAttributesLabels(int companyId, int equityHolderId)
        {
            var attributes = context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(a => a.COMPANYID == companyId && a.DISABLE.ToUpper().Equals("N"))
                .SelectMany(
                    a => a.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS.Where(
                        m => m.EQUITYHOLDERID == equityHolderId && m.DISABLE.ToUpper().Equals("N")).DefaultIfEmpty(),
                    (a, m) => new ParticipantAttributeMappingResult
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

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.UpdateParticipantAttribute"/>
        [Transaction]
        public ISaveEquityHolderResult UpdateParticipantAttribute(EquityHolder equityHolder, int userId, int companyId)
        {
            var equityHolderId = equityHolder.Id;
            var result = new SaveEquityHolderResult();
            var paIds = equityHolder.ParticipantAttributes.Select(x => x.AttributeId).ToList();

            var mappingQuery = context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .Where(x => x.EQUITYHOLDERID == equityHolderId
                                     && x.COMPANYID == companyId
                                     && paIds.Contains(x.EQUITYHOLDERATTRIBUTEID));

            var attributeValues = mappingQuery
                .Where(x => x.EMS_EQUITYHOLDER_ATTRIBUTE.ISTRACKED.ToUpper().Equals("Y")
                            && x.DISABLE.ToUpper().Equals("N")).ToList();

            var attributes = context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(p => p.COMPANYID == companyId
              && paIds.Contains(p.ID)).ToList();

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

            foreach (var pa in equityHolder.ParticipantAttributes)
            {
                result = ValidateMappingData(mappingValues, pa, attributes);
                if (result.Errors.Any()) return result;

                var paData = mappingValues
                    .FirstOrDefault(f => f.EQUITYHOLDERATTRIBUTEID == pa.AttributeId);

                if (paData == null)
                {
                    //creating new PA mapping when already not exists.
                    paData = new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING()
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
                    context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.Add(paData);
                }
                else if (paData.EMS_EQUITYHOLDER_ATTRIBUTE.ISTRACKED.ToUpper().Equals("Y"))
                {
                    TrackedEntityUpdate(userId, pa, historicalMappingData, paData, futureMappingData);
                }
                else
                {
                    NonTrackedEntityUpdate(userId, paData, pa);
                }
            }
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetParticipantAttributeMappingByParticipantIdAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeMappingResult>> GetParticipantAttributeMappingByParticipantIdAsync(decimal participantAttributeId, decimal companyId)
        {
            var paMapping = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.AsNoTracking().AsExpandable().
                Where(x => x.EQUITYHOLDERATTRIBUTEID == participantAttributeId && x.DISABLE == "N" && x.COMPANYID == companyId)
                .Select(x => new ParticipantAttributeMappingResult
                {
                    AttributeId = x.EQUITYHOLDERATTRIBUTEID,
                    AsOfDate = x.ASOFDATE
                }).ToListAsync();
            return paMapping;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetAllPaMappingForHistoryAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var mappingData = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                .AsExpandable()
                .FirstOrDefaultAsync(c => c.COMPANYID == companyId
                                      && c.EQUITYHOLDERATTRIBUTEID == attributeId && c.EQUITYHOLDERID == equityHolderId
                                      && c.EMS_EQUITYHOLDER_ATTRIBUTE.DISABLE == "N" && c.EMS_EQUITYHOLDER_ATTRIBUTE.ISTRACKED == "Y");

            if (mappingData == null)
                return new List<ParticipantAttributeHistoryResult>();

            var mappingHistoryData = mappingData.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES
                .Select(s => new ParticipantAttributeHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.EQUITYHOLDERATTRIBUTEMAPPINGID,
                    Value = s.EQUITYHOLDERATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE,
                    ValueType = ParticipantAttributeValue.Historical
                })
                .ToList();

            var mappingFutureData = mappingData.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                .Select(s => new ParticipantAttributeHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.EQUITYHOLDERATTRIBUTEMAPPINGID,
                    Value = s.EQUITYHOLDERATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE,
                    ValueType = ParticipantAttributeValue.Future
                })
                .ToList();
            mappingHistoryData.AddRange(mappingFutureData);

            if (mappingData.DISABLE.Equals("N", StringComparison.OrdinalIgnoreCase))
            {
                var data = new ParticipantAttributeHistoryResult
                {
                    MappingId = mappingData.ID,
                    Value = mappingData.EQUITYHOLDERATTRIBUTEVALUE,
                    AsOfDate = mappingData.ASOFDATE,
                    ValueType = ParticipantAttributeValue.Current
                };
                mappingHistoryData.Add(data);
            }


            var materializedData = mappingHistoryData.OrderBy(o => o.AsOfDate);

            return materializedData.ToList();
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.UpdatePaMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(int userId, ParticipantAttributeHistoryToUpdate historyToUpdate, decimal companyId)
        {
            var result = new SaveResult();
            var systemDate = DateTime.Now;

            var mappingData = historyToUpdate.Histories.FirstOrDefault(c => c.Id == default);
            if (mappingData != null)
            {
                var mappingDataToUpdate = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                    .AsExpandable()
                    .FirstOrDefaultAsync(f => f.ID == mappingData.MappingId && f.COMPANYID == companyId);

                if (mappingDataToUpdate != null)
                {
                    mappingDataToUpdate.EQUITYHOLDERATTRIBUTEVALUE = mappingData.Value;
                    mappingDataToUpdate.LASTMODDATETIME = systemDate;
                    mappingDataToUpdate.LASTMODUSERID = userId;
                }
            }
            var historyData = historyToUpdate.Histories.Where(c => c.Id != default && c.ValueType == ParticipantAttributeValue.Historical).ToList();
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
            var futureData = historyToUpdate.Histories.Where(c => c.Id != default && c.ValueType == ParticipantAttributeValue.Future).ToList();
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
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.DeletePaMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, IList<ParticipantAttributeValueType> historyIds, int userId, decimal companyId)
        {
            var result = new SaveResult();

            var isMappingData = historyIds.Any(k => k.ValueType == ParticipantAttributeValue.Current && k.Id == 0);
            var hisIds = historyIds.Where(k => k.ValueType == ParticipantAttributeValue.Historical).Select(y => y.Id).ToList();
            var futureIds = historyIds.Where(k => k.ValueType == ParticipantAttributeValue.Future).Select(y => y.Id).ToList();
            var mappingDataToDelete = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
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

            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeMappingRepository.GetParticipantAttributeForAutocomplete"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeAutoCompleteResult>> GetParticipantAttributeForAutocomplete(int companyId)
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

            var result = res.GroupBy(p => p.AttributeName).Select(grp => new ParticipantAttributeAutoCompleteResult
            {
                Name = grp.Key,
                AttributeValues = grp.SelectMany(x => x.History).Union(grp.Where(x => x.Disable == "N").Select(x => x.AttributeValue).ToList()).ToList()
            }).ToList();
            return result;
        }

        [Trace]
        private void ParticipantAttributeMappingHistory(int userId, EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING paData, ParticipantAttributeMappingCreate paNewValue)
        {
            context.Database.ExecuteSqlCommand("BEGIN PKG_PARTICIPANT_ATTRIBUTE.UPDATE_TRACKED_ATTR(:p0, :p1, :p2, :p3, :p4, :p5, :p6); END;",
                paData.EQUITYHOLDERID, paData.COMPANYID, paNewValue.AttributeId, paNewValue.Value, paNewValue.AsOfDate, "USER", userId);
        }

        [Trace]
        private static void NonTrackedEntityUpdate(int userId, EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING paData,
            ParticipantAttributeMappingCreate pa)
        {
            paData.DISABLE = "N";
            paData.LASTMODDATETIME = DateTime.Now;
            paData.LASTMODUSERID = userId;

            //Disabling PA mapping entry when no value is provided in update flow.
            if (!string.IsNullOrWhiteSpace(paData.EQUITYHOLDERATTRIBUTEVALUE) &&
                string.IsNullOrWhiteSpace(pa.Value))
            {
                paData.DISABLE = "Y";
            }
            else
            {
                paData.EQUITYHOLDERATTRIBUTEVALUE = pa.Value;
            }
        }

        [Trace]
        private void TrackedEntityUpdate(int userId, ParticipantAttributeMappingCreate pa, IEnumerable<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY> historicalMappingData,
            EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING paData, IEnumerable<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA> futureMappingData)
        {
            if (string.IsNullOrWhiteSpace(pa.Value))
            {
                paData.DISABLE = "N";
                paData.LASTMODDATETIME = DateTime.Now;
                paData.LASTMODUSERID = userId;

                var hisRes = historicalMappingData.OrderByDescending(x => x.ASOFDATE)
                    .FirstOrDefault(x => x.EQUITYHOLDERATTRIBUTEMAPPINGID == paData.ID);

                if (hisRes != null)
                {
                    paData.EQUITYHOLDERATTRIBUTEVALUE = hisRes.EQUITYHOLDERATTRIBUTEVALUE;
                    paData.ASOFDATE = hisRes.ASOFDATE;

                    context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY.Remove(hisRes);
                }
                else
                {
                    //GET FUTURE DATA AND SET IT IN MAPPING
                    var futureData = futureMappingData.OrderBy(x => x.ASOFDATE)
                        .FirstOrDefault(x => x.EQUITYHOLDERATTRIBUTEMAPPINGID == paData.ID);

                    if (futureData != null)
                    {
                        paData.EQUITYHOLDERATTRIBUTEVALUE = futureData.EQUITYHOLDERATTRIBUTEVALUE;
                        paData.ASOFDATE = futureData.ASOFDATE;

                        context.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.Remove(futureData);
                    }
                    else
                    {
                        paData.DISABLE = "Y";
                    }
                }
            }
            else
            {
                //Adding PA history data for tracked entity.
                ParticipantAttributeMappingHistory(userId, paData, pa);
            }
        }

        [Trace]
        private SaveEquityHolderResult ValidateMappingData(IList<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> attributeValues, ParticipantAttributeMappingCreate pa, List<EMS_EQUITYHOLDER_ATTRIBUTE> attributes)
        {
            var result = new SaveEquityHolderResult();

            if (attributes.All(c => c.ID != pa.AttributeId))
            {
                result.AddError(InvalidData);
                return result;
            }

            var paData = attributeValues
                .FirstOrDefault(f => f.EQUITYHOLDERATTRIBUTEID == pa.AttributeId);

            if (paData == null && string.IsNullOrWhiteSpace(pa.Value))
            {
                result.AddError(InvalidData);
                return result;
            }

            //If track entity then validate if value is available for same date then throw error msg
            if (IsValueAvailableForSameDate(attributeValues, pa.AttributeId, pa.AsOfDate, pa.Value) && pa.AsOfDate.HasValue)
            {
                result.AddError(string.Format(duplicateAttributeValue, pa.AsOfDate.Value.ToString("MM/dd/yyyy")));
                return result;
            }

            var trackedAttributes = attributes.Where(p => p.ISTRACKED.ToUpper().Equals("Y")).Select(s => s.ID);
            if (!pa.AsOfDate.HasValue && !string.IsNullOrWhiteSpace(pa.Value) && trackedAttributes.Contains(pa.AttributeId))
            {
                result.AddError(InvalidAsOfDate);
                return result;
            }

            return result;
        }

        [Trace]
        private bool IsValueAvailableForSameDate(IList<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> lstMapping, decimal attributeId, DateTime? asOfDate, string value)
        {
            var res = lstMapping.FirstOrDefault(x => x.EQUITYHOLDERATTRIBUTEID == attributeId);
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
    }
}
