using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class DocumentPackageQuery
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Description { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public string Name { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalErrors { get; set; }
        public int TotalReleased { get; set; }
        public int TotalEnvelopes { get; set; }
        public int TotalVoided { get; set; }
        public RecipientDynamicType? LinkedType { get; set; }
        public PackageType PackageType { get;  set; }
        public DateTimeOffset? EffectiveDate { get; set; }
    }
}
