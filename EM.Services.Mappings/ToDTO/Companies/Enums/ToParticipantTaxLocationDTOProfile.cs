using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies.Enums
{
    /// <summary>
    /// Participant Tax Location 
    /// </summary>
    public class ToParticipantTaxLocationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantTaxLocation, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}