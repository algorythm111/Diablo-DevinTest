using System.Collections.Generic;
using EM.DTO.LongShares;

namespace EM.BusinessLogic.LongShares
{
    public class LongShareOrdersApiResponse
    {
        public IEnumerable<LongShareOrderDto> Orders { get; set; }
        public LongSharesOrderSettingsDto OrderSettings { get; set; }
    }
}