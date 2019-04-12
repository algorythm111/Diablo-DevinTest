using System.Collections.Generic;

namespace EM.BusinessLogic.Communications
{
    public class GrantPackage
    {
        public GrantPackage()
        {
            Documents = new List<Document>();
            GrantPackageAwardCount = new GrantPackageAwardCount();
        }
        public List<Document> Documents { get; set; }
        public GrantPackageAwardCount GrantPackageAwardCount { get; set; }
    }
}