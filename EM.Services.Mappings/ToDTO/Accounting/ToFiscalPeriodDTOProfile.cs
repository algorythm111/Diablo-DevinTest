using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// FiscalPeriod to FiscalPeriodDTO
    /// </summary>
    public class ToFiscalPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FiscalPeriod, FiscalPeriodDTO>();
        }
    }
}