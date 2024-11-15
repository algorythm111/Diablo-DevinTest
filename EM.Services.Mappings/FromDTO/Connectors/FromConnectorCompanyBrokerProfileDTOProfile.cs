using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Services.Mappings.FromDTO.Taxes;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// ConnectorCompanyBrokerProfileDTO to ConnectorCompanyBrokerProfile
    /// </summary>
    public class FromConnectorCompanyBrokerProfileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorCompanyBrokerProfileDTO, ConnectorCompanyProfile>()
                .ForMember(dest => dest.TaxLookupLocation, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxAddressApplication(x.TaxLookupLocation)))
                .IgnoreAllNonExisting();
        }
    }
}