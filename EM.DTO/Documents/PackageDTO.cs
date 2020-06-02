using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class PackageDTO : PackageBaseDTO
    {
        public string Status { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalReleased { get; set; }
        public string LinkedType { get; set; }
        public int TemplateDocumentCounts { get; set; }
        public int TotalErrors { get; set; }
    }
}
