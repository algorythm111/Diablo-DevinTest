using AutoMapper;
using EM.BusinessLogic.PourOver;
using EM.DTO.PourOver;

namespace EM.Services.Mappings.ToDTO.PourOver
{
    public class ToPourOverGetDto : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<PourOverResult, PourOverGetDto>();
        }
    }
}
