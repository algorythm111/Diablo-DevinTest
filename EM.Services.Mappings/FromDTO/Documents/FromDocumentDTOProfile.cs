using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents
{
    public class FromDocumentDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<DocumentDTO, Document>().IgnoreAllNonExisting();
        }
    }
}
