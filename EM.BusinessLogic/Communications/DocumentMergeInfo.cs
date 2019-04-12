using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Communications
{
    public class DocumentMergeInfo
    {
        public int DocumentMergeId { get; set; }
        public string MergeSQL { get; set; }
        public string BeginMarker { get; set; }
        public string EndMarker { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
    }
}
