using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Transactions
{
    public class ProcessOverrideDTO
    {
        public DateTime? OverrideEventDate { get; set; }
        public decimal? OverrideTaxCompensationFmv { get; set; }
        public decimal? OverrideWhtcFmv { get; set; }
        public string OverrideAcctEffectiveDateType { get; set; }
        public DateTime? OverrideAcctEffectiveDate { get; set; }
        public decimal? OverrideRepurchasePrice { get; set; }
    }
}
