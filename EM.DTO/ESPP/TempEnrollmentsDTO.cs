using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.ESPP
{
    public class TempEnrollmentsDTO
    {
        public string Id { get; set; }
        public string EnrollmentId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string Displayname { get; set; }
        public DateTime AsofDate { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Status)]
        public string Status { get; set; }
        public DateTime EnrollmentElectionDate { get; set; }
        public string EnrollmentPayrollElection { get; set; }
        public DateTime LastElectionDate { get; set; }
        public string LastPayrollElection { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityholderCode { get; set; }
        public string ContributionStatus { get; set; }
        public string PayrollSiteId { get; set; }
        public string EnrollmentPayrollElectionCurrency { get; set; }
        public string LastPayrollElectionCurrency { get; set; }
    }
}
