using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Factories.Interfaces;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Documents.Recipients.Validation;
using EM.BusinessLogic.Documents.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageBaseValidator<T> : AbstractValidator<T> where T : PackageBase
    {
        public PackageBaseValidator(IDocumentManagementRepository documentManagementRepository, IDocumentManagementQueryFactory documentManagementQueryFactory)
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleForEach(x => x.Documents).SetValidator(new DocumentValidator());
            RuleForEach(x => x.Recipients).SetValidator(x => new PolymorphicValidator<IRecipient>()
                .Add(new CompanyContactRecipientValidator())
                .Add(new DynamicRecipientValidator(x, documentManagementRepository, documentManagementQueryFactory))
                .Add(new EquityHolderRecipientValidator()));
        }
    }
}
