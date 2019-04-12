using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// 
    /// </summary>
    /// <summary>
    /// FixOrder to FixOrderDTO
    /// </summary>
    public class ToFixOrderDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FixOrder, FixOrderDTO>();
        }
    }
}