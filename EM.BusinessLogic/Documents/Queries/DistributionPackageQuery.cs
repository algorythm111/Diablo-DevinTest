using System;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DistributionPackageQuery : DocumentPackageQuery
    {
        public DateTimeOffset? EffectiveDate { get; set; }
        public bool? PublicToParticipantPortal { get; set; }
    }
}
