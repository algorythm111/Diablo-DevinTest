namespace EM.BusinessLogic.Workflow
{
    public class ImportStatusLogQueryable : BaseImportLogQueryable
    {
        public string FileType { get; set; }
        public string UploadedBy { get; set; }
        public string Status { get; set; }
        public bool IsCustomImportFile { get; set; }
    }
}
