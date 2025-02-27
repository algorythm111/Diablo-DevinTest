using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// BulkExpenseOverride to BulkExpenseOverrideDTO
    /// </summary>
    public class ToBulkExpenseOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkExpenseOverride, BulkExpenseOverrideDTO>();
        }
    }
}