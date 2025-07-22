using EM.BusinessLogic.Common;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Validation;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes;
using EM.Utilities;
using FluentValidation.Results;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Logi;
using EM.BusinessLogic.Features.Enums;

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
        public bool HasLongShareLot { get; set; }        
        public DateTime? DateOfBirth { get; set; }
        public DateTime? ParticipantRetEligibilityDate { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public DateTime? TaxationREDate { get; set; }
        public string TransferAgentAccountNumber { get; set; }
        public string Comments { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public bool ValidBrokerageAccount { get; set; }

        #region Participant-level Long Shares restrictions

        public bool ProhibitEsppLongShares { get; set; }
        public bool ProhibitOptionLongShares { get; set; }
        public bool ProhibitRsLongShares { get; set; }
        public bool ExcludeFICATax { get; set; }
        #endregion

        public EquityHolderInfo EquityHolderInfo { get; set; }
        public EquityHolderCompanyInfo EquityHolderCompanyInfo { get; set; }
        public Address ResidentialAddress { get; set; }
        public Address BusinessAddress { get; set; }
        public List<TaxWithholding> TaxWithholdings { get; set; }
        public List<CompensationEntry> CompensationHistory { get; set; }
        public List<EquityHolderBeneficiary> Beneficiaries { get; set; }

        /// <summary>
        /// A list of termination overrides used to disable the execution of termination rules for specific grants
        /// and optionally override the termination behavior for those grants.
        /// </summary>
        /// <remarks>
        /// This property is only valid when the equity holder is being terminated and must be empty otherwise.
        /// </remarks>
        public List<TerminationOverride> TerminationOverrides { get; set; }

        public ParticipantAdvisor ParticipantAdvisor { get; set; }
        public DateTime AsOfDate { get; set; }

        public EquityHolderBrokerData EquityHolderBrokerData { get; set; }
        public IList<EquityHolderAttributeMappingCreate> EquityHolderAttributes { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public string AccActivationSetting { get; set; }
        public string CompensationSourceCurrency { get; set; }
        public Address MobilityAddress { get; set; }


        public EquityHolder()
        {
            ResidentialAddress = new Address { AddressType = AddressType.Residential };
            BusinessAddress = new Address { AddressType = AddressType.Work };
            MobilityAddress = new Address { AddressType = AddressType.Mobility };
            EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
            EquityHolderInfo = new EquityHolderInfo();
            TaxWithholdings = new List<TaxWithholding>();
            CompensationHistory = new List<CompensationEntry>();
            Beneficiaries = new List<EquityHolderBeneficiary>();
            ParticipantAdvisor = new ParticipantAdvisor();
            EquityHolderAttributes = new List<EquityHolderAttributeMappingCreate>();
            TerminationOverrides = new List<TerminationOverride>();
        }


        [Trace]
        public ISaveResult Save(IEquityHolderRepository equityHolderRepo, IAwardRepository awardRepo, IEquityHolderValidationRepository valRepo, IAccountingRepository accountingRepository, IFeatureRepository featureRepository, int userId, int companyId, bool applyRetirementDatetoAllGrants = false, bool applyTaxRetirementDatetoAllGrants = false)
        {
            var phoneNumberUtil = new PhoneNumberUtilProxy();
            foreach (var beneficiary in Beneficiaries)
            {
                if (phoneNumberUtil.TryFormatNumber(beneficiary?.Contact?.Phone, out string e164PhoneNumber))
                {
                    beneficiary.Contact.Phone = e164PhoneNumber;
                }
            }

            // date fixup (any change here should apply to bulk edit as well!)
            if (EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
            {
                EquityHolderCompanyInfo.TerminationDate = EquityHolderCompanyInfo.StatusAsOf;
            }
            else
            {
                EquityHolderCompanyInfo.TerminationDate = null;
                EquityHolderCompanyInfo.TerminationType = null;
                EquityHolderCompanyInfo.TerminationTypeId = null;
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
                var updateResult = equityHolderRepo.UpdateEquityHolder(this, companyId, userId, applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants);

                ProcessNonEmployeeStatus(awardRepo, equityHolderRepo, userId);
                // if participant attributes are saved
                if(updateResult.Successful && featureRepository.IsFeatureEnabled(FeatureCode.EnableTaxRateDriver, companyId).Enabled) SetEntityCode(accountingRepository, equityHolderRepo, companyId, userId);

                // was this user terminated?
                if (EquityHolderCompanyInfo.TerminationDate.HasValue || EquityHolderCompanyInfo.TerminationType?.Length > 0 || EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
                {

                    if (EquityHolderCompanyInfo.TerminationDateAsOf != EquityHolderCompanyInfo.TerminationTypeAsOf &&
                        EquityHolderCompanyInfo.TerminationDateAsOf != EquityHolderCompanyInfo.StatusAsOf)
                    {
                        updateResult.Errors.Add("Termination type, date, and status As Of Dates must match.");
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
                var saveResult = Save(equityHolderRepo, awardRepo, valRepo, accountingRepository, featureRepository, userId, companyId, applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants);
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
        [Trace]
        public ISaveResult Delete(IEquityHolderRepository equityHolderRepo)
        {
            var result = equityHolderRepo.DeleteEquityHolder(Id, CompanyId);
            return result;
        }

        [Trace]
        public ValidationResult Validate(IEquityHolderValidationRepository validationRepo, bool neverBeenTerminated = false)
        {
            var validator = new EquityHolderValidator(validationRepo, neverBeenTerminated);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        public List<DateTime> GetUniqueAsOfDates()
        {
            List<DateTime> asOfDates = new[]
            {
                EquityHolderInfo.AnnualSalaryAsOf.Date,
                EquityHolderInfo.CompensationSourceAsOf.Date,
                EquityHolderInfo.CitizenshipAsOf.Date,
                EquityHolderInfo.ExerciseTaxTreatmentAsOf.Date,
                EquityHolderInfo.ExpatriateTaxStatusAsOf.Date,
                EquityHolderInfo.HomeCountryAsOf.Date,
                EquityHolderInfo.HostCountryAsOf.Date,
                EquityHolderInfo.Is10b51AsOf.Date,
                EquityHolderInfo.IsMobileTaxGroupAsOf.Date,
                EquityHolderInfo.TaxGroupAsOf.Date,
                EquityHolderCompanyInfo.RelationshipAsOf.Date,
                EquityHolderCompanyInfo.StatusAsOf.Date,
                EquityHolderCompanyInfo.TerminationTypeAsOf.Date,
                EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf.Date,
                EquityHolderCompanyInfo.IsDirectorAsOf.Date,
                EquityHolderCompanyInfo.IsBlackoutInsiderAsOf.Date,
                EquityHolderCompanyInfo.IsNamedExecutiveAsOf.Date,
                EquityHolderCompanyInfo.IsOfficerAsOf.Date,
                EquityHolderCompanyInfo.IsSection16InsiderAsOf.Date,
            }
            .Distinct()
            .Where(d => d.Year > 1900)
            .DefaultIfEmpty(DateTime.Now.Date)
            .ToList();

            return asOfDates;
        }

        /// <summary>
        /// This will fire during a save operation if they became a non-employee
        /// </summary>
        /// <param name="awardRepo"></param>
        /// <param name="equityHolderRepo"></param>
        /// <param name="userId"></param>
        [Trace]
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

        [Trace]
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
            EquityHolderInfo.TaxGroupAsOf = hireDate;

            EquityHolderCompanyInfo.TerminationDate = null;

        }

        /// <summary>
        /// Terminates this Equityholder. This is automatically called during a Save operation if a termination date is present
        /// </summary>
        /// <param name="awardRepo">Data store</param>
        /// <param name="valRepo"></param>
        /// <param name="userId"></param>
        [Trace]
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
            awardRepo.VoidPendingGrants(CompanyId, Id, userId);

            // forfeit grants and awards as per line 645 in equityholder_detail.aspx.vb
            // seems like dead code?
            //awardRepo.ForfeitOptions(Id, EquityHolderCompanyInfo.TerminationDate.Value, userId);
            //awardRepo.ForfeitAwards(CompanyId, Id, EquityHolderCompanyInfo.TerminationDate.Value);
        }

        [Trace]
        private void SetEntityCode(IAccountingRepository accountingRepository, IEquityHolderRepository equityHolderRepository, int companyId, int userId)
        {
            var driver = accountingRepository.GetTaxRateDriver(companyId);
            var taxRateDriverAttributeId = driver?.TaxRateDriver;
            if (!taxRateDriverAttributeId.HasValue) return;

            var taxRateDriverValue = EquityHolderAttributes.Where(x => x.AttributeId == taxRateDriverAttributeId.Value).FirstOrDefault();
            if (taxRateDriverValue == null) return;

            // Delete Existing Entities
            equityHolderRepository.DeleteTaxEntities(Id);

            // Get all Tax Driver EquityHolder attributes
            var taxRateDriverAttributeValues = equityHolderRepository.GetTaxDriverEquityHolderAttributeValues(companyId, Id, taxRateDriverAttributeId.Value);
            taxRateDriverAttributeValues.Add(new EquityHolderAttributeHistoryResult
            {
                AsOfDate = taxRateDriverValue.AsOfDate,
                Value = taxRateDriverValue.Value
            });

            // Create Tax entities if not present
            foreach (var attr in taxRateDriverAttributeValues)
            {

                if(string.IsNullOrWhiteSpace(attr.Value)) continue;

                var taxEntity = accountingRepository.GetTaxEntityByCode(companyId, attr.Value);
                var taxEntityId = -1;
                if (taxEntity == null)
                {
                    var taxEntityToAdd = new TaxEntity()
                    {
                        TaxEntityCode = attr.Value,
                        TaxEntityDescription = driver?.TaxRateDriverName,
                        CorporateDefault = false,
                        companyId = companyId,
                        LastModUserId = userId
                    };

                    taxEntityId = accountingRepository.SaveTaxEntity(taxEntityToAdd, companyId, true).CreatedIds.FirstOrDefault();
                }
                else
                {
                    taxEntityId = taxEntity.Id;
                }

                if (taxEntityId > 0)
                {
                    equityHolderRepository.UpdateTaxEntity(Id, (DateTime)attr.AsOfDate, taxEntityId, userId);
                }
            }

        }

        [Trace]
        private void Unterminate()
        {
            // this lives in Oracle today
            throw new NotImplementedException();
        }

    }
}
