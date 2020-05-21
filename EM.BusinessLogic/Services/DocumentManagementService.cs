using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.BusinessLogic.Services
{
    public class DocumentManagementService : IDocumentManagementService
    {
        private readonly IDocumentManagementRepository _documentManagementRepository;
        private readonly IDistributionCreateValidator _distributionCreateValidator;
        private readonly IExerciseAcceptanceCreateValidator _exerciseAcceptanceCreateValidator;
        private readonly IGrantAcceptanceCreateValidator _grantAcceptanceCreateValidator;
        private readonly IGrantAcceptanceUpdateValidator _grantAcceptanceUpdateValidator;
        private readonly IPackageDeleteValidator _packageDeleteValidator;
        private readonly ISeedCapitalAcceptanceCreateValidator _seedCapitalAcceptanceCreateValidator;
        private readonly ISignatureCreateValidator _signatureCreateValidator;

        public DocumentManagementService(
            IDocumentManagementRepository documentManagementRepository,
            IDistributionCreateValidator distributionCreateValidator,
            IExerciseAcceptanceCreateValidator exerciseAcceptanceCreateValidator,
            IGrantAcceptanceCreateValidator grantAcceptanceCreateValidator,
            IGrantAcceptanceUpdateValidator grantAcceptanceUpdateValidator,
            IPackageDeleteValidator packageDeleteValidator,
            ISeedCapitalAcceptanceCreateValidator seedCapitalAcceptanceCreateValidator,
            ISignatureCreateValidator signatureCreateValidator)
        {
            _documentManagementRepository = documentManagementRepository;
            _distributionCreateValidator = distributionCreateValidator;
            _exerciseAcceptanceCreateValidator = exerciseAcceptanceCreateValidator;
            _grantAcceptanceCreateValidator = grantAcceptanceCreateValidator;
            _grantAcceptanceUpdateValidator = grantAcceptanceUpdateValidator;
            _packageDeleteValidator = packageDeleteValidator;
            _seedCapitalAcceptanceCreateValidator = seedCapitalAcceptanceCreateValidator;
            _signatureCreateValidator = signatureCreateValidator;
        }

        /// <summary>
        /// Quick and dirty for adding envelope
        /// </summary>
        /// <param name="envelope"></param>
        /// <param name="v"></param>
        public void AddEnvelope(Envelope envelope, int packageId)
        {
            this._documentManagementRepository.SaveTransaction(() =>
            {
                decimal envelopeId = _documentManagementRepository.AddEnvelope(envelope, packageId);
                envelope.Documents.ForEach(d => _documentManagementRepository.AddEnvelopeDocument(d, envelopeId));
                envelope.Recipients.ForEach(r => _documentManagementRepository.AddDocumentRecipient(r, envelopeId));
                return envelopeId;
            });
        }

        #region link
        public decimal AddNewLink(Documents.Links.EquityHolder link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(Exercise link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(Plan link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(RsAward link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(Security link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(SecurityIssue link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(SeedCapitalIssue link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(StockOption link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }
        #endregion

        #region recipient
        public decimal AddNewRecipient(CompanyContact recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }

        public decimal AddNewRecipient(DistributionGroup recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }

        public decimal AddNewRecipient(Dynamic recipient, decimal packageId, decimal userId)
        {
            var recipientId = _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
            if (recipient.Links != null)
            {
                foreach (var link in recipient.Links)
                {
                    link.AddNew(this, recipient.Id.Value, userId);
                }
            }
            return recipientId;
        }

        public decimal AddNewRecipient(Documents.Recipients.EquityHolder recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }
        #endregion

        #region package
        public void AttachPackageFiles(IList<Document> documents, HttpFileCollection files)
        {
            if (files?.AllKeys != null)
            {
                if (documents == null) documents = new List<Document>();
                HttpPostedFile file;
                foreach (var key in files.AllKeys)
                {
                    file = HttpContext.Current.Request.Files[key];
                    if (file.ContentLength <= 0) continue;
                    var buffer = new byte[file.ContentLength];
                    file.InputStream.Read(buffer, 0, file.ContentLength);
                    var matching = documents.Where(x => x.FileName == file.FileName).ToList();
                    if (matching.Count <= 0)
                    {
                        documents.Add(new Document()
                        {
                            ContentLength = file.ContentLength,
                            ContentType = file.ContentType,
                            Data = buffer,
                            FileName = file.FileName,
                            Name = file.FileName,
                            Ordinal = (ushort)(documents.Select(x => x.Ordinal).DefaultIfEmpty().Max() + 1)
                        });
                        continue;
                    }
                    foreach (var document in matching)
                    {
                        document.ContentType = file.ContentType;
                        document.Data = buffer;
                    }
                }
            }
        }

        public ISaveResult CreatePackage(Distribution package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _distributionCreateValidator.Validate, CreatePackage, () =>
            {
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    if (package.Recipients != null)
                    {
                        foreach (var recipient in package.Recipients)
                        {
                            recipient.AddNew(this, packageId, userId);
                        }
                    }
                    return packageId;
                });
            });
        }

        public ISaveResult CreatePackage(ExerciseAcceptance package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _exerciseAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                var exercisePackageCodeId = _documentManagementRepository.GetExercisePackageCodeId(companyId, package.Name);
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, exercisePackageCodeId, userId);
                    if (package.Recipients != null)
                    {
                        foreach (var recipient in package.Recipients)
                        {
                            recipient.AddNew(this, packageId, userId);
                        }
                    }
                    return packageId;
                });
            });
        }

        public ISaveResult CreatePackage(GrantAcceptance package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _grantAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                var grantPackageCodeId = _documentManagementRepository.GetGrantPackageCodeId(companyId, package.Name);
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, grantPackageCodeId, userId);
                    if (package.Recipients != null)
                    {
                        foreach (var recipient in package.Recipients)
                        {
                            recipient.AddNew(this, packageId, userId);
                        }
                    }
                    return packageId;
                });
            });
        }

        public ISaveResult CreatePackage(SeedCapitalAcceptance package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _seedCapitalAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    if (package.Recipients != null)
                    {
                        foreach (var recipient in package.Recipients)
                        {
                            recipient.AddNew(this, packageId, userId);
                        }
                    }
                    return packageId;
                });
            });
        }

        public ISaveResult CreatePackage(Signature package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _signatureCreateValidator.Validate, CreatePackage, () =>
            {
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    if (package.Recipients != null)
                    {
                        foreach (var recipient in package.Recipients)
                        {
                            recipient.AddNew(this, packageId, userId);
                        }
                    }
                    return packageId;
                });
            });
        }

        public ISaveResult DeletePackage(decimal id, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public (List<PackageDTO> pageData, int filterCount) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto)
        {
            (int totalData, List<IPackage> packages) = _documentManagementRepository.GetPackages(companyId, pageSize, page, filter ?? new Dictionary<string, List<string>>(), sortDto ?? new SortDTO());

            return (packages.Select(p => p.CreateDto(this)).ToList(), totalData);
        }

        public ISaveResult UpdatePackage(Distribution package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(ExerciseAcceptance package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(GrantAcceptance package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(SeedCapitalAcceptance package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(Signature package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region private
        private ISaveResult ValidateWrapper<T>(T package, decimal userId, decimal companyId,
            Func<T, ValidationResult> validate,
            Func<T, decimal, decimal, ISaveResult> createPackage,
            Func<ISaveResult> func) where T : PackageBase
        {
            if (package.IsValid)
            {
                return func();
            }
            package.CompanyId = companyId;
            var result = validate(package);
            package.IsValid = result.IsValid;
            return result.IsValid ? createPackage(package, userId, companyId) : new ResultErrorFactory().GetErrorResult(result);
        }
        #endregion
    }
}
