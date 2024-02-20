using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Companies
{
    public class CompanyRule
    {
        public string RuleId { get; set; }
        public string CompanyId { get; set; }
        public string AgeRangeFrom { get; set; }
        public string AgeRangeTo { get; set; }
        public string YearsOfServiceFrom { get; set; }
        public string YearsOfServiceTo { get; set; }
        public string GrantHoldingPeriodFrom { get; set; }
        public string GrantHoldingPeriodTo { get; set; }
        public bool ApplyToFRRE { get; set; }
        public bool ApplyToTaxFicaRE { get; set; }
    }
}
