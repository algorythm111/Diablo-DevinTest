using AutoMapper;
using EM.BusinessLogic.LongShares;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongSharesDetailPptDtoProfile : Profile
    {

        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesLotDetail, LongSharesDetailPptDto>();
        }
    }
}
