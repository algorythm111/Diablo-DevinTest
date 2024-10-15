using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities.Enums
{
    /// <summary>
    /// IssueType to string
    /// </summary>
    public class ToIssueTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IssueType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}