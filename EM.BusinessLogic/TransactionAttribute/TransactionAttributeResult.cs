using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.TransactionAttribute
{
    public class TransactionAttributeResult : TransactionAttributeBase
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
        public bool? AttributeValueExist { get; set; }
    }
}
