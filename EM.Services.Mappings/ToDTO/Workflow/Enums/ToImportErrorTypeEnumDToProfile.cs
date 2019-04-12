using AutoMapper;
using EM.BusinessLogic.Workflow.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Workflow.Enums
{
    /// <summary>
    /// ImportErrorType to string
    /// </summary>
    public class ToImportErrorTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ImportErrorType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}