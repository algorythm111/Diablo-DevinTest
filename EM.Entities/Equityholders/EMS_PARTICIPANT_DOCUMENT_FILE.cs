using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_PARTICIPANT_DOCUMENT_FILE")]
    public partial class EMS_PARTICIPANT_DOCUMENT_FILE
    {
        [Key]
        public decimal DOCID { get; set; }

        public decimal COMPANYID { get; set; }

        public byte[] DOCUMENT { get; set; }

        public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT { get; set; }
    }
}
