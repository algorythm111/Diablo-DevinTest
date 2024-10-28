using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Services.Mappings.FromDTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// SecurityDTO to Security
    /// </summary>
    public class FromSecurityTransactionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecurityTransactionDTO, SecurityTransaction>()
                .ForMember(dest => dest.IssueStatus, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapIssueStatus(x.IssueStatus)))
                .ForMember(dest => dest.IssueType, src => src.ResolveUsing(x => ReverseSecurityEnumMapping.MapIssueType(x.IssueType)))
                .IgnoreAllNonExisting();
        }
    }
}