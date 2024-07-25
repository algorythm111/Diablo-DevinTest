using System;

namespace EM.DTO.EquityHolderAttribute
{
    public class EquityHolderAttributeGetDto : EquityHolderAttributeCreateDTO
    {
        public long Id { get; set; }
        public decimal CompanyId { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
