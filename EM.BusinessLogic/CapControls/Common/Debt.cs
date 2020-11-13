using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.BusinessLogic.CapControls.Common
{
    public class Debt
    {
        public short Period { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Balance { get; set; }
        public decimal Payment { get; set; }
        public decimal Interest { get; set; }
        public decimal CumInterest { get; set; }
        public decimal InterestRate { get; set; }
        public Debt(short period, DateTime paymentDate, decimal balance, decimal payment, decimal interest, decimal cumInterest, decimal interestRate)
        {
            Period = period;
            PaymentDate = paymentDate;
            Balance = balance;
            Payment = payment;
            Interest = interest;
            CumInterest = cumInterest;
            InterestRate = interestRate;

            if (Balance < 0)
                Balance = 0;
        }
    }
}
