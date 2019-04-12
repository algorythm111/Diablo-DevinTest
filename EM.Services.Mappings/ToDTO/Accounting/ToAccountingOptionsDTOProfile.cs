using AutoMapper;
using EM.BusinessLogic.Accounting;
using EM.DTO.Accounting;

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
        protected override void Configure()
        {
            Mapper.CreateMap<AccountingOptions, AccountingOptionsDTO>();
        }
    }
}