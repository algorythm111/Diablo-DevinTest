using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Equityholders
{
    /// <summary>
    /// ?
    /// </summary>
    [Table("EMS_EQUITYHOLDER_ADVISOR")]
    public partial class EMS_EQUITYHOLDER_ADVISOR
    {
        [Key]
        [Column(Order = 0)]
        public decimal EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 3)]
        public decimal USERID { get; set; }

        [StringLength(50)]
        public string ACCOUNTNUMBER { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY_ROLE_USER BS__EMS_COMPANY_ROLE_USER { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
