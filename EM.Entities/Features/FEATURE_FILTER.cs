using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Features
{
    [Table("FEATURE_FILTER")]
    public class FEATURE_FILTER
    {
        [Key]
        public decimal ID { get; set; }
        [Required]
        [StringLength(255)]
        public string KEY { get; set; }
        public decimal REFERENCEID { get; set; }
    }
}
