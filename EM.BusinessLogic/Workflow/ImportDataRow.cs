using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Workflow
{
    [Serializable]
    public class ImportDataRow
    {
        public List<string> Values { get; set; }
        public List<List<string>> Errors { get; set; }
    }
}
