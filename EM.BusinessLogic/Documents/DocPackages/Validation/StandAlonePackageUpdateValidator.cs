using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class StandAlonePackageUpdateValidator : PackageBaseValidator<StandAlonePackage>, IStandAlonePackageUpdateValidator
    {
        public StandAlonePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
        }
    }
}
