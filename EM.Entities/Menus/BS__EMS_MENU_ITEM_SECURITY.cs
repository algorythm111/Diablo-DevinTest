using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Menus
{
    [Table("BS__EMS_MENU_ITEM_SECURITY")]
    public partial class BS__EMS_MENU_ITEM_SECURITY
    {
        public BS__EMS_MENU_ITEM_SECURITY()
        {
            BS__EMS_USER_SECURITY_LEVEL = new HashSet<BS__EMS_USER_SECURITY_LEVEL>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal MENUID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal SECURITYLEVEL { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_MENU_ITEM BS__EMS_MENU_ITEM { get; set; }

        public virtual BS__EMS_SECURITY_LEVEL BS__EMS_SECURITY_LEVEL { get; set; }

        public virtual ICollection<BS__EMS_USER_SECURITY_LEVEL> BS__EMS_USER_SECURITY_LEVEL { get; set; }
    }
}
