using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents
{
    public class FromDocumentDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DocumentDTO, Document>().IgnoreAllNonExisting();
        }
    }
}
