using System;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Dividends.Validations
{
    public class DEVestingSegmentValidator : AbstractValidator<DEVestingSegment>
    {
        public DEVestingSegmentValidator()
        {
            RuleFor(x => x.Seg).NotNull();
            RuleFor(x => x.Shares).NotNull();
            RuleFor(x => x.CashDeu).NotNull();
            RuleFor(x => x.CashDeuInterest).NotNull();
            RuleFor(x => x.CashDeuCancelled).NotNull();
            RuleFor(x => x.Frequency).NotNull();
            RuleFor(x => x.VestDate).NotNull();
            RuleFor(x => x.SharesFixed).NotNull();
            RuleFor(x => x.IsShareEditable).NotNull();
            RuleFor(x => x.AsOfDate).NotNull();
        }
    }
}
