using System;
using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    /// <summary>
    /// Required User Details for Logi Account Creation
    /// </summary>
    public class UserDetailDTO
    {
        public string Name { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public string DisplayName { get; set; }
        public string EmailAddress { get; set; }
    }

}
