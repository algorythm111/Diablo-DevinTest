using AutoMapper;
using EM.BusinessLogic.Common;
using EM.DTO.Common;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// DateSensitivePrimitiveDTO to DateSensitivePrimitive
    /// </summary>
    public class FromDateSensitivePrimitiveDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DateSensitivePrimitiveDTO, DateSensitivePrimitive>().IgnoreAllNonExisting();
        }
    }
}