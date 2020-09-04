using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    public class FromEquityHolderGroupDTOProfile : Profile
    {
        public FromEquityHolderGroupDTOProfile()
        {
            Mapper.CreateMap<EquityHolderGroupDTO, EquityHolderGroup>();
        }
    }
}
