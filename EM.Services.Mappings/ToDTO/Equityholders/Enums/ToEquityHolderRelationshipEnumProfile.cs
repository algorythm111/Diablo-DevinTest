using AutoMapper;
using EM.BusinessLogic.Equityholders.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders.Enums
{
    /// <summary>
    /// EquityHolderRelationship to string
    /// </summary>
    public class ToEquityHolderRelationshipEnumProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderRelationship, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}