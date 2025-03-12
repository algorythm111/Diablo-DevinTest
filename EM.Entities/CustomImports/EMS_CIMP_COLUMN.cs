using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.CustomImports
{
    [Table("EMS_CIMP_COLUMN")]
    public class EMS_CIMP_COLUMN
    {
        [Key, Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal CIMPCOLUMNID { get; set; }

        [Key, Column(Order = 1)]
        [Required]
        public decimal CIMPFILETYPEID { get; set; }

        [Required, MaxLength(100)]
        public string CODE { get; set; }

        [Required, MaxLength(200)]
        public string DISPLAYNAME { get; set; }

        [Required, StringLength(1)]
        public string DATATYPE { get; set; }

        public int? MAXLENGTH { get; set; }

        [Required, StringLength(1)]
        public string REQUIREMENTTYPE { get; set; }

        public virtual EMS_CIMP_FILE_TYPE EMS_CIMP_FILE_TYPE { get; set; }
    }
}
