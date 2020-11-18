using EM.BusinessLogic.Plans.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions.Queries
{
    public class SeedCapitalIssuanceQuery
    {
        public int Id { get; set; }
        public string SecurityName { get; set; }
        public DateTime IssueDate { get; set; }
        public string ConversionSecurityName { get; set; }
        public string DebtIdNumber { get; set; }
        public decimal DebtIssued { get; set; }
        public string GrantPackageCode { get; set; }
        public GrantActionSetup GrantActionSetup { get; set; }
    }
}
