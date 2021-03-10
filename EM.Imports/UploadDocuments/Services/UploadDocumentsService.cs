using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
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
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Imports.UploadDocuments.Services
{
    public class UploadDocumentsService : IUploadDocumentsService
    {
        private readonly IDocumentManagementService _documentManagmentService;
        private readonly IDocumentRepository _documentRepository;
        private readonly ILogger<UploadDocumentsService> _logger;
        private readonly IUploadDocumentsDal _uploadDocumentsDal;
        private readonly IValidateService _validateService;

        private const string DateFormat = "MM/dd/yyyy";
        private const string DefaultMimeType = "application/octet-stream";
        private readonly List<string> AllowedMimeTypes;
        private readonly Dictionary<string, RecipientDynamicType> LinkTypes;
        private readonly Dictionary<int, string> Categories;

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

        public UploadDocumentsService(IDocumentManagementService documentManagmentService, IDocumentRepository documentRepository, ILogger<UploadDocumentsService> logger, IUploadDocumentsDal uploadDocumentsDal, IValidateService validateService)
        {
            _documentManagmentService = documentManagmentService;
            _documentRepository = documentRepository;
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
                { "none", RecipientDynamicType.LinkedNone },
                { "participants", RecipientDynamicType.LinkedEquityHolders }
            };
            Categories = _documentRepository.GetAvailableCategories();
            if (Categories == null) throw new NullReferenceException($"Object reference not set to an instance of an object (Object Name: {nameof(Categories)}).");
        }

        [Transaction]
        public void Import(decimal runLogId, string clientCompanyId)
        {
            ProcessUnassociatedAttachments(runLogId);
            var fileRecNum = _uploadDocumentsDal.GetUnprocessedFileRecordNumbers(runLogId).FirstOrDefault();
            while (fileRecNum.HasValue)
            {
                var result = _uploadDocumentsDal.UpdateRecordStatus(runLogId, fileRecNum.Value, RecordStatus.Processing);
                if (result.Successful && result.RecordsChanged > 0) //Only process the record if the status was actually updated
                {
                    var record = _uploadDocumentsDal.GetRecord(runLogId, fileRecNum.Value, DateFormat.ToUpperInvariant()).FirstOrDefault();
                    if (record == null)
                    {
                        _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.RowLevelError, errorMessage: "Staged record not found.");
                        continue;
                    }
                    if (IsValid(record, clientCompanyId, out decimal categoryId, out string mimeType, out RecipientDynamicType recipientDynamicType))
                    {
                        CreateDocument(record, categoryId, mimeType, recipientDynamicType);
                    }
                    result = _uploadDocumentsDal.UpdateRecordStatus(record.RunLogid, record.FileRecNum, RecordStatus.Complete);
                }
                fileRecNum = _uploadDocumentsDal.GetUnprocessedFileRecordNumbers(runLogId).FirstOrDefault();
            }
        }

        private bool CategoryIsValid(UploadDocument record, out decimal categoryId)
        {
            categoryId = 0;
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.CategoryCodeRequired, nameof(record.CategoryCode), record.CategoryCode))
            {
                var id = Categories.Where(x => x.Value.Equals(record.CategoryCode.Trim(), StringComparison.InvariantCultureIgnoreCase)).Select(x => (decimal?)x.Key).FirstOrDefault();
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
                _validateService.InsertErrorLog(runLogId, --minRowNumber, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.FileNotFoundOnTemplate, keyValue: document.Name ?? "null");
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
            using (var transaction = _uploadDocumentsDal.BeginTransaction())
            {
                try
                {
                    createResult.Add(package.Create(_documentManagmentService, 0, (int)record.CompanyId.Value));
                    if (createResult.Successful)
                    {
                        transaction.Commit();
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during save operation (FileRecNumber: {FileRecNum}).", record.FileRecNum);
                    createResult.Errors.Add("Error during save operation.");
                    transaction.Rollback();
                }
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
                _validateService.InsertErrorLog(record.RunLogid, record.FileRecNum, ImportErrorType.CustomErrorMessage, (int)UploadDocumentsErrorCode.FileNotFoundInZip, keyValue: record.FileName);
                valid = false;
            }
            return valid;
        }

        private bool GrantDateIsValid(UploadDocument record)
        {
            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedGrantDateRequired, nameof(record.LinkedGrantDate), record.LinkedGrantDate))
            {
                return _validateService.TryParseDate(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.InvalidLinkedGrantDate, nameof(record.LinkedGrantDate), record.LinkedGrantDate, DateFormat, out DateTime? date);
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
            return CategoryIsValid(record, out categoryId)
                & _validateService.CompanyExists(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.InvalidClientCompanyId, record.CompanyId, clientCompanyId)
                & FileIsValid(record, out mimeType)
                & LinkIsValid(record, out recipientDynamicType)
                & _validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.FriendlyNameRequired, nameof(record.FriendlyName), record.FriendlyName);
        }

        private bool LinkIsValid(UploadDocument record, out RecipientDynamicType recipientDynamicType)
        {
            var participantIsValid = ParticipantIsValid(record);

            if (!LinkTypeIsValid(record, out recipientDynamicType)) return false;

            if (recipientDynamicType != RecipientDynamicType.LinkedGrants) return participantIsValid;

            if (_validateService.RequiredFieldHasValue(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedGrantNumberRequired, nameof(record.LinkedGrantNumber), record.LinkedGrantNumber)
                & GrantDateIsValid(record)
                & GrantTypeIsValid(record)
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
                return _validateService.EquityHolderExists(record.RunLogid, record.FileRecNum, (int)UploadDocumentsErrorCode.LinkedParticipantId, record.EquityHolderId, record.LinkedParticipantId);
            }
            return false;
        }
    }
}
