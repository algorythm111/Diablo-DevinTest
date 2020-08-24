using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    public class FromEquityHolderGroupMemberDTOProfile : Profile
    {
        public FromEquityHolderGroupMemberDTOProfile()
        {
            Mapper.CreateMap<EquityHolderGroupMemberDTO, EquityHolderGroupMember>();
        }
    }
}
