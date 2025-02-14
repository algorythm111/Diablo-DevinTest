using AutoMapper;
using EM.DTO.Connectors;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.CustomImport;
using EM.Services.Mappings.FromDTO.CustomImports;
namespace EM.Services.Mappings.ToDTO.CustomImports
{
    /// <summary>
    /// CustomImportLayout to CustomImportLayoutDTO
    /// </summary>
    public class ToCustomImportLayoutDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CustomImportLayout, CustomImportLayoutDTO>()
                .ForMember(dest => dest.ActionType, src => src.ResolveUsing(x => ReverseCustomImportMapping.MapActionType(x.ActionType)));
            Mapper.CreateMap<CustomImportLayoutColumn, CustomImportLayoutColumnDTO>();
        }
    }
}
