using EM.BusinessLogic.Awards;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Awards;
using EM.DTO.GrantAttribute;
using EM.DTO.GrantAttribute.Enums;
using EM.DTO.Logi;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.GrantAttribute;
using EM.Entities.Helpers;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class GrantAttributeMappingRepository : SessionInfoRepository, IGrantAttributeMappingRepository
    {
        private const string InvalidData = "Invalid Data.";
        private const string DataTypeMismatch = "The value is not allowed for this datatype";
        public GrantAttributeMappingRepository(IOracleContext context) : base(context) 
        {
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.GetAllGrantAttributeLabels"/>
        [Transaction]
        public IList<GrantAttributeMappingResult> GetAllAwardGrantAttributeLabels(int companyId, int grantId)
        {
            var grantAttributes = context.EMS_GRANT_ATTRIBUTE
                .Where(a => a.CompanyId == companyId && a.Disable.ToUpper().Equals("N"))
                .SelectMany(a => a.EMS_GRANT_ATTRIBUTE_RS_AWARD.Where(m => m.RSAwardId == grantId).DefaultIfEmpty(),
                (a, m) => new
                {
                    AttributeId = a.Id,
                    Name = a.AttributeName,
                    Description = a.Description,
                    DisplayOrder = a.DisplayOrder,
                    Value = m.GrantAttributeValue,
                    ListValue = a.ListValue,
                    AttributeIdForValues = a.Id 
                })
                .OrderBy(o => o.DisplayOrder)
                .ToList(); 

            var attributes = grantAttributes.Select(a => new GrantAttributeMappingResult
            {
                AttributeId = (long)a.AttributeId,
                Name = a.Name,
                Description = a.Description,
                DisplayOrder = (int)a.DisplayOrder,
                Value = a.Value,
                ListValue = a.ListValue.ToUpper().Equals("Y"),
                ListOfValues = a.ListValue.ToUpper().Equals("Y")
                    ? context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                        .Where(x => x.GrantAttributeId == a.AttributeIdForValues)
                        .Select(x => new GrantAttributeListValueResult
                        {
                            Id = x.Id,
                            Value = x.Value
                        }).ToList()
                    : new List<GrantAttributeListValueResult>()
            }).ToList();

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
                .AsEnumerable() // Switch to LINQ to Objects
                .Select(am => new GrantAttributeMappingResult
                {
                    AttributeId = (long)am.Attribute.Id,
                    Name = am.Attribute.AttributeName,
                    Description = am.Attribute.Description,
                    DisplayOrder = (int)am.Attribute.DisplayOrder,
                    Value = am.OptionGrant?.GrantAttributeValue,
                    ListValue = am.Attribute.ListValue.ToUpper() == "Y",
                    ListOfValues = am.Attribute.ListValue.ToUpper() == "Y"
                        ? context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                            .Where(x => x.GrantAttributeId == am.Attribute.Id)
                            .Select(x => new GrantAttributeListValueResult
                            {
                                Id = x.Id,
                                Value = x.Value
                            })
                            .ToList()
                        : new List<GrantAttributeListValueResult>()
                })
                .OrderBy(o => o.DisplayOrder)
                .ToList();

            return attributes;
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.UpdateGrantAttributeMapping"/>
        [Transaction]
        public ISaveResult UpdateGrantAttributeMapping(IStockOption model, int userId, int companyId)
        {
            try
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
                        // Create new grant attribute mapping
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

                        // If the attribute has a list of values, add those list values as well
                        if (attributes.First(a => a.Id == ga.AttributeId).ListValue.ToUpper() == "Y")
                        {
                            foreach (var listValue in ga.ListOfValues)
                            {
                                var newListValue = new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                {
                                    GrantAttributeId = ga.AttributeId,
                                    Value = listValue.Value,
                                    LastModDateTime = DateTime.Now,
                                    LastModUserId = userId
                                };
                                context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Add(newListValue);
                            }
                        }
                    }
                    else
                    {
                        // Validate that the new value exists in the list of allowed values
                        if (attributes.First(a => a.Id == ga.AttributeId).ListValue.ToUpper() == "Y")
                        {
                            var allowedValues = context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                .Where(lv => lv.GrantAttributeId == ga.AttributeId)
                                .Select(lv => lv.Value)
                                .ToList();

                            if (!allowedValues.Contains(ga.Value))
                            {
                                result.Errors.Add($"The value '{ga.Value}' is not allowed for the attribute '{attributes.First(a => a.Id == ga.AttributeId).AttributeName}'.");
                                return result;
                            }
                        }

                        GrantEntityUpdate(userId, grantAttributeData, ga);
                    }

                    if (attributes.First(a => a.Id == ga.AttributeId).ListValue.ToUpper() == "Y")
                    {
                        var existingListValues = context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                            .Where(lv => lv.GrantAttributeId == ga.AttributeId).ToList();

                        foreach (var listValue in ga.ListOfValues)
                        {
                            var existingValue = existingListValues
                                .FirstOrDefault(ev => ev.Id == listValue.Id);

                            if (existingValue == null)
                            {
                                var newListValue = new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                {
                                    GrantAttributeId = ga.AttributeId,
                                    Value = listValue.Value,
                                    LastModDateTime = DateTime.Now,
                                    LastModUserId = userId
                                };
                                context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Add(newListValue);
                            }
                            else
                            {
                                existingValue.Value = listValue.Value;
                                existingValue.LastModDateTime = DateTime.Now;
                                existingValue.LastModUserId = userId;
                            }
                        }
                    }
                }

                context.SaveChanges();
                return result;
            }
            catch (Exception ex)
            {
               
            }
            return null;
        }

        /// <inheritdoc cref="IGrantAttributeMappingRepository.UpdateAwardAttributeMapping"/>
        [Transaction]
        public ISaveResult UpdateAwardAttributeMapping(IRestrictedAward model, int userId, int companyId)
        {
            try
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

                    if (grantAttributeData == null)
                    {
                        // Create new grant attribute mapping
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

                        // If the attribute has a list of values, add those list values as well
                        if (attributes.First(a => a.Id == ga.AttributeId).ListValue.ToUpper() == "Y")
                        {
                            foreach (var listValue in ga.ListOfValues)
                            {
                                var newListValue = new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                {
                                    GrantAttributeId = ga.AttributeId,
                                    Value = listValue.Value,
                                    LastModDateTime = DateTime.Now,
                                    LastModUserId = userId
                                };
                                context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Add(newListValue);
                            }
                        }
                    }
                    else
                    {
                        // Validate that the new value exists in the list of allowed values
                        if (attributes.First(a => a.Id == ga.AttributeId).ListValue.ToUpper() == "Y")
                        {
                            var allowedValues = context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                .Where(lv => lv.GrantAttributeId == ga.AttributeId)
                                .Select(lv => lv.Value)
                                .ToList();

                            if (!allowedValues.Contains(ga.Value))
                            {
                                result.Errors.Add($"The value '{ga.Value}' is not allowed for the attribute '{attributes.First(a => a.Id == ga.AttributeId).AttributeName}'.");
                                return result;
                            }
                        }

                        AwardEntityUpdate(userId, grantAttributeData, ga);
                    }

                    if (attributes.First(a => a.Id == ga.AttributeId).ListValue.ToUpper() == "Y")
                    {
                        var existingListValues = context.EMS_GRANT_ATTRIBUTE_LIST_VALUE
                            .Where(lv => lv.GrantAttributeId == ga.AttributeId).ToList();

                        foreach (var listValue in ga.ListOfValues)
                        {
                            var existingValue = existingListValues
                                .FirstOrDefault(ev => ev.Id == listValue.Id);

                            if (existingValue == null)
                            {
                                var newListValue = new EMS_GRANT_ATTRIBUTE_LIST_VALUE
                                {
                                    GrantAttributeId = ga.AttributeId,
                                    Value = listValue.Value,
                                    LastModDateTime = DateTime.Now,
                                    LastModUserId = userId
                                };
                                context.EMS_GRANT_ATTRIBUTE_LIST_VALUE.Add(newListValue);
                            }
                            else
                            {
                                existingValue.Value = listValue.Value;
                                existingValue.LastModDateTime = DateTime.Now;
                                existingValue.LastModUserId = userId;
                            }
                        }
                    }
                }

                context.SaveChanges();
                return result;
            }
            catch (Exception ex)
            {

            }
            return null;
        }

        [Trace]
        private void GrantEntityUpdate(int userId, EMS_GRANT_ATTRIBUTE_OPTION_GRANT grantAttributeData,
          GrantAttributeMappingResult ga)
        {
            grantAttributeData.LastModDateTime = DateTime.Now;
            grantAttributeData.LastModUserId = userId;

            // Deleting grant mapping entry when no value is provided in update flow.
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

            // Deleting grant mapping entry when no value is provided in update flow.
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

            if (gaData == null && string.IsNullOrWhiteSpace(grantAttributeMapping.Value) && !grantAttributeMapping.ListValue)
            {
                result.AddError(InvalidData);
                return result;
            }

            //GrantAttributeDataType expectedDataType = (GrantAttributeDataType)grantAttributeMapping.DataTypeId;
            //object value = grantAttributeMapping.Value;

            //switch (expectedDataType)
            //{
            //    case GrantAttributeDataType.Date:
            //        if (!(value is DateTime))
            //        {
            //            result.AddError(DataTypeMismatch);
            //        }
            //        break;

            //    case GrantAttributeDataType.Number:
            //        if (!(value is int || value is decimal || value is double || value is float))
            //        {
            //            result.AddError(DataTypeMismatch);
            //        }
            //        break;

            //    case GrantAttributeDataType.Text:
            //        if (!(value is string))
            //        {
            //            result.AddError(DataTypeMismatch);
            //        }
            //        break;

            //    default:
            //        result.AddError(DataTypeMismatch);
            //        return result;
            //}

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

            if (gaData == null && string.IsNullOrWhiteSpace(grantAttributeMapping.Value) && !grantAttributeMapping.ListValue)
            {
                result.AddError(InvalidData);
                return result;
            }

            //GrantAttributeDataType expectedDataType = (GrantAttributeDataType)grantAttributeMapping.DataTypeId;
            //object value = grantAttributeMapping.Value;

            //switch (expectedDataType)
            //{
            //    case GrantAttributeDataType.Date:
            //        if (!(value is DateTime))
            //        {
            //            result.AddError(DataTypeMismatch);
            //        }
            //        break;

            //    case GrantAttributeDataType.Number:
            //        if (!(value is int || value is decimal || value is double || value is float))
            //        {
            //            result.AddError(DataTypeMismatch);
            //        }
            //        break;

            //    case GrantAttributeDataType.Text:
            //        if (!(value is string))
            //        {
            //            result.AddError(DataTypeMismatch);
            //        }
            //        break;

            //    default:
            //        result.AddError(DataTypeMismatch);
            //        return result;
            //}

            return result;
        }

    }
}
