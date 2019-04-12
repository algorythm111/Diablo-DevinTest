using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class ProcessAwardOptionsDTO
    {
        public ProcessAwardOptionsDTO()
        {
            EventTypes = new Dictionary<string, string>();
            GrantPackageCodes = new Dictionary<int, string>();
        }

        public Dictionary<string, string> EventTypes { get; set; }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
    }
}