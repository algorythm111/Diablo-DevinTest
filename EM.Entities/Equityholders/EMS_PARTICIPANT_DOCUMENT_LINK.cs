using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_PARTICIPANT_DOCUMENT_LINK")]
    public partial class EMS_PARTICIPANT_DOCUMENT_LINK
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal DOCID { get; set; }

        public decimal? PLANID { get; set; }

        public decimal? RSAWARDID { get; set; }

        public decimal? GRANTID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? GRANTPACKAGECODEID { get; set; }

        public decimal? EXERCISEPACKAGECODEID { get; set; }

        [StringLength(25)]
        public string SOURCETYPE { get; set; }

        public decimal? SOURCEID { get; set; }

        public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT { get; set; }
    }
}
