using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Documents
{
    public class GrantPackageCode : LookupValueDomain
    {
        public string PackageName { get; set; }
        public int? PackageId { get; set; }
    }
}
