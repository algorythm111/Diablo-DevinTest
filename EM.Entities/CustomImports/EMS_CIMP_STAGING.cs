using EM.Entities.CustomImports;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CIMP_STAGING")]
    public partial class EMS_CIMP_STAGING
    {
        [Key]
        public decimal CIMPSTAGINGID { get; set; }

        public decimal TRANSFERQUEUEID { get; set; }

        public decimal FILERECNUM { get; set; }

        public decimal CIMPLAYOUTCOLUMNID { get; set; }

        [StringLength(2000)]
        public string VALUE { get; set; }

        public virtual EMS_TRANSFER_QUEUE EMS_TRANSFER_QUEUE { get; set; }

        public virtual EMS_CIMP_LAYOUT_COLUMN EMS_CIMP_LAYOUT_COLUMN { get; set; }
    }
}
