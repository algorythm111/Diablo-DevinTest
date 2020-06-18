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
        public decimal Id { get; set; }
        public decimal CompanyId { get; set; }
        public string Description { get; set; }
        public DateTime LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public string Name { get; set; }
        public int TemplateDocumentsCount { get; set; }
        public int TotalCompleted { get; set; }
        public int TotalErrors { get; set; }
        public int TotalReleased { get; set; }
        public int TotalEnvelopes { get; set; }
        public int TotalVoided { get; set; }
        public RecipientDynamicType? LinkedType { get; set; }
    }
}
