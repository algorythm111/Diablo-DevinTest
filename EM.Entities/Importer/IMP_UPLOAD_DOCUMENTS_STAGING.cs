using EM.Entities.Importer.Enums;
using System;

namespace EM.Entities.Importer
{
    public class IMP_UPLOAD_DOCUMENTS_STAGING
    {
        public decimal RUNLOGID { get; set; }
        public decimal FILERECNUM { get; set; }
        public string FILENAME { get; set; }
        public string FRIENDLYNAME { get; set; }
        public string CATEGORYCODE { get; set; }
        public string LINKTYPE { get; set; }
        public string LINKEDPARTICIPANTID { get; set; }
        public string LINKEDGRANTNUMBER { get; set; }
        public string LINKEDGRANTDATE { get; set; }
        public string LINKEDGRANTTYPE { get; set; }
        public RecordStatus? Status { get; set; }
        public DateTimeOffset? STATUSTIME { get; set; }
        public virtual IMP_RUNLOG IMP_RUNLOG { get; set; }
    }
}
