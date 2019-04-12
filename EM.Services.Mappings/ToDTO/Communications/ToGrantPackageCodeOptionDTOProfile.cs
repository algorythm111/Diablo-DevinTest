using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackageCodeOption to GrantPackageCodeOptionDTO
    /// </summary>
    public class ToGrantPackageCodeOptionDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageCodeOption, GrantPackageCodeOptionDTO>();
        }
    }
}