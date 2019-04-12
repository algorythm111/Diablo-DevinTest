using AutoMapper;
using EM.BusinessLogic.Workflow;
using EM.DTO.Workflow;

namespace EM.Services.Mappings.ToDTO.Workflow
{
    /// <summary>
    /// ImportData to ImportDataDTO
    /// </summary>
    public class ToImportDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ImportData, ImportDataDTO>();
        }
    }
}