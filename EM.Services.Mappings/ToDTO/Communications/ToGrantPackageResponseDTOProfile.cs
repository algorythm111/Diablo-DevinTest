using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackageResponse to GrantPackageResponseDTO
    /// </summary>
    public class ToGrantPackageResponseDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageResponse, GrantPackageResponseDTO>();
        }
    }
}