
using System;
using System.Collections.Generic;

namespace EM.DTO.LOGI
{
    public class GroupDataPostDTO
    {
        public string Name { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public string AllowedIPAddresses { get; set; }

        public string CultureName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ProjectId { get; set; } = string.Empty;

        public GroupKindDTO GroupKind { get; set; }

        public SeatKindDTO SeatKind { get; set; }

        public string TeanantId { get; set; } = string.Empty;

        public string TimeZone { get; set; } = string.Empty;

    }
}
