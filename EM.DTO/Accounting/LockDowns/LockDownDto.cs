using System;

namespace EM.DTO.Accounting.LockDowns
{
    public class LockDownDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTimeOffset AsOfDate { get; set; }
        public string CreatedBy { get; set; }

        public int CompanyId { get; set; }
    }
}
