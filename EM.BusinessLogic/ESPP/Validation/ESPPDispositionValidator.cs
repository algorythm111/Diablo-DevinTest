using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;


namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPDispositionValidator : AbstractValidator<ESPPDisposition>
    {
        public ESPPDispositionValidator(IESPPValidationRepository validationRepository)
        {
            RuleFor(x => x).Must(x => IsDispositionNumberUnique(x.DispositionNumber, x.EquityHolder.Id, x.DispositionId, validationRepository)).WithMessage("Disposition number must be unique for the equityholder.");
            RuleFor(x => x.DispositionNumber != null);
            RuleFor(x => x.DispositionDate != null);
            RuleFor(x => x.Shares > 0);
            RuleFor(x => x.DispositionPrice > 0);
        }

        public bool IsDispositionNumberUnique(string dispNumber, int eqhId, int dispId, IESPPValidationRepository repo)
        {
            return repo.IsDispositionNumberUnique(dispNumber, eqhId , dispId);
        }


    }
}
