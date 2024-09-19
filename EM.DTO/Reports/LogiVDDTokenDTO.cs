namespace EM.DTO.Reports
{
    public class LogiVddTokenDTO
    {
        public string TrustedAccessToken  { get; set; }
        public int ExpiringIn { get; set; }
        public string LogiVddUrl { get; set; }
        public string SessionId { get; set; }
        public long CompanyId { get; set; }
    }   
}
