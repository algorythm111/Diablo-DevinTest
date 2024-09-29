using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi File Data Post Dto
    /// </summary>
    public class LogiFileDataDto
    {
        public string Description { get; set; }

        public IList<LogiFileDataDto> Files { get; set; }

        public IList<LogiFileDataDto> Folders { get; set; }

        public string FriendlyFullName { get; set; }

        public string FriendlyLocation { get; set; }

        public IList<string> FriendlyLocationElements { get; set; }

        public string FriendlyName { get; set; }

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ObjectType { get; set; }

        public Guid ParentId { get; set; }

        public IList<LogiPrivilegeAssignmentDataDto> Privileges { get; set; }

        public Guid ProjectId { get; set; }

        public int Subtype { get; set; }

        public IList<DataWarningData> Warnings { get; set; }

        public string UIClassName { get; set; }

    }

    public class MemberInfoData
    {
        public string DisplayName { get; set; }
        public string GroupKind { get; set; }
        public Guid Id { get; set; }
    }

    public class DataWarningData
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
    }
}
