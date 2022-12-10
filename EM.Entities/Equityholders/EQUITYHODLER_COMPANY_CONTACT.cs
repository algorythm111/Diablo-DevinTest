using EM.Entities.Companies;
using EM.Entities.CompanyContacts;
using EM.Entities.Lookups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EQUITYHODLER_COMPANY_CONTACT")]
    public partial class EQUITYHODLER_COMPANY_CONTACT
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        [Required]
        public decimal EQUITYHOLDERID { get; set; }

        [Required]
        public decimal COMPANYCONTACTID { get; set; }

        [Required]
        public decimal LOOKUPID { get; set; }

        [ForeignKey(nameof(EQUITYHOLDERID))]
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        [ForeignKey(nameof(COMPANYCONTACTID))]
        public virtual COMPANY_CONTACT COMPANY_CONTACT { get; set; }

        [ForeignKey(nameof(LOOKUPID))]
        public virtual BS__LOOKUP_VALUE LOOKUP_VALUE { get; set; }
    }
}
