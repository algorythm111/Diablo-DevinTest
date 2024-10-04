using System;
using System.Collections.Generic;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi File System Entries Option Dto
    /// </summary>
    public class LogiFileSystemEntriesOptionsDto
    {
        public LogiFileSystemEntriesOptionsDto(LogiQueryFileSystemEntriesOptionsDto queryFileSystemEntriesOptions = null)
        {
            QueryFileSystemEntriesOptions = queryFileSystemEntriesOptions;
        }
        public LogiQueryFileSystemEntriesOptionsDto QueryFileSystemEntriesOptions { get; set; }
    }
}
