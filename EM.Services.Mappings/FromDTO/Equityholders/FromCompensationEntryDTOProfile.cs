using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<CompensationEntryDTO, CompensationEntry>().IgnoreAllNonExisting();
        }
    }
}