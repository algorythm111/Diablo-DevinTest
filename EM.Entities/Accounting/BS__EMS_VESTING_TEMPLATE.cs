using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Entities.Companies;

namespace EM.Entities.Accounting
{
    [Table("BS__EMS_VESTING_TEMPLATE")]
    public partial class BS__EMS_VESTING_TEMPLATE
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public BS__EMS_VESTING_TEMPLATE()
        {
            BS__EMS_VESTING_TMPLT_SEGMENT = new HashSet<BS__EMS_VESTING_TMPLT_SEGMENT>();
            EMS_PERF_SCHEDULE = new HashSet<EMS_PERF_SCHEDULE>();
        }

        [Key]
        public decimal VESTINGTEMPLATEID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(50)]
        public string VESTINGTEMPLATENAME { get; set; }

        [StringLength(1)]
        public string IMMEDIATEFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [StringLength(1)]
        public string USEASDEFAULT { get; set; }

        public decimal? VESTINGYEARS { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(2000)]
        public string VESTINGTEMPLATEDESC { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<BS__EMS_VESTING_TMPLT_SEGMENT> BS__EMS_VESTING_TMPLT_SEGMENT { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<EMS_PERF_SCHEDULE> EMS_PERF_SCHEDULE { get; set; }
    }
}
