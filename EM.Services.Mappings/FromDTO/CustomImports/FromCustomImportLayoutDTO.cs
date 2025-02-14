using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.CustomImport;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.CustomImports
{
    /// <summary>
    /// CustomImportLayoutDTO to CustomImportLayout
    /// </summary>
    public class FromCustomImportLayoutDTO : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CustomImportLayoutDTO, CustomImportLayout>().IgnoreAllNonExisting()
                .ForMember(dest => dest.ActionType, src => src.ResolveUsing(x => ReverseCustomImportMapping.MapActionType(x.ActionType)));
            Mapper.CreateMap<CustomImportLayoutColumnDTO, CustomImportLayoutColumn>().IgnoreAllNonExisting();
        }
    }
}
