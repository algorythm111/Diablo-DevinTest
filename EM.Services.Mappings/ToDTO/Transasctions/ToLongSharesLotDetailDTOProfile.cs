using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// LongSharesLotDetail to LongSharesLotDetailDTO
    /// </summary>
    public class ToLongSharesLotDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesLotDetail, LongSharesLotDetailDTO>();
        }
    }
}