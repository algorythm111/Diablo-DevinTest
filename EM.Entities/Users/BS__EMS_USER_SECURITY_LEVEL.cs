using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Menus;

namespace EM.Entities.Users
{
    [Table("BS__EMS_USER_SECURITY_LEVEL")]
    public partial class BS__EMS_USER_SECURITY_LEVEL
    {
        [Key]
        [Column(Order = 0)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal MENUID { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal USERID { get; set; }

        public decimal? SECURITYLEVEL { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual BS__EMS_MENU_ITEM_SECURITY BS__EMS_MENU_ITEM_SECURITY { get; set; }

        public virtual BS__EMS_ROLE_MENU_ITEM BS__EMS_ROLE_MENU_ITEM { get; set; }

        public virtual BS__EMS_USER_ROLE BS__EMS_USER_ROLE { get; set; }
    }
}
