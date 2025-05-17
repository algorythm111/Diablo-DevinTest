using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ChildTransferDetailsDTO to ChildTransferDetails
    /// </summary>
    public class FromChildTransferDetailsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ChildTransferDetailsDTO, ChildTransferDetails>();
        }
    }
}

