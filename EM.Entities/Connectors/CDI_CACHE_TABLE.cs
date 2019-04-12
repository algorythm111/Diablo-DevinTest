using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("CDI_CACHE_TABLE")]
    public partial class CDI_CACHE_TABLE
    {
        [Key]
        public decimal CACHETABLEID { get; set; }

        [Required]
        [StringLength(30)]
        public string CACHETABLENAME { get; set; }
    }
}
