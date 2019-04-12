using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// SecurityTransferDTO to SecurityTransfer
    /// </summary>
    public class FromSecurityTransferDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityTransferDTO, SecurityTransfer>();
        }
    }
}