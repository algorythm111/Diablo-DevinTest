using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Views
{    
    public class V_EMS_P_DOC_LINK
    {
        [Key]
        [Column(Order = 0)]
        public decimal COMPANYID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal DOCID { get; set; }

        public string SOURCETYPE { get; set; }

        public string SOURCETYPE_DISP { get; set; }

        [Key]
        [Column(Order = 2)]
        public decimal SOURCEID { get; set; }

        public string SOURCENAME { get; set; }
    }
}
