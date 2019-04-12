using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Companies
{
    [Table("EMS_DOCUMENT_IMAGE")]
    public partial class EMS_DOCUMENT_IMAGE
    {
        [Key]
        public decimal DOCUMENTIMAGEID { get; set; }

        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(50)]
        public string IMAGETAG { get; set; }

        [StringLength(200)]
        public string IMAGEDESCR { get; set; }

        [Required]
        public byte[] IMAGE { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }
    }
}
