using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackage to GrantPackageDTO
    /// </summary>
    public class ToGrantPackageDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackage, GrantPackageDTO>();
        }
    }
}