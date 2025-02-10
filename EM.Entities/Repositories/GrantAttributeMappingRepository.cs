using EM.BusinessLogic.Awards;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities.GrantAttribute;
using EM.Entities.Helpers;
using EM.Entities.Results;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.DTO.GrantAttribute;
using System.Threading.Tasks;
using System.Data.Entity;
using LinqKit;

namespace EM.Entities.Repositories
{
    public class GrantAttributeMappingRepository : SessionInfoRepository, IGrantAttributeMappingRepository
    {
        private const string InvalidData = "Invalid Data.";
        public GrantAttributeMappingRepository(IOracleContext context) : base(context)
        {
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.GetAllGrantAttributeLabels"/>
        [Trace]
        public IList<GrantAttributeMappingResult> GetAllAwardGrantAttributeLabels(int companyId, int grantId)
        {
            var attributes = context.EMS_GRANT_ATTRIBUTE
                .Where(a => a.CompanyId == companyId && a.Disable.ToUpper().Equals("N"))
                .SelectMany(a => a.EMS_GRANT_ATTRIBUTE_RS_AWARD.Where(m => m.RSAwardId == grantId).DefaultIfEmpty(),
                (a, m) => new
                {
                    Attribute = a,
                    AwardGrant = m
                })
                .AsEnumerable()
                .Select(am => new GrantAttributeMappingResult
                {
                    AttributeId = (long)am.Attribute.Id,
                    Name = am.Attribute.AttributeName,
                    Description = am.Attribute.Description,
                    DisplayOrder = (int)am.Attribute.DisplayOrder,
                    DataTypeId = (GrantAttributeDataType)am.Attribute.GrantAttributeDataTypeId,
                    Value = am.AwardGrant?.GrantAttributeValue,
                    ListValue = am.Attribute.ListValue.ToUpper().Equals("Y"),
                    ListOfValues = am.Attribute.ListValue.ToUpper().Equals("Y")
                    ? am.Attribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                        .Where(x => x.GrantAttributeId == am.Attribute.Id)
                        .Select(x => new GrantAttributeListValueResult
                        {
                            Id = x.Id,
                            Value = x.Value
                        })
                        .OrderBy(y => y.Value.ToUpper())
                        .ThenBy(y => y.Value)
                        .ToList()
                    : new List<GrantAttributeListValueResult>()
                })
                .OrderBy(o => o.DisplayOrder)
                .ToList();

            return attributes;
        }

        public IList<GrantAttributeMappingResult> GetAllOptionGrantAttributeLabels(int companyId, int grantId)
        {
            var attributes = context.EMS_GRANT_ATTRIBUTE
                .Where(a => a.CompanyId == companyId && a.Disable.ToUpper() == "N")
                .SelectMany(a => a.EMS_GRANT_ATTRIBUTE_OPTION_GRANT
                    .Where(m => m.GrantId == grantId).DefaultIfEmpty(),
                    (a, m) => new
                    {
                        Attribute = a,
                        OptionGrant = m
                    })
                .AsEnumerable()
                .Select(am => new GrantAttributeMappingResult
                {
                    AttributeId = (long)am.Attribute.Id,
                    Name = am.Attribute.AttributeName,
                    Description = am.Attribute.Description,
                    DisplayOrder = (int)am.Attribute.DisplayOrder,
                    DataTypeId = (GrantAttributeDataType)am.Attribute.GrantAttributeDataTypeId,
                    Value = am.OptionGrant?.GrantAttributeValue,
                    ListValue = am.Attribute.ListValue.ToUpper() == "Y",
                    ListOfValues = am.Attribute.ListValue.ToUpper() == "Y"
                        ? am.Attribute.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                            .Where(x => x.GrantAttributeId == am.Attribute.Id)
                            .Select(x => new GrantAttributeListValueResult
                            {
                                Id = x.Id,
                                Value = x.Value
                            })
                            .OrderBy(y => y.Value.ToUpper())
                            .ThenBy(y => y.Value)
                            .ToList()
                        : new List<GrantAttributeListValueResult>()
                })
                .OrderBy(o => o.DisplayOrder)
                .ToList();

            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.UpdateGrantAttributeMapping"/>
        [Trace]
        public ISaveResult UpdateGrantAttributeMapping(IStockOption model, int userId, int companyId)
        {
            var grantId = model.Id;
            var result = new SaveResult();
            var grantAttributeIds = model.GrantAttributes.Select(x => x.AttributeId).ToList();

            var mappingQuery = context.EMS_GRANT_ATTRIBUTE_OPTION_GRANT
                                .Where(x => x.GrantId == grantId
                                     && x.CompanyId == companyId
                                     && grantAttributeIds.Contains((long)x.GrantAttributeId));

            var attributes = context.EMS_GRANT_ATTRIBUTE
                             .Where(p => p.CompanyId == companyId && grantAttributeIds.Contains((long)p.Id))
                             .ToList();

            var mappingValues = mappingQuery.ToList();

            foreach (var ga in model.GrantAttributes)
            {
                result = ValidateMappingData(mappingValues, ga, attributes);
                if (result.Errors.Any()) return result;

                var grantAttributeData = mappingValues.Find(f => f.GrantAttributeId == ga.AttributeId);

                if (grantAttributeData == null)
                {
                    grantAttributeData = new EMS_GRANT_ATTRIBUTE_OPTION_GRANT()
                    {
                        CompanyId = companyId,
                        GrantId = grantId,
                        GrantAttributeId = ga.AttributeId,
                        GrantAttributeValue = ga.Value,
                        LastModDateTime = DateTime.Now,
                        LastModUserId = userId
                    };
                    context.EMS_GRANT_ATTRIBUTE_OPTION_GRANT.Add(grantAttributeData);

                }
                else
                {
                    GrantEntityUpdate(userId, grantAttributeData, ga);
                }
            }
            context.SaveChanges();
            return result;
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.UpdateAwardAttributeMapping"/>
        [Trace]
        public ISaveResult UpdateAwardAttributeMapping(IRestrictedAward model, int userId, int companyId)
        {
            var grantId = model.Id;
            var result = new SaveResult();
            var grantAttributeIds = model.GrantAttributes.Select(x => x.AttributeId).ToList();

            var mappingQuery = context.EMS_GRANT_ATTRIBUTE_RS_AWARD
                                .Where(x => x.RSAwardId == grantId
                                     && x.CompanyId == companyId
                                     && grantAttributeIds.Contains((long)x.GrantAttributeId));

            var attributes = context.EMS_GRANT_ATTRIBUTE
                             .Where(p => p.CompanyId == companyId && grantAttributeIds.Contains((long)p.Id))
                             .ToList();

            var mappingValues = mappingQuery.ToList();

            foreach (var ga in model.GrantAttributes)
            {
                result = ValidateAwardMappingData(mappingValues, ga, attributes);
                if (result.Errors.Any()) return result;               

                var grantAttributeData = mappingValues.Find(f => f.GrantAttributeId == ga.AttributeId);

                if (result.Errors.Any()) return result;

                if (grantAttributeData == null)
                {
                    grantAttributeData = new EMS_GRANT_ATTRIBUTE_RS_AWARD()
                    {
                        CompanyId = companyId,
                        RSAwardId = grantId,
                        GrantAttributeId = ga.AttributeId,
                        GrantAttributeValue = ga.Value,
                        LastModDateTime = DateTime.Now,
                        LastModUserId = userId
                    };
                    context.EMS_GRANT_ATTRIBUTE_RS_AWARD.Add(grantAttributeData);

                }
                else
                {
                    AwardEntityUpdate(userId, grantAttributeData, ga);
                }
            }

            context.SaveChanges();
            return result;
        }

        [Trace]
        private void GrantEntityUpdate(int userId, EMS_GRANT_ATTRIBUTE_OPTION_GRANT grantAttributeData,
          GrantAttributeMappingResult ga)
        {
            grantAttributeData.LastModDateTime = DateTime.Now;
            grantAttributeData.LastModUserId = userId;

            if (!string.IsNullOrWhiteSpace(grantAttributeData.GrantAttributeValue) &&
                string.IsNullOrWhiteSpace(ga.Value))
            {
                context.EMS_GRANT_ATTRIBUTE_OPTION_GRANT.Remove(grantAttributeData);
            }
            else
            {
                grantAttributeData.GrantAttributeValue = ga.Value;
            }
        }

        [Trace]
        private void AwardEntityUpdate(int userId, EMS_GRANT_ATTRIBUTE_RS_AWARD grantAttributeData,
         GrantAttributeMappingResult ga)
        {
            grantAttributeData.LastModDateTime = DateTime.Now;
            grantAttributeData.LastModUserId = userId;

            if (!string.IsNullOrWhiteSpace(grantAttributeData.GrantAttributeValue) &&
                string.IsNullOrWhiteSpace(ga.Value))
            {
                context.EMS_GRANT_ATTRIBUTE_RS_AWARD.Remove(grantAttributeData);
            }
            else
            {
                grantAttributeData.GrantAttributeValue = ga.Value;
            }
        }
        
        [Trace]
        private SaveResult ValidateMappingData(IList<EMS_GRANT_ATTRIBUTE_OPTION_GRANT> attributeValues, GrantAttributeMappingResult grantAttributeMapping, List<EMS_GRANT_ATTRIBUTE> attributes)
        {
            var result = new SaveResult();

            if (attributes.TrueForAll(c => c.Id != grantAttributeMapping.AttributeId))
            {
                result.AddError(InvalidData);
                return result;
            }

            var gaData = attributeValues
                .FirstOrDefault(f => f.GrantAttributeId == grantAttributeMapping.AttributeId);

            if (gaData == null && string.IsNullOrWhiteSpace(grantAttributeMapping.Value))
            {
                result.AddError(InvalidData);
                return result;
            }

            if (attributes.First(a => a.Id == grantAttributeMapping.AttributeId).ListValue.ToUpper() == "Y")
            {
                var allowedValues = context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                    .Where(lv => lv.GrantAttributeId == grantAttributeMapping.AttributeId)
                    .Select(lv => lv.Value)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(grantAttributeMapping.Value) && !allowedValues.Contains(grantAttributeMapping.Value))
                {
                    result.Errors.Add($"The value '{grantAttributeMapping.Value}' is not allowed for the attribute '{attributes.First(a => a.Id == grantAttributeMapping.AttributeId).AttributeName}'.");
                    return result;
                }
            }

            return result;
        }

        [Trace]
        private SaveResult ValidateAwardMappingData(IList<EMS_GRANT_ATTRIBUTE_RS_AWARD> attributeValues, GrantAttributeMappingResult grantAttributeMapping, List<EMS_GRANT_ATTRIBUTE> attributes)
        {
            var result = new SaveResult();

            if (attributes.TrueForAll(c => c.Id != grantAttributeMapping.AttributeId))
            {
                result.AddError(InvalidData);
                return result;
            }

            var gaData = attributeValues
                .FirstOrDefault(f => f.GrantAttributeId == grantAttributeMapping.AttributeId);

            if (gaData == null && string.IsNullOrWhiteSpace(grantAttributeMapping.Value))
            {
                result.AddError(InvalidData);
                return result;
            }

            if (attributes.First(a => a.Id == grantAttributeMapping.AttributeId).ListValue.ToUpper() == "Y")
            {
                var allowedValues = context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                    .Where(lv => lv.GrantAttributeId == grantAttributeMapping.AttributeId)
                    .Select(lv => lv.Value)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(grantAttributeMapping.Value) && !allowedValues.Contains(grantAttributeMapping.Value))
                {
                    result.Errors.Add($"The value '{grantAttributeMapping.Value}' is not allowed for the attribute '{attributes.First(a => a.Id == grantAttributeMapping.AttributeId).AttributeName}'.");
                    return result;
                }
            }

            return result;
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.GetGrantAttributeValuesByIdAsync"/>
        [Trace]
        public async Task<IList<GrantAttributeValuesMappingResult>> GetGrantAttributeValuesByIdAsync(decimal grantAttributeId, decimal companyId)
        {
            var optionAttributeValues = await context.EMS_GRANT_ATTRIBUTE_OPTION_GRANT
                .AsNoTracking()
                .AsExpandable()
                .Where(optionAttributeValue => optionAttributeValue.CompanyId == companyId
                            && optionAttributeValue.GrantAttributeId == grantAttributeId)// && a.DISABLE == "N")
                .Select(optionAttributeValue => new GrantAttributeValuesMappingResult
                {
                    CompanyId = optionAttributeValue.CompanyId,
                    EquityHolderAttributeValue = optionAttributeValue.GrantAttributeValue
                })
                .Distinct()
                .OrderBy(x => x.EquityHolderAttributeValue)
                .ToListAsync();
            var awardAttributeValues = await context.EMS_GRANT_ATTRIBUTE_RS_AWARD
                .AsNoTracking()
                .AsExpandable()
                .Where(grantAttributeValue => grantAttributeValue.CompanyId == companyId
                            && grantAttributeValue.GrantAttributeId == grantAttributeId)// && a.DISABLE == "N")
                .Select(grantAttributeValue => new GrantAttributeValuesMappingResult
                {
                    CompanyId = grantAttributeValue.CompanyId,
                    EquityHolderAttributeValue = grantAttributeValue.GrantAttributeValue
                })
                .Distinct()
                .OrderBy(awardAttributeValue => awardAttributeValue.EquityHolderAttributeValue)
                .ToListAsync();
            optionAttributeValues.AddRange(awardAttributeValues);

            return optionAttributeValues.OrderBy(optionAttributeValue => optionAttributeValue.EquityHolderAttributeValue).ToList();
        }
    }
}
