using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Preclearance
{
    [Table("EMS_ATTESTATION_MESSAGE")]
    public class EMS_ATTESTATION_MESSAGE
    {
        [Key]
        public decimal MESSAGEID { get; set; }
        public int COMPANYID { get; set; }
        public int? DOCID { get; set; }
        public string CATEGORY { get; set; }
        [StringLength(500)]
        public string ATTESTATION_MESSAGE { get; set; }
    }
}
