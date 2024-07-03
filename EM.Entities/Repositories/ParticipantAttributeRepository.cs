using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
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
    public class ParticipantAttributeRepository : SessionInfoRepository, IParticipantAttributeRepository
    {
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";
        private const string ParticipantExistInMapping = "The Participant Attribute cannot be deleted as it contains participant data.";
        private const string LimitReachedMessage = "Max 150 Participant Attributes definition limit reached.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const string ParticipantTrackToUntrack = "The Participant Attribute cannot be updated to untracked as it contains participant tracked data.";
        private const int LimitReached = 150;

        public ParticipantAttributeRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IParticipantAttributeRepository.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(int userId, int companyId,
            ParticipantAttributeToCreate newParticipantAttribute)
        {
            if (newParticipantAttribute is null)
                return ResultErrorFactory.GetErrorResult(InvalidParticipantAttributeDefinition);

            using (var transaction = context.BeginTransaction())
            {
                var count = GetCount(companyId);

                //Validating if participant attribute limit reached.
                if (count >= LimitReached)
                    return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

                //Validating if participant attribute name already exists.
                newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                if (IsNameTakenByOthers(companyId, newParticipantAttribute.Name, null))
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

                var maxDisplayOrder = count == 0 ? 0 : GetMaxDisplayOrder(companyId);
                newParticipantAttribute.DisplayOrder = maxDisplayOrder + 1;



                var entity = CreateNewEntity(userId, companyId, newParticipantAttribute);
                context.EMS_PARTICIPANT_ATTRIBUTE.Add(entity);

                var result = new SaveResult();
                transaction.Commit();
                result.RecordsChanged += await context.SaveChangesAsync();
                result.CreatedIds.Add((int)entity.ID);

                return result;
            }
        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(int userId, int companyId,
           ParticipantAttributeToUpdate newParticipantAttribute)
        {
            var defaultAsOfDate = false;
            using (var transaction = context.BeginTransaction())
            {
                var oldParticipantAttribute = context.EMS_PARTICIPANT_ATTRIBUTE.FirstOrDefault(s => s.ID == newParticipantAttribute.Id && s.COMPANYID == companyId);
                if (oldParticipantAttribute is null)
                    return ResultErrorFactory.GetErrorResult(InvalidParticipantAttributeDefinition);

                var paMapping = await context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.AsExpandable().
                   Where(x => x.PARTICIPANTATTRIBUTEID == newParticipantAttribute.Id && x.DISABLE == "N" && x.COMPANYID == companyId)
                   .Select(x => new ParticipantAttributeMappingResult
                   {
                       AttributeId = x.PARTICIPANTATTRIBUTEID,
                       AsOfDate = x.ASOFDATE
                   }).ToListAsync();

                switch (oldParticipantAttribute.ISTRACKED.ToUpper())
                {
                    case "Y" when !newParticipantAttribute.IsTracked && paMapping.Any(x => x.AsOfDate.HasValue):
                        return ResultErrorFactory.GetErrorResult(ParticipantTrackToUntrack);
                    case "N" when newParticipantAttribute.IsTracked && !paMapping.Any(x => x.AsOfDate.HasValue):
                        defaultAsOfDate = true;
                        break;
                }

                //Validating if participant attribute name already exists.
                newParticipantAttribute.Name = newParticipantAttribute.Name.Trim();//Trimming name to maintain uniqueness.
                if (IsNameTakenByOthers(companyId, newParticipantAttribute.Name, newParticipantAttribute.Id))
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);


                var paMappingDefaults = oldParticipantAttribute.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS
                    .Where(x => x.DISABLE == "N" && x.COMPANYID == companyId)
                    .ToList();

                if (defaultAsOfDate)
                    paMappingDefaults.ForEach(x => x.ASOFDATE = new DateTime(1980, 1, 1, 0, 0, 0, DateTimeKind.Local));

                oldParticipantAttribute.ATTRIBUTENAME = newParticipantAttribute.Name;
                oldParticipantAttribute.DESCRIPTION = newParticipantAttribute.Description;
                oldParticipantAttribute.DISABLE = newParticipantAttribute.Disable.ToDbString().ToUpper();
                oldParticipantAttribute.ISTRACKED = newParticipantAttribute.IsTracked.ToDbString().ToUpper();
                oldParticipantAttribute.SECURITYMATRIXENABLED = newParticipantAttribute.SecurityMatrixEnabled.ToDbString().ToUpper();
                oldParticipantAttribute.LASTMODDATETIME = DateTime.Now;
                oldParticipantAttribute.LASTMODUSERID = userId;

                var result = new SaveResult();
                transaction.Commit();
                result.RecordsChanged += await context.SaveChangesAsync();

                return result;
            }
        }

        /// <inheritdoc cref="IParticipantAttributeRepository.UpdatePADisplayOrderAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdatePADisplayOrderAsync(IList<ParticipantAttributeDisplayOrderToUpdate> newParticipantAttributeDisplayOrders, int companyId, int userId)
        {
            var result = new SaveResult();

            var attributeIds = newParticipantAttributeDisplayOrders.Select(s => s.Id);

            var displayOrderDataToUpdate = context.EMS_PARTICIPANT_ATTRIBUTE
                    .AsExpandable()
                    .Where(c => attributeIds.Contains(c.ID));

            foreach (var participantOrder in displayOrderDataToUpdate)
            {
                participantOrder.DISPLAYORDER = newParticipantAttributeDisplayOrders.First(f => f.Id == participantOrder.ID).DisplayOrder;
                participantOrder.LASTMODDATETIME = DateTime.Now;
                participantOrder.LASTMODUSERID = userId;
            }
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeRepository.GetAllParticipantAttributesAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeResult>> GetAllParticipantAttributesAsync(int companyId)
        {
            var attributes = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId)
                .Select(x => new
                {
                    Id = x.ID,
                    CompanyId = x.COMPANYID,
                    Name = x.ATTRIBUTENAME,
                    Description = x.DESCRIPTION,
                    IsTracked = x.ISTRACKED,
                    DisplayOrder = x.DISPLAYORDER,
                    Disable = x.DISABLE,
                    SecurityMatrixEnabled = x.SECURITYMATRIXENABLED,
                    LastModDateTime = x.LASTMODDATETIME
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();

            var attributeResponse = new List<ParticipantAttributeResult>();
            attributes.ForEach(x =>
            {
                attributeResponse.Add(MaterializeWithBoolean(x));
            });
            return attributeResponse;
        }

        [Transaction]
        public decimal GetMaxDisplayOrder(int companyId)
        {
            return context.EMS_PARTICIPANT_ATTRIBUTE
                   .Where(a => a.COMPANYID == companyId).Max(b => b.DISPLAYORDER);
        }

        [Transaction]
        private int GetCount(int companyId)
        {
            return context.EMS_PARTICIPANT_ATTRIBUTE
               .Where(a => a.COMPANYID == companyId).Count();
        }

        [Transaction]
        private bool IsNameTakenByOthers(int companyId, string name, decimal? excludeId)
        {
            return context.EMS_PARTICIPANT_ATTRIBUTE
               .Any(a => a.COMPANYID == companyId
                && (!excludeId.HasValue || a.ID != excludeId.Value)
                && a.ATTRIBUTENAME.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        [Transaction]
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(decimal id, decimal companyId)
        {
            var attributes = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.ID == id && a.COMPANYID == companyId)
                .Select(x => new
                {
                    Id = x.ID,
                    CompanyId = x.COMPANYID,
                    Name = x.ATTRIBUTENAME,
                    Description = x.DESCRIPTION,
                    IsTracked = x.ISTRACKED,
                    DisplayOrder = x.DISPLAYORDER,
                    Disable = x.DISABLE,
                    SecurityMatrixEnabled = x.SECURITYMATRIXENABLED,
                    LastModDateTime = x.LASTMODDATETIME
                }).FirstOrDefaultAsync();

            return MaterializeWithBoolean(attributes);
        }

        [Transaction]
        public async Task<ISaveResult> DeleteParticipantAttributeAsync(decimal id, decimal companyId)
        {
            using (var transaction = context.BeginTransaction())
            {
                var paMapping = context.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPING.AsNoTracking().AsExpandable().
                Any(x => x.PARTICIPANTATTRIBUTEID == id && x.DISABLE == "N" && x.COMPANYID == companyId);

                if (paMapping)
                    return ResultErrorFactory.GetErrorResult(ParticipantExistInMapping);

                var data = context.EMS_PARTICIPANT_ATTRIBUTE.FirstOrDefault(x => x.ID == id && x.COMPANYID == companyId);

                //update the display orders of the Participant Attributes listed after the attribute which is deleted,
                //to keep the display orders consistent, as the display order is used in dragging functionality                        
                await UpdateDisplayOrderOnDelete(data.COMPANYID, data.DISPLAYORDER);

                context.EMS_PARTICIPANT_ATTRIBUTE.Remove(data);

                var result = new SaveResult();
                transaction.Commit();
                result.RecordsChanged += await context.SaveChangesAsync();

                return result;
            }
        }

        //update the display orders of other the Participant Attributes after an attribute is deleted
        [Trace]
        private async Task UpdateDisplayOrderOnDelete(decimal companyId, decimal displayOrder)
        {
            var allParticipantAttributes = await context.EMS_PARTICIPANT_ATTRIBUTE.AsExpandable().Where(c => c.COMPANYID == companyId && c.DISPLAYORDER > displayOrder).ToListAsync();

            foreach (var participantOrder in allParticipantAttributes)
            {
                participantOrder.DISPLAYORDER--;
            }
        }

        [Trace]
        private static EMS_PARTICIPANT_ATTRIBUTE CreateNewEntity(int userId, int companyId,
            ParticipantAttributeToCreate newParticipantAttribute)
        {
            return new EMS_PARTICIPANT_ATTRIBUTE
            {
                COMPANYID = companyId,
                ATTRIBUTENAME = newParticipantAttribute.Name,
                DESCRIPTION = newParticipantAttribute.Description,
                DISPLAYORDER = newParticipantAttribute.DisplayOrder,
                ISTRACKED = newParticipantAttribute.IsTracked.ToDbString().ToUpper(),
                SECURITYMATRIXENABLED = newParticipantAttribute.SecurityMatrixEnabled.ToDbString().ToUpper(),
                DISABLE = newParticipantAttribute.Disable.ToDbString().ToUpper(),
                LASTMODUSERID = userId,
                LASTMODDATETIME = DateTime.Now
            };
        }

        [Trace]
        private static ParticipantAttributeResult MaterializeWithBoolean(dynamic attribute)
        {
            if (attribute is null)
                return new ParticipantAttributeResult();

            return new ParticipantAttributeResult
            {
                Id = attribute.Id,
                CompanyId = attribute.CompanyId,
                Name = attribute.Name,
                Description = attribute.Description,
                IsTracked = StringExtensions.ToBoolean(attribute.IsTracked),
                DisplayOrder = attribute.DisplayOrder,
                Disable = StringExtensions.ToBoolean(attribute.Disable),
                SecurityMatrixEnabled = StringExtensions.ToBoolean(attribute.SecurityMatrixEnabled),
                LastModDateTime = attribute.LastModDateTime
            };
        }
    }
}
