using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ProposedSeries"/> to <see cref="ProposedSeriesDTO"/> 
    /// </summary>
    public class ToProposedSeriesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProposedSeries, ProposedSeriesDTO>();
        }
    }
}
