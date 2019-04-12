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
    [Table("ESPP_EMPLOYEE_DATA")]
    public partial class ESPP_EMPLOYEE_DATA
    {
        [Key]
        public decimal EQUITYHOLDERID { get; set; }

        [StringLength(50)]
        public string ACCOUNTNUMBER { get; set; }

        [StringLength(150)]
        public string REGISTRATIONNAME { get; set; }

        [StringLength(1)]
        public string ISSUANCETYPECODE { get; set; }

        public DateTime? TERMINATIONPROCESSDATE { get; set; }

        public decimal? SHARELIMIT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
