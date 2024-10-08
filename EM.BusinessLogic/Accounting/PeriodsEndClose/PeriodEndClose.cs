using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;
using System;
using System.Linq;

namespace EM.BusinessLogic.Accounting.PeriodsEndClose
{
    public class PeriodEndClose : BaseEntity
    {
        public string Name { get; set; }
        public int FiscalPeriodId { get; set; }
        public int? PredecessorId { get; set; }
        public string PredecessorName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string AccountingStandard { get; set; }

        public DateTime RunTimeStart { get; set; }
        public DateTime RunTimeEnd { get; set; }
        public bool Active { get; set; }
        public bool FutureProjection { get; set; }
        public bool Reported { get; set; }
        public string CreatedBy { get; set; }

        public int LockDownId { get; set; }
        public string LockDownName { get; set; }

        public int CompanyId { get; set; }


        [Transaction]
        public ISaveResult Save(IAccountingRepository accountingRepository, int fiscalPeriodId)
        {
            var fiscalPeriod = accountingRepository.GetFiscalPeriod(CompanyId, fiscalPeriodId);
            if (fiscalPeriod is null)
            {
                throw new Exception("Fiscal Period does not exist");
            }

            StartDate = fiscalPeriod.StartDate;
            EndDate = fiscalPeriod.EndDate;
            FiscalPeriodId = fiscalPeriod.Id;
            Name = CreateName(fiscalPeriod);
            Active = true;
            RunTimeStart = DateTime.Now;

            if (PredecessorId.HasValue)
            {
                var prev = new PeriodEndClose(){EndDate = fiscalPeriod.EndDate }; //TODO: get prev period End close from DB
                StartDate = prev.EndDate;
            }

            var result = Validate(accountingRepository);
            if (result.IsValid)
            {
                return accountingRepository.CreatePeriodEndClose(this);
            }
            else
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(result);
            }
        }

        [Transaction]
        public ISaveResult SetAsReported(IAccountingRepository accountingRepository)
        {
            //Only one record can be marked as ‘reported - Yes’ for each reporting period per Accounting Methodology
            var duplicateReported = accountingRepository.GetPeriodEndCloseList(CompanyId).FirstOrDefault(x => x.FiscalPeriodId == FiscalPeriodId
                                                                                                              && x.AccountingStandard == AccountingStandard 
                                                                                                              && x.Id != Id);
            if (duplicateReported == null)
            {
                //save as reported
                Reported = true;
                return accountingRepository.UpdatePeriodEndClose(this);
            }
            else
            {
                return ResultErrorFactory.GetErrorResult("Only one record can be marked as ‘Reported - Yes’ for each reporting period per Accounting Methodology. An existing record is already set as ‘Reported - Yes’.");
            }
        }

        public ISaveResult SetAsInactive(IAccountingRepository accountingRepository)
        {
            Active = false;
            return accountingRepository.UpdatePeriodEndClose(this);
        }

        [Transaction]
        private ValidationResult Validate(IAccountingRepository accountingRepository)
        {
            var validator = new PeriodEndCloseValidator(accountingRepository);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        private string CreateName(FiscalPeriod fiscalPeriod)
        {
            var now = DateTime.Now;
            return $"{fiscalPeriod.FiscalPeriodCode}_{AccountingStandard}_{now:MMddyyyy_HHmm}_{Name}"; //2023Y_FAS_08062024_1146AM_Abbas
        }
    }
}
