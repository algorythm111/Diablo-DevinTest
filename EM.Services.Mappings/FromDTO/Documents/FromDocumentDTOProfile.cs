using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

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
