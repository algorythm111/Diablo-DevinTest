using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExercisePaymentShareElectionConfiguration, ExercisePaymentShareElectionConfigurationDTO>();
        }
    }
}