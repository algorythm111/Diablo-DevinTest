using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    public class FromCustomAttributeFilterDTO: Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CustomAttributeFilterDTO, CustomAttributeFilter>();
        }
    }
}
