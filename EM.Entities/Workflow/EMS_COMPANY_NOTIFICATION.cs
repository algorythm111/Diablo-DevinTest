using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Companies;

namespace EM.Entities.Workflow
{
    [Table("EMS_COMPANY_NOTIFICATION")]
    public partial class EMS_COMPANY_NOTIFICATION
    {
        [Key]
        public decimal COMPANYID { get; set; }

        [StringLength(1)]
        public string EEOPTIONNOTIFYFLAG { get; set; }

        [StringLength(1)]
        public string EERSNOTIFYFLAG { get; set; }

        [StringLength(1)]
        public string EEALLOWONLINEACK { get; set; }

        [StringLength(1)]
        public string SOANOTIFYOFEEACTIONFLAG { get; set; }

        [StringLength(1)]
        public string OPTIONAUTOACTIVATIONFLAG { get; set; }

        [StringLength(1)]
        public string RSAUTOACTIVATIONFLAG { get; set; }

        [StringLength(1)]
        public string ELECTRONICSIGNREQFLAG { get; set; }

        [StringLength(1)]
        public string OPTIONEXPIRE30 { get; set; }

        [StringLength(1)]
        public string OPTIONEXPIRE60 { get; set; }

        [StringLength(1)]
        public string OPTIONEXPIRE90 { get; set; }

        [StringLength(1)]
        public string OPTIONEXPIRE180 { get; set; }

        [StringLength(1)]
        public string EXERCISEAPPROVALNEEDED { get; set; }

        [StringLength(1)]
        public string EXERCISEAPPROVED { get; set; }

        [StringLength(1)]
        public string EXERCISEDENIED { get; set; }

        [StringLength(1)]
        public string EXERCISESETTLED { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string OPTIONEXPIRE14 { get; set; }

        [StringLength(1)]
        public string RETELIGIBILITY15 { get; set; }

        [StringLength(1)]
        public string RETELIGIBILITY30 { get; set; }

        [StringLength(1)]
        public string RETELIGIBILITY60 { get; set; }

        [StringLength(1)]
        public string SECTION16EVENT { get; set; }

        [StringLength(1)]
        public string RSTAXEVENT { get; set; }

        [StringLength(1)]
        public string SECURITYISSUE { get; set; }

        [StringLength(1)]
        public string EMPTERMEVENT { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [StringLength(1)]
        public string FUTURERSTAXABLEEVENT { get; set; }

        [StringLength(1)]
        public string BDBIFILEFAILURE { get; set; }

        [StringLength(1)]
        public string BDBIFILESUCCESS { get; set; }

        [StringLength(1)]
        public string EXPIRINGCERTIFICATE { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [StringLength(1)]
        public string HRPCSUCCESSNOERRORS { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [StringLength(1)]
        public string HRPCSUCCESSWITHERRORS { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [StringLength(1)]
        public string HRPCFAILURE { get; set; }

        [StringLength(1)]
        public string PARTICIPANTSUCCESS { get; set; }

        [StringLength(250)]
        public string DEFAULTFROMADDRESS { get; set; }

        [Required]
        [StringLength(1)]
        public string ENABLESENDTOPARTICIPANT { get; set; }

        [Required]
        [StringLength(1)]
        public string ENABLESENDTOROLE { get; set; }

        [Required]
        [StringLength(1)]
        public string ENABLESENDTOEMAIL { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

    }
}