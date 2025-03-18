using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// Define automapper profile for ServicePeriod to ServicePeriodDTO
    /// </summary>
    public class ToServicePeriodDTOProfile : Profile
    {

        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriod, ServicePeriodDTO>()
                .ForMember(dest => dest.UnamortizedExpense, opt =>
                {
                    opt.PreCondition(c => !string.IsNullOrWhiteSpace(c.UnamortizedExpense));
                    opt.MapFrom(src => src.UnamortizedExpense.ToUpper().Equals("Y"));
                });
        }
    }
}
