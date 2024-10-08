using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Group Data Post DTO
    /// </summary>
    public class LogiGroupDataPostDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string DisplayName { get; set; } = string.Empty;

        public string AllowedIPAddresses { get; set; }

        public string CultureName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ProjectId { get; set; } = string.Empty;

        public string GroupKind { get; set; } = LogiGroupKindDTO.Standard.ToString();

        public string SeatKind { get; set; } = LogiSeatKindDTO.StandardUser.ToString();

        public string TeanantId { get; set; } = string.Empty;

        public string TimeZone { get; set; } = string.Empty;

    }
}
