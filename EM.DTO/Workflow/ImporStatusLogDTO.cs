using System;

namespace EM.DTO.Workflow
{
    public class ImportStatusLogDTO : BaseImportLogDTO
    {
        public string FileType { get; set; }
        public string UploadedBy { get; set; }
        public string Status { get; set; }
        public bool IsCustomImportFile { get; set; }
    }
}
