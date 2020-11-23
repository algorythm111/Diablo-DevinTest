using AutoMapper;
using EM.BusinessLogic.Common;
using EM.DTO.Common;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Common
{
    /// <summary>
    /// Mapping for DateSensitivePrimitive to DateSensitivePrimitiveDTO
    /// </summary>
    public class ToDateSensitivePrimitiveDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DateSensitivePrimitive, DateSensitivePrimitiveDTO>();
        }
    }
}