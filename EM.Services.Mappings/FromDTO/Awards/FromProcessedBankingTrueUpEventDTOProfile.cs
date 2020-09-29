using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromProcessedBankingTrueUpEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessedPerformanceTrueUpEventDTO, ProcessedPerformanceTrueUpEvent>().ForMember(dest => dest.AwardType,
                src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)));
        }
    }

}
