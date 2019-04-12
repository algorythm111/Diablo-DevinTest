using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<IssueStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}