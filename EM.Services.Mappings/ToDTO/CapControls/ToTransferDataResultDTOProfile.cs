using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    /// <summary>
    /// SharesNotSent Value DTO Profile
    /// </summary>
    public class ToTransferDataResultDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransferDataResult, TransferDataResultDTO>()
                .IgnoreAllNonExisting();
        }
    }
}