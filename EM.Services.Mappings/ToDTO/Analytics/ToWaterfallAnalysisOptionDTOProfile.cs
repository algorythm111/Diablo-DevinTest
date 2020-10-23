using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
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
        protected override void Configure()
        {
            Mapper.CreateMap<WaterfallAnalysisOptions, WaterfallAnalysisOptionsDTO>();
        }
    }
}