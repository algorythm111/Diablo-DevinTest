
using AutoMapper;
using EM.DTO.Dividend;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    public class ToDividendAndDeuDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Dividends.DividendAndDeu, DividendAndDeuDTO>();
        }
    }
}
