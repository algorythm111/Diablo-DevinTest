using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    class ToEquityHolderGroupDTOProfile : Profile
    {
        public ToEquityHolderGroupDTOProfile()
        {
            Mapper.CreateMap<EquityHolderGroup, EquityHolderGroupDTO>();
        }
    }
}
