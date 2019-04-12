using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// EquityHolderCompanyInfo to EquityHolderCompanyInfoDTO
    /// </summary>
    public class ToEquityHolderCompanyInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderCompanyInfo, EquityHolderCompanyInfoDTO>();
        }
    }
}