using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Communications
{
    public class DocumentMergeFields
    {
        public int DocumentMergeFieldsId { get; set; }
        public int DocumentMergeId { get; set; }
        public string MergeFieldDisplayName { get; set; }
        public string MergeFieldSQLName { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
    }
}
