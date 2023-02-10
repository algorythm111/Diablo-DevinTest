using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Workflow.Enums;
using EM.DTO.Documents.Enums;
using EM.Entities.Importer.Enums;
using EM.Imports.Common.Services.Interfaces;
using EM.Imports.PPTContacts.DataAccess.Interfaces;
using EM.Imports.PPTContacts.DataAccess.Models;
using EM.Imports.PPTContacts.Services.Interfaces;
using EM.Utilities;
using Microsoft.Extensions.Logging;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EM.Imports.PPTContacts.Services

{
    public class ImportPPTContactsService : IImportPPTContactsService
    {
        private readonly ILogger<ImportPPTContactsService> _logger;
        private readonly IImportPPTContactsDal _importPPTContactsDal;
        private readonly IImportService _importService;
        private readonly IValidateService _validateService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;

        private readonly string[] AuthTypeValues = { "sms", "email"};
        private readonly string SMSAuthType = "sms";
        private const string DateFormatOracle = "MM/DD/YYYY";
        private enum PPTContactsErrorCode
        {
            RowError,
            InvalidClientCompanyId,
            RowLevelError,
            ValueRequired,
            DocumentManagementNotEnabled,
            InvalidEquityHolderCode,
            InvalidContactType,
            InvalidFirstName,
            InvalidLastName,
            InvalidPhone,
            InvalidEmail,
            InvalidAuthType,
            UnknownError
        }

        public ImportPPTContactsService(ILogger<ImportPPTContactsService> logger,
         IImportService importService,
         IValidateService validateService,
         ICompanyRepository companyRepository,
         IFeatureRepository featureRepository,
         IEquityHolderRepository equityHolderRepository,
         IImportPPTContactsDal importPPTContactsDal)
        {
            _logger = logger;
            _importService = importService;
            _validateService = validateService;
            _companyRepository = companyRepository;
            _featureRepository = featureRepository;
            _equityHolderRepository = equityHolderRepository;
            _importPPTContactsDal = importPPTContactsDal;
        }

        public void Import(decimal runLogId, string clientCompanyId)
        {
            var stagingInfo = _importPPTContactsDal.GetStagingInfo(runLogId).FirstOrDefault();
            int counter = 1;
            while (stagingInfo != null && stagingInfo.FirstUnprocessedFileRecordNumber.HasValue)
            {
                var result = _importPPTContactsDal.UpdateRecordStatus(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, RecordStatus.Processing);
                if (result.Successful && result.RecordsChanged > 0) //Only process the record if the status was actually updated
                {
                    var record = _importPPTContactsDal.GetRecord(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, DateFormatOracle).FirstOrDefault();
                    var keyValue = (record.FileRecNum - 2).ToString();
                    if (record == null)
                    {
                        _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)PPTContactsErrorCode.RowLevelError, errorMessage: "Staged record not found.");
                        continue;
                    }

                    var company = _companyRepository.GetCompanyByClientCompanyID(clientCompanyId);
                    if (company.Id == 0)
                    {
                        _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)PPTContactsErrorCode.InvalidClientCompanyId, errorMessage: "Client Company record not found.");
                        continue;
                    }

                    if (IsValid(record, company.Id, keyValue))
                    {
                        CreatePPTContact(record, company.Id);
                    }
                    _importPPTContactsDal.UpdateRecordStatus(record.RunLogid, record.FileRecNum, RecordStatus.Complete);

                    //TODO: Below logic was ported from the stored procedure pattern. 
                    //      Values updated can be computed from existing data.  We may want the UI to compute on page refresh instead of updated this way. 
                    if (counter % 100 == 0) _importService.UpdateRunLog(runLogId, (stagingInfo?.CompletedCount ?? 0) + 1);
                }
                stagingInfo = _importPPTContactsDal.GetStagingInfo(runLogId).FirstOrDefault();
                counter++;
            }
            _importService.UpdateRunLog(runLogId, stagingInfo?.CompletedCount ?? 0, true);
        }

        private void CreatePPTContact(PPTContactsRecord record, int companyId)
        {
            var equityholderId = _importPPTContactsDal.GetEquityHolderId(record.EquityholderCode, companyId);
            var lookUpId = _importPPTContactsDal.GetLookUpId(record.ContactType);
            var companyContactId = _importPPTContactsDal.GetCompanyContactId(record.EquityholderCode, companyId, lookUpId);
            EquityHolderBeneficiary beneficiary = new EquityHolderBeneficiary()
            {
                Lookup = new BusinessLogic.Lookup.LookupValueDomain() { Id = lookUpId },
                Contact = new BusinessLogic.CompanyContacts.ContactInfoCompanyContact()
                {
                    FirstName = record.FirstName,
                    LastName = record.LastName,
                    Email = record.Email,
                    Phone = record.Phone,
                    AuthType = record.AuthType.Equals(SMSAuthType, StringComparison.OrdinalIgnoreCase) ? RecipientAuth.SmsTwoFactor : RecipientAuth.EmailTwoFactor,
                    IsActive = true,
                    Id = companyContactId
                }
            };
            _equityHolderRepository.PersistEquityHolderBeneficiary(beneficiary, equityholderId, -1, companyId);

        }

        private bool IsValid(PPTContactsRecord record, int companyId, string keyValue)
        {
            if (IsDocumentManagementFeatureEnabledForCompany(record, companyId)
                && AllRequiredFieldsArePresentAndInCorrectFormat(record, keyValue)
                && IsValidEquityHolderCode(record, companyId, keyValue)
                & IsValidContactType(record, keyValue)
                & IsValidEmail(record, keyValue)
                & IsValidAuthType(record, keyValue)
                & IsValidPhone(record, keyValue, out string e164PhoneNumber))
            {
                record.Phone = e164PhoneNumber;
                return true;
            }
            return false;
        }

        private bool IsValidAuthType(PPTContactsRecord record, string keyValue)
        {
            if (AuthTypeValues.Any(x => x.Equals(record.AuthType.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
            _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.FieldContainsUnallowedValues, (int)PPTContactsErrorCode.InvalidAuthType, errorMessage: "AuthType should be SMS/Email", keyValue: keyValue, fieldName: nameof(record.AuthType));
            return false;
        }

        private bool IsValidEmail(PPTContactsRecord record, string keyValue)
        {
            if (new EmailAddressAttribute().IsValid(record.Email))
            {
                return true;
            }
            _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.DatatypeInvalid, (int)PPTContactsErrorCode.InvalidEmail, errorMessage: "Email format is invalid", keyValue: keyValue, fieldName: nameof(record.Email));
            return false;
        }

        private bool IsValidContactType(PPTContactsRecord record, string keyValue)
        {
            if (_importPPTContactsDal.GetBeneficiaryNames().ToList().Any(x => x.Equals(record.ContactType.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
            _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.FieldContainsUnallowedValues, (int)PPTContactsErrorCode.InvalidContactType, errorMessage: "ContactType should be Spouse/Beneficiary/Witness", keyValue: keyValue, fieldName: nameof(record.ContactType));
            return false;
        }

        private bool IsDocumentManagementFeatureEnabledForCompany(PPTContactsRecord record, int companyId)
        {
            var featureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId);
            if (featureEnabled.Enabled)
                return true;
            else
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)PPTContactsErrorCode.DocumentManagementNotEnabled, errorMessage: "Document Management feature not enabled for company");
            return false;
        }

        private bool AllRequiredFieldsArePresentAndInCorrectFormat(PPTContactsRecord record, string keyValue)
        {
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.EquityholderCode), record.EquityholderCode, keyValue)
                & _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.ContactType), record.ContactType, keyValue)
                & _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.FirstName), record.FirstName, keyValue)
                & _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.LastName), record.LastName, keyValue)
                & _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.Email), record.Email, keyValue)
                & _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.AuthType), record.AuthType, keyValue))
            {
                return true;
            }

            return false;
        }
        private bool IsValidEquityHolderCode(PPTContactsRecord record, int companyId, string keyValue)
        {
            if (_importPPTContactsDal.IsEquityHolderByCode(record.EquityholderCode, companyId))
                return true;
            else
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.RecordNotFound, (int)PPTContactsErrorCode.InvalidEquityHolderCode, errorMessage: "Equityholder Code is not valid", keyValue: keyValue, fieldName: nameof(record.EquityholderCode));
            return false;
        }

        private bool IsValidPhone(PPTContactsRecord record, string keyValue, out string e164PhoneNumber)
        {
            e164PhoneNumber = String.Empty;
            var phoneNumberUtil = new PhoneNumberUtilProxy();
            if (record.AuthType.Trim().Equals(SMSAuthType, StringComparison.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(record.Phone))
            {
                if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)PPTContactsErrorCode.ValueRequired, nameof(record.Phone), record.Phone, keyValue))
                {
                    if (!(phoneNumberUtil.TryFormatNumber(record.Phone, out e164PhoneNumber, "US") && phoneNumberUtil.IsValidNumber(e164PhoneNumber)))
                    {
                        _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.DatatypeInvalid, (int)PPTContactsErrorCode.InvalidPhone, errorMessage: "Phone Code is invalid", keyValue: keyValue, fieldName: nameof(record.Phone));
                        return false;
                    }
                }
            }
            return true;
        }
    }
}

