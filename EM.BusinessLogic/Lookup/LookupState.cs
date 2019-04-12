using System.Collections.Generic;

namespace EM.BusinessLogic.Lookup
{
    public class LookupState
    {
        public LookupState()
        {
            States = new Dictionary<string, string>();
            Countries = new Dictionary<int, string>();
        }
        public IDictionary<string, string> States { get; set; }
        public IDictionary<int, string> Countries { get; set; }
    }
}