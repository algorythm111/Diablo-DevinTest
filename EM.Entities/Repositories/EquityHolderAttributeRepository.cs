using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.Results;
using EM.Utilities.Extensions;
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
    /// Defining the contract for working with equity-holder attribute database operation.
    /// </summary>
    public class EquityHolderAttributeRepository : SessionInfoRepository, IEquityHolderAttributeRepository
    {
        private const string InvalidEquityHolderAttributeDefinition = "Invalid participant attribute definition.";
        private const string EquityHolderExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string LimitReachedMessage = "Max 150 Participant Attributes definition limit reached.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string EquityHolderTrackToUntrack = "The Participant Attribute cannot be updated to untracked as it contains participant tracked data.";
        private const string EquityHolderAttributeExistInRe = "Participant Attribute is utilized in Retirement Eligibility Rule";
        private const string EquityHolderExistInMasking = "Participant Attribute is utilized in Security Admin Masking";
        private const string EquityHolderExistInFiltering = "Participant Attribute is utilized in Security Admin Filtering";
        private const int LimitReached = 150;
        private readonly ICompanyPlanRuleRepository _companyPlanRuleRepository;
        private readonly IFieldLevelRestrictionMaskingRepository _fieldLevelRestrictionMaskingRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;

        public EquityHolderAttributeRepository(IOracleContext dbContext, ICompanyPlanRuleRepository companyPlanRuleRepository,
                                                IFieldLevelRestrictionMaskingRepository fieldLevelRestrictionMaskingRepository,
                                                IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository)
            : base(dbContext)
        {
            _companyPlanRuleRepository = companyPlanRuleRepository;
            _fieldLevelRestrictionMaskingRepository = fieldLevelRestrictionMaskingRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
        }

        /// <inheritdoc cref="IEquityHolderAttributeRepository.CreateEquityHolderAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateEquityHolderAttributeAsync(int userId, int companyId,
            EquityHolderAttributeToCreate newEquityHolderAttribute)
        {
            if (newEquityHolderAttribute is null)
                return ResultErrorFactory.GetErrorResult(InvalidEquityHolderAttributeDefinition);

            using (var transaction = context.BeginTransaction())
            {
                var count = await GetEquityHolderAttributeByCompanyId(companyId).AsExpandable().CountAsync();

                //Validating if participant attribute limit reached.
                if (count >= LimitReached)
                    return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

                //Validating if participant attribute name already exists.
                newEquityHolderAttribute.Name = newEquityHolderAttribute.Name.Trim();//Trimming name to maintain uniqueness.

                var isAttributeExists = await GetEquityHolderAttributeByCompanyId(companyId).AsExpandable()
                    .AnyAsync(a => a.ATTRIBUTENAME.ToUpper().Equals(newEquityHolderAttribute.Name.ToUpper()));

                if (isAttributeExists)
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

                var maxDisplayOrder = count == 0 ? 0 : await GetEquityHolderAttributeByCompanyId(companyId).AsExpandable().MaxAsync(b => b.DISPLAYORDER);
                newEquityHolderAttribute.DisplayOrder = maxDisplayOrder + 1;



                var entity = CreateNewEntity(userId, companyId, newEquityHolderAttribute);
                context.EMS_EQUITYHOLDER_ATTRIBUTE.Add(entity);

                var result = new SaveResult();

                result.RecordsChanged += await context.SaveChangesAsync();
                transaction.Commit();
                result.CreatedIds.Add((int)entity.ID);

                return result;
            }
        }

        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeAsync(int userId, int companyId,
           EquityHolderAttributeToUpdate newEquityHolderAttribute)
        {
            var defaultAsOfDate = false;
            using (var transaction = context.BeginTransaction())
            {
                var oldEquityHolderAttribute = context.EMS_EQUITYHOLDER_ATTRIBUTE.AsExpandable()
                    .FirstOrDefault(s => s.ID == newEquityHolderAttribute.Id && s.COMPANYID == companyId);
                if (oldEquityHolderAttribute is null)
                    return ResultErrorFactory.GetErrorResult(InvalidEquityHolderAttributeDefinition);


                if (oldEquityHolderAttribute.SECURITYMATRIXENABLED.ToUpper().Equals("Y") && !newEquityHolderAttribute.SecurityMatrixEnabled)
                {
                    var errorMsg = await ValidateMaskingAndFiltering(newEquityHolderAttribute.Id);
                    if (errorMsg.Any())
                        return ResultErrorFactory.GetErrorResult(errorMsg.ToArray());
                }


                var equityHolderMapping = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.AsExpandable().
                   Where(x => x.EQUITYHOLDERATTRIBUTEID == newEquityHolderAttribute.Id && x.DISABLE.ToUpper().Equals("N") && x.COMPANYID == companyId)
                   .Select(x => new EquityHolderAttributeMappingResult
                   {
                       AttributeId = x.EQUITYHOLDERATTRIBUTEID,
                       AsOfDate = x.ASOFDATE
                   }).ToListAsync();

                switch (oldEquityHolderAttribute.ISTRACKED.ToUpper())
                {
                    case "Y" when !newEquityHolderAttribute.IsTracked && equityHolderMapping.Exists(x => x.AsOfDate.HasValue):
                        return ResultErrorFactory.GetErrorResult(EquityHolderTrackToUntrack);
                    case "N" when newEquityHolderAttribute.IsTracked && !equityHolderMapping.Exists(x => x.AsOfDate.HasValue):
                        defaultAsOfDate = true;
                        break;
                }

                //Validating if participant attribute name already exists.
                newEquityHolderAttribute.Name = newEquityHolderAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                var isAttributeExists = await GetEquityHolderAttributeByCompanyId(companyId).AsExpandable()
                    .AnyAsync(a => a.ID != newEquityHolderAttribute.Id
                        && a.ATTRIBUTENAME.ToUpper().Equals(newEquityHolderAttribute.Name.ToUpper()));

                if (isAttributeExists)
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);


                var equityHolderMappingDefaults = oldEquityHolderAttribute.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS
                    .Where(x => x.DISABLE.ToUpper().Equals("N") && x.COMPANYID == companyId)
                    .ToList();

                if (defaultAsOfDate)
                    equityHolderMappingDefaults.ForEach(x => x.ASOFDATE = new DateTime(1980, 1, 1, 0, 0, 0, DateTimeKind.Local));

                oldEquityHolderAttribute.ATTRIBUTENAME = newEquityHolderAttribute.Name;
                oldEquityHolderAttribute.DESCRIPTION = newEquityHolderAttribute.Description;
                oldEquityHolderAttribute.DISABLE = newEquityHolderAttribute.Disable.ToDbString().ToUpper();
                oldEquityHolderAttribute.ISTRACKED = newEquityHolderAttribute.IsTracked.ToDbString().ToUpper();
                oldEquityHolderAttribute.SECURITYMATRIXENABLED = newEquityHolderAttribute.SecurityMatrixEnabled.ToDbString().ToUpper();
                oldEquityHolderAttribute.LASTMODDATETIME = DateTime.Now;
                oldEquityHolderAttribute.LASTMODUSERID = userId;

                var result = new SaveResult();
                result.RecordsChanged += await context.SaveChangesAsync();
                transaction.Commit();

                return result;
            }
        }

        /// <inheritdoc cref="IEquityHolderAttributeRepository.UpdateEquityHolderAttributeDisplayOrderAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateEquityHolderAttributeDisplayOrderAsync(IList<EquityHolderAttributeDisplayOrderToUpdate> newEquityHolderAttributeDisplayOrders, int companyId, int userId)
        {
            var result = new SaveResult();

            var attributeIds = newEquityHolderAttributeDisplayOrders.Select(s => s.Id);

            var displayOrderDataToUpdate = context.EMS_EQUITYHOLDER_ATTRIBUTE
                    .AsExpandable()
                    .Where(c => attributeIds.Contains(c.ID));

            foreach (var equityHolderAttributeOrder in displayOrderDataToUpdate)
            {
                equityHolderAttributeOrder.DISPLAYORDER = newEquityHolderAttributeDisplayOrders.First(f => f.Id == equityHolderAttributeOrder.ID).DisplayOrder;
                equityHolderAttributeOrder.LASTMODDATETIME = DateTime.Now;
                equityHolderAttributeOrder.LASTMODUSERID = userId;
            }
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc cref="IEquityHolderAttributeRepository.GetAllEquityHolderAttributesAsync"/>
        [Transaction]
        public async Task<IList<EquityHolderAttributeResult>> GetAllEquityHolderAttributesAsync(int companyId)
        {
            var attributes = await context.EMS_EQUITYHOLDER_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId)
                .Select(x => new EquityHolderAttributeResult
                {
                    Id = x.ID,
                    CompanyId = x.COMPANYID,
                    Name = x.ATTRIBUTENAME,
                    Description = x.DESCRIPTION,
                    IsTracked = x.ISTRACKED.ToUpper().Equals("Y"),
                    DisplayOrder = x.DISPLAYORDER,
                    Disable = x.DISABLE.ToUpper().Equals("Y"),
                    SecurityMatrixEnabled = x.SECURITYMATRIXENABLED.ToUpper().Equals("Y"),
                    LastModDateTime = x.LASTMODDATETIME
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();

            return attributes;
        }

        [Trace]
        private IQueryable<EMS_EQUITYHOLDER_ATTRIBUTE> GetEquityHolderAttributeByCompanyId(int companyId)
        {
            return context.EMS_EQUITYHOLDER_ATTRIBUTE
               .Where(a => a.COMPANYID == companyId);
        }

        [Transaction]
        public async Task<EquityHolderAttributeResult> GetEquityHolderAttributeByIdAsync(decimal id, decimal companyId)
        {
            var attributes = await context.EMS_EQUITYHOLDER_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.ID == id && a.COMPANYID == companyId)
                .Select(x => new EquityHolderAttributeResult
                {
                    Id = x.ID,
                    CompanyId = x.COMPANYID,
                    Name = x.ATTRIBUTENAME,
                    Description = x.DESCRIPTION,
                    IsTracked = x.ISTRACKED.ToUpper().Equals("Y"),
                    DisplayOrder = x.DISPLAYORDER,
                    Disable = x.DISABLE.ToUpper().Equals("Y"),
                    SecurityMatrixEnabled = x.SECURITYMATRIXENABLED.ToUpper().Equals("Y"),
                    LastModDateTime = x.LASTMODDATETIME
                }).FirstOrDefaultAsync();

            return attributes;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteEquityHolderAttributeAsync(decimal id, decimal companyId)
        {
            var result = new SaveResult();
            using (var transaction = context.BeginTransaction())
            {
                var data = await context.EMS_EQUITYHOLDER_ATTRIBUTE.AsExpandable()
                    .FirstOrDefaultAsync(x => x.ID == id && x.COMPANYID == companyId);

                if (data == null) return result;

                var equityHolderMapping = data.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS.
                Any(x => x.DISABLE.ToUpper().Equals("N"));

                if (equityHolderMapping)
                    return ResultErrorFactory.GetErrorResult(EquityHolderExistInMapping);

                var reRuleExist = await _companyPlanRuleRepository.GetRERuleByParticipantAttributeId(id);
                if (reRuleExist.Any())
                {
                    var errMsg = EquityHolderAttributeExistInRe + ": " + string.Join(", ", reRuleExist.Take(2));
                    errMsg = reRuleExist.Count > 2 ? errMsg + "..." : errMsg;
                    return ResultErrorFactory.GetErrorResult(errMsg);
                }

                var errorMsg = await ValidateMaskingAndFiltering(id);
                if (errorMsg.Any())
                    return ResultErrorFactory.GetErrorResult(errorMsg.ToArray());

                //update the display orders of the Participant Attributes listed after the attribute which is deleted,
                //to keep the display orders consistent, as the display order is used in dragging functionality                        
                await UpdateDisplayOrderOnDelete(data.COMPANYID, data.DISPLAYORDER);

                context.EMS_EQUITYHOLDER_ATTRIBUTE.Remove(data);

                result.RecordsChanged += await context.SaveChangesAsync();
                transaction.Commit();

                return result;
            }
        }

        [Transaction]
        public async Task<IList<EquityHolderAttributeNameResult>> GetParticipantAttributeNamesAsync(decimal companyId)
        {
            var attributes = await context.EMS_EQUITYHOLDER_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId &&
                            a.DISABLE == "N")
                .OrderBy(x => x.DISPLAYORDER)
                .Select(x => new EquityHolderAttributeNameResult
                {
                    Id = x.ID,
                    Name = x.ATTRIBUTENAME
                })
                .ToListAsync();
            return attributes;
        }

        [Trace]
        private async Task<List<string>> ValidateMaskingAndFiltering(decimal id)
        {
            var errorMsg = new List<string>();
            var maskingRes = await _fieldLevelRestrictionMaskingRepository.GetMaskValuesByParticipantAttributeId(id);
            if (maskingRes.Any())
            {
                var errMsg = $"{EquityHolderExistInMasking} : {string.Join(", ", maskingRes.Take(2))}";
                errMsg = maskingRes.Count > 2 ? string.Concat(errMsg, "...") : errMsg;
                errorMsg.Add(errMsg);
            }
            var filteringRes = await _fieldLevelRestrictionFilterRepository.GetFilterValuesByParticipantAttributeId(id);
            if (filteringRes.Any())
            {
                var errMsg = $"{EquityHolderExistInFiltering} : {string.Join(", ", filteringRes.Take(2))}";
                errMsg = filteringRes.Count > 2 ? string.Concat(errMsg, "...") : errMsg;
                errorMsg.Add(errMsg);
            }

            return errorMsg;
        }

        //update the display orders of other the Equity-Holder Attributes after an attribute is deleted
        [Trace]
        private async Task UpdateDisplayOrderOnDelete(decimal companyId, decimal displayOrder)
        {
            var allEquityHolderAttributes = await context.EMS_EQUITYHOLDER_ATTRIBUTE.AsExpandable().Where(c => c.COMPANYID == companyId && c.DISPLAYORDER > displayOrder).ToListAsync();

            foreach (var participantOrder in allEquityHolderAttributes)
            {
                participantOrder.DISPLAYORDER--;
            }
        }

        [Trace]
        private static EMS_EQUITYHOLDER_ATTRIBUTE CreateNewEntity(int userId, int companyId,
            EquityHolderAttributeToCreate newEquityHolderAttribute)
        {
            return new EMS_EQUITYHOLDER_ATTRIBUTE
            {
                COMPANYID = companyId,
                ATTRIBUTENAME = newEquityHolderAttribute.Name,
                DESCRIPTION = newEquityHolderAttribute.Description,
                DISPLAYORDER = newEquityHolderAttribute.DisplayOrder,
                ISTRACKED = newEquityHolderAttribute.IsTracked.ToDbString().ToUpper(),
                SECURITYMATRIXENABLED = newEquityHolderAttribute.SecurityMatrixEnabled.ToDbString().ToUpper(),
                DISABLE = newEquityHolderAttribute.Disable.ToDbString().ToUpper(),
                LASTMODUSERID = userId,
                LASTMODDATETIME = DateTime.Now
            };
        }
    }
}
