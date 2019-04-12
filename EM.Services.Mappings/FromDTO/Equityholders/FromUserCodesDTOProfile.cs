using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// UserCodesDTO to UserCodes
    /// </summary>
    public class FromUserCodesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<UserCodesDTO, UserCodes>();
        }
    }
}