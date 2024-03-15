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
                result.CreatedIds.Add((int)entity.Id);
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
                .Where(a => a.CompanyId == companyId)
                .Select(x => new ParticipantAttributeResult
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    Name = x.AttributeName,
                    Description = x.Description,
                    IsTracked = x.IsTracked,
                    DisplayOrder = x.DisplayOrder,
                    Disable = x.Disable,
                    SecurityMatrixEnabled = x.SecurityMatrixEnabled,
                    LastModDateTime = x.LastModDateTime
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
            return attributes;
        }


        [Trace]
        private static EmsParticipantAttribute CreateNewEntity(int userId, int companyId,
            ParticipantAttributeToCreate newParticipantAttribute)
        {
            return new EmsParticipantAttribute
            {
                CompanyId = companyId,
                AttributeName = newParticipantAttribute.Name,
                Description = newParticipantAttribute.Description,
                DisplayOrder = newParticipantAttribute.DisplayOrder,
                Source = newParticipantAttribute.Source,
                IsTracked = newParticipantAttribute.IsTracked,
                SecurityMatrixEnabled = newParticipantAttribute.SecurityMatrixEnabled,
                Disable = newParticipantAttribute.Disable,
                LastModUserId = userId,
                LastModDateTime = DateTime.Now
            };
        }
    }
}
