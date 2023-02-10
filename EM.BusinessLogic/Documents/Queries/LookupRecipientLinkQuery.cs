using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class LookupRecipientLinkQuery : Lookup.Queries.LookupQuery
    {
        public int LinkId { get; set; }
        public int RecipientId { get; set; }
    }
}
