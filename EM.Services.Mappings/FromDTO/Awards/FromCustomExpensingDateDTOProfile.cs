using AutoMapper;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// CustomExpensingDateDTO to CustomExpensingDates
    /// </summary>
    public class FromCustomExpensingDateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CustomExpensingDateDTO, CustomExpensingDates>();
        }
    }
}