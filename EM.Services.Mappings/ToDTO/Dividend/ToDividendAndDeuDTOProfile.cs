
using AutoMapper;
using EM.DTO.Dividend;

namespace EM.Services.Mappings.ToDTO.Dividend
{
    public class ToDividendAndDeuDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<BusinessLogic.Dividends.DividendAndDeu, DividendAndDeuDTO>();
        }
    }
}
