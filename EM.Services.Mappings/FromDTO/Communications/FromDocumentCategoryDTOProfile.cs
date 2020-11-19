using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Communications
{
    /// <summary>
    /// 
    /// </summary>
    public class FromDocumentCategoryDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DocumentCategoryDTO, DocumentCategory>();
        }
    }
}