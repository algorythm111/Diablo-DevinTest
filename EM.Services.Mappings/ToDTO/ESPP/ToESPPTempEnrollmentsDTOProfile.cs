using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using AutoMapper;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// From TempEnrollments to TempEnrollmentsDTO
    /// </summary>
    public class ToESPPTempEnrollmentsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TempEnrollments, TempEnrollmentsDTO>();
        }
    }
}