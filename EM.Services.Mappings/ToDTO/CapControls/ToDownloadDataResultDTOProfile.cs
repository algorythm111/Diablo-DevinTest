using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    /// <summary>
    /// SharesNotSent Value DTO Profile
    /// </summary>
    public class ToDownloadDataResultDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<DownloadDataResult, DownloadDataResultDTO>()
                .IgnoreAllNonExisting();
        }
    }
}