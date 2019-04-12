using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class PreferredOwnershipData
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }

        public string ExternalInvestorKey
        {
            get { return EquityHolderId.ToString(); }
        }
        public int? EquityHolderId { get; set; }
        public string SecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public DateTime IssueDate { get; set; }

        public decimal SharesIssued
        {
            get { return (decimal) NumberOfShares; }
        }
        public int NumberOfShares { get; set; }
        public string Status { get; set; }
        public DateTime? CancelDate { get; set; }
        public string LegalName { get; set; }
        public string CertificateNumber { get; set; }
        public int? PreviousOwnershipKey { get; set; }
        public string ExerciseReleaseId { get; set; }
    }
}
