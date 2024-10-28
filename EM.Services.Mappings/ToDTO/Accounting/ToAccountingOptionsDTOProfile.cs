using AutoMapper;
using EM.BusinessLogic.Accounting;
using EM.DTO.Accounting;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// AccountingOptions DTO to AccountingOptions
    /// </summary>
    public class ToAccountingOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AccountingOptions, AccountingOptionsDTO>();
        }
    }
}