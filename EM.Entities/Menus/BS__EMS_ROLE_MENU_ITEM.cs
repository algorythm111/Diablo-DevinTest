using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;
using EM.Entities.Users;

namespace EM.Entities.Menus
{

    [Table("BS__EMS_ROLE_MENU_ITEM")]
    public partial class BS__EMS_ROLE_MENU_ITEM
    {
        public BS__EMS_ROLE_MENU_ITEM()
        {
            BS__EMS_USER_SECURITY_LEVEL = new HashSet<BS__EMS_USER_SECURITY_LEVEL>();
        }

        [Key]
        [Column(Order = 0)]
        public decimal ROLEID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal MENUID { get; set; }

        public decimal? UPPERROLEMENUID { get; set; }

        public decimal SORTORDER { get; set; }

        public decimal ITEMLEVEL { get; set; }

        public decimal CHILDCOUNT { get; set; }

        [Required]
        [StringLength(1)]
        public string VISIBLEFLAG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? VISIBLEPRODUCTITEMID { get; set; }

        [StringLength(30)]
        public string VISIBLECOMPANYDATABASEFIELD { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual BS__EMS_MENU_ITEM BS__EMS_MENU_ITEM { get; set; }

        public virtual BS__EMS_ROLE BS__EMS_ROLE { get; set; }

        public virtual ICollection<BS__EMS_USER_SECURITY_LEVEL> BS__EMS_USER_SECURITY_LEVEL { get; set; }
    }
}
