using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Workflow.Enums;
using EM.DTO.Documents.Enums;
using EM.Entities.Importer.Enums;
using EM.Entities.Results;
using EM.Imports.Common.Services.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Interfaces;
using EM.Imports.UploadDocuments.DataAccess.Models;
using EM.Imports.UploadDocuments.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EM.Utilities.Extensions;

namespace EM.Imports.UploadDocuments.Services
{
    public class UploadDocumentsService : IUploadDocumentsService
    {
        private readonly IDocumentManagementService _documentManagmentService;
        private readonly IUploadDocumentsDal _uploadDocumentsDal;
        private readonly ILogger<UploadDocumentsService> _logger;
        private readonly IImportService _importService;
        private readonly IValidateService _validateService;

        private readonly string[] DateFormats = { "M/d/yyyy", "MM/d/yyyy", "M/dd/yyyy", "MM/dd/yyyy" };
        private const string DateFormatOracle = "MM/DD/YYYY";
        private const string DefaultMimeType = "application/octet-stream";
        private readonly List<string> AllowedMimeTypes;
        private readonly Dictionary<string, RecipientDynamicType> LinkTypes;
        private readonly Dictionary<decimal, string> Categories;

        private enum UploadDocumentsErrorCode
        {
            RowNumber,
            InvalidClientCompanyId,
            FileNotFoundInZip,
            FileNotFoundOnTemplate,
            FileNameRequired,
            InvalidFileType,
            FriendlyNameRequired,
            CategoryCodeRequired,
            LinkTypeRequired,
            LinkedParticipantIdRequired,
            InvalidCategoryCode,
            InvalidLinkType,
            LinkedParticipantId,
            LinkedGrantNumberRequired,
            LinkedGrantDateRequired,
            LinkedGrantTypeRequired,
            InvalidLinkedGrantType,
            InvalidLinkedGrantDate,
            LinkedGrantNumber,
            RowLevelError
        }

        public UploadDocumentsService(IDocumentManagementService documentManagmentService, IImportService importService, ILogger<UploadDocumentsService> logger, IUploadDocumentsDal uploadDocumentsDal, IValidateService validateService)
        {
            _documentManagmentService = documentManagmentService;
            _importService = importService;
            _logger = logger;
            _uploadDocumentsDal = uploadDocumentsDal;
            _validateService = validateService;
            AllowedMimeTypes = new string[]
            {
                MimeMapping.GetMimeMapping(".doc"),
                MimeMapping.GetMimeMapping(".docx"),
                MimeMapping.GetMimeMapping(".html"),
                MimeMapping.GetMimeMapping(".htm"),
                MimeMapping.GetMimeMapping(".pdf"),
            }.Distinct().ToList();
            LinkTypes = new Dictionary<string, RecipientDynamicType>()
            {
                { "grants", RecipientDynamicType.LinkedGrants },
                //{ "none", RecipientDynamicType.LinkedNone },
                { "participants", RecipientDynamicType.LinkedEquityHolders }
            };
            Categories = _uploadDocumentsDal.GetDocumentCategories()
                .ToList()
                .Where(x => !string.IsNullOrWhiteSpace(x.Prefix))
                .Select(x => new { x.CategoryId, Prefix = x.Prefix.Trim() })
                .ToDictionary(k => k.CategoryId, v => v.Prefix);
            if (Categories == null || !Categories.Any()) throw new InvalidOperationException("Document categories not found.");
        }

        [Trace]
        public void Import(decimal runLogId, string clientCompanyId)
        {
            ProcessUnassociatedAttachments(runLogId);
            var stagingInfo = _uploadDocumentsDal.GetStagingInfo(runLogId).FirstOrDefault();
            int counter = 1;
            while (stagingInfo != null && stagingInfo.FirstUnprocessedFileRecordNumber.HasValue)
            {
                var result = _uploadDocumentsDal.UpdateRecordStatus(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, RecordStatus.Processing);
                if (result.Successful && result.RecordsChanged > 0) //Only process the record if the status was actually updated
                {
                    var record = _uploadDocumentsDal.GetRecord(runLogId, stagingInfo.FirstUnprocessedFileRecordNumber.Value, DateFormatOracle).FirstOrDefault();
                    if (record == null)
                    {
                        _validateService.InsertErrorLog(runLogId, 0, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.RowLevelError, errorMessage: "Staged record not found.");
                        continue;
                    }
                    if (IsValid(record, clientCompanyId, out decimal categoryId, out string mimeType, out RecipientDynamicType recipientDynamicType))
                    {
                        CreateDocument(record, categoryId, mimeType, recipientDynamicType);
                    }
                    _uploadDocumentsDal.UpdateRecordStatus(record.RunLogid, record.FileRecNum, RecordStatus.Complete);

                    //TODO: Below logic was ported from the stored procedure pattern. 
                    //      Values updated can be computed from existing data.  We may want the UI to compute on page refresh instead of updated this way. 
                    if (counter % 100 == 0) _importService.UpdateRunLog(runLogId, (stagingInfo.CompletedCount) + 1);
                }
                stagingInfo = _uploadDocumentsDal.GetStagingInfo(runLogId).FirstOrDefault();
                counter++;
            }
            _importService.UpdateRunLog(runLogId, stagingInfo?.CompletedCount ?? 0, true);
        }

        private bool CategoryIsValid(UploadDocument record, out decimal categoryId)
        {
            categoryId = 0;
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.CategoryCodeRequired, nameof(record.CategoryCode), record.CategoryCode))
            {
                var id = Categories
                    .Where(x => x.Value.Equals(record.CategoryCode.Trim(), StringComparison.InvariantCultureIgnoreCase))
                    .Select(x => (decimal?)x.Key)
                    .FirstOrDefault();
                if (id.HasValue)
                {
                    categoryId = id.Value;
                    return true;
                }
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.FieldContainsUnallowedValues, (int)UploadDocumentsErrorCode.InvalidCategoryCode, keyValue: record.CategoryCode);
            }
            return false;
        }

        private void ProcessUnassociatedAttachments(decimal runLogId)
        {
            var minRowNumber = _uploadDocumentsDal.GetMinimumErrorLogRowNumber(runLogId);
            if (minRowNumber < 0) return;
            foreach (var document in _uploadDocumentsDal.GetUnassociatedAttachments(runLogId))
            {
                _validateService.InsertErrorLog(runLogId, --minRowNumber, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.FileNotFoundOnTemplate, keyValue: document.Name.Truncate(50) ?? "null");
            }
        }

        private void CreateDocument(UploadDocument record, decimal categoryId, string mimeType, RecipientDynamicType recipientDynamicType)
        {
            var package = new StandAlonePackage()
            {
                CompanyId = record.CompanyId.Value,
                Description = string.Empty,
                Documents = new List<Document>() { new Document()
                {
                    CategoryId = categoryId,
                    ContentLength = record.Data?.Length ?? 0,
                    ContentType = mimeType,
                    Data = record.Data,
                    Description = null,
                    DocId = null,
                    DocumentIndex = 1,
                    FileName = record.FileName,
                    Id = null,
                    Name = record.FriendlyName,
                    UseMergeTags = false
                }},
                EffectiveDate = null,
                Id = null,
                Name = "StandAlone",
                Recipients = recipientDynamicType == RecipientDynamicType.LinkedNone ? null : new List<IRecipient>() { new DynamicRecipient()
                {
                    Authentication = RecipientAuth.Portal,
                    DynamicType = recipientDynamicType,
                    Email = null,
                    FirstName = null,
                    Id = null,
                    LastName = null,
                    Links = recipientDynamicType == RecipientDynamicType.LinkedEquityHolders ?
                        new List<ILink>() { new EquityHolderLink() { EquityHolderId = record.EquityHolderId.Value, Id = null } } :
                        (record.GrantId.HasValue ?
                            new List<ILink>() { new StockOptionLink() { GrantId = record.GrantId.Value, Id = null } } :
                            new List<ILink>() { new RsAwardLink() { Id = null, RsAwardId = record.RsAwardId.Value } }),
                    Phone = null,
                    RecipientIndex = 1,
                    Role = RecipientRole.Signer,
                    SignOrder = 1
                }},
                Status = PackageStatus.PendingRelease,
            };
            var createResult = new SaveResult();
            try
            {
                createResult.Add(package.Create(_documentManagmentService, 0, (int)record.CompanyId.Value));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during save operation (FileRecNumber: {FileRecNum}).", record.FileRecNum);
                createResult.Errors.Add("Error during save operation.");
            }
            if (!createResult.Successful)
            {
                foreach (var error in createResult.Errors.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.RowLevelError, errorMessage: error);
                }
            }
        }

        private bool FileIsValid(UploadDocument record, out string mimeType)
        {
            mimeType = DefaultMimeType;
            if (!_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.FileNameRequired, nameof(record.FileName), record.FileName))
            {
                return false;
            }
            var valid = true;
            var tempMimeType = MimeMapping.GetMimeMapping(record.FileName);
            if (!string.IsNullOrWhiteSpace(tempMimeType) && AllowedMimeTypes.Contains(tempMimeType))
            {
                mimeType = tempMimeType;
            }
            else
            {
                valid = false;
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.FieldContainsUnallowedValues, (int)UploadDocumentsErrorCode.InvalidFileType, keyValue: mimeType);
            }
            if (!record.AttachmentNumber.HasValue)
            {
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.FileNotFoundInZip, keyValue: record.FileName.Truncate(50));
                valid = false;
            }
            return valid;
        }

        private bool GrantDateIsValid(UploadDocument record)
        {
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedGrantDateRequired, nameof(record.LinkedGrantDate), record.LinkedGrantDate))
            {
                return _validateService.TryParseDate(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.InvalidLinkedGrantDate, nameof(record.LinkedGrantDate), record.LinkedGrantDate, DateFormats, out DateTime? date);
            }
            return false;
        }

        private bool GrantTypeIsValid(UploadDocument record)
        {
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedGrantTypeRequired, nameof(record.LinkedGrantType), record.LinkedGrantType))
            {
                if (!string.IsNullOrWhiteSpace(record.SecondaryCode)) return true;
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.FieldContainsUnallowedValues, (int)UploadDocumentsErrorCode.InvalidLinkedGrantType, keyValue: record.LinkedGrantType);
            }
            return false;
        }

        private bool IsValid(UploadDocument record, string clientCompanyId, out decimal categoryId, out string mimeType, out RecipientDynamicType recipientDynamicType)
        {
            bool isValid = true;

            bool isCategoryValid = CategoryIsValid(record, out categoryId);
            isValid &= isCategoryValid;

            bool isCompanyIdValid = _validateService.CompanyIdHasValue(
                record.RunLogid, record.FileRecNum,
                (int)UploadDocumentsErrorCode.InvalidClientCompanyId,
                record.CompanyId, clientCompanyId);
            isValid &= isCompanyIdValid;

            bool isFileValid = FileIsValid(record, out mimeType);
            isValid &= isFileValid;

            bool isLinkValid = LinkIsValid(record, out recipientDynamicType);
            isValid &= isLinkValid;

            bool isFriendlyNameValid = _validateService.RequiredFieldHasValue(
                record.RunLogid, record.FileRecNum,
                (int)UploadDocumentsErrorCode.FriendlyNameRequired,
                nameof(record.FriendlyName), record.FriendlyName);
            isValid &= isFriendlyNameValid;

            return isValid;
        }

        private bool LinkIsValid(UploadDocument record, out RecipientDynamicType recipientDynamicType)
        {
            var participantIsValid = ParticipantIsValid(record);

            if (!LinkTypeIsValid(record, out recipientDynamicType)) return false;

            if (recipientDynamicType != RecipientDynamicType.LinkedGrants) return participantIsValid;

            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedGrantNumberRequired, nameof(record.LinkedGrantNumber), record.LinkedGrantNumber)
                && GrantDateIsValid(record)
                && GrantTypeIsValid(record)
                && participantIsValid)
            {
                if ((record.GrantId.HasValue && !record.RsAwardId.HasValue) || (!record.GrantId.HasValue && record.RsAwardId.HasValue)) return true;
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.ParentRecordNotFound, (int)UploadDocumentsErrorCode.LinkedGrantNumber, keyValue: record.LinkedGrantNumber);
            }
            return false;
        }

        private bool LinkTypeIsValid(UploadDocument record, out RecipientDynamicType recipientDynamicType)
        {
            recipientDynamicType = RecipientDynamicType.LinkedNone;
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkTypeRequired, nameof(record.LinkType), record.LinkType))
            {
                var temp = record.LinkType.Trim().ToLowerInvariant();
                if (LinkTypes.ContainsKey(temp))
                {
                    recipientDynamicType = LinkTypes[temp];
                    return true;
                }
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.FieldContainsUnallowedValues, (int)UploadDocumentsErrorCode.InvalidLinkType, keyValue: record.LinkType);
            }
            return false;
        }

        private bool ParticipantIsValid(UploadDocument record)
        {
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedParticipantIdRequired, nameof(record.LinkedParticipantId), record.LinkedParticipantId))
            {
                return _validateService.EquityHolderIdHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedParticipantId, record.EquityHolderId, record.LinkedParticipantId);
            }
            return false;
        }
    }
}
