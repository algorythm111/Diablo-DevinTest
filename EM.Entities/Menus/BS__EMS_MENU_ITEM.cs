using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Menus
{
    [Table("BS__EMS_MENU_ITEM")]
    public partial class BS__EMS_MENU_ITEM
    {
        public BS__EMS_MENU_ITEM()
        {
            BS__EMS_MENU_ITEM_SECURITY = new HashSet<BS__EMS_MENU_ITEM_SECURITY>();
            BS__EMS_ROLE_MENU_ITEM = new HashSet<BS__EMS_ROLE_MENU_ITEM>();
        }

        [Key]
        public decimal MENUID { get; set; }

        [Required]
        [StringLength(100)]
        public string CAPTION { get; set; }

        [StringLength(255)]
        public string DESCRIPTION { get; set; }

        [StringLength(1000)]
        public string URL { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<BS__EMS_MENU_ITEM_SECURITY> BS__EMS_MENU_ITEM_SECURITY { get; set; }

        public virtual ICollection<BS__EMS_ROLE_MENU_ITEM> BS__EMS_ROLE_MENU_ITEM { get; set; }
    }
}
