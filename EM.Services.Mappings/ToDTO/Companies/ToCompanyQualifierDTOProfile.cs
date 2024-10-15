using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    public class ToCompanyQualifierDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Company, CompanyQualifierDTO>()
                .IgnoreAllNonExisting()
                .ForMember(dest => dest.TickerSymbol, opt => opt.MapFrom(scr => scr.FixSettings.FixTickerSymbol));
        }
    }
}
