using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// AwardTempData to AwardTempDataDTO
    /// </summary>
    public class ToAwardTempDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempData, AwardTempDataDTO>();
        }
    }
}