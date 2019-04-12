using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;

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
        protected override void Configure()

        {
            Mapper.CreateMap<DocumentCategoryDTO, DocumentCategory>();
        }
    }
}