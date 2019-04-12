using System;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Communications
{
    public class GrantPackageResponse
    {
        public string GrantActionStatusChangedBy { get; set; }
        public GrantActionStatus GrantActionStatus { get; set; }
        public DateTime? GrantActionStatusChangedByDate { get; set; }
        public string GrantActionStatusChangedByName { get; set; }
    }
}
