using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate
{
    /// <summary>
    /// ServicePeriodUpdateDTO to ServicePeriodUpdate
    /// </summary>
    public class FromServicePeriodUpdateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriodUpdateDTO, ServicePeriodUpdate>()
                  .ForMember(dest => dest.UnamortizedExpense, opt =>
                        opt.MapFrom(src => src.UnamortizedExpense.HasValue ? (src.UnamortizedExpense.Value ? "Y" : "N") : null)
                  );
        }
    }
}
