using System.Collections.Generic;

namespace EM.DTO.EquityHolderAttribute
{
    public class EquityHolderAttributeHistoryUpdateDto
    {
        public IEnumerable<EquityHolderAttributeHistoryValueUpdateDto> Histories { get; set; }
    }
}
