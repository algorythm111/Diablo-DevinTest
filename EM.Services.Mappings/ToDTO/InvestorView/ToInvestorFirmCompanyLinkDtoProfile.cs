using AutoMapper;
using EM.BusinessLogic.InvestorView;
using EM.DTO.InvestorView;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.InvestorView
{
    public class ToInvestorFirmCompanyLinkDtoProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InvestorFirmCompanyLink, InvestorFirmCompanyLinkDto>();
        }
    }
}