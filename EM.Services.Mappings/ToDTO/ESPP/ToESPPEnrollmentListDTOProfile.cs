using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using AutoMapper;

namespace EM.Services.Mappings.ToDTO.ESPP
{
  /// <summary>
 /// From ESPPEnrollmentList to ESPPEnrollmentListDTO
 /// </summary>
    public class ToESPPEnrollmentListDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEnrollmentList, ESPPEnrollmentListDTO>();
        }
    }
}