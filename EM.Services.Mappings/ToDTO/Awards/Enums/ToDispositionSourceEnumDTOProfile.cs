using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// DispositionSource to string
    /// </summary>
    public class ToDispositionSourceEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DispositionSource, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}