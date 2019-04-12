using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.InboundLogistics;

namespace EM.BusinessLogic.CapControls
{
    public class CommonOwnershipData
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalInvestorKey
        {
            get { return EquityHolderId.ToString(); }
        }
        public decimal EquityHolderId { get; set; }
        public string SecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public int NumberOfShares { get; set; }
        public DateTime? IssueDate { get; set; }
        public string CertificateNumber { get; set; }
        public string LegalName { get; set; }
        public int? PreviousOwnershipKey { get; set; }
        public string ExerciseReleaseId { get; set; }
        public string Status { get; set; }
        public DateTime? CancelDate { get; set; }
    }
}
