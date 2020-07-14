using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DyanamicPackageRecipientQuery : PackageRecipientQuery
    {
        public int PackageRecipientId { get; set; }
        public RecipientDynamicType? LinkedType { get; set; }
    }
}
