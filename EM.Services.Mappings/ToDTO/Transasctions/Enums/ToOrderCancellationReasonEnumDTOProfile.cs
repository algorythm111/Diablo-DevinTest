using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Transasctions.Enums
{
    /// <summary>
    /// OrderCancellationReason to string
    /// </summary>
    public class ToOrderCancellationReasonEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OrderCancellationReason, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}