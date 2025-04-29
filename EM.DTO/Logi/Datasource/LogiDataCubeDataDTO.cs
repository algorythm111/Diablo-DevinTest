using System;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDataCubeDataDTO
    {
        public LogiDataCubeProcessDTO Process { get; set; }
        public Guid Id { get; set; }
        public string ObjectType { get; set; }
        public string Name { get; set; }
        public string ProjectId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime LastModifiedTime { get; set; }
        public bool IsCheckedOut { get; set; }

    }
}
