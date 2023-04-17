using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.DocPackages
{
    public class ReleasePackages
    {
        public IList<int> PackageIds { get; set; } = new List<int>();
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int CompanyId { get; set; }
    }
}
