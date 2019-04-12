namespace EM.DTO.Reports
{
    public class InteractiveDataDTO
    {
        public string DataSource { get; set; }
        public string EncryptedSession { get; set; }
        public string ActuateJsApiUrl { get; set; }
        public string ActuateInitializeUrl { get; set; }
        public bool IsStandard { get; set; }
        public string SUID { get; set; }
        //
        public string SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
    }
}
