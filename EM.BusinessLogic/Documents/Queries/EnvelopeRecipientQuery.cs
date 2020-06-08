using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class EnvelopeRecipientQuery
    {
        public RecipientDynamicType RecipientDynamicType { get; set; }
        public int EquityHolderId { get; set; }
    }
}
