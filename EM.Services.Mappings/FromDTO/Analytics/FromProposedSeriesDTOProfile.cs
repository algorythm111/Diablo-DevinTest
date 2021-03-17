using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="ProposedSeriesDTO"/> to <see cref="ProposedSeries"/> 
    /// </summary>
    public class FromProposedSeriesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProposedSeriesDTO, ProposedSeries>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src =>  src.Id.Split('_')[0]));
        }
    }
}
