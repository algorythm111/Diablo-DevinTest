using System;

namespace EM.BusinessLogic.Logi
{
    public class LogiDatasourceMappingModel
    {
        public long Id { get; set; }
        public string DatasourceId { get; set; }
        public decimal? RoleId { get; set; }
        public decimal UserId { get; set; }
        public decimal CompanyId { get; set; }
        public short SecurityLevel { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public decimal? LastModUserId { get; set; }
    }
}
