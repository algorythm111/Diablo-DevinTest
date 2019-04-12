using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// From ESPPEnrollmentListDTO to ESPPEnrollmentList
    /// </summary>
    public class FromESPPEnrollmentListDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentListDTO, ESPPEnrollmentList>();
        }
    }
}