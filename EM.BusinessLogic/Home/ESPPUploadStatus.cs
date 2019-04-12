using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Home
{
    public class ESPPUploadStatus : BaseEntity
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public int RecordsReadFromFile { get; set; }
        public int TotalErrors { get; set; }
        public DateTime? EndTime { get; set; }
        public string ErrorTypes { get; set; }
    }
}
