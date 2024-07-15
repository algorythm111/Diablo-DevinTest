using EM.Entities.Analytics;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.BatchStatus
{
    [Table("EMS_RE_BATCH_RPT")]
    public partial class EMS_RE_BATCH_RPT
    {
        [Key]
        public int ID { get; set; }    
        public decimal BATCHNO { get; set; }
        public string PARTICIPANTID { get; set; }
        public string PARTICIPANTNAME { get; set; }
        public string GRANTNUMBER { get; set; }
        public string GRANTTYPE { get; set; }
        public string PLANNAME { get; set; }
        public DateTime? REDATE { get; set; }
        public string RULEID { get; set; }
        public DateTime? RULELASTMODDATETIME { get; set; }
        public DateTime? TAXATIONREDATE { get; set; }
        public string TAXATIONRULEID { get; set; }
        public DateTime? TAXATIONLASTMODDATETIME { get; set; }
        public DateTime? GRANTDATE { get; set; }
        public string GRANTHOLDING { get; set; }
        public DateTime? BIRTHDATE { get; set; }
        public string AGE { get; set; }
        public DateTime? HIREDATE { get; set; }
        public string EXPERIENCE { get; set; }
        public DateTime? PARTICIPANTREDATE { get; set; }
        public DateTime? PARTICIPANTTAXATIONREDATE { get; set; }
        public string PARTICIPANTATTRIBUTE1 { get; set; }
        public string PARTICIPANTATTRIBUTE2 { get; set; }
        public string PARTICIPANTATTRIBUTE3 { get; set; }
        public string PARTICIPANTATTRIBUTE4 { get; set; }
        public string PARTICIPANTATTRIBUTE5 { get; set; }
        public string PARTICIPANTATTRIBUTE6 { get; set; }
        public string PARTICIPANTATTRIBUTE7 { get; set; }
        public string PARTICIPANTATTRIBUTE8 { get; set; }
        public string PARTICIPANTATTRIBUTE9 { get; set; }
        public string PARTICIPANTATTRIBUTE10 { get; set; }
        public string MOREPARTICIPANTATTRIBUTES { get; set; }
        
        [ForeignKey("BATCHNO")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }

    }
}
