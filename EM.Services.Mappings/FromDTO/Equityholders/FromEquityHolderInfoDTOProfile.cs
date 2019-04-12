using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// EquityholderDTO to Equityholder
    /// </summary>
    public class FromEquityHolderInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderInfoDTO, EquityHolderInfo>().IgnoreAllNonExisting();
        }
    }
}