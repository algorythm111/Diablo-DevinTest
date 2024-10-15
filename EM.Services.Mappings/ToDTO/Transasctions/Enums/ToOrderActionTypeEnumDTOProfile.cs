using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions.Enums
{
    /// <summary>
    /// OrderActionType to string
    /// </summary>
    public class ToOrderActionTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OrderActionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}