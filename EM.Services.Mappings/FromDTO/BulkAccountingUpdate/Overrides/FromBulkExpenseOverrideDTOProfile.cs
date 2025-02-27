using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    /// <summary>
    /// BulkExpenseOverrideDTO to BulkExpenseOverride
    /// </summary>
    public class FromBulkExpenseOverrideDTOProfile:Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkExpenseOverrideDTO, BulkExpenseOverride>();
        }

    }
}
