using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using System.Collections.Generic;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPData
    {
        public CompanyExtendedShallow CompanyExtended { get; set; }
        public List<ESPPDispositionShallow> Dispositions { get; set; }
        public List<ESPPEligibilityShallow> Eligibilities { get; set; }
        public List<ESPPEmployeeEnrollmentShallow> EmployeeEnrollments { get; set; }
        public List<ESPPEmployeeTransactionShallow> EmployeeTransactions { get; set; }
        public List<ESPPEnrollmentPeriod> EnrollmentPeriods { get; set; }
        public List<EquityHolderDataShallow> EquityHolderData { get; set; }
        public int? EquityHolderId { get; set; }
        public List<ESPPEquityholderPayrollDataShallow> EquityHolderPayrollData { get; set; }
        public List<ESPPOfferingPeriodShallow> OfferingPeriods { get; set; }
        public List<ESPPPayrollElectionHistoryShallow> PayrollElectionHistory { get; set; }
        public List<ESPPPlanShallow> Plans { get; set; }
        public List<ESPPPurchasePeriodShallow> PurchasePeriods { get; set; }
        public List<ESPPPurchaseShallow> Purchases { get; set; }

        public ESPPData()
        {
            CompanyExtended = null;
            Dispositions = new List<ESPPDispositionShallow>();
            Eligibilities = new List<ESPPEligibilityShallow>();
            EmployeeEnrollments = new List<ESPPEmployeeEnrollmentShallow>();
            EmployeeTransactions = new List<ESPPEmployeeTransactionShallow>();
            EnrollmentPeriods = new List<ESPPEnrollmentPeriod>();
            EquityHolderData = new List<EquityHolderDataShallow>();
            EquityHolderId = null;
            EquityHolderPayrollData = new List<ESPPEquityholderPayrollDataShallow>();
            OfferingPeriods = new List<ESPPOfferingPeriodShallow>();
            PayrollElectionHistory = new List<ESPPPayrollElectionHistoryShallow>();
            Plans = new List<ESPPPlanShallow>();
            PurchasePeriods = new List<ESPPPurchasePeriodShallow>();
            Purchases = new List<ESPPPurchaseShallow>();
        }
    }
}
