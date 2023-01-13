using AutoMapper;
using EM.BusinessLogic.Documents.Queries;
using EM.DTO.Lookup;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// <see cref="LookupRecipientLinkQuery"/> to <see cref="LookupValueDTO"/>
    /// </summary>
    public class ToLookupValueDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LookupRecipientLinkQuery, LookupValueDTO>();
        }
    }
}
