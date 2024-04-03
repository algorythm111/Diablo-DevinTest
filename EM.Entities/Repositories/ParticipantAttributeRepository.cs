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
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with participant attribute database operation.
    /// </summary>
    public class ParticipantAttributeRepository : SessionInfoRepository, IParticipantAttributeRepository
    {
        private const string ErrorWhileSaving = "There was an error while saving participant attribute.";
        private const string InvalidParticipantAttributeDefinition = "Invalid participant attribute definition.";
        private const string ParticipantExistInMapping = "Participant can not be deleted.";
        private const string ParticipantTracktoUntrack = "Can not untrack participant.";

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
           ParticipantAttributeToUpdate newParticipantAttribute)
        {
            var result = new SaveResult();
            try
            {
                if (newParticipantAttribute is null)
                    throw new ValidationException(InvalidParticipantAttributeDefinition);

                var oldParticipantAttribute = context.EMS_PARTICIPANT_ATTRIBUTE.FirstOrDefault(x => x.ID == newParticipantAttribute.Id);
                if(oldParticipantAttribute is null)
                {
                    throw new ValidationException(InvalidParticipantAttributeDefinition);
                }

                if (oldParticipantAttribute.ISTRACKED == "Y" && newParticipantAttribute.IsTracked == "N")
                {
                    var paMapping = context.EMS_PARTICIPANT_ATTRIBUTE_MAPPING.FirstOrDefault(x => x.PARTICIPANTATTRIBUTEID == newParticipantAttribute.Id && x.DISABLE == "N");
                    if(paMapping != null && paMapping.ASOFDATE.HasValue)
                    {
                        throw new ValidationException(ParticipantTracktoUntrack);
                    }
                }

                if(oldParticipantAttribute.ISTRACKED == "N" && newParticipantAttribute.IsTracked == "Y")
                {
                    var paMapping = context.EMS_PARTICIPANT_ATTRIBUTE_MAPPING.FirstOrDefault(x => x.PARTICIPANTATTRIBUTEID == newParticipantAttribute.Id && x.DISABLE == "N");
                    if(paMapping != null && !paMapping.ASOFDATE.HasValue)
                    {
                        paMapping.ASOFDATE = new DateTime(1980, 1, 1);
                        await context.SaveChangesAsync();
                    }
                }
                oldParticipantAttribute.ATTRIBUTENAME = newParticipantAttribute.Name;
                oldParticipantAttribute.DESCRIPTION = newParticipantAttribute?.Description;
                oldParticipantAttribute.DISABLE = newParticipantAttribute.Disable;
                oldParticipantAttribute.ISTRACKED = newParticipantAttribute.IsTracked;
                oldParticipantAttribute.SECURITYMATRIXENABLED = newParticipantAttribute.SecurityMatrixEnabled;
                oldParticipantAttribute.LASTMODDATETIME = DateTime.Now;
                oldParticipantAttribute.LASTMODUSERID = userId;
                result.RecordsChanged += await context.SaveChangesAsync();
                result.CreatedIds.Add(newParticipantAttribute.Id);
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
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByIdAsync(int id)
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
        public async Task<ISaveResult> DeleteParticipantAttribute(int id)
        {
            var result = new SaveResult();
            var data = context.EMS_PARTICIPANT_ATTRIBUTE.FirstOrDefault(x => x.ID == id);
            if (data is null)
            {
                result.Errors.Add(InvalidParticipantAttributeDefinition);
                return result;
            }
            var paMapping = context.EMS_PARTICIPANT_ATTRIBUTE_MAPPING.FirstOrDefault(x => x.PARTICIPANTATTRIBUTEID == id && x.DISABLE == "N");
            if (paMapping != null)
            {
                result.Errors.Add(ParticipantExistInMapping);
                return result;
            }
            context.EMS_PARTICIPANT_ATTRIBUTE.Remove(data);
            await context.SaveChangesAsync();
            return result;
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
