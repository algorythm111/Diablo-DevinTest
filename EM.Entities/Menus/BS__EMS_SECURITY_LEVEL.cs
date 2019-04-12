using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Menus
{
    [Table("BS__EMS_SECURITY_LEVEL")]
    public partial class BS__EMS_SECURITY_LEVEL
    {
        public BS__EMS_SECURITY_LEVEL()
        {
            BS__EMS_COMPANY_ROLE_USER = new HashSet<BS__EMS_COMPANY_ROLE_USER>();
            BS__EMS_MENU_ITEM_SECURITY = new HashSet<BS__EMS_MENU_ITEM_SECURITY>();
        }

        [Key]
        public decimal SECURITYLEVEL { get; set; }

        [Required]
        [StringLength(50)]
        public string NAME { get; set; }

        [StringLength(100)]
        public string DESCRIPTION { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<BS__EMS_COMPANY_ROLE_USER> BS__EMS_COMPANY_ROLE_USER { get; set; }

        public virtual ICollection<BS__EMS_MENU_ITEM_SECURITY> BS__EMS_MENU_ITEM_SECURITY { get; set; }
    }
}
