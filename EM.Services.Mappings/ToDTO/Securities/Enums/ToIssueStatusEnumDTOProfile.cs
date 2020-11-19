using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Securities.Enums
{
    /// <summary>
    /// IssueStatus to string
    /// </summary>
    public class ToIssueStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<IssueStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}