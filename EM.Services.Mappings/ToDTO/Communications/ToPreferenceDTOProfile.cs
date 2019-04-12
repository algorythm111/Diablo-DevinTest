using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// Preference to PreferenceDTO
    /// </summary>
    public class ToPreferenceDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<Preference, PreferenceDTO>();
        }
    }
}