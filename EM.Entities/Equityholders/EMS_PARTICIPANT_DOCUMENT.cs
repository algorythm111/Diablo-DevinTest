using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Awards;
using EM.Entities.Companies;

namespace EM.Entities.Equityholders
{
    [Table("EMS_PARTICIPANT_DOCUMENT")]
    public partial class EMS_PARTICIPANT_DOCUMENT
    {
        public EMS_PARTICIPANT_DOCUMENT()
        {
            EMS_GRANT_DOCUMENT = new HashSet<EMS_GRANT_DOCUMENT>();
            EMS_PARTICIPANT_DOCUMENT_LINK = new HashSet<EMS_PARTICIPANT_DOCUMENT_LINK>();
        }

        [Key]
        public decimal DOCID { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal CATEGORYID { get; set; }

        public decimal DOCNUMBER { get; set; }

        [StringLength(200)]
        public string DOCTITLE { get; set; }

        [StringLength(4000)]
        public string DESCR { get; set; }

        [StringLength(300)]
        public string FILENAME { get; set; }

        [StringLength(100)]
        public string CONTENTTYPE { get; set; }

        public decimal? FILESIZE { get; set; }

        [Required]
        [StringLength(1)]
        public string PUBLICFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string DELETEDFLAG { get; set; }

        public DateTime ASOFDATE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [Required]
        [StringLength(1)]
        public string MERGETYPEDOCUMENT { get; set; }

        [StringLength(10)]
        public string TYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCEPTANCEREQUIRED { get; set; }

        [StringLength(1)]
        public string ISRESTRICTED { get; set; }

        [StringLength(300)]
        
        public string EXTSVC_EXTID { get; set; }
        [StringLength(1)]
        public string ISSECURITYCERTIFICATE { get; set; }

        [StringLength(1)]
        public string ISSECURITYISSUECERTIFICATE { get; set; }

        public decimal? EXTSVC_VENDOR_SERVICE_ID { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_GRANT_DOCUMENT> EMS_GRANT_DOCUMENT { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_DOCUMENT_LINK> EMS_PARTICIPANT_DOCUMENT_LINK { get; set; }

        public virtual EMS_PARTICIPANT_DOCUMENT_CAT EMS_PARTICIPANT_DOCUMENT_CAT { get; set; }

        public virtual EMS_PARTICIPANT_DOCUMENT_FILE EMS_PARTICIPANT_DOCUMENT_FILE { get; set; }
    }
}
