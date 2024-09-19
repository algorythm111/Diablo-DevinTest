using EM.DTO.Logi.Enums;
using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Group Data Post DTO
    /// </summary>
    public class LogiFileDataDTO
    {
        public MemberInfoData CheckedOutTo { get; set; }
        public int ChildCount { get; set; }

        public MemberInfoData CreatedBy { get; set; }

        public DateTime CreatedTime { get; set; }

        public List<Guid> EffectiveCallerPrivileges { get; set; }

        public List<LogiFileDataDTO> Files { get; set; }

        public List<LogiFileDataDTO> Folders { get; set; }

        public string FriendlyFullName { get; set; }

        public string FriendlyLocation { get; set; } = string.Empty;

        public IList<string> FriendlyLocationElements { get; set; }

        public string FriendlyName { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public Guid Id { get; set; }

        public bool IsCheckedOut { get; set; }

        public bool IsCheckedOutToCaller { get; set; }

        public bool IsRecycled { get; set; }

        public Guid ParentId { get; set; }

        public Guid ProjectId { get; set; }

        public DateTime? LastCheckedInTime { get; set; }

        public DateTime? LastModifiedTime { get; set; }

        public List<DataWarningData> Warnings { get; set; }

    }

    public class MemberInfoData
    {
        public string DisplayName { get; set; }
        public GroupKind? GroupKind { get; set; }
        public Guid Id { get; set; }
        public bool IsGlobal { get; set; }
        public MemberInfoKind MemberKind { get; set; }
        public string Name { get; set; }
    }

    public class DataWarningData
    {
        public WarningCode Code { get; set; }
        public string Message { get; set; }
        public string Source { get; set; }
    }
}
