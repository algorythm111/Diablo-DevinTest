using EM.Entities.Users;
using System;

namespace EM.Entities.Datasource
{
    public class EMS_DATASOURCE
    {
        public long Id { get; set; }
        public string DatasourceId { get; set; }
        public string DatasourceName { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
        public virtual BS__EMS_USER BS__EMS_USER { get; set; }
    }
}
