using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Factories.Models
{
    public class PackageDtoQuery
    {
        public int CompanyId { get; set; }
        public string Description { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public string Name { get; set; }
        public PackageType PackageType { get; set; }
        public PackageStatus Status { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalErrors { get; set; }
        public int TotalReleased { get; set; }
        public RecipientDynamicType? LinkType { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public int TotalEnvelopeCount { get; set; }
        public bool? PublicToParticipantPortal { get; set; }
        public decimal Id { get; set; }
    }
}
