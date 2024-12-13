using System.Collections.Generic;

namespace EM.BusinessLogic.Workflow
{
    public class ImportStatusQueryLog : BaseImportStatusLog
    {
        public IEnumerable<string> ErrorTypeList { get; set; } = [];
    }
}
