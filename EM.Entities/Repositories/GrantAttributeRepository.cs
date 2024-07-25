using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.GrantAttribute;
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
    /// Defining the contract for working with grant attribute database operation.
    /// </summary>
    public class GrantAttributeRepository : SessionInfoRepository, IGrantAttributeRepository
    {
        private const int LimitReached = 100;
        private readonly string MaxListValueLimit = $"Not more than {LimitReached} list of values are allowed";
        private const string InvalidGrantAttributeDefinition = "Invalid grant attribute definition.";
        private const string NameAlreadyExists = "Grant Attribute name already exists.";

        public GrantAttributeRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="IGrantAttributeRepository.CreateGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> CreateGrantAttributeAsync(int userId, int companyId,
            GrantAttributeToCreate newGrantAttribute)
        {
            if (newGrantAttribute == null) throw new ArgumentNullException(nameof(newGrantAttribute));

            if (newGrantAttribute.ListOfValues.Count > LimitReached)
            {
                return ResultErrorFactory.GetErrorResult(MaxListValueLimit);
            }

            var result = new SaveResult();
            var entity = CreateNewEntity(userId, companyId, newGrantAttribute);
            context.EMS_GRANT_ATTRIBUTE.Add(entity);
            result.RecordsChanged += await context.SaveChangesAsync();
            result.CreatedIds.Add((int)entity.Id);
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.UpdateGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> UpdateGrantAttributeAsync(int userId, int companyId, GrantAttributeToUpdate grantAttributeToUpdate)
        {           
            using (var transaction = context.BeginTransaction())
            {               
                var oldGrantAttribute = await context.EMS_GRANT_ATTRIBUTE
               .Include(x => x.EMS_GRANT_ATTRIBUTE_LIST_VALUE)
               .FirstOrDefaultAsync(a => a.Id == grantAttributeToUpdate.Id && a.Disable == "N" && a.CompanyId == companyId);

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

                foreach (var val in grantAttributeToUpdate.ListOfValues)
                {
                    if (val.Id == 0)
                    {
                        context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Add(new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                        { Id = 0, Value = val.Value, GrantAttributeId = oldGrantAttribute.Id, LastModDateTime = DateTime.Now, LastModUserId = userId });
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

                result.RecordsChanged += await context.SaveChangesAsync();
                transaction.Commit();
                return result;
            }
        }

        [Trace]
        private IQueryable<EMS_GRANT_ATTRIBUTE> GetGrantAttributesByCompanyId(int companyId)
        {
            return context.EMS_GRANT_ATTRIBUTE
               .Where(a => a.CompanyId == companyId);
        }

        /// <inheritdoc cref="IGrantAttributeRepository.DeleteGrantAttributeAsync"/>
        [Transaction]
        public async Task<ISaveResult> DeleteGrantAttributeAsync(decimal Id, int companyId)
        {
            var result = new SaveResult();           

            var data = await context.EMS_GRANT_ATTRIBUTE.AsExpandable()
                   .FirstOrDefaultAsync(x => x.Id == Id && x.CompanyId == companyId);

            if (data == null) return result;

            //update the display orders of the Grant Attributes listed after the attribute which is deleted,
            //to keep the display orders consistent, as the display order is used in dragging functionality                        
            //To be added once drag and drop functionality is added

            context.EMS_GRANT_ATTRIBUTE.Remove(data);
            await context.SaveChangesAsync();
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
                    Disable = x.Disable.ToUpper().Equals("Y"),
                    LastModDateTime = x.LastModDateTime,
                    ListValue = x.ListValue.ToUpper().Equals("Y")
                })
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync();
            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeByIdAsync"/>
        [Transaction]
        public async Task<GrantAttributeResult> GetGrantAttributeByIdAsync(decimal Id, int companyId)
        {
            var grantAttribute = await context.EMS_GRANT_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(a => a.Id == Id && a.Disable == "N" && a.CompanyId == companyId)                
                .FirstOrDefaultAsync();

            var grantAttributeResult = new GrantAttributeResult
            {
                Id = grantAttribute.Id,
                CompanyId = grantAttribute.CompanyId,
                Name = grantAttribute.AttributeName,
                Description = grantAttribute.Description,
                DisplayOrder = grantAttribute.DisplayOrder,
                Disable = grantAttribute.Disable.ToUpper().Equals("y"),
                LastModDateTime = grantAttribute.LastModDateTime,
                LastModUserId = grantAttribute.LastModUserId,
                ListValue = grantAttribute.ListValue.ToUpper().Equals("y"),
                ListOfValues = grantAttribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Select(x => new GrantAttributeListValueResult
                {
                    Id = x.Id,
                    Value = x.Value
                }).ToList()
            };

            return grantAttributeResult;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeDataType"/>
        [Transaction]
        public async Task<IList<GrantAttributeDataTypeResult>> GetGrantAttributeDataType()
        {
            var lstGADataType = await context.EMS_GRANT_ATTRIBUTE_DATATYPE
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new GrantAttributeDataTypeResult
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Name
                })
                .OrderBy(x => x.Name)
                .ToListAsync();
            return lstGADataType;
        }

        /// <inheritdoc cref="IGrantAttributeRepository.GetGrantAttributeListValue"/>
        [Transaction]
        public async Task<IList<GrantAttributeListValueResult>> GetGrantAttributeListValue(decimal attributeId)
        {
            var lstGADataType = await context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Where(x => x.GrantAttributeId == attributeId)
                .AsNoTracking()
                .AsExpandable()
                .Select(x => new GrantAttributeListValueResult
                {
                    Id = x.Id,
                    Value = x.Value
                })
                .OrderBy(x => x.Id)
                .ToListAsync();
            return lstGADataType;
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
                Disable = newGrantAttribute.Disable.ToDbString().ToUpper(),
                LastModUserId = userId,
                LastModDateTime = DateTime.Now,
                GrantAttributeDataTypeId = newGrantAttribute.DataTypeId,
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
