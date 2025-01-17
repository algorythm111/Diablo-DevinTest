using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.CustomImport;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.CustomImports
{
    /// <summary>
    /// CustomImportFileDTO to CustomImportFile
    /// </summary>
    public class FromCustomImportFileDTO : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CustomImportFileDTO, CustomImportFile>().IgnoreAllNonExisting()
                .ForMember(dest => dest.ActionType, src => src.ResolveUsing(x => ReverseCustomImportMapping.MapActionType(x.ActionType)));
        }
    }
}
