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
