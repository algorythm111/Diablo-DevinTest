using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.GrantAttribute
{
    public class GrantAttributeResult : GrantAttributeBase
    {
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public decimal DisplayOrder { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModifiedUserId { get; set; }
        public List<GrantAttributeListValueResult> ListOfValues { get; set;}
    }
}
