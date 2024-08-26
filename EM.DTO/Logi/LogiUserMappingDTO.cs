using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi User Mapping DTO
    /// </summary>
    public class LogiUserMappingDto
    {
        public int UserId { get; set; }
        public Guid LogiAccountId { get; set; }
        public string LogiAccountName { get; set; }
        public int CompanyId { get; set; }
    }
}
