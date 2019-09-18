using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// CreateLotRequestDTO to CreateLotRequest
    /// </summary>
    public class FromCreateLotRequestDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CreateLotRequestDTO, CreateLotRequest>();
        }
    }
}
