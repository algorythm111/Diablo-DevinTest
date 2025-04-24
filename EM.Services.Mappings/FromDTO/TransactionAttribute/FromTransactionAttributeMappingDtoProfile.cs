using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO.TransactionAttribute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.TransactionAttribute
{
    public class FromTransactionAttributeMappingDtoProfile: Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransactionAttributeMappingDto, TransactionAttributeMapping>();
        }
    }
}
