using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override.ServicePeriodOverides;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// Define automapper profile for ServicePeriodGet to ServicePeriodGetDTO
    /// </summary>
    public class ToServicePeriodGetDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriodGet, ServicePeriodGetDTO>()
                .ForMember(dest => dest.UnamortizedExpense, opt =>
                {
                    opt.PreCondition(c => !string.IsNullOrWhiteSpace(c.UnamortizedExpense));
                    opt.MapFrom(src => src.UnamortizedExpense.ToUpper().Equals("Y"));
                })
                .ForMember(dest => dest.Metric, opt =>
                {
                    opt.PreCondition(c => c.MetricNumber.HasValue && !string.IsNullOrWhiteSpace(c.MetricName));
                    opt.MapFrom(src => $"{src.MetricNumber} - {src.MetricName}");
                });
        }
    }
}
