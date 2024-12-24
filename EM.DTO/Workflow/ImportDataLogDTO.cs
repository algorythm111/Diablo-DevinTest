using System.Collections.Generic;

namespace EM.DTO.Workflow
{
    public class ImportDataLogDTO
    {
        public List<string> Headings { get; set; }
        public List<string> ErrorColumns { get; set; }
        public List<ImportDataRowDTO> DataRows { get; set; }
    }
}
