using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ContImp
{
    [Table("CONTIMP_FILE_STATUS")]
    public class CONTIMP_FILE_STATUS
    {
        [Key]
        public decimal FILESTATUSID { get; set; }

        [StringLength(25)]
        public string NAME { get; set; }

        public DateTime? LASTMODIFIEDDATE { get; set; }
    }
}
