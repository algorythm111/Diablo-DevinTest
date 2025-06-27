using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.BusinessLogic.Accounting.Validations;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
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
        public DateTime? RunTimeEnd { get; set; }
        public bool Active { get; set; }
        public bool FutureProjection { get; set; }
        public short? NumberOfFutureProjections { get; set; }
        public bool Reported { get; set; }
        public bool LifeToDate { get; set; }
        public string CreatedBy { get; set; }

        public int LockDownId { get; set; }
        public string LockDownName { get; set; }
        public bool IsNewLockdown { get; set; }
        public string Status { get; set; }
        public bool IsLive { get; set; } = false;

        public int CompanyId { get; set; }
        public int? ParticipantAttributeId { get; set; }
        public string ParticipantAttribute { get; set; }


        [Trace]
        public ISaveResult Save(IAccountingRepository accountingRepository, int fiscalPeriodId)
        {
            var fiscalPeriod = accountingRepository.GetFiscalPeriod(CompanyId, fiscalPeriodId);
            if (fiscalPeriod is null)
            {
                throw new Exception("Fiscal Period does not exist");
            }

            var exist = accountingRepository.GetPeriodEndCloseList(CompanyId, false).Any(x => x.Name == Name);
            if (exist)
            {
                return ResultErrorFactory.GetErrorResult($"Name '{Name}' already exists. Please select another Name.");
            }

            ParticipantAttributeId = accountingRepository.GetParticipantAttributeId(CompanyId) ?? 0;
            if (ParticipantAttributeId > 0)
            {
                var periodAndClose = accountingRepository?.GetPeriodEndCloseList(CompanyId, false)?.Where(x => x.Id == this.PredecessorId)?.FirstOrDefault();
                if (periodAndClose != null && periodAndClose?.ParticipantAttributeId != ParticipantAttributeId) 
                {
                    return ResultErrorFactory.GetErrorResult("A new participant attribute for financial reporting calculations has been updated, a new life to date period end close will need to be created.");
                }
            }

            StartDate = fiscalPeriod.StartDate;
            EndDate = fiscalPeriod.EndDate;
            FiscalPeriodId = fiscalPeriod.Id;
            Active = true;
            RunTimeStart = DateTime.Now;

            if (LifeToDate)
            {
                StartDate = new DateTime(1900, 1, 1);
            }

            PeriodEndClose predecessor = null;
            if (PredecessorId.HasValue)
            {
                predecessor = accountingRepository.GetPeriodEndCloseOrDefault(PredecessorId.Value);
                if (predecessor is null)
                    throw new Exception($"Predecessor {PredecessorId} does not exist");

                StartDate = predecessor.EndDate.AddDays(1);
            }
            
            if (Reported == true)
            {
                var errorMsg = CheckDuplicatedReported(accountingRepository);
                if (errorMsg != null)
                    return ResultErrorFactory.GetErrorResult(errorMsg);
            }

            if (LockDownId == 0)//Create a new Lockdown
            {
                IsNewLockdown = true; // Use this flag for FBA job
                var utcNow = DateTime.UtcNow;
                var lockDown = new LockDown
                {
                    AsOfDate = utcNow,
                    Name = $"Lockdown_{utcNow:yyyyMMdd_HHmmss}",
                    CompanyId = CompanyId,
                    CreatedBy = CreatedBy
                };
                lockDown.Save(accountingRepository);
                LockDownId = lockDown.Id;
            }

            var result = Validate(accountingRepository);
            if (result.IsValid)
            {
                var saveResult = accountingRepository.CreatePeriodEndClose(this);
                return saveResult;
            }
            else
            {
                var errResult = new ResultErrorFactory();
                return errResult.GetErrorResult(result);
            }
        }

        [Trace]
        public ISaveResult SetReported(IAccountingRepository accountingRepository, bool reported)
        {
            if (reported == true)
            {
                if(Status != "COMPLETED")
                    return ResultErrorFactory.GetErrorResult("Status is not COMPLETED. You can not set Reported = Yes.");

                var errorMsg = CheckDuplicatedReported(accountingRepository);
                if (errorMsg != null)
                    return ResultErrorFactory.GetErrorResult(errorMsg);
            }

            //save as reported
            Reported = reported;
            return accountingRepository.UpdatePeriodEndClose(this);
        }

        private string CheckDuplicatedReported(IAccountingRepository accountingRepository)
        {
            //Only one snapshot can be marked as final/reported (changing existing to non-final/not reported) per
            // Accounting Methodology (US GAAP vs IFRS
            //Only one record can be marked as ‘reported - Yes’ for each reporting period per Accounting Methodology
            var duplicateReported = accountingRepository.GetPeriodEndCloseList(CompanyId, false).FirstOrDefault(x => x.FiscalPeriodId == FiscalPeriodId
                                                                                                             && x.Reported == true
                                                                                                             && x.AccountingStandard == AccountingStandard
                                                                                                             && x.Active == true
                                                                                                             && x.Id != Id);
            if (duplicateReported != null)
            {
                return $"Only one record can be marked as ‘Reported - Yes’ for each reporting period per Accounting Methodology. Record '{duplicateReported.Name}' is already set as ‘Reported - Yes’.";
            }

            return null;
        }

        public ISaveResult ToggleActive(IAccountingRepository accountingRepository)
        {
            var newActive = !Active;
            if (newActive == false)//Activate = false
            {
                if(Reported)
                    return ResultErrorFactory.GetErrorResult($"The record (Name: {Name}) marked as ‘Reported - Yes’ cannot be marked as Inactive. If you want to deactivate please first set ‘Reported - No’.");

                //Marking a Period End Close as Inactive/Delete is done in sequence, in chronological order to
                // maintain the integrity and continuity of the data chain
                if (accountingRepository.HasNextPeriodEndClose(Id, active: true))
                {
                    return ResultErrorFactory.GetErrorResult("To mark this PEC as inactive, you must first inactive the linked PECs in Subsequent periods");
                }
            }
            else //Activate = true
            {
                //Marking a Period End Close as Active is done in sequence, in chronological order to
                // maintain the integrity and continuity of the data chain
                if (PredecessorId != null)
                {
                    var prevPec = accountingRepository.GetPeriodEndCloseOrDefault(PredecessorId.Value);
                    if (prevPec != null && prevPec.Active == false)
                    {
                        return ResultErrorFactory.GetErrorResult("To mark this PEC as Active, you must first activate the linked PECs in Previous periods");
                    }
                }
            }

            Active = newActive;
            accountingRepository.RemovePeriodEndCloseFromTransactionUsedTables(this);
            return accountingRepository.UpdatePeriodEndClose(this);
        }

        public ISaveResult RemovePeriodEndClose(IAccountingRepository accountingRepository)
        {
            if (accountingRepository.HasNextPeriodEndClose(Id, active: null))
            {
                return ResultErrorFactory.GetErrorResult("To delete this PEC, you must first delete the linked PECs in Subsequent periods");
            }

            return accountingRepository.RemovePeriodEndClose(this);
        }


        [Trace]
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
