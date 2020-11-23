using AutoMapper;
using EM.BusinessLogic.SchemaProperties;
using EM.DTO.SchemaProperties;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.SchemaProperties
{
    /// <summary>
    /// Schema Property DTO Profile
    /// </summary>
    public class ToSchemaPropertyDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SchemaProperty, SchemaPropertyDTO>()
                .IgnoreAllNonExisting();
        }
    }
}