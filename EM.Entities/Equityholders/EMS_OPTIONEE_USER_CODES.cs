using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_OPTIONEE_USER_CODES")]
    public partial class EMS_OPTIONEE_USER_CODES
    {
        [Key]
        public decimal EQUITYHOLDERID { get; set; }

        [StringLength(250)]
        public string USERCODE1 { get; set; }

        [StringLength(250)]
        public string USERCODE2 { get; set; }

        [StringLength(250)]
        public string USERCODE3 { get; set; }

        [StringLength(250)]
        public string USERCODE4 { get; set; }

        [StringLength(250)]
        public string USERCODE5 { get; set; }

        [StringLength(250)]
        public string USERCODE6 { get; set; }

        [StringLength(250)]
        public string USERCODE7 { get; set; }

        [StringLength(250)]
        public string USERCODE8 { get; set; }

        [StringLength(250)]
        public string USERCODE9 { get; set; }

        [StringLength(250)]
        public string USERCODE10 { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(250)]
        public string USERCODE11 { get; set; }

        [StringLength(250)]
        public string USERCODE12 { get; set; }

    }
}