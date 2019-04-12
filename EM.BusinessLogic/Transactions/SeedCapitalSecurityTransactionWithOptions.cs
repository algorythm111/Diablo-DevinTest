using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Validation;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Validation;
using FluentValidation;
using FluentValidation.Results;

namespace EM.BusinessLogic.Transactions
{
    public class SeedCapitalSecurityTransactionWithOptions : SeedCapitalSecurityTransaction
    {
        public string SecurityName { get; set; }
        public string ConversionSecurityName { get; set; }
        public string SecurityHolderCategory { get; set; }
        public string FractionalSharePayoutMethod { get; set; }
        public decimal? TotalConversionAmount { get; set; }
        public decimal? CashResidual { get; set; }
        public decimal? InterestPaid { get; set; }
        public decimal? DebtConverted { get; set; }
    }
}
