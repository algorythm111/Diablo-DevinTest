using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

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
        protected override void Configure()
        {
            Mapper.CreateMap<CompensationEntry, CompensationEntryDTO>();
        }
    }
}