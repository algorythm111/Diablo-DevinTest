using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{    /// <summary>
     /// ESPP Election source to string
     /// </summary>
    public class ToESPPElectionSourceEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ElectionSource, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}