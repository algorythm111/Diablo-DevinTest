using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class PackageDTO : PackageBaseDTO
    {
        public int TotalCompleted { get; set; }
        public int TotalReleased { get; set; }
        public RecipientDynamicType? LinkedType { get; set; }
        public int TotalErrors { get; set; }
        public int TotalEnvelopeCount{ get; set; }
    }
}
