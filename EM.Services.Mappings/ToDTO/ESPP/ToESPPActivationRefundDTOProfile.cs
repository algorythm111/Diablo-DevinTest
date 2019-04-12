using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPActivationRefund to ESPPActivationRefundDTO
    /// </summary>
    public class ToESPPActivationRefundDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPActivationRefund, ESPPActivationRefundDTO>();
        }
    }
}