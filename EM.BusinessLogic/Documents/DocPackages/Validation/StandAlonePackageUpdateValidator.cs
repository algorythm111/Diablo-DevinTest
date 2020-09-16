using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class StandAlonePackageUpdateValidator : StandAlonePackageBaseValidator, IStandAlonePackageUpdateValidator
    {
        public StandAlonePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
        }
    }
}
