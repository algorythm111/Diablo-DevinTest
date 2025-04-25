using System;

namespace EM.DTO.Logi.Datasource
{
    public class LogiDataCubeInfoDataDTO
    {
        public string Storage { get; set; }
        public Guid Id { get; set; }
        public string ObjectType { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Location { get; set; }
        public string FriendlyName { get; set; }
        public string FriendlyFullName { get; set; }
        public string FriendlyLocation { get; set; }
        public string Description { get; set; }
        public string ParentId { get; set; }
        public string projectId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime LastModifiedTime { get; set; }
        public string PrivilegeInheritanceBehavior { get; set; }
    }
}
