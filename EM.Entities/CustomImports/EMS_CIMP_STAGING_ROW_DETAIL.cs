using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_CIMP_STAGING_ROW_DETAIL")]
    public partial class EMS_CIMP_STAGING_ROW_DETAIL
    {
        [Key]
        public decimal CIMPSTAGINGROWDETAILID { get; set; }

        public decimal TRANSFERQUEUEID { get; set; }

        public decimal FILERECNUM { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public virtual EMS_TRANSFER_QUEUE EMS_TRANSFER_QUEUE { get; set; }
    }
}
