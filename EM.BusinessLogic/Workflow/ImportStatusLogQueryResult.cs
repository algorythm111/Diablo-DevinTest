namespace EM.BusinessLogic.Workflow
{
    public class ImportStatusLogQueryResult : BaseImportLogQueryResult
    {
        public string FileType { get; set; }
        public string UploadedBy { get; set; }
        public string Status { get; set; }
        public int? CImpLayoutId { get; set; }
        public bool IsCustomImportFile { get; set; }
    }
}
