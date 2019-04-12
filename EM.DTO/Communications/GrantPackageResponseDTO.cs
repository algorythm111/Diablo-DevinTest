using System;

namespace EM.DTO.Communications
{
    public class GrantPackageResponseDTO
    {
        public string GrantActionStatusChangedBy { get; set; }
        public string GrantActionStatus { get; set; } // enum
        public DateTime? GrantActionStatusChangedByDate { get; set; }
        public string GrantActionStatusChangedByName { get; set; }
    }
}
