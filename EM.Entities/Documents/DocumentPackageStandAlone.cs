using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DocumentPackageStandAlone : DocumentPackageExtended
    {
        public override PackageType PackageType { get; } = PackageType.StandAlone;
    }
}
