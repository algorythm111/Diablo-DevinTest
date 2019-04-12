using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackageAwardCount to GrantPackageAwardCountDTO
    /// </summary>
    public class ToGrantPackageAwardCountDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageAwardCount, GrantPackageAwardCountDTO>();
        }
    }
}