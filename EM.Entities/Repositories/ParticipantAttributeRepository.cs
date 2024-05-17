using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.ParticipantAttribute;
using EM.Entities.ParticipantAttribute;
using EM.Entities.Results;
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
        private const string ErrorWhileSaving = "There was an error while saving participant attribute.";
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";


        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<FxRateRepository>();

        public ParticipantAttributeRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IParticipantAttributeRepository.CreateParticipantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateParticipantAttributeAsync(int userId, int companyId,
            ParticipantAttributeToCreate newParticipantAttribute)
        {
            var result = new SaveResult();
            try
            {
                if (newParticipantAttribute is null)
                    throw new ValidationException(InvalidParticipantAttributeDefinition);

                var entity = CreateNewEntity(userId, companyId, newParticipantAttribute);
                context.EMS_PARTICIPANT_ATTRIBUTE.Add(entity);
                result.RecordsChanged += await context.SaveChangesAsync();
                result.CreatedIds.Add((int)entity.ID);
            }
            catch (ValidationException validationException)
            {
                result.Errors.Add(validationException.Message);
                Log.Error(validationException, ErrorWhileSaving);
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileSaving);
                Log.Error(ex, ErrorWhileSaving);
                return result;
            }
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> UpdateParticipantAttributeAsync(int userId, int companyId,
           ParticipantAttributeToUpdate newParticipantAttribute, bool defaultAsOfDate = false)
        {
            var result = new SaveResult();
            try
            {
                var oldParticipantAttribute = context.EMS_PARTICIPANT_ATTRIBUTE.FirstOrDefault(s => s.ID == newParticipantAttribute.Id);
                var paMapping = oldParticipantAttribute.EMS_PARTICIPANT_ATTRIBUTE_PARTICIPANT_MAPPINGS.Where(x => x.DISABLE == "N").ToList();
                if (defaultAsOfDate)
                {
                    paMapping.ForEach(x => x.ASOFDATE = new DateTime(1980, 1, 1));
                }
                oldParticipantAttribute.ATTRIBUTENAME = newParticipantAttribute.Name;
                oldParticipantAttribute.DESCRIPTION = newParticipantAttribute.Description;
                oldParticipantAttribute.DISABLE = newParticipantAttribute.Disable;
                oldParticipantAttribute.ISTRACKED = newParticipantAttribute.IsTracked;
                oldParticipantAttribute.SECURITYMATRIXENABLED = newParticipantAttribute.SecurityMatrixEnabled;
                oldParticipantAttribute.LASTMODDATETIME = DateTime.Now;
                oldParticipantAttribute.LASTMODUSERID = userId;
                result.RecordsChanged += await context.SaveChangesAsync();
            }
            catch (ValidationException validationException)
            {
                result.Errors.Add(validationException.Message);
                Log.Error(validationException, ErrorWhileSaving);
                return result;
            }
            catch (Exception ex)
            {
                result.Errors.Add(ErrorWhileSaving);
                Log.Error(ex, ErrorWhileSaving);
                return result;
            }
            return result;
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
                .Select(x => new ParticipantAttributeResult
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
            return attributes;
        }

        [Transaction]
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(decimal id)
        {
            var attributes = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.ID == id)
                .Select(x => new ParticipantAttributeResult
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
            return attributes;
        }

        [Transaction]
        public async Task<ISaveResult> DeleteParticipantAttributeAsync(decimal id)
        {
            var result = new SaveResult();
            var data = context.EMS_PARTICIPANT_ATTRIBUTE.FirstOrDefault(x => x.ID == id);
            if (data is null)
            {
                result.Errors.Add(InvalidParticipantAttributeDefinition);
                return result;
            }

            //update the display orders of the Participant Attributes listed after the attribute which is deleted,
            //to keep the display orders consistent, as the display order is used in dragging functionality                        
            await UpdateDisplayOrderOnDelete(data.COMPANYID,data.DISPLAYORDER);
            
            context.EMS_PARTICIPANT_ATTRIBUTE.Remove(data);
            await context.SaveChangesAsync();

            return result;
        }

        /// <inheritdoc cref="IParticipantAttributeRepository.GetParticipantAttributeNamesAsync"/>
        [Transaction]
        public async Task<IList<ParticipantAttributeNameResult>> GetParticipantAttributeNamesAsync(decimal companyId)
        {
            var attributes = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.COMPANYID == companyId && 
                            a.DISABLE=="N")
                .OrderBy(x=>x.DISPLAYORDER)
                .Select(x => new ParticipantAttributeNameResult
                {
                    Id = x.ID,
                    Name = x.ATTRIBUTENAME
                })
                .ToListAsync();
            return attributes;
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
                ISTRACKED = newParticipantAttribute.IsTracked,
                SECURITYMATRIXENABLED = newParticipantAttribute.SecurityMatrixEnabled,
                DISABLE = newParticipantAttribute.Disable,
                LASTMODUSERID = userId,
                LASTMODDATETIME = DateTime.Now
            };
        }
    }
}
