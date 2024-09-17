using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Project Dto
    /// </summary>
    public class LogiProjectDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string ObjectType { get; set; }
        public string Location { get; set; }
        public string FullName { get; set; }
        public Guid ParentId { get; set; }
        public Guid ProjectId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime LastModifiedTime { get; set; }
        public string ClassType { get; set; }
    }
}
