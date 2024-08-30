using System;
using System.Collections.Generic;

namespace EM.DTO.Reports
{
    public class LogiVDDTokenDTO
    {
        public string TrustedAccessToken  { get; set; }
        public int ExpiringIn { get; set; }
        public string LogiVDDUrl { get; set; }
        public string SessionId { get; set; }
        public long CompanyId { get; set; }
    }   
}
