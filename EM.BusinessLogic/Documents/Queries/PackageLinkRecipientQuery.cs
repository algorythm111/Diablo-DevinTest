using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PackageLinkRecipientQuery<T>
    {
        public int Id { get; set; }
        public T LinkedItemQuery { get; set; }
    }
}
