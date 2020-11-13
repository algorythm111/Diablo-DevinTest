using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageRecipientQuery
    {
        public int PackageRecipientId { get; set; }
        public int PackageId { get; set; }
        public RecipientRole RecipientRole { get; set; }
        public RecipientType RecipientType { get; set; }
        public RecipientAuth AuthType { get; set; }
        public int RecipientIndex { get; set; }
        public int SignOrder { get; set; }
    }
}
