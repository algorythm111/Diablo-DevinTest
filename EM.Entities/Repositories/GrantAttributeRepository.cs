using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.GrantAttribute;
using EM.Entities.Results;
using FluentValidation;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with grant attribute database operation.
    /// </summary>
    public class GrantAttributeRepository : SessionInfoRepository, IGrantAttributeRepository
    {
        private const string InvalidGrantAttributeDefinition = "Invalid grant attribute definition.";

        public GrantAttributeRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IGrantAttributeRepository.CreateGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateGrantAttributeAsync(int userId, int companyId,
            GrantAttributeToCreate newGrantAttribute)
        {
            var result = new SaveResult();
            if (newGrantAttribute is null)
                return ResultErrorFactory.GetErrorResult(InvalidGrantAttributeDefinition);

            var entity = CreateNewEntity(userId, companyId, newGrantAttribute);
            context.EMS_GRANT_ATTRIBUTE.Add(entity);
            result.RecordsChanged += await context.SaveChangesAsync();
            result.CreatedIds.Add((int)entity.Id);

            return result;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetAllGrantAttributesAsync"/>
        [Transaction]
        public async Task<IList<GrantAttributeResult>> GetAllGrantAttributesAsync(int companyId)
        {
            var attributes = await context.EMS_GRANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.CompanyId == companyId)
                .Select(x => new GrantAttributeResult
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    Name = x.AttributeName,
                    Description = x.Description,
                    DisplayOrder = x.DisplayOrder,
                    Disable = x.Disable,
                    LastModDateTime = x.LastModDateTime
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.UpdateAttributeDisplayOrderAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<GrantAttributeDisplayOrderToUpdate> newGrantAttributeDisplayOrders, int companyId, int userId, CancellationToken ct)
        {
            var attributeIds = newGrantAttributeDisplayOrders.Select(s => s.Id);

            var displayOrderDataToUpdate = context.EMS_GRANT_ATTRIBUTE
                    .AsExpandable()
                    .Where(g => g.CompanyId == companyId && attributeIds.Contains(g.Id));

            foreach (var grantAttributeOrder in displayOrderDataToUpdate)
            {
                grantAttributeOrder.DisplayOrder = newGrantAttributeDisplayOrders.First(f => f.Id == grantAttributeOrder.Id).DisplayOrder;
                grantAttributeOrder.LastModDateTime = DateTime.Now;
                grantAttributeOrder.LastModUserId = userId;
            }
            int recordsChanged = await context.SaveChangesAsync(ct);
            return new SaveResult(recordsChanged);
        }

        [Trace]
        private static EMS_GRANT_ATTRIBUTE CreateNewEntity(int userId, int companyId,
            GrantAttributeToCreate newGrantAttribute)
        {
            return new EMS_GRANT_ATTRIBUTE
            {
                CompanyId = companyId,
                AttributeName = newGrantAttribute.Name,
                Description = newGrantAttribute.Description,
                DisplayOrder = newGrantAttribute.DisplayOrder,
                Disable = newGrantAttribute.Disable,
                LastModUserId = userId,
                LastModDateTime = DateTime.Now
            };
        }
    }
}
