using AutoMapper;
using EM.BusinessLogic.Dividends;
using EM.DTO.Dividend;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Dividend
{
    /// <summary>
    /// DividendDTO to Dividend
    /// </summary>
    public class FromDividendTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DividendTransactionDTO, DividendTransaction>();
        }
    }
}