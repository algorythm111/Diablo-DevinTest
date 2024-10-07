using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Member info data
    /// </summary>
    public class LogiMemberInfoDataDto
    {
        public string DisplayName { get; set; }
        public string GroupKind { get; set; }
        public Guid Id { get; set; }
    }
}
