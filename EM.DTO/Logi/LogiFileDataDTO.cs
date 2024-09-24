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
        public MemberInfoData CheckedOutTo { get; set; }

        public int ChildCount { get; set; }

        public MemberInfoData CreatedBy { get; set; }

        public DateTime CreatedTime { get; set; }

        public string Description { get; set; }

        public IList<Guid> EffectiveCallerPrivileges { get; set; }

        public IList<LogiFileDataDto> Files { get; set; }

        public IList<LogiFileDataDto> Folders { get; set; }

        public string FriendlyFullName { get; set; }

        public string FriendlyLocation { get; set; } = string.Empty;

        public IList<string> FriendlyLocationElements { get; set; }

        public string FriendlyName { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public Guid Id { get; set; }

        public bool IsCheckedOut { get; set; }

        public bool IsCheckedOutToCaller { get; set; }

        public bool IsRecycled { get; set; }

        public DateTime? LastCheckedInTime { get; set; }

        public DateTime? LastModifiedTime { get; set; }

        public string Location { get; set; } = String.Empty;

        public string Name { get; set; }

        public string ObjectType { get; set; }

        public Guid ParentId { get; set; }

        public Guid PrimaryEntryId { get; set; }

        public IList<PrivilegeAssignmentData> Privileges { get; set; }

        public Guid ProjectId { get; set; }

        public int Subtype { get; set; }

        public Guid? TenantId { get; set; }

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
