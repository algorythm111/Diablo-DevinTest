using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Workflow
{
    [Serializable]
    public class ImportData
    {
        public List<string> Headings { get; set; }
        public List<string> ErrorColumns { get; set; }
        public List<ImportDataRow> DataRows { get; set; }
    }
}
