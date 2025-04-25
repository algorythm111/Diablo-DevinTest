using System;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDataCubeTransformDTO
    {
        public Guid DataCubeId { get; set; }
        public string ComponentId { get; set; }
        public string ComponentName { get; set; }
        public string ComponentDescription { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
