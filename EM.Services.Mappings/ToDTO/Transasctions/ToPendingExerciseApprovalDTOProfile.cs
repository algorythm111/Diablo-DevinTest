using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PendingExerciseApproval, PendingExerciseApprovalDTO>();
        }
    }
}