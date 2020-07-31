using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Companies
{
    public class EsppColumnsSettings
    {
        //Enrollment
        public bool EMOfferingNumber { get; set; }
        public bool EMOfferingPeriod { get; set; }
        public bool EMPeriod { get; set; }
        public bool EMPeriodStatus { get; set; }
        public bool EMPurchasePeriod { get; set; }
        public bool EMPurchaseDate { get; set; }
        public bool EMStatus { get; set; }
        public bool EMStatusChangeDate { get; set; }
        public bool EMContributionElection { get; set; }
        public bool EMContributionBalanceDate { get; set; }
        public bool EMAction { get; set; }

        //Purchase History

        public bool PHOfferingPeriod { get; set; }
        public bool PHPurchaseDate { get; set; }
        public bool PHContributionsUsed { get; set; }
        public bool PHSharesPurchased { get; set; }
        public bool PHPurchasePrice { get; set; }
        public bool PHAvailableShares { get; set; }
        public bool PHSoldDisposite { get; set; }
        public bool PHEstimatedValue { get; set; }
        public bool PHTotal { get; set; }

        //Holdings
        public bool HDAcquiredDate { get; set; }
        public bool HDAvailableSaleDate { get; set; }
        public bool HDSource { get; set; }
        public bool HDCostBasis { get; set; }
        public bool HDQuantity { get; set; }
        public bool HDTransferred { get; set; }
        public bool HDPendingSale { get; set; }
        public bool HDAvailable { get; set; }
        public bool HDEstimatedGain { get; set; }
        public bool HDEstimatedProceed { get; set; }
    }
}
