using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_EQUITYHOLDER_GROUP")]
    public class EMS_EQUITYHOLDER_GROUP
    {
        public EMS_EQUITYHOLDER_GROUP()
        {
            this.GROUP_MEMBERS = new HashSet<EMS_EQUITYHOLDER_GROUP_MEMBER>();
        }

        [Key]
        public decimal ID { get; set; }
        public decimal HEADEQUITYHOLDERID { get; set; }
        public DateTime CREATIONDATETIME { get; set; }
        public decimal? CREATEDBYUSERID { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        [Required]
        [StringLength(1)]
        public string GROUPMEMBERMANAGEMENTENABLED { get; set; }

        public virtual EMS_EQUITYHOLDER HEADEQUITYHOLDER { get; set; }
        public virtual ICollection<EMS_EQUITYHOLDER_GROUP_MEMBER> GROUP_MEMBERS { get; set; }
        public virtual BS__EMS_USER CREATEDBY { get; set; }
        public virtual BS__EMS_USER LASTMODIFIEDBY { get; set; }
    }

}
