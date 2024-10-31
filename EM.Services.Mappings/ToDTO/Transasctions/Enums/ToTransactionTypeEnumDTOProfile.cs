using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions.Enums
{
    /// <summary>
    /// TransactionType to string
    /// </summary>
    public class ToTransactionTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TransactionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}