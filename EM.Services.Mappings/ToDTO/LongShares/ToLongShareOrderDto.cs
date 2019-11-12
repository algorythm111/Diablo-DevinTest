using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongShareOrderDto : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LongShareOrder, LongShareOrderDto>()
                .AfterMap((order, dto) => {
                              dto.SharesRemainingToBeFilled = order.RequestedShares - order.SharesFilled;
                          });
        }
    }
}