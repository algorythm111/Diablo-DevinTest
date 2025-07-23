using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities.GrantAttribute;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using FluentValidation;
using LinqKit;
using Datadog.Trace.Annotations;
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
        private const int LimitReached = 100;
        private const string InvalidGrantAttributeDefinition = "Invalid grant attribute definition.";
        private readonly string MaxListValueLimit = $"Not more than {LimitReached} list of values are allowed";
        private const string NameAlreadyExists = "Grant Attribute name already exists.";
        private const string LimitReachedMessage = "Only 150 grant attributes can be defined.";
        private const int GrantAttributeLimitReached = 150;
        private const string GrantAttributesExistInMapping = "The Grant Attribute cannot be deleted as it contains grant data: {0}";
        private const string GrantAttributeDataTypeCantUpdate = "Can not change Data type as values exists.";
        private const string GrantAttributeDataTypeCantUpdateClearList = "Can not change Data type. Please clear list of values to change Data type.";
        
        public GrantAttributeRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IGrantAttributeRepository.CreateGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateGrantAttributeAsync(int userId, int companyId,
            GrantAttributeToCreate newGrantAttribute)
        {
            using (var transaction = context.BeginTransaction())
            {
                if (newGrantAttribute is null)
                    return ResultErrorFactory.GetErrorResult(InvalidGrantAttributeDefinition);

                //Validating if grant attribute limit reached.
                var allGrants = await GetAllGrantAttributesAsync(companyId, default);

                if (allGrants.Count >= GrantAttributeLimitReached)
                    return ResultErrorFactory.GetErrorResult(LimitReachedMessage);

                //Validating if grant attribute list of values limit reached.
                if (newGrantAttribute.ListOfValues?.Count > LimitReached)
                {
                    return ResultErrorFactory.GetErrorResult(MaxListValueLimit);
                }
                //Validating if grant attribute name already exists.
                if (allGrants.Any(s => s.Name.Equals(newGrantAttribute.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

                var displayOrder = allGrants.Select(s => s.DisplayOrder).ToList();
                newGrantAttribute.DisplayOrder = displayOrder.Any() ? displayOrder.Max() + 1 : 1;

                var result = new SaveResult();
                var entity = CreateNewEntity(userId, companyId, newGrantAttribute);
                context.EMS_GRANT_ATTRIBUTE.Add(entity);

                int recordsChanged = await context.SaveChangesAsync();
                transaction.Commit();
                return new SaveResult(recordsChanged, (int)entity.Id);
            }
        }

        /// <inheritdoc cref="IGrantAttributeRepository.UpdateGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateGrantAttributeAsync(int userId, int companyId, GrantAttributeToUpdate grantAttributeToUpdate)
        {
            using (var transaction = context.BeginTransaction())
            {
                var oldGrantAttribute = await context.EMS_GRANT_ATTRIBUTE
               .FirstOrDefaultAsync(a => a.Id == grantAttributeToUpdate.Id && a.CompanyId == companyId);

                if (oldGrantAttribute is null)
                    return ResultErrorFactory.GetErrorResult(InvalidGrantAttributeDefinition);

                //Validating if grant attribute name already exists.
                oldGrantAttribute.AttributeName = oldGrantAttribute.AttributeName.Trim();//Trimming name to maintain uniqueness.
                var isAttributeExists = await GetGrantAttributesByCompanyId(companyId).AsExpandable()
                    .AnyAsync(a => a.Id != grantAttributeToUpdate.Id
                        && a.AttributeName.ToUpper().Equals(grantAttributeToUpdate.Name.ToUpper()));

                if (isAttributeExists)
                    return ResultErrorFactory.GetErrorResult(NameAlreadyExists);

                var result = new SaveResult();

                oldGrantAttribute.AttributeName = grantAttributeToUpdate.Name;
                oldGrantAttribute.Description = grantAttributeToUpdate.Description;
                oldGrantAttribute.Disable = grantAttributeToUpdate.Disable.ToDbString().ToUpper();
                oldGrantAttribute.LastModDateTime = DateTime.Now;
                oldGrantAttribute.LastModUserId = userId;
                oldGrantAttribute.ListValue = grantAttributeToUpdate.ListValue.ToDbString().ToUpper();

                if (oldGrantAttribute.GrantAttributeDataTypeId != (byte)grantAttributeToUpdate.DataTypeId)
                {
                    var grantAttributeAwardMapping = oldGrantAttribute.EMS_GRANT_ATTRIBUTE_RS_AWARD.
                    Any(x => x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N"));

                    var grantAttributeOptionMapping = oldGrantAttribute.EMS_GRANT_ATTRIBUTE_OPTION_GRANT.
                        Any(x => x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N"));

                    var termRuleConditionsExist = oldGrantAttribute.EMS_TERM_RULE_QLF_COND.Any();

                    var grantAttributeListValuesMapping = oldGrantAttribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE.
                    Any(x => x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N"));

                    if (grantAttributeAwardMapping || grantAttributeOptionMapping || termRuleConditionsExist)
                        return ResultErrorFactory.GetErrorResult(GrantAttributeDataTypeCantUpdate);

                    if (grantAttributeListValuesMapping)
                        return ResultErrorFactory.GetErrorResult(GrantAttributeDataTypeCantUpdateClearList);

                    oldGrantAttribute.GrantAttributeDataTypeId = (byte)grantAttributeToUpdate.DataTypeId;
                }

                foreach (var val in grantAttributeToUpdate.ListOfValues)
                {
                    if (val.Id == 0)
                    {
                        oldGrantAttribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Add(new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                        { Value = val.Value, GrantAttributeId = oldGrantAttribute.Id, LastModDateTime = DateTime.Now, LastModUserId = userId });
                    }
                    else
                    {
                        var updatedValue = oldGrantAttribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                            .FirstOrDefault(y => y.Id == val.Id);

                        if (updatedValue != null)
                        {
                            updatedValue.Value = val.Value;
                            updatedValue.LastModDateTime = DateTime.Now;
                            updatedValue.LastModUserId = userId;
                        }
                    }
                }

                foreach (var val in grantAttributeToUpdate.DeletedListOfValues)
                {
                    context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Remove(oldGrantAttribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE.FirstOrDefault(x => x.Id == val.Id));
                }

                if (oldGrantAttribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Count > LimitReached)
                {
                    return ResultErrorFactory.GetErrorResult(MaxListValueLimit);
                }
                int recordsChanged = await context.SaveChangesAsync();
                transaction.Commit();

                return new SaveResult(recordsChanged);
            }
        }

        /// <summary>
        /// To get the grant attribute by given Company Id
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private IQueryable<EMS_GRANT_ATTRIBUTE> GetGrantAttributesByCompanyId(int companyId)
        {
            return context.EMS_GRANT_ATTRIBUTE
               .Where(a => a.CompanyId == companyId);
        }

        /// <inheritdoc cref="IGrantAttributeRepository.DeleteGrantAttributeAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteGrantAttributeAsync(decimal Id, int companyId)
        {
            var result = new SaveResult();

            var data = await context.EMS_GRANT_ATTRIBUTE.AsExpandable()
                   .FirstOrDefaultAsync(x => x.Id == Id && x.CompanyId == companyId);

            if (data == null) return result;

            var grantAttributeAwardMappingIds = data.EMS_GRANT_ATTRIBUTE_RS_AWARD
                                                .Where(x => x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N"))
                                                .Select(x => x.EMS_RS_AWARD.AWARDNUMBER).ToList();

            var grantAttributeOptionMappingIds = data.EMS_GRANT_ATTRIBUTE_OPTION_GRANT
                                                 .Where(x => x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N"))
                                                 .Select(x => x.BS__EMS_OPTION_GRANT.GRANTNUMBER).ToList();

            var grantIdsArr = new List<string>();

            grantIdsArr.AddRange(grantAttributeAwardMappingIds);
            grantIdsArr.AddRange(grantAttributeOptionMappingIds);

            string errorMessage = "";

#pragma warning disable S2583 // Conditionally executed code should be reachable
            if (grantIdsArr.Count > 0)
            {
                string idsPart = grantIdsArr.Count > 3
                    ? $"{grantIdsArr[0]}, {grantIdsArr[1]}, {grantIdsArr[2]}, ..."
                    : string.Join(", ", grantIdsArr);

                errorMessage = string.Format(GrantAttributesExistInMapping, idsPart);
                return ResultErrorFactory.GetErrorResult(errorMessage);
            }
#pragma warning restore S2583 // Conditionally executed code should be reachable

            //update the display orders of the Grant Attributes listed after the attribute which is deleted,
            //to keep the display orders consistent, as the display order is used in dragging functionality                        
            await UpdateDisplayOrderOnDelete(data.CompanyId, data.DisplayOrder);

            context.EMS_GRANT_ATTRIBUTE.Remove(data);
            int recordsChanged = await context.SaveChangesAsync();

            return new SaveResult(recordsChanged);
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetAllGrantAttributesAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeResult>> GetAllGrantAttributesAsync(int companyId, CancellationToken ct)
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
                    Disable = x.Disable.ToUpper().Equals("Y"),
                    LastModDateTime = x.LastModDateTime,
                    ListValue = x.ListValue.ToUpper().Equals("Y")
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync(ct);
            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeByIdAsync"/>
        [Trace]
        public async Task<GrantAttributeResult> GetGrantAttributeByIdAsync(decimal Id, int companyId)
        {
            var grantAttribute = await context.EMS_GRANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.Id == Id && a.CompanyId == companyId)
                .Select(x => new GrantAttributeResult
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    Name = x.AttributeName,
                    Description = x.Description,
                    DataTypeId = (GrantAttributeDataType)x.GrantAttributeDataTypeId,
                    DisplayOrder = x.DisplayOrder,
                    Disable = x.Disable.ToUpper().Equals("Y"),
                    LastModDateTime = x.LastModDateTime,
                    ListValue = x.ListValue.ToUpper().Equals("Y"),
                    ListOfValues = x.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                    .Select(val => new GrantAttributeListValueResult
                    {
                        Id = val.Id,
                        Value = val.Value,
                        IsValueUsed = x.EMS_GRANT_ATTRIBUTE_OPTION_GRANT
                       .Any(y => y.EMS_GRANT_ATTRIBUTE.Disable.Equals("N") && y.GrantAttributeValue == val.Value)
                        || x.EMS_GRANT_ATTRIBUTE_RS_AWARD
                       .Any(y => y.EMS_GRANT_ATTRIBUTE.Disable.Equals("N") && y.GrantAttributeValue == val.Value)
                    })
                    .OrderBy(y => y.Value.ToUpper()).ThenBy(o => o.Value)
                    .ToList()
                })
                .FirstOrDefaultAsync();

            return grantAttribute;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeListValueAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeListValueResult>> GetGrantAttributeListValueAsync(decimal attributeId, int companyId, CancellationToken ct)
        {
            var lstGADataType = await context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Where(x => x.GrantAttributeId == attributeId && x.EMS_GRANT_ATTRIBUTE.CompanyId == companyId)
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new GrantAttributeListValueResult
                {
                    Id = x.Id,
                    Value = x.Value
                })
                .OrderBy(x => x.Id)
                .ToListAsync(ct);
            return lstGADataType;
        }

        //update the display orders of other the Grant Attributes after an attribute is deleted
        [Trace]
        private async Task UpdateDisplayOrderOnDelete(decimal companyId, decimal displayOrder)
        {
            var allGrantAttributes = await context.EMS_GRANT_ATTRIBUTE.AsExpandable().Where(c => c.CompanyId == companyId && c.DisplayOrder > displayOrder).ToListAsync();

            foreach (var grantOrder in allGrantAttributes)
            {
                grantOrder.DisplayOrder--;
            }
        }

        /// <inheritdoc cref="IGrantAttributeRepository.UpdateAttributeDisplayOrderAsync"/>
        [Trace]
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

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeForAutocomplete"/>
        [Trace]
        public async Task<IList<GrantAttributeAutoCompleteResult>> GetGrantAttributeForAutocomplete(int companyId)
        {
            var res = await context.EMS_GRANT_ATTRIBUTE_OPTION_GRANT
                     .Where(x => x.CompanyId == companyId && x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N") 
                     && x.EMS_GRANT_ATTRIBUTE.GrantAttributeDataTypeId != (byte)GrantAttributeDataType.Date)
                     .Select(x => new
                     {
                         AttributeId = x.GrantAttributeId,
                         AttributeName = x.EMS_GRANT_ATTRIBUTE.AttributeName,
                         AttributeValue = x.GrantAttributeValue,
                     }).Union(context.EMS_GRANT_ATTRIBUTE_RS_AWARD
                     .Where(x => x.CompanyId == companyId && x.EMS_GRANT_ATTRIBUTE.Disable.ToUpper().Equals("N")
                     && x.EMS_GRANT_ATTRIBUTE.GrantAttributeDataTypeId != (byte)GrantAttributeDataType.Date)
                     .Select(x => new
                     {
                         AttributeId = x.GrantAttributeId,
                         AttributeName = x.EMS_GRANT_ATTRIBUTE.AttributeName,
                         AttributeValue = x.GrantAttributeValue,
                     }))
                     .OrderBy(x => x.AttributeValue.ToUpper()).ThenBy(x => x.AttributeValue)
                     .ToListAsync();

            var result = res.GroupBy(p => p.AttributeName).Select(grp => new GrantAttributeAutoCompleteResult
            {
                Name = grp.Key,
                AttributeId = grp.Select(x => x.AttributeId).FirstOrDefault(),
                AttributeValues = grp.Select(x => x.AttributeValue)
                                     .Distinct()
                                     .OrderBy(x => x)
                                     .ToList()
            }).ToList();

            return result;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeNamesAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeNameResult>> GetGrantAttributeNamesAsync(long companyId)
        {
            var grantAttributeNames = await context.EMS_GRANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.CompanyId == companyId &&
                            a.Disable.ToUpper().Equals("N"))
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new GrantAttributeNameResult
                {
                    Id = x.Id,
                    Name = x.AttributeName
                })
                .ToListAsync();
            return grantAttributeNames;
        }

        [Trace]
        private static EMS_GRANT_ATTRIBUTE CreateNewEntity(int userId, int companyId,
            GrantAttributeToCreate newGrantAttribute)
        {
            return new EMS_GRANT_ATTRIBUTE
            {
                CompanyId = companyId,
                AttributeName = newGrantAttribute.Name,
                Description = newGrantAttribute.Description.Trim(),
                DisplayOrder = newGrantAttribute.DisplayOrder,
                Disable = newGrantAttribute.Disable.ToDbString().ToUpper(),
                LastModUserId = userId,
                LastModDateTime = DateTime.Now,
                GrantAttributeDataTypeId = (byte)newGrantAttribute.DataTypeId,
                ListValue = newGrantAttribute.ListValue.ToDbString().ToUpper(),
                EMS_GRANT_ATTRIBUTE_LIST_VALUE = GrantAttributeListValueEntity(newGrantAttribute.ListOfValues, userId)
            };
        }
        [Trace]
        private static IList<EMS_GRANT_ATTRIBUTE_LIST_VALUE> GrantAttributeListValueEntity(IList<GrantAttributeListValueResult> model, int userId)
        {
            var lstGaListValue = new List<EMS_GRANT_ATTRIBUTE_LIST_VALUE>();
            foreach (var item in model)
            {
                lstGaListValue.Add(new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                {
                    Value = item.Value,
                    LastModUserId = userId,
                    LastModDateTime = DateTime.Now
                });
            }
            return lstGaListValue;
        }
    }
}
