using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.Accounting.LockDowns
{
    public class LockDown : BaseEntity
    {
        public string Name { get; set; }
        public DateTime AsOfDate { get; set; }
        public string CreatedBy { get; set; }

        public int CompanyId { get; set; }
    }
}
