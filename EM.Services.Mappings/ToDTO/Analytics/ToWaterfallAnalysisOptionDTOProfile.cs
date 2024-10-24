using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="WaterfallAnalysisOptions"/> to <see cref="WaterfallAnalysisOptionsDTO"/>
    /// </summary>
    public class ToWaterfallAnalysisOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<WaterfallAnalysisOptions, WaterfallAnalysisOptionsDTO>();
        }
    }
}