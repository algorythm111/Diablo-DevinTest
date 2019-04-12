using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Brokers;
using EM.Entities.Brokers.Configurations;
using EM.Entities.Users;

namespace EM.Entities.Equityholders
{
    [Table("EMS_PARTICIPANT_ADVISOR")]
    public partial class EMS_PARTICIPANT_ADVISOR
    {
        [Key]
        public decimal PARTICIPANTADVISORID { get; set; }

        public decimal BROKERID { get; set; }

        public decimal EQUITYHOLDERID { get; set; }

        public decimal? CONTACTINFOID { get; set; }

        public decimal? ADVISORID { get; set; }

        [Required]
        [StringLength(1)]
        public string W8ONFILEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string W9ONFILEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCOUNTACTIVEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCOUNTTYPECODE { get; set; }

        [Required]
        [StringLength(25)]
        public string ACCOUNTASSOCIATIONCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string SLOAONFILEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ONLINETRADINGAGREEMENTONFILE { get; set; }

        public DateTime? DATEOPENED { get; set; }

        public DateTime? DATECLOSED { get; set; }

        [StringLength(25)]
        public string WIREROUTINGNUMBER { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        public decimal LASTMODUSERID { get; set; }

        [MaxLength(256)]
        public byte[] ACCOUNTNUMBER { get; set; }

        public virtual BS__EMS_CONTACT_INFO BS__EMS_CONTACT_INFO { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
    }
}
