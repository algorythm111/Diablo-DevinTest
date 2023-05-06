using System.Collections.Generic;

namespace EM.BusinessLogic.FileManager.Base
{
    public class AccessDetails
    {
        public string Role { get; set; }

        public IEnumerable<AccessRule> AccessRules { get; set; }
    }
}