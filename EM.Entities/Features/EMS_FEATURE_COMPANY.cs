namespace EM.Entities.Features
{
    using EM.Entities.Companies;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("EMS_FEATURE_COMPANY")]
    public partial class EMS_FEATURE_COMPANY
    {
        [Key]
        public decimal FEATURECOMPANYID { get; set; }

        public decimal FEATUREID { get; set; }

        public decimal COMPANYID { get; set; }

        [StringLength(1)]
        public string ENABLED { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_FEATURE EMS_FEATURE { get; set; }
    }
}
