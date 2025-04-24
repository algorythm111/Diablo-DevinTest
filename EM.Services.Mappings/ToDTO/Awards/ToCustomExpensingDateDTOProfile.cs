using AutoMapper;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// CustomExpensingDates to CustomExpensingDateDTO
    /// </summary>
    public class ToCustomExpensingDateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CustomExpensingDates, CustomExpensingDateDTO>();
        }
    }
}