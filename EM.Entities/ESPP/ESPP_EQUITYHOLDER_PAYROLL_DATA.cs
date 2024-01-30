using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Equityholders;

namespace EM.Entities.ESPP
{
    [Table("ESPP_EQUITYHOLDER_PAYROLL_DATA")]
    public partial class ESPP_EQUITYHOLDER_PAYROLL_DATA
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime ASOFDATE { get; set; }

        public decimal? ANNUALSALARY { get; set; }

        [StringLength(2)]
        public string PAYPERIODFREQUENCY { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public decimal? PAYROLLDATAID { get; set; }
        [StringLength(3)]
        public string ANNUALSALARYCURRENCY { get; set; }
    }
}
