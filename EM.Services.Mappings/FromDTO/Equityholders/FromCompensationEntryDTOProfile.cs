using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// CompensationEntryDTO to CompensationEntry
    /// </summary>
    public class FromCompensationEntryDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompensationEntryDTO, CompensationEntry>().IgnoreAllNonExisting();
        }
    }
}