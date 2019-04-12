using EM.DTO.Companies;
using EM.DTO.Equityholders;
using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPDataDTO
    {
        public CompanyExtendedShallowDTO CompanyExtended { get; set; }
        public List<ESPPEligibilityShallowDTO> Eligibilities { get; set; }
        public List<ESPPDispositionShallowDTO> Dispositions { get; set; }
        public List<ESPPEmployeeEnrollmentShallowDTO> EmployeeEnrollments { get; set; }
        public List<ESPPEmployeeTransactionShallowDTO> EmployeeTransactions { get; set; }
        public List<ESPPEnrollmentPeriodsDTO> EnrollmentPeriods { get; set; }
        public List<EquityHolderDataShallowDTO> EquityHolderData { get; set; }
        public int? EquityHolderId { get; set; }
        public List<EquityHolderShallowDTO> EquityHolders { get; set; }
        public List<ESPPEquityholderPayrollDataShallowDTO> EquityHolderPayrollData { get; set; }
        public List<ESPPOfferingPeriodShallowDTO> OfferingPeriods { get; set; }
        public List<ESPPPayrollElectionHistoryShallowDTO> PayrollElectionHistory { get; set; }
        public List<ESPPPlanShallowDTO> Plans { get; set; }
        public List<ESPPPurchasePeriodShallowDTO> PurchasePeriods { get; set; }
        public List<ESPPPurchaseShallowDTO> Purchases { get; set; }
    }
}
