using System;
using System.Collections.Generic;

namespace EM.DTO.Securities
{
    public class NewSeedCapitalPaymentsDto
    {
        public int       CompanyId                       { get; set; }
        public List<int> IssuanceIds                     { get; set; }
        public decimal   PartialInterestFixedAmount      { get; set; }
        public decimal   PartialInterestPercentageAmount { get; set; }
        public bool      PayCurrentInterestAccrued       { get; set; }
        public DateTime  PaymentDate                     { get; set; }
        public bool      PayPartialInterestAccrued       { get; set; }
    }
}