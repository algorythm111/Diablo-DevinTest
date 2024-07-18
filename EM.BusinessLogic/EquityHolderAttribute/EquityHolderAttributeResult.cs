using System;

namespace EM.BusinessLogic.EquityHolderAttribute
{
    public class EquityHolderAttributeResult : EquityHolderAttributeBase
    {
        public long Id { get; set; }
        public decimal CompanyId { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
    }
}
