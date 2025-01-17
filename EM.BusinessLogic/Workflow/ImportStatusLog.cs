using System;

namespace EM.BusinessLogic.Workflow
{
    public class ImportStatusLog : BaseImportLog
    {
        public string FileType { get; set; }
        public string UploadedBy { get; set; }
        public string Status { get; set; }
        public int? CImpLayoutId { get; set; }
        public bool IsCustomImportFile { get; set; }
    }
}
