using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Companies;
using EM.Entities.Lookups;

namespace EM.Entities.Accounting
{
    [Table("EMS_OPTION_EXPECTED_LIFE")]
    public partial class EMS_OPTION_EXPECTED_LIFE
    {
        [Key]
        public decimal OPTIONEXPECTEDLIFEID { get; set; }

        public DateTime ASOFDATE { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? EXPERIENCEGROUPID { get; set; }

        public decimal? VESTINGYEARS { get; set; }

        public decimal? STATISTICALEXPECTEDLIFEFACTOR { get; set; }

        public decimal? EXPECTEDLIFE { get; set; }

        public decimal? VESTINGYEARSFACTOR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string ALLEXPERIENCEGROUPS { get; set; }

        [StringLength(1)]
        public string ALLVESTINGYEARS { get; set; }

        public DateTime? BEGINDATE { get; set; }

        public decimal? SAMPLEYEARS { get; set; }

        [StringLength(1)]
        public string DAYSAFTERVESTFLAG { get; set; }

        public decimal? DAYSAFTERVEST { get; set; }

        public string ACCOUNTINGSTANDARD { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
    }
}
