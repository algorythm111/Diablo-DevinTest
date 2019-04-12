using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// From TempEnrollmentsDTO to TempEnrollments
    /// </summary>
    public class FromESPPTempEnrollmentsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TempEnrollmentsDTO, TempEnrollments>();
        }
    }
}