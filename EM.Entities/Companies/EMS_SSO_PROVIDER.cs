using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Users;

namespace EM.Entities.Companies
{
    [Table("EMS_SSO_PROVIDER")]
    public partial class EMS_SSO_PROVIDER
    {
        public EMS_SSO_PROVIDER()
        {
            EMS_SSO_FEDERATIONID_MAP = new HashSet<EMS_SSO_FEDERATIONID_MAP>();
            BS__EMS_COMPANY1 = new HashSet<BS__EMS_COMPANY>();
        }

        [Key]
        public decimal COMPANYID { get; set; }

        [Required]
        [StringLength(500)]
        public string UNIQUENAMEIDENTIFIER { get; set; }

        [StringLength(1)]
        public string ISENABLED { get; set; }

        [StringLength(30)]
        public string IMPLEMENTATION { get; set; }

        [StringLength(4000)]
        public string IDENTITYPROVIDERURL { get; set; }

        [StringLength(4000)]
        public string SESSIONENDURL { get; set; }

        [StringLength(4000)]
        public string AUTHFAILURL { get; set; }

        [StringLength(10)]
        public string ENCRYPTIONMETHOD { get; set; }

        public decimal? SECONDSUNTILTOKENEXPIRES { get; set; }

        public string CERTIFICATE { get; set; }

        public string CERTIFICATE2 { get; set; }

        [StringLength(100)]
        public string COMPANYATTRIBUTENAME { get; set; }

        [StringLength(100)]
        public string ROLEATTRIBUTENAME { get; set; }

        [StringLength(100)]
        public string USERATTRIBUTENAME { get; set; }

        [StringLength(100)]
        public string FEDERATIONIDEASIFIELD { get; set; }

        [StringLength(1)]
        public string ISPRIVATEPROVIDERFLAG { get; set; }

        [StringLength(3000)]
        public string NOTES { get; set; }

        public decimal? PRIVATECERTID { get; set; }

        [StringLength(40)]
        public string LOCATIONOFUSER { get; set; }

        [StringLength(40)]
        public string LOCATIONOFCOMPANY { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual EMS_SSO_PRIVATE_CERTIFICATE EMS_SSO_PRIVATE_CERTIFICATE { get; set; }

        public virtual ICollection<EMS_SSO_FEDERATIONID_MAP> EMS_SSO_FEDERATIONID_MAP { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY1 { get; set; }
    }
}
