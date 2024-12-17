using System.Collections.Generic;

namespace EM.BusinessLogic.Workflow
{
    public class ImportStatusLog : BaseImportStatusLog
    {
        public string FileType { get; set; }
        public IEnumerable<string> ErrorTypeList { get; set; } = [];
    }
}
