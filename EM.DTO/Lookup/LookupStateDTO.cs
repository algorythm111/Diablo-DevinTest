using System.Collections.Generic;

namespace EM.DTO.Lookup
{
    public class LookupStateDTO
    {
        public LookupStateDTO()
        {
            States = new Dictionary<string, string>();
            Countries = new Dictionary<int, string>();
        }
        public IDictionary<string, string> States { get; set; }
        public IDictionary<int, string> Countries { get; set; }
    }
}