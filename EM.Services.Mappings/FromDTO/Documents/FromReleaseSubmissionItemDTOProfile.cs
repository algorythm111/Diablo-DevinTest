using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents
{
    /// <summary>
    /// <see cref="ReleaseSubmissionItemDTO"/> to <see cref="ReleaseSubmissionItem"/>
    /// </summary>
    public class FromReleaseSubmissionItemDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReleaseSubmissionItemDTO, ReleaseSubmissionItem>();
        }
    }
}
