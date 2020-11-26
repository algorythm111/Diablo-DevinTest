using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackageCodeOption to GrantPackageCodeOptionDTO
    /// </summary>
    public class ToGrantPackageCodeOptionDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageCodeOption, GrantPackageCodeOptionDTO>();
        }
    }
}