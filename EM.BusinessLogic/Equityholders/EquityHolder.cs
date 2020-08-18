using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes;
using FluentValidation.Results;

namespace EM.BusinessLogic.Equityholders
{
    /// <summary>
    /// Aggregrate root to work with equity holders
    /// </summary>
    public class EquityHolder : BaseEntity
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(OwnerName)) return OwnerName;
                if (string.IsNullOrEmpty(FirstName) && string.IsNullOrEmpty(LastName)) return "N/A";
                return LastName + ", " + FirstName + " " + MiddleName;
            }
        }
        public int EquityHolderId { get; set; }
        public string EquityHolderCode { get; set; }        
        public string OwnerName { get; set; }
        public string NickName { get; set; }
        public string TaxID { get; set; }
        public string EmailAddress { get; set; }
        public string ReferenceField { get; set; }
        public bool PreClearanceRequired { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public string TransferAgentAccountNumber { get; set; }
        public string Comments { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public bool ValidBrokerageAccount { get; set; }

        #region Participant-level Long Shares restrictions

        public bool ProhibitEsppLongShares   { get; set; }
        public bool ProhibitOptionLongShares { get; set; }
        public bool ProhibitRsLongShares     { get; set; }

        #endregion

        public EquityHolderInfo EquityHolderInfo { get; set; }
        public EquityHolderCompanyInfo EquityHolderCompanyInfo { get; set; }
        public Address ResidentialAddress { get; set; }
        public Address BusinessAddress { get; set; }
        public List<TaxWithholding> TaxWithholdings { get; set; }
        public List<CompensationEntry> CompensationHistory { get; set; }

        public ParticipantAdvisor ParticipantAdvisor { get; set; }
        public DateTime AsOfDate { get; set; }

        public EquityHolderBrokerData EquityHolderBrokerData { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public EquityHolder()
        {
            ResidentialAddress = new Address { AddressType = AddressType.Residential };
            BusinessAddress = new Address { AddressType = AddressType.Work };
            EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
            EquityHolderInfo = new EquityHolderInfo();
            TaxWithholdings = new List<TaxWithholding>();
            CompensationHistory = new List<CompensationEntry>();
            ParticipantAdvisor = new ParticipantAdvisor();
        }


        public ISaveResult Save(IEquityHolderRepository equityHolderRepo,IAwardRepository awardRepo, IEquityHolderValidationRepository valRepo, int userId, int companyId)
        {
            // date fixup (any change here should apply to bulk edit as well!)
            if (EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                EquityHolderCompanyInfo.TerminationDate = EquityHolderCompanyInfo.StatusAsOf;
            }
            else
            {
                EquityHolderCompanyInfo.TerminationDate = null;
                EquityHolderCompanyInfo.TerminationType = null;
            }

            // see line 640 in equityholder_detail.aspx for where this came from
            if (IsValid)
            {
                if (Id == 0)
                {
                    SetHireDates();
                    var saveResult = equityHolderRepo.CreateEquityHolder(this, companyId, userId);
                    return saveResult;
                }

                // persist their updated data
                var updateResult = equityHolderRepo.UpdateEquityHolder(this, companyId, userId);

                ProcessNonEmployeeStatus(awardRepo, equityHolderRepo, userId);

                // was this user terminated?
                if (EquityHolderCompanyInfo.TerminationDate.HasValue || EquityHolderCompanyInfo.TerminationType?.Length > 0 || EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
                {

                    if (EquityHolderCompanyInfo.TerminationDateAsOf != EquityHolderCompanyInfo.TerminationTypeAsOf &&
                        EquityHolderCompanyInfo.TerminationDateAsOf != EquityHolderCompanyInfo.StatusAsOf)
                    {
                        updateResult.Errors.Add("Termination type, date, and status As Of Dates must match.");
                        return updateResult;
                    }

                    if (string.IsNullOrEmpty(EquityHolderCompanyInfo.TerminationType))
                    {
                        updateResult.Errors.Add("Termination reason required");
                        return updateResult;
                    }

                    // fire proc to do term stuff
                    //Terminate(awardRepo, valRepo,userId);
                }
                //else
                //{
                    // this all lives in Oracle today. uncomment this when we move the logic out of the database
                    // fire proc to do potential un-term stuff
                    //Unterminate();
                //}

                return updateResult;
            }
            if (CompanyId == 0) CompanyId = companyId;
            var neverBeenTerminated = equityHolderRepo.GetStatusHistory(Id, companyId).Count == 1;
            var result = Validate(valRepo, neverBeenTerminated);
            if (result.IsValid)
            {
                var saveResult = Save(equityHolderRepo, awardRepo, valRepo, userId, companyId);
                return saveResult;
            }
            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);

        }

        /// <summary>
        /// Deletes an equityholder 
        /// </summary>
        /// <param name="equityHolderRepo"></param>
        /// <returns></returns>
        public ISaveResult Delete(IEquityHolderRepository equityHolderRepo)
        {
            var result = equityHolderRepo.DeleteEquityHolder(Id, CompanyId);
            return result;
        }

        public ValidationResult Validate(IEquityHolderValidationRepository validationRepo, bool neverBeenTerminated = false)
        {
            var validator = new EquityHolderValidator(validationRepo, neverBeenTerminated);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        public List<DateTime> GetUniqueAsOfDates()
        {
            List<DateTime> asOfDates = new List<DateTime>();
            if (!asOfDates.Contains(EquityHolderInfo.AnnualSalaryAsOf.Date)) asOfDates.Add(EquityHolderInfo.AnnualSalaryAsOf.Date);
            if (!asOfDates.Contains(EquityHolderInfo.CompensationSourceAsOf.Date)) asOfDates.Add(EquityHolderInfo.CompensationSourceAsOf.Date);
            if (!asOfDates.Contains(EquityHolderInfo.CitizenshipAsOf.Date)) asOfDates.Add(EquityHolderInfo.CitizenshipAsOf.Date);
            if (!asOfDates.Contains(EquityHolderInfo.ExerciseTaxTreatmentAsOf.Date)) asOfDates.Add(EquityHolderInfo.ExerciseTaxTreatmentAsOf.Date);
            if (!asOfDates.Contains(EquityHolderInfo.ExpatriateTaxStatusAsOf.Date)) asOfDates.Add(EquityHolderInfo.ExpatriateTaxStatusAsOf.Date);
            if (!asOfDates.Contains(EquityHolderInfo.HomeCountryAsOf.Date)) asOfDates.Add(EquityHolderInfo.HomeCountryAsOf.Date);
            if (!asOfDates.Contains(EquityHolderInfo.HostCountryAsOf.Date)) asOfDates.Add(EquityHolderInfo.HostCountryAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.RelationshipAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.RelationshipAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.StatusAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.StatusAsOf.Date);
            //if (EquityHolderCompanyInfo.BranchAsOf != null && !asOfDates.Contains(EquityHolderCompanyInfo.BranchAsOf.Value.Date)) asOfDates.Add(EquityHolderCompanyInfo.BranchAsOf.Value.Date);
            //if (EquityHolderCompanyInfo.DepartmentAsOf != null && !asOfDates.Contains(EquityHolderCompanyInfo.DepartmentAsOf.Value.Date)) asOfDates.Add(EquityHolderCompanyInfo.DepartmentAsOf.Value.Date);
            //if (EquityHolderCompanyInfo.ExperienceGroupAsOf != null && !asOfDates.Contains(EquityHolderCompanyInfo.ExperienceGroupAsOf.Value.Date)) asOfDates.Add(EquityHolderCompanyInfo.ExperienceGroupAsOf.Value.Date);
            //if (EquityHolderCompanyInfo.TitleAsOf != null && !asOfDates.Contains(EquityHolderCompanyInfo.TitleAsOf.Value.Date)) asOfDates.Add(EquityHolderCompanyInfo.TitleAsOf.Value.Date);
            //if (!asOfDates.Contains(EquityHolderCompanyInfo.HireDateAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.HireDateAsOf.Date);
            //if (!asOfDates.Contains(EquityHolderCompanyInfo.TerminationDateAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.TerminationDateAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.TerminationTypeAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.TerminationTypeAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.IsDirectorAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.IsDirectorAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.IsBlackoutInsiderAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.IsBlackoutInsiderAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.IsNamedExecutiveAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.IsNamedExecutiveAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.IsOfficerAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.IsOfficerAsOf.Date);
            if (!asOfDates.Contains(EquityHolderCompanyInfo.IsSection16InsiderAsOf.Date)) asOfDates.Add(EquityHolderCompanyInfo.IsSection16InsiderAsOf.Date);
            //if (EquityHolderCompanyInfo.HireDate.HasValue) if (!asOfDates.Contains(EquityHolderCompanyInfo.HireDate.Value.Date)) asOfDates.Add(EquityHolderCompanyInfo.HireDate.Value.Date);
            asOfDates = asOfDates.Distinct().ToList();
            var badDates = asOfDates.Where(x => x.Year <= 1900).ToList();
            asOfDates.RemoveAll(x => badDates.Contains(x));
            if (asOfDates.Count == 0)
            {
                asOfDates.Add(DateTime.Now.Date);
            }

            return asOfDates;
        }

        /// <summary>
        /// This will fire during a save operation if they became a non-employee
        /// </summary>
        /// <param name="awardRepo"></param>
        /// <param name="equityHolderRepo"></param>
        /// <param name="userId"></param>
        public void ProcessNonEmployeeStatus(IAwardRepository awardRepo, IEquityHolderRepository equityHolderRepo, int userId)
        {
            // are they not an employee anymore?
            if (EquityHolderCompanyInfo.Relationship != EquityHolderRelationship.Employee)
            {
                EquityHolderCompanyInfo.IsNamedExecutive = false;
                awardRepo.ConvertActiveISOs(Id, EquityHolderCompanyInfo.RelationshipAsOf.Date);
            }
            else
            {
                // they are an employee, but do they own more than 10%?
                if (EquityHolderCompanyInfo.IsOver10PercentOwner)
                {
                    // allegedly we want to reprice active ISO's, but there is nothing in the VB code that actually does this. See Roger for details
                }
            }
        }

        private void SetHireDates()
        {
            // sets all as-of-dates to the hire date. used for creating a new participant typically
            var hireDate = EquityHolderCompanyInfo.HireDate ?? DateTime.Now.Date;
            EquityHolderCompanyInfo.RelationshipAsOf = hireDate;
            EquityHolderCompanyInfo.StatusAsOf = hireDate;
            EquityHolderCompanyInfo.HireDateAsOf = hireDate;
            EquityHolderCompanyInfo.TerminationDateAsOf = hireDate;
            EquityHolderCompanyInfo.TerminationTypeAsOf = hireDate;
            EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = hireDate;
            EquityHolderCompanyInfo.IsDirectorAsOf = hireDate;
            EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = hireDate;
            EquityHolderCompanyInfo.IsNamedExecutiveAsOf = hireDate;
            EquityHolderCompanyInfo.IsOfficerAsOf = hireDate;
            EquityHolderCompanyInfo.IsSection16InsiderAsOf = hireDate;
            EquityHolderCompanyInfo.BranchAsOf = hireDate;
            EquityHolderCompanyInfo.DepartmentAsOf = hireDate;
            EquityHolderCompanyInfo.ExperienceGroupAsOf = hireDate;
            EquityHolderCompanyInfo.TitleAsOf = hireDate;
            EquityHolderCompanyInfo.TaxEntityIDAsOf = hireDate;
            EquityHolderCompanyInfo.SectionAsOf = hireDate;
            EquityHolderCompanyInfo.SubsidiaryAsOf = hireDate;
            EquityHolderInfo.AnnualSalaryAsOf = hireDate; 
            EquityHolderInfo.CitizenshipAsOf = hireDate;
            EquityHolderInfo.CompensationSourceAsOf = hireDate;
            EquityHolderInfo.ExerciseTaxTreatmentAsOf = hireDate;
            EquityHolderInfo.ExpatriateTaxStatusAsOf = hireDate;
            EquityHolderInfo.HomeCountryAsOf = hireDate;
            EquityHolderInfo.HostCountryAsOf = hireDate;
            EquityHolderInfo.SecurityHolderCategoryAsOf = hireDate;
            EquityHolderInfo.SecurityHolderGroupAsOf = hireDate;

            EquityHolderCompanyInfo.TerminationDate = null;

        }

        /// <summary>
        /// Terminates this Equityholder. This is automatically called during a Save operation if a termination date is present
        /// </summary>
        /// <param name="awardRepo">Data store</param>
        /// <param name="valRepo"></param>
        /// <param name="userId"></param>
        private void Terminate(IAwardRepository awardRepo, IEquityHolderValidationRepository valRepo, int userId)
        {
            if (!IsValid)
            {
                var result = Validate(valRepo);
                if (!result.IsValid) throw new InvalidOperationException("Equityholder must be in a valid state prior to termination");
            }
            if (!EquityHolderCompanyInfo.TerminationDate.HasValue)
            {
                throw new InvalidOperationException("Equityholder must have a termination date prior to termination");
            }

            // void pending grants
            awardRepo.VoidPendingGrants(CompanyId,Id,userId);

            // forfeit grants and awards as per line 645 in equityholder_detail.aspx.vb
            // seems like dead code?
            //awardRepo.ForfeitOptions(Id, EquityHolderCompanyInfo.TerminationDate.Value, userId);
            //awardRepo.ForfeitAwards(CompanyId, Id, EquityHolderCompanyInfo.TerminationDate.Value);
        }

        private void Unterminate()
        {
            // this lives in Oracle today
            throw new NotImplementedException();
        }

    }
}
