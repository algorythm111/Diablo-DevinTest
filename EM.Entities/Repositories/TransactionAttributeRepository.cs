using Datadog.Trace.Annotations;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute.Enums;
using EM.Entities.GrantAttribute;
using EM.Entities.Results;
using EM.Entities.TransactionAttribute;
using EM.Utilities.Extensions;
using FluentValidation;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with transaction attribute database operation.
    /// </summary>
    public class TransactionAttributeRepository : SessionInfoRepository, ITransactionAttributeRepository
    {
        private const string InvalidTransactionAttributeDefinition = "Invalid transaction attribute definition.";
        private const string NameAlreadyExists = "Transaction Attribute name already exists.";
        private const string LimitReachedMessage = "Only 15 transaction attributes can be defined.";
        private const int TransactionAttributeLimitReached = 15;
        private const string TranAttributesExistInMapping = "The Grant Attribute cannot be deleted as it contains grant data: {0}";
        private const string TranAttributeDataTypeCantUpdate = "Can not change Data type as values exists.";
        private const string TranAttributeDataTypeCantUpdateClearList = "Can not change Data type. Please clear list of values to change Data type.";

        public TransactionAttributeRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="ITransactionAttributeRepository.CreateTransactionAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateTransactionAttributeAsync(long userId, long companyId, TransactionAttributeToCreate newTransactionAttribute)
        {
            using (var transaction = context.BeginTransaction())
            {
                if (newTransactionAttribute is null)
                    return ResultErrorFactory.GetErrorResult(InvalidTransactionAttributeDefinition);

                //Validating if transaction attribute limit reached.
                var allTransactions = await GetAllTransactionAttributesAsync(companyId, default);

                if (allTransactions.Count >= TransactionAttributeLimitReached)
                    return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

                //Validating if transaction attribute name already exists.
                if (allTransactions.Any(s => s.Name.Equals(newTransactionAttribute.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

                var displayOrder = allTransactions.Select(s => s.DisplayOrder).ToList();
                newTransactionAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;

                var result = new SaveResult();
                var entity = CreateNewEntity(userId, companyId, newTransactionAttribute);
                context.EMS_TRANSACTION_ATTRIBUTE.Add(entity);

                int recordsChanged = await context.SaveChangesAsync();
                transaction.Commit();
                return new SaveResult(recordsChanged, (int)entity.Id);
            }
        }

        /// <summary>
        /// To get the transaction attribute by given Company Id
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private IQueryable<EMS_TRANSACTION_ATTRIBUTE> GetTransactionAttributesByCompanyId(long companyId)
        {
            return context.EMS_TRANSACTION_ATTRIBUTE.Where(a => a.CompanyId == companyId);
        }

        /// <inheritdoc cref="ITransactionAttributeRepository.GetAllTransactionAttributesAsync"/>
        [Trace]
        public async Task<IList<TransactionAttributeResult>> GetAllTransactionAttributesAsync(long companyId, CancellationToken ct)
        {
            var attributes = await context.EMS_TRANSACTION_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.CompanyId == companyId)
                .Select(x => new TransactionAttributeResult
                {
                    Id = x.Id,
                    CompanyId = (long)x.CompanyId,
                    Name = x.AttributeName,
                    Description = x.Description,
                    DisplayOrder = x.DisplayOrder,
                    Disable = x.Disable.ToUpper().Equals("Y"),
                    LastModDateTime = x.LastModDateTime
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync(ct);
            return attributes;
        }

        /// <inheritdoc cref="ITransactionAttributeRepository.GetTransactionAttributeByIdAsync"/>
        [Trace]
        public async Task<TransactionAttributeResult> GetTransactionAttributeByIdAsync(long Id, long companyId)
        {
            var transactionAttribute = await context.EMS_TRANSACTION_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.Id == Id && a.CompanyId == companyId)
                .Select(x => new TransactionAttributeResult
                {
                    Id = x.Id,
                    CompanyId = (long)x.CompanyId,
                    Name = x.AttributeName,
                    Description = x.Description,
                    DataTypeId = (TransactionAttributeDataType)x.TransactionAttributeDataTypeId,
                    DisplayOrder = x.DisplayOrder,
                    Disable = x.Disable.ToUpper().Equals("Y"),
                    LastModDateTime = x.LastModDateTime
                })
                .FirstOrDefaultAsync();

            return transactionAttribute;
        }

        //update the display orders of other the Transaction Attributes after an attribute is deleted
        [Trace]
        private async Task UpdateDisplayOrderOnDelete(long companyId, int displayOrder)
        {
            var allTransactionAttributes = await context.EMS_TRANSACTION_ATTRIBUTE.AsExpandable().Where(c => c.CompanyId == companyId && c.DisplayOrder > displayOrder).ToListAsync();

            foreach (var transactionOrder in allTransactionAttributes)
            {
                transactionOrder.DisplayOrder--;
            }
        }

        [Trace]
        private static EMS_TRANSACTION_ATTRIBUTE CreateNewEntity(long userId, long companyId, TransactionAttributeToCreate newTransactionAttribute)
        {
            return new EMS_TRANSACTION_ATTRIBUTE
            {
                CompanyId = companyId,
                AttributeName = newTransactionAttribute.Name,
                Description = newTransactionAttribute.Description.Trim(),
                DisplayOrder = newTransactionAttribute.DisplayOrder,
                Disable = newTransactionAttribute.Disable.ToDbString().ToUpper(),
                LastModUserId = userId,
                LastModDateTime = DateTime.Now,
                TransactionAttributeDataTypeId = (byte)newTransactionAttribute.DataTypeId
            };
        }

        /// <inheritdoc cref="ITransactionAttributeRepository.UpdateAttributeDisplayOrderAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateAttributeDisplayOrderAsync(IList<TransactionAttributeDisplayOrderToUpdate> newTransactionAttributeDisplayOrders, long companyId, long userId, CancellationToken ct)
        {
            var attributeIds = newTransactionAttributeDisplayOrders.Select(s => s.Id);

            var displayOrderDataToUpdate = context.EMS_TRANSACTION_ATTRIBUTE.Where(g => g.CompanyId == companyId && attributeIds.Contains(g.Id));

            foreach (var transactionAttributeOrder in displayOrderDataToUpdate)
            {
                transactionAttributeOrder.DisplayOrder = newTransactionAttributeDisplayOrders.First(f => f.Id == transactionAttributeOrder.Id).DisplayOrder;
                transactionAttributeOrder.LastModDateTime = DateTime.Now;
                transactionAttributeOrder.LastModUserId = userId;
            }
            int recordsChanged = await context.SaveChangesAsync(ct);
            return new SaveResult(recordsChanged);
        }

        /// <inheritdoc cref="IGrantAttributeRepository.UpdateGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateTransactionAttributeAsync(TransactionAttributeToUpdate tranAttributeToUpdate, long userId, long companyId)
        
        {
            using (var transaction = context.BeginTransaction())
            {
                var oldTransactionAttribute = await context.EMS_TRANSACTION_ATTRIBUTE
               .FirstOrDefaultAsync(a => a.Id == tranAttributeToUpdate.Id && a.CompanyId == companyId);

                if (oldTransactionAttribute is null)
                    return ResultErrorFactory.GetErrorResult(InvalidTransactionAttributeDefinition);

                //Validating if grant attribute name already exists.
                oldTransactionAttribute.AttributeName = oldTransactionAttribute.AttributeName.Trim();//Trimming name to maintain uniqueness.
                var isAttributeExists = await GetTransactionAttributesByCompanyId(companyId).AsExpandable()
                    .AnyAsync(a => a.Id != tranAttributeToUpdate.Id
                        && a.AttributeName.ToUpper().Equals(tranAttributeToUpdate.Name.ToUpper()));

                if (isAttributeExists)
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

                var result = new SaveResult();

                oldTransactionAttribute.AttributeName = tranAttributeToUpdate.Name;
                oldTransactionAttribute.Description = tranAttributeToUpdate.Description;
                oldTransactionAttribute.Disable = tranAttributeToUpdate.Disable.ToDbString().ToUpper();
                oldTransactionAttribute.LastModDateTime = DateTime.Now;
                oldTransactionAttribute.LastModUserId = userId;
                

                //if (oldTransactionAttribute.TransactionAttributeDataTypeId != (byte)grantAttributeToUpdate.DataTypeId)
                //{
                //    var grantAttributeAwardMapping = oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_RS_AWARD.
                //    Any(x => x.EMS_TRANSACTION_ATTRIBUTE.Disable.ToUpper().Equals("N"));

                //    var grantAttributeOptionMapping = oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_OPTION_GRANT.
                //        Any(x => x.EMS_TRANSACTION_ATTRIBUTE.Disable.ToUpper().Equals("N"));

                //    var grantAttributeListValuesMapping = oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE.
                //    Any(x => x.EMS_TRANSACTION_ATTRIBUTE.Disable.ToUpper().Equals("N"));

                //    if (grantAttributeAwardMapping || grantAttributeOptionMapping)
                //        return ResultErrorFactory.GetErrorResult(TranAttributeDataTypeCantUpdate);

                //    if (grantAttributeListValuesMapping)
                //        return ResultErrorFactory.GetErrorResult(TranAttributeDataTypeCantUpdateClearList);

                //    oldTransactionAttribute.GrantAttributeDataTypeId = (byte)grantAttributeToUpdate.DataTypeId;
                //}

                //foreach (var val in grantAttributeToUpdate.ListOfValues)
                //{
                //    if (val.Id == 0)
                //    {
                //        oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE.Add(new EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE
                //        { Value = val.Value, GrantAttributeId = oldTransactionAttribute.Id, LastModDateTime = DateTime.Now, LastModUserId = userId });
                //    }
                //    else
                //    {
                //        var updatedValue = oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE
                //            .FirstOrDefault(y => y.Id == val.Id);

                //        if (updatedValue != null)
                //        {
                //            updatedValue.Value = val.Value;
                //            updatedValue.LastModDateTime = DateTime.Now;
                //            updatedValue.LastModUserId = userId;
                //        }
                //    }
                //}

                //foreach (var val in grantAttributeToUpdate.DeletedListOfValues)
                //{
                //    context.EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE.Remove(oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE.FirstOrDefault(x => x.Id == val.Id));
                //}

                //if (oldTransactionAttribute.EMS_TRANSACTION_ATTRIBUTE_LIST_VALUE.Count > TransactionAttributeLimitReached)
                //{
                //    return ResultErrorFactory.GetErrorResult(LimitReachedMessage);
                //}
                int recordsChanged = await context.SaveChangesAsync();
                transaction.Commit();

                return new SaveResult(recordsChanged);
            }
        }
        /// <inheritdoc cref="IGrantAttributeRepository.DeleteGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteTransactionAttributeAsync(decimal Id, long companyId)
        {
            var result = new SaveResult();

            var data = await context.EMS_TRANSACTION_ATTRIBUTE.AsExpandable()
                   .FirstOrDefaultAsync(x => x.Id == Id && x.CompanyId == companyId);

            if (data == null) return result;

            //var grantAttributeAwardMappingIds = data.EMS_TRANSACTION_ATTRIBUTE_RS_AWARD
            //                                    .Where(x => x.EMS_TRANSACTION_ATTRIBUTE.Disable.ToUpper().Equals("N"))
            //                                    .Select(x => x.EMS_RS_AWARD.AWARDNUMBER).ToList();

            //var grantAttributeOptionMappingIds = data.EMS_TRANSACTION_ATTRIBUTE_OPTION_GRANT
            //                                     .Where(x => x.EMS_TRANSACTION_ATTRIBUTE.Disable.ToUpper().Equals("N"))
            //                                     .Select(x => x.BS__EMS_OPTION_GRANT.GRANTNUMBER).ToList();

            var grantIdsArr = new List<string>();

            //grantIdsArr.AddRange(grantAttributeAwardMappingIds);
            //grantIdsArr.AddRange(grantAttributeOptionMappingIds);

            string errorMessage = "";

#pragma warning disable S2583 // Conditionally executed code should be reachable
            //if (grantIdsArr.Count > 0)
            //{
            //    string idsPart = grantIdsArr.Count > 3
            //        ? $"{grantIdsArr[0]}, {grantIdsArr[1]}, {grantIdsArr[2]}, ..."
            //        : string.Join(", ", grantIdsArr);

            //    errorMessage = string.Format(TranAttributesExistInMapping, idsPart);
            //    return ResultErrorFactory.GetErrorResult(errorMessage);
            //}
#pragma warning restore S2583 // Conditionally executed code should be reachable

            //update the display orders of the Grant Attributes listed after the attribute which is deleted,
            //to keep the display orders consistent, as the display order is used in dragging functionality                        
            await UpdateDisplayOrderOnDelete(companyId, data.DisplayOrder);

            context.EMS_TRANSACTION_ATTRIBUTE.Remove(data);
            int recordsChanged = await context.SaveChangesAsync();

            return new SaveResult(recordsChanged);
        }
    }
}
