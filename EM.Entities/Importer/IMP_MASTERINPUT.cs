using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Brokers;

namespace EM.Entities.Importer
{
    [Table("IMP_MASTERINPUT")]
    public partial class IMP_MASTERINPUT
    {
        public IMP_MASTERINPUT()
        {
            EMS_AUTOEX_COMPANY_LIST = new HashSet<EMS_AUTOEX_COMPANY_LIST>();
            IMP_DETAILINPUT = new HashSet<IMP_DETAILINPUT>();
        }

        [Key]
        public decimal MASTERINPUTID { get; set; }

        [Required]
        [StringLength(30)]
        public string DESCRIPTION { get; set; }

        [Required]
        [StringLength(25)]
        public string FILETYPE { get; set; }

        [Required]
        [StringLength(30)]
        public string STAGINGTABLE { get; set; }

        [Required]
        [StringLength(35)]
        public string SPNAME { get; set; }

        public decimal? PRIORITYORDER { get; set; }

        [Required]
        [StringLength(1)]
        public string FILEFORMAT { get; set; }

        [StringLength(3)]
        public string DELIMITER { get; set; }

        [Required]
        [StringLength(30)]
        public string PROGRAM { get; set; }

        [StringLength(1)]
        public string CCIDFLAG { get; set; }

        [StringLength(50)]
        public string EPNAME { get; set; }

        [StringLength(3)]
        public string EXTENSION { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LIST { get; set; }

        public virtual IMP_DELIMITER_VALIDATION IMP_DELIMITER_VALIDATION { get; set; }

        public virtual ICollection<IMP_DETAILINPUT> IMP_DETAILINPUT { get; set; }
    }
}
