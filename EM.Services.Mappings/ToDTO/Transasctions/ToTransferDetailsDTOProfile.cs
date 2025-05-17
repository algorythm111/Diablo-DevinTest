using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    internal class ToTransferDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferDetails, TransferDetailsDTO>();
        }
    }
}
