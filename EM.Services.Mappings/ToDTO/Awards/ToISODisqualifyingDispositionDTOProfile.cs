using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Awards;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ISODisqualifyingDisposition to ISODisqualifyingDispositionDTO
    /// </summary>
    public class ToISODisqualifyingDispositionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ISODisqualifyingDisposition, ISODisqualifyingDispositionDTO>();
        }
    }
}