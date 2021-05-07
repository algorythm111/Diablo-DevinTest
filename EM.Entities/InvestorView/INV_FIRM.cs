using System.Collections.Generic;

// ReSharper disable InconsistentNaming

namespace EM.Entities.InvestorView
{
    public class INV_FIRM
    {
        public INV_FIRM()
        {
            // ReSharper disable once VirtualMemberCallInConstructor
            INV_COMPANIES = new HashSet<INV_COMPANY>();
        }

        public int    ID       { get; set; }
        public string NAME     { get; set; }

        public virtual ICollection<INV_COMPANY> INV_COMPANIES { get; set; }
    }
}