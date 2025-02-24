using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride;

namespace EM.Services.Mappings.FromDTO.BulkAccountingUpdate.Overrides
{
    /// <summary>
    /// BulkExpenseOverrideDeleteDTO to BulkExpenseOverrideDelete
    /// </summary>
    public class FromBulkExpenseOverrideDeleteDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BulkExpenseOverrideDeleteDTO, BulkExpenseOverrideDelete>();
        }
    }
}
