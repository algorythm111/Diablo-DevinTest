using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// SecurityIssue to SecurityIssueDTO
    /// </summary>
    public class ToSeedCapitalSecurityTransactionWithOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalSecurityTransactionWithOptions, SeedCapitalSecurityTransactionWithOptionsDTO>();
        }
    }
}