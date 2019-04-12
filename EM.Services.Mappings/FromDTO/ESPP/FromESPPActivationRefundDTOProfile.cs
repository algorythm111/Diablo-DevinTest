using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// From ESPPActivationRefundDTO to ESPPActivationRefund
    /// </summary>
    public class FromESPPActivationRefundDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPActivationRefundDTO, ESPPActivationRefund>();
        }
    }
}