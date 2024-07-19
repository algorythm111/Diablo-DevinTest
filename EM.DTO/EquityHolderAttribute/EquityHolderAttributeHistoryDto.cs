using System;

namespace EM.DTO.EquityHolderAttribute
{
    public class EquityHolderAttributeHistoryDto : EquityHolderAttributeHistoryValueUpdateDto
    {
        public DateTime? AsOfDate { get; set; }
    }
}
