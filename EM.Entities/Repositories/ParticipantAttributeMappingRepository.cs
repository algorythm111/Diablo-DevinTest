using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities.Extensions;
using EM.Entities.Helpers;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using FluentValidation;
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
    public class ParticipantAttributeMappingRepository : SessionInfoRepository, IParticipantAttributeMappingRepository
    {
        private const string duplicateAttributeValue = "Value is already present for the date {0}";

        private const string InvalidAsOfDate = "Invalid AsOfDate.";
        public ParticipantAttributeMappingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetAllParticipantAttributesLabels"/>
        [Transaction]
        public IList<ParticipantAttributeMappingResult> GetAllParticipantAttributesLabels(int companyId, int equityHolderId)
        {
            var attributes = context.EMS_PARTICIPANT_ATTRIBUTE
                .Where(c => c.COMPANYID == companyId && c.DISABLE == "N")
                .OrderBy(o => o.DISPLAYORDER)
                .Select(s => new
                {
                    AttributeId = s.ID,
                    Name = s.ATTRIBUTENAME,
                    Description = s.DESCRIPTION,
                    IsTracked = s.ISTRACKED,
                    Value = s.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS
                        .FirstOrDefault(c => c.EQUITYHOLDERID == equityHolderId
                                             && c.DISABLE == "N")
                        .PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = s.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS
                        .FirstOrDefault(c => c.EQUITYHOLDERID == equityHolderId
                                             && c.DISABLE == "N")
                        .ASOFDATE
                })
                .ToList();

            var attributeResponse = new List<ParticipantAttributeMappingResult>();
            attributes.ForEach(x =>
            {
                attributeResponse.Add(MaterializeWithBoolean(x));
            });
            return attributeResponse;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.UpdateParticipantAttribute"/>
        [Transaction]
        public ISaveEquityHolderResult UpdateParticipantAttribute(EquityHolder equityHolder, int userId, int companyId)
        {
            var equityHolderId = equityHolder.Id;
            var result = new SaveEquityHolderResult();
            var paIds = equityHolder.ParticipantAttributes.Select(x => x.AttributeId).ToList();
            var attributeValues = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                .Where(x => x.COMPANYID == companyId
                && x.EQUITYHOLDERID == equityHolderId
                && x.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED == "Y"
                && x.DISABLE == "N"
                && paIds.Contains(x.PARTICIPANTATTRIBUTEID)).ToList();

            var trackedAttributes = context.EMS_PARTICIPANT_ATTRIBUTE
                .Where(p => p.COMPANYID == companyId
                && p.ISTRACKED.Equals("Y", StringComparison.InvariantCultureIgnoreCase)
                && paIds.Contains(p.ID)).Select(p => p.ID).ToList();

            foreach (var pa in equityHolder.ParticipantAttributes)
            {
                //If track entity then validate if value is available for same date then throw error msg
                if (IsValueAvailableForSameDate(attributeValues, pa.AttributeId, pa.AsOfDate, pa.Value))
                {
                    result.AddError(string.Format(duplicateAttributeValue, pa.AsOfDate.Value.ToString("MM/dd/yyyy")));
                    return result;
                }

                if (!pa.AsOfDate.HasValue && !string.IsNullOrWhiteSpace(pa.Value) && trackedAttributes.Contains(pa.AttributeId))
                {
                    result.AddError(InvalidAsOfDate);
                    return result;
                }

                var paData = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                     .FirstOrDefault(f => f.EQUITYHOLDERID == equityHolderId
                                          && f.COMPANYID == companyId
                                          && f.PARTICIPANTATTRIBUTEID == pa.AttributeId);

                if (paData == null && !InvalidMappingData(companyId, pa, equityHolderId))
                {
                    //creating new PA mapping when already not exists.
                    paData = new EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING()
                    {
                        COMPANYID = companyId,
                        EQUITYHOLDERID = equityHolderId,
                        PARTICIPANTATTRIBUTEID = pa.AttributeId,
                        DISABLE = "N",
                        PARTICIPANTATTRIBUTEVALUE = pa.Value,
                        ASOFDATE = pa.AsOfDate,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    };
                    context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.Add(paData);
                }
                else if (paData?.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED == "Y")
                {
                    TrackedEntityUpdate(userId, pa, paData, companyId);
                }
                else if (paData != null)
                {
                    paData.DISABLE = "N";
                    //Disabling PA mapping entry when no value is provided in update flow.
                    if (!string.IsNullOrWhiteSpace(paData.PARTICIPANTATTRIBUTEVALUE) && string.IsNullOrWhiteSpace(pa.Value))
                        paData.DISABLE = "Y";
                    //Updating PA value for non track entity.
                    paData.PARTICIPANTATTRIBUTEVALUE = string.IsNullOrWhiteSpace(pa.Value) ? " " : pa.Value;
                    paData.LASTMODDATETIME = DateTime.Now;
                    paData.LASTMODUSERID = userId;
                }
            }
            return result;
        }

        private bool IsValueAvailableForSameDate(IList<EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING> lstMapping, decimal attributeId, DateTime? asOfDate, string value)
        {
            var res = lstMapping.FirstOrDefault(x => x.PARTICIPANTATTRIBUTEID == attributeId);
            if (res == null)
                return false;

            if (asOfDate == null && string.IsNullOrWhiteSpace(value))
                return false;

            if (res.ASOFDATE == asOfDate && res.PARTICIPANTATTRIBUTEVALUE.ToUpper() != value.ToUpper()
                || res.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Any(y => y.ASOFDATE == asOfDate && y.PARTICIPANTATTRIBUTEVALUE.ToUpper() != value.ToUpper())
                || res.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.Any(y => y.ASOFDATE == asOfDate && y.PARTICIPANTATTRIBUTEVALUE.ToUpper() != value.ToUpper()))
                return true;

            return false;
        }
        private void TrackedEntityUpdate(int userId, ParticipantAttributeMappingCreate pa,
            EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING paData, int companyId)
        {
            //Disabling PA mapping entry when no value is provided in update flow for track entity.
            if (string.IsNullOrWhiteSpace(pa.Value))
            {
                var objectToDelete = new List<ParticipantAttributeValueType>
                {
                    new ParticipantAttributeValueType
                    {
                        Id = 0,
                        ValueType = ParticipantAttributeValue.Current
                    }
                };
                DeletePaMappingHistoryAsync(paData.ID, objectToDelete, userId, companyId).ConfigureAwait(false);
            }
            else
            {
                //Adding PA history data for tracked entity.
                ParticipantAttributeMappingHistory(userId, paData, pa);
            }
        }

        private bool InvalidMappingData(int companyId, ParticipantAttributeMappingCreate pa, int equityHolderId)
        {
            //Ignoring PA mapping date when mapping value is not available for creating new mapping.
            //Ignoring PA mapping data for invalid PA & participant for a given company.
            return string.IsNullOrWhiteSpace(pa.Value) ||
                   !context.EMS_PARTICIPANT_ATTRIBUTE.Any(a => a.ID == pa.AttributeId && a.COMPANYID == companyId) ||
                   !context.EMS_EQUITYHOLDERS.Any(a => a.EQUITYHOLDERID == equityHolderId && a.COMPANYID == companyId);
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetParticipantAttributeMappingByParticipantIdAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeMappingResult>> GetParticipantAttributeMappingByParticipantIdAsync(decimal participantAttributeId, decimal companyId)
        {
            var paMapping = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.AsNoTracking().AsExpandable().
                Where(x => x.PARTICIPANTATTRIBUTEID == participantAttributeId && x.DISABLE == "N" && x.COMPANYID == companyId)
                .Select(x => new ParticipantAttributeMappingResult
                {
                    AttributeId = x.PARTICIPANTATTRIBUTEID,
                    AsOfDate = x.ASOFDATE
                }).ToListAsync();
            return paMapping;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetAllPaMappingForHistoryAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeHistoryResult>> GetAllPaMappingForHistoryAsync(int companyId, decimal equityHolderId, decimal attributeId)
        {
            var mappingData = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                .AsExpandable()
                .FirstOrDefaultAsync(c => c.COMPANYID == companyId
                                      && c.PARTICIPANTATTRIBUTEID == attributeId && c.EQUITYHOLDERID == equityHolderId
                                      && c.EMS_PARTICIPANT_ATTRIBUTE.DISABLE == "N" && c.EMS_PARTICIPANT_ATTRIBUTE.ISTRACKED == "Y");

            if (mappingData == null)
                return new List<ParticipantAttributeHistoryResult>();

            var mappingHistoryData = mappingData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES
                .Select(s => new ParticipantAttributeHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.PARTICIPANTATTRIBUTEMAPPINGID,
                    Value = s.PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = s.ASOFDATE,
                    ValueType = ParticipantAttributeValue.Historical
                })
                .ToList();

            var mappingFutureData = mappingData.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                .Select(s => new ParticipantAttributeHistoryResult
                {
                    Id = s.ID,
                    MappingId = s.PARTICIPANTATTRIBUTEMAPPINGID,
                    Value = s.PARTICIPANTATTRIBUTEVALUE,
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
                    Value = mappingData.PARTICIPANTATTRIBUTEVALUE,
                    AsOfDate = mappingData.ASOFDATE,
                    ValueType = ParticipantAttributeValue.Current
                };
                mappingHistoryData.Add(data);
            }


            var materializedData = mappingHistoryData.OrderBy(o => o.AsOfDate);

            return materializedData.ToList();
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.UpdatePaMappingHistoricalDataAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePaMappingHistoricalDataAsync(int userId, ParticipantAttributeHistoryToUpdate historyToUpdate, decimal companyId)
        {
            var result = new SaveResult();
            var systemDate = DateTime.Now;

            var mappingData = historyToUpdate.Histories.FirstOrDefault(c => c.Id == default);
            if (mappingData != null)
            {
                var mappingDataToUpdate = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                    .AsExpandable()
                    .FirstOrDefaultAsync(f => f.ID == mappingData.MappingId && f.COMPANYID == companyId);

                if (mappingDataToUpdate != null)
                {
                    mappingDataToUpdate.PARTICIPANTATTRIBUTEVALUE = mappingData.Value;
                    mappingDataToUpdate.LASTMODDATETIME = systemDate;
                    mappingDataToUpdate.LASTMODUSERID = userId;
                }
            }
            var historyData = historyToUpdate.Histories.Where(c => c.Id != default && c.ValueType == ParticipantAttributeValue.Historical).ToList();
            var historyIds = historyData.Select(s => s.Id);

            var historyDataToUpdate = context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .AsExpandable()
                .Where(c => historyIds.Contains(c.ID));

            foreach (var history in historyDataToUpdate)
            {
                history.PARTICIPANTATTRIBUTEVALUE = historyData.First(f => f.Id == history.ID).Value;
                history.LASTMODDATETIME = systemDate;
                history.LASTMODUSERID = userId;
            }


            // Update Future Data
            var futureData = historyToUpdate.Histories.Where(c => c.Id != default && c.ValueType == ParticipantAttributeValue.Future).ToList();
            var futureIds = futureData.Select(s => s.Id);

            var futureDataToUpdate = context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                .AsExpandable()
                .Where(c => futureIds.Contains(c.ID));

            foreach (var future in futureDataToUpdate)
            {
                future.PARTICIPANTATTRIBUTEVALUE = futureData.First(f => f.Id == future.ID).Value;
                future.LASTMODDATETIME = systemDate;
                future.LASTMODUSERID = userId;
            }

            result.RecordsChanged = await context.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.DeletePaMappingHistoryAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeletePaMappingHistoryAsync(decimal mappingId, IList<ParticipantAttributeValueType> historyIds, int userId, decimal companyId)
        {
            var result = new SaveResult();

            var isMappingData = historyIds.Any(k => k.ValueType == ParticipantAttributeValue.Current && k.Id == 0);
            var hisIds = historyIds.Where(k => k.ValueType == ParticipantAttributeValue.Historical).Select(y => y.Id).ToList();
            var futureIds = historyIds.Where(k => k.ValueType == ParticipantAttributeValue.Future).Select(y => y.Id).ToList();
            var mappingDataToDelete = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING
                .AsExpandable()
                .FirstOrDefaultAsync(f => f.ID == mappingId && isMappingData && f.COMPANYID == companyId);

            if (mappingDataToDelete != null)
            {

                // GET LATEST VALUE FROM HISTORY AND SET IN MAPPING IF ANY

                var hisRes = await context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY.AsExpandable().OrderByDescending(x => x.ASOFDATE).FirstOrDefaultAsync(x => x.PARTICIPANTATTRIBUTEMAPPINGID == mappingId && !hisIds.Contains(x.ID));
                if (hisRes != null)
                {
                    mappingDataToDelete.PARTICIPANTATTRIBUTEVALUE = hisRes.PARTICIPANTATTRIBUTEVALUE;
                    mappingDataToDelete.ASOFDATE = hisRes.ASOFDATE;
                    mappingDataToDelete.DISABLE = "N";
                    mappingDataToDelete.LASTMODDATETIME = DateTime.Now;
                    mappingDataToDelete.LASTMODUSERID = userId;
                    hisIds.Add(hisRes.ID);
                }
                else
                {
                    //GET FUTURE DATA AND SET IT IN MAPPING
                    var futureData = await context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.AsExpandable().OrderBy(x => x.ASOFDATE).FirstOrDefaultAsync(x => x.PARTICIPANTATTRIBUTEMAPPINGID == mappingId && !futureIds.Contains(x.ID));
                    if (futureData != null)
                    {
                        mappingDataToDelete.PARTICIPANTATTRIBUTEVALUE = futureData.PARTICIPANTATTRIBUTEVALUE;
                        mappingDataToDelete.ASOFDATE = futureData.ASOFDATE;
                        mappingDataToDelete.DISABLE = "N";
                        mappingDataToDelete.LASTMODDATETIME = DateTime.Now;
                        mappingDataToDelete.LASTMODUSERID = userId;
                        futureIds.Add(futureData.ID);
                    }
                    else
                    {
                        mappingDataToDelete.PARTICIPANTATTRIBUTEVALUE = " ";
                        mappingDataToDelete.ASOFDATE = null;
                        mappingDataToDelete.DISABLE = "Y";
                        mappingDataToDelete.LASTMODDATETIME = DateTime.Now;
                        mappingDataToDelete.LASTMODUSERID = userId;
                    }
                }

            }
            var historyDataToDelete = context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY
                .AsExpandable()
                .Where(c => hisIds.Contains(c.ID));

            var futureDataToDelete = context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                 .AsExpandable()
                 .Where(c => futureIds.Contains(c.ID));

            if (historyDataToDelete.Any())
                context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORY.RemoveRange(historyDataToDelete);

            if (futureDataToDelete.Any())
                context.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA.RemoveRange(futureDataToDelete);

            if (mappingDataToDelete != null || historyDataToDelete.Any() || futureDataToDelete.Any())
                result.RecordsChanged = await context.SaveChangesAsync();

            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeMappingRepository.GetParticipantAttributeForAutocomplete"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeAutoCompleteResult>> GetParticipantAttributeForAutocomplete(int companyId)
        {
            var res = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.AsNoTracking()
                      .AsExpandable()
                      .Where(x => x.COMPANYID == companyId)
                      .Select(x => new
                      {
                          AttributeName = x.EMS_PARTICIPANT_ATTRIBUTE.ATTRIBUTENAME,
                          AttributeValue = x.PARTICIPANTATTRIBUTEVALUE,
                          MappingId = x.ID,
                          Disable = x.DISABLE,
                          History = x.EMS_PARTICIPANT_ATTRIBUTE_TRACKED_ENTITY_HISTORIES.Select(y => y.PARTICIPANTATTRIBUTEVALUE)
                      }).ToListAsync();

            var result = res.GroupBy(p => p.AttributeName).Select(grp => new ParticipantAttributeAutoCompleteResult
            {
                Name = grp.Key,
                AttributeValues = grp.SelectMany(x => x.History).Union(grp.Where(x => x.Disable == "N").Select(x => x.AttributeValue).ToList()).ToList()
            }).ToList();
            return result;
        }


        [Trace]
        private void ParticipantAttributeMappingHistory(int userId, EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING paData, ParticipantAttributeMappingCreate paNewValue)
        {
            context.Database.ExecuteSqlCommand("BEGIN PKG_PARTICIPANT_ATTRIBUTE.UPDATE_TRACKED_ATTR(:p0, :p1, :p2, :p3, :p4, :p5, :p6); END;",
                paData.EQUITYHOLDERID, paData.COMPANYID, paNewValue.AttributeId, paNewValue.Value, paNewValue.AsOfDate, "USER", userId);
        }

        [Trace]
        private static ParticipantAttributeMappingResult MaterializeWithBoolean(dynamic attribute)
        {
            if (attribute is null)
                return new ParticipantAttributeMappingResult();

            return new ParticipantAttributeMappingResult
            {
                AttributeId = attribute.AttributeId,
                Name = attribute.Name,
                Description = attribute.Description,
                IsTracked = StringExtensions.ToBoolean(attribute.IsTracked),
                Value = attribute.Value,
                AsOfDate = attribute.AsOfDate
            };
        }
    }
}
