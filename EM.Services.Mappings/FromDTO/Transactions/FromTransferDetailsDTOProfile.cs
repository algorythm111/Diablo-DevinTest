using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;


namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// TransferDetailsDTO to TransferDetails
    /// </summary>
    public class FromTransferDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferDetailsDTO, TransferDetails>();
        }
    }
}
