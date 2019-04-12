using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// ExercisePaymentShareElectionConfiguration to ExercisePaymentShareElectionConfigurationDTO
    /// </summary>
    public class ToExercisePaymentShareElectionConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ExercisePaymentShareElectionConfiguration, ExercisePaymentShareElectionConfigurationDTO>();
        }
    }
}