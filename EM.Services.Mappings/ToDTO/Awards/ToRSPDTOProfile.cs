using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// RSP to RSPDTO
    /// </summary>
    public class ToRSPDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RSP, RSPDTO>().IgnoreAllNonExisting();
        }
    }
}