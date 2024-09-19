using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi User Mapping DTO
    /// </summary>
    public class LogiUserMappingDto
    {
        public int UserId { get; set; }
        public Guid DundasUserId { get; set; }
        public string LogiUserName { get; set; }
        public string ComposerUserId { get; set; }
        public int CompanyId { get; set; }
    }
}
