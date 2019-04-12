using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_COMPANY_FILE_DATA")]
    public partial class EMS_COMPANY_FILE_DATA
    {
        [Key]
        public decimal FILEID { get; set; }

        public decimal COMPANYID { get; set; }

        public byte[] DATA { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_COMPANY_FILE EMS_COMPANY_FILE { get; set; }
    }
}
