using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.TransactionAttribute;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.TransactionAttribute.Enums;
using EM.Entities.TransactionAttribute;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class TransactionAttributeMappingRepository : SessionInfoRepository, ITransactionAttributeMappingRepository
    {
        public TransactionAttributeMappingRepository(IOracleContext dbContext) : base(dbContext)
        {

        }   
    public List<TransactionAttributeMapping> GetOptionExerciseTransactionAttributeMappings(decimal transactionId, int companyId)
        {
            var result = context.EMS_TRANSACTION_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(ta => ta.Disable == "N" && ta.CompanyId == companyId)
                .Select(x => new TransactionAttributeMapping
                {
                    Id = x.Id,
                    Name = x.AttributeName,
                    Description = x.Description,
                    DisplayOrder = x.DisplayOrder,
                    DataTypeId = (TransactionAttributeDataType)x.TransactionAttributeDataTypeId,
                    TransactionId = x.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES
                        .Where(mapping => mapping.ExerciseId == transactionId)
                        .Select(mapping => mapping.ExerciseId)
                        .FirstOrDefault(),
                    Value = x.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES
                        .Where(mapping => mapping.ExerciseId == transactionId)
                        .Select(mapping => mapping.TransactionAttributeValue)
                        .FirstOrDefault()
                })
                .OrderBy(mapping => mapping.DisplayOrder)
                .ToList();

            return result;
        }

        public List<TransactionAttributeMapping> GetRsEventTransactionAttributeMappings(decimal transactionId, int companyId)
        {
            var result = context.EMS_TRANSACTION_ATTRIBUTE
                .AsNoTracking()
                .AsExpandable()
                .Where(ta => ta.Disable == "N" && ta.CompanyId == companyId)
                .Select(x => new TransactionAttributeMapping
                {
                    Id = x.Id,
                    Name = x.AttributeName,
                    Description = x.Description,
                    DisplayOrder = x.DisplayOrder,
                    DataTypeId = (TransactionAttributeDataType)x.TransactionAttributeDataTypeId,
                    TransactionId = (long)x.EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS
                        .Where(mapping => mapping.RsTaxableEventId == transactionId)
                        .Select(mapping => mapping.RsTaxableEventId)
                        .FirstOrDefault(),
                    Value = x.EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS
                        .Where(mapping => mapping.RsTaxableEventId == transactionId)
                        .Select(mapping => mapping.TransactionAttributeValue)
                        .FirstOrDefault()
                })
                .OrderBy(mapping => mapping.DisplayOrder)
                .ToList();

            return result;
        }

        public void SaveTransactionAttributeOptionExerciseMappings(List<TransactionAttributeMapping> transactionAttributeMappings, int companyId, int userId)
        {
           foreach(var ta in transactionAttributeMappings)
           {
                var entity = context.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES
                    .Where(x => x.ExerciseId == ta.TransactionId && x.TransactionAttributeId == ta.Id)
                    .FirstOrDefault();

                if (entity != null && string.IsNullOrWhiteSpace(ta.Value))
                {                     
                    context.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES.Remove(entity);
                    continue;
                }

                if (entity == null && !string.IsNullOrWhiteSpace(ta.Value))
                {
                    entity = new EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE
                    {
                        CompanyId = companyId,
                        ExerciseId = (long)ta.TransactionId,
                        TransactionAttributeId = ta.Id
                    };
                    context.EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES.Add(entity);
                }

                if (entity != null)
                {
                    entity.Source = "USER";
                    entity.TransactionAttributeValue = ta.Value;
                    entity.LastModDateTime = DateTime.Now;
                    entity.LastModUserId = userId;
                }
           }

           context.SaveChanges();
        }

        public void SaveTransactionAttributeRsEventMappings(List<TransactionAttributeMapping> transactionAttributeMappings, int companyId, int userId)
        {
            foreach (var ta in transactionAttributeMappings)
            {
                var entity = context.EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS
                    .Where(x => x.RsTaxableEventId == ta.TransactionId && x.TransactionAttributeId == ta.Id)
                    .FirstOrDefault();
                
                if(entity != null && string.IsNullOrWhiteSpace(ta.Value))
                {
                    context.EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS.Remove(entity);
                    continue;
                }

                if (entity == null && !string.IsNullOrWhiteSpace(ta.Value))
                {
                    entity = new EMS_TRANSACTION_ATTRIBUTE_RS_EVENT
                    {
                        CompanyId = companyId,
                        RsTaxableEventId = (long)ta.TransactionId,
                        TransactionAttributeId = ta.Id
                    };
                    context.EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS.Add(entity);
                }

                if (entity != null)
                {
                    entity.Source = "USER";
                    entity.TransactionAttributeValue = ta.Value;
                    entity.LastModDateTime = DateTime.Now;
                    entity.LastModUserId = userId;
                }
            }

            context.SaveChanges();
        }
    }
}
