using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// CompensationEntry to CompensationEntryDTO
    /// </summary>
    public class ToCompensationEntryDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompensationEntry, CompensationEntryDTO>();
        }
    }
}