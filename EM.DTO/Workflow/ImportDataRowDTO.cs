using System.Collections.Generic;

namespace EM.DTO.Workflow
{
    public class ImportDataRowDTO
    {
        public List<string> Values { get; set; }
        public List<List<string>> Errors { get; set; }
    }
}
