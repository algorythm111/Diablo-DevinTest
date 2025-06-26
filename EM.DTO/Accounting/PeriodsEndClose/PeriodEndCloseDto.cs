using System;

namespace EM.DTO.Accounting.PeriodsEndClose
{
    public class PeriodEndCloseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int FiscalPeriodId { get; set; }
        public string FiscalPeriodCode { get; set; }
        public int? PredecessorId { get; set; }
        public string PredecessorName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string AccountingStandard { get; set; }

        public DateTime RunTimeStart { get; set; }
        public DateTime? RunTimeEnd { get; set; }
        public bool Active { get; set; }
        public bool FutureProjection { get; set; }
        public short? NumberOfFutureProjections { get; set; }
        public bool Reported { get; set; }
        public bool LifeToDate { get; set; }
        public string CreatedBy { get; set; }
        public string Status { get; set; }
        public bool IsLive { get; set; }

        public int LockDownId { get; set; }
        public string LockDownName { get; set; }
        public int? ParticipantAttributeId { get; set; }
        public string ParticipantAttribute { get; set; }
    }
}
