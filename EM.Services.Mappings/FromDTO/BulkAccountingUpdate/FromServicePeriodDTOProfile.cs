using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    public class FromServicePeriodDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CreateServicePeriodDTO, CreateServicePeriod>()
                  .ForMember(dest => dest.UnamortizedExpense, opt =>
                        opt.MapFrom(src => src.UnamortizedExpense.HasValue ? (src.UnamortizedExpense.Value ? "Y" : "N") : null)
                  );
        }
    }
}
