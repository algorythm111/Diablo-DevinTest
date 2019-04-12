using System;
using EM.DTO.Securities;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPActivationDTO
    {
        public List<ESPPActivationResultDTO> Result { get; set; }
        public List<ESPPActivationRefundDTO> Refund { get; set; }
    }
}
