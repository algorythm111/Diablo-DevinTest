using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Equityholders;

namespace EM.Entities.Companies
{
    [Table("EMS_TAX_ENTITY")]
    public partial class EMS_TAX_ENTITY
    {
        public EMS_TAX_ENTITY()
        {
            EMS_EQUITYHOLDER_TAX_ENTITY = new HashSet<EMS_EQUITYHOLDER_TAX_ENTITY>();
            EMS_TAX_ENTITY_RATE = new HashSet<EMS_TAX_ENTITY_RATE>();
        }

        [Key]
        public decimal TAXENTITYID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(100)]
        public string TAXENTITYCODE { get; set; }

        [StringLength(100)]
        public string TAXENTITYDESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string DEFAULTFLAG { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_TAX_ENTITY> EMS_EQUITYHOLDER_TAX_ENTITY { get; set; }

        public virtual ICollection<EMS_TAX_ENTITY_RATE> EMS_TAX_ENTITY_RATE { get; set; }
    }
}
