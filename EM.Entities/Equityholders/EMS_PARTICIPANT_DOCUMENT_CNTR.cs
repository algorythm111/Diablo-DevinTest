using EM.Entities.Companies;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Equityholders
{
    [Table("EMS_PARTICIPANT_DOCUMENT_CNTR")]
    public class EMS_PARTICIPANT_DOCUMENT_CNTR 
    {
        public EMS_PARTICIPANT_DOCUMENT_CNTR()
        {
            //what is this used for?
            //BS__EMS_COMPANY = new HashSet<BS__EMS_COMPANY>();
        }

        [Key]
        [Required]
        public decimal COMPANYID { get; set; }

        [Required]
        public decimal NEXTNUMBER { get; set; }
        
        public decimal? LASTMODUSERID { get; set; }

        //public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

    }
}
