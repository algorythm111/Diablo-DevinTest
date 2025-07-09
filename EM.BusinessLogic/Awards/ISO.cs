using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Transactions;
using FluentValidation.Results;

namespace EM.BusinessLogic.Awards
{
    /// <summary>
    /// Incentive Stock Option
    /// </summary>
    public class ISO : StockOption
    {
        public override AwardType AwardType => AwardType.ISO;
        public bool TaxAsNQSO { get; set; }
        public bool ExcludeFromISOSplit { get; set; }
        public bool RelatedISOSplitGrantPresent { get; set; }
        public List<ISODisqualifyingDisposition> ISODisqualifyingDispositions { get; set; }

        public ISO()
        {
            ISODisqualifyingDispositions = new List<ISODisqualifyingDisposition>();
        }

        public override ValidationResult Validate(IAwardValidationRepository repo)
        {
            var validator = new ISOValidator(repo);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }


        /// <summary>
        /// this sets the iso grant price depending on whether the grant is 10% owner or not
        /// </summary>
        /// <param name="marketPrice"></param>
        public void SetGrantPrice(IAwardRepository repo, decimal marketPrice)
        {
            GrantPrice = repo.GetIsoGrantPrice(EquityHolder, GrantPrice, marketPrice);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="repo"></param>
        /// <param name="valRepo"></param>
        /// <param name="planRepo"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        public override ISaveResult Save(IAwardRepository repo, IAwardValidationRepository valRepo, IPlanRepository planRepo, int userId,int companyId)
        {
            if (IsValid)
            {
                var saveResult = base.Save(repo, valRepo, planRepo, userId, companyId);

                if (Id != 0 && saveResult.Successful)
                {
                    var message = repo.ISO422Adjustment(Id, companyId, userId);
                    if (message.ToUpper() == "ISO" || message.ToUpper() == "NQSO")
                    {
                        saveResult.Warnings.Add("IRC 422(d) non - compliance detected.");
                    }
                }

                return saveResult;
            }

            if (Id == 0) CompanyId = companyId;
            var result = Validate(valRepo);
            if (result.IsValid)
            {
                var saveResult = Save(repo, valRepo, planRepo, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);

        }


        public ISaveResult AddDisqualifyingDisposition(ISODisqualifyingDisposition isodd, int companyId, int userId, IAwardRepository repo)
        {
            List<string> errors = new List<string>();
            if (isodd.DispositionDate < GrantDate) errors.Add("Disposition cannot be earlier than grant date.");
            if (isodd.SharesDisposed > ExercisedShares - ISODisqualifyingDispositions.Sum(x=>x.SharesDisposed)) errors.Add("Shares disposed cannot be more than shares available.");
            if (errors.Any())
            {
                var errFac = new ResultErrorFactory();
                return errFac.GetErrorResult(errors);
            }

            var result = repo.CreateISODisqualifyingDisposition(companyId, Id, userId, isodd);
            return result;
        }

        public ISaveResult DeleteDisqualifyingDisposition(int isoddId, int companyId, IAwardRepository repo)
        {
            var existingISOdds = repo.GetISODisqualifyingDispositions(companyId, Id);
            if (existingISOdds.Any(x => x.Id == isoddId))
            {
                var result = repo.DeleteISODisqualifyingDisposition(isoddId);
                return result;
            }
            var errFac = new ResultErrorFactory();
            var errs = new List<string> {""};
            return errFac.GetErrorResult(errs);
        }

        public ISaveResult UpdateDisqualifyingDisposition(int existingISOddId, ISODisqualifyingDisposition isodd,
            int companyId, int userId,
            IAwardRepository repo)
        {
            List<string> errors = new List<string>();
            if (isodd.DispositionDate < GrantDate) errors.Add("Disposition cannot be earlier than grant date.");
            if (isodd.SharesDisposed > ShareBalance) errors.Add("Shares disposed cannot be more than shares available.");
            if (errors.Any())
            {
                var errFac = new ResultErrorFactory();
                return errFac.GetErrorResult(errors);
            }

            var result = repo.UpdateISODisqualifyingDisposition(companyId, userId, isodd);
            return result;
        }

        public override void Exercise()
        {
            // TODO exercise the ISO
            // TODO be aware of exercise dates for tax purposes. gotta hold these things for a bit!
            // TODO be aware of the 100K limit per calendar year
            // Cannot dispose of any shares to keep ISO treatment. Anything disposed (like WHTC) loses tax benefit
            // must track dispositions for tax stuff for issuers
        }

        public override void Forfeit()
        {
            throw new NotImplementedException();
        }

        public override void Transfer()
        {
            throw new NotImplementedException();
        }

        public override void Reprice()
        {
            // TODO reprice the ISO 
        }
    }
}
