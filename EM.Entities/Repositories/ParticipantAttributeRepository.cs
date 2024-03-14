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

using CodeAndDisplayOrder = EM.BusinessLogic.ParticipantAttribute.ParticipantAttributeCodeDisplayOrderResult;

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

        /// <inheritdoc cref="IParticipantAttributeRepository.GetParticipantAttributeCountAsync"/>
        [Transaction]
        public async Task<int> GetParticipantAttributeCountAsync(int companyId)
        {
            var participantAttributeCount = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(c => c.CompanyId == companyId)
                .CountAsync();

            return participantAttributeCount;
        }

        /// <inheritdoc cref="IParticipantAttributeRepository.GetParticipantAttributeByCodeAsync"/>
        [Transaction]
        public async Task<ParticipantAttributeResult> GetParticipantAttributeByCodeAsync(int companyId, string code)
        {
            var participantAttribute = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(c => c.CompanyId == companyId && c.Code.Equals(code))
                .Select(pa => new ParticipantAttributeResult
                {
                    Id = pa.Id,
                    CompanyId = pa.CompanyId,
                    Code = pa.Code,
                    Name = pa.AttributeName,
                    Description = pa.Description,
                    DisplayOrder = pa.DisplayOrder,
                    IsTracked = pa.IsTracked,
                    SecurityMatrixEnabled = pa.SecurityMatrixEnabled,
                    Disable = pa.Disable
                })
                .FirstOrDefaultAsync();

            return participantAttribute;
        }

        /// <inheritdoc cref="IParticipantAttributeRepository.GetAllCodeAndDisplayOrderAsync"/>
        [Transaction]
        public async Task<IList<CodeAndDisplayOrder>> GetAllCodeAndDisplayOrderAsync(int companyId)
        {
            var results = await context.EMS_PARTICIPANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(c => c.CompanyId == companyId)
                .Select(pa => new CodeAndDisplayOrder
                {
                    Code = pa.Code,
                    DisplayOrder = pa.DisplayOrder
                })
                .ToListAsync();

            return results;
        }

        [Trace]
        private static EmsParticipantAttribute CreateNewEntity(int userId, int companyId,
            ParticipantAttributeToCreate newParticipantAttribute)
        {
            return new EmsParticipantAttribute
            {
                CompanyId = companyId,
                AttributeName = newParticipantAttribute.Name,
                Code = newParticipantAttribute.Code,
                Description = newParticipantAttribute.Description,
                DisplayOrder = newParticipantAttribute.DisplayOrder,
                IsTracked = newParticipantAttribute.IsTracked,
                SecurityMatrixEnabled = newParticipantAttribute.SecurityMatrixEnabled,
                Disable = newParticipantAttribute.Disable,
                LastModUserId = userId,
                LastModDateTime = DateTime.Now
            };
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
                    Code = x.Code,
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
    }
}
