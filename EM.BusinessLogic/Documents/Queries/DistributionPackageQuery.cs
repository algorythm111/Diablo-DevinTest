using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DistributionPackageQuery : DocumentPackageQuery
    {
        public DateTimeOffset? EffectiveDate { get; set; }
        public bool? PublicToParticipantPortal { get; set; }
    }
}
