using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    class ToEquityHolderGroupMemberDTOProfile : Profile
    {
        public ToEquityHolderGroupMemberDTOProfile()
        {
            Mapper.CreateMap<EquityHolderGroupMember, EquityHolderGroupMemberDTO>();
        }
    }
}
