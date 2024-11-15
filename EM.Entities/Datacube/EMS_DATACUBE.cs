using EM.Entities.Users;
using System;

namespace EM.Entities.Datacube
{
    public class EMS_DATACUBE
    {
        public long Id { get; set; }
        public Guid DatacubeId { get; set; }
        public string DatacubeName { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
