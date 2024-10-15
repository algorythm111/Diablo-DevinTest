using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// PendingExerciseApproval to PendingExerciseApprovalDTO
    /// </summary>
    public class ToPendingExerciseApprovalDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PendingExerciseApproval, PendingExerciseApprovalDTO>();
        }
    }
}