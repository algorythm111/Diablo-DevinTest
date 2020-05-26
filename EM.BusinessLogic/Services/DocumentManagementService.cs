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
        private readonly IDistributionPackageCreateValidator _distributionCreateValidator;
        private readonly IExerciseAcceptancePackageCreateValidator _exerciseAcceptanceCreateValidator;
        private readonly IGrantAcceptancePackageCreateValidator _grantAcceptanceCreateValidator;
        private readonly IGrantAcceptancePackageUpdateValidator _grantAcceptanceUpdateValidator;
        private readonly ISecurityCertificatePackageCreateValidator _securityCertificatePackageCreateValidator;
        private readonly IPackageDeleteValidator _packageDeleteValidator;
        private readonly ISeedCapitalAcceptancePackageCreateValidator _seedCapitalAcceptanceCreateValidator;
        private readonly ISignaturePackageCreateValidator _signatureCreateValidator;

        public DocumentManagementService(
            IDocumentManagementRepository documentManagementRepository,
            IDistributionPackageCreateValidator distributionCreateValidator,
            IExerciseAcceptancePackageCreateValidator exerciseAcceptanceCreateValidator,
            IGrantAcceptancePackageCreateValidator grantAcceptanceCreateValidator,
            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator,
            ISecurityCertificatePackageCreateValidator securityCertificatePackageCreateValidator,
            IPackageDeleteValidator packageDeleteValidator,
            ISeedCapitalAcceptancePackageCreateValidator seedCapitalAcceptanceCreateValidator,
            ISignaturePackageCreateValidator signatureCreateValidator)
        {
            _documentManagementRepository = documentManagementRepository;
            _distributionCreateValidator = distributionCreateValidator;
            _exerciseAcceptanceCreateValidator = exerciseAcceptanceCreateValidator;
            _grantAcceptanceCreateValidator = grantAcceptanceCreateValidator;
            _grantAcceptanceUpdateValidator = grantAcceptanceUpdateValidator;
            _securityCertificatePackageCreateValidator = securityCertificatePackageCreateValidator;
            _packageDeleteValidator = packageDeleteValidator;
            _seedCapitalAcceptanceCreateValidator = seedCapitalAcceptanceCreateValidator;
            _signatureCreateValidator = signatureCreateValidator;
        }


        #region link
        public decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        public decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }
        #endregion

        #region recipient
        public decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }

        public decimal AddNewRecipient(DistributionGroupRecipient recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }

        public decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId)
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

        public decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId)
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

        public PackageDTO CreateDto(SeedCapitalAcceptance seedCapitalAcceptance)
        {
            return new PackageDTO()
            {
                Description = seedCapitalAcceptance.Description,
                Id = seedCapitalAcceptance.Id,
                LastModDateTime = DateTime.Now,
                LastModUserId = 0,
                LinkedType = "",
                Name = seedCapitalAcceptance.Name,
                Status = "",
                TotalCompleted = 0,
                TotalReleased = 0,
                Type = ""
            };
        }

        public PackageDTO CreateDto(GrantAcceptance grantAcceptance)
        {
            return new PackageDTO()
            {
                Description = grantAcceptance.Description,
                Id = grantAcceptance.Id,
                LastModDateTime = DateTime.Now,
                LastModUserId = 0,
                LinkedType = "",
                Name = grantAcceptance.Name,
                Status = "",
                TotalCompleted = 0,
                TotalReleased = 0,
                Type = ""
            };
        }

        public PackageDTO CreateDto(ExerciseAcceptance exerciseAcceptance)
        {
            return new PackageDTO()
            {
                Description = exerciseAcceptance.Description,
                Id = exerciseAcceptance.Id,
                LastModDateTime = DateTime.Now,
                LastModUserId = 0,
                LinkedType = "",
                Name = exerciseAcceptance.Name,
                Status = "",
                TotalCompleted = 0,
                TotalReleased = 0,
                Type = ""
            };
        }

        public PackageDTO CreateDto(Signature signature)
        {
            return new PackageDTO()
            {
                Description = signature.Description,
                Id = signature.Id,
                LastModDateTime = DateTime.Now,
                LastModUserId = 0,
                LinkedType = "",
                Name = signature.Name,
                Status = "",
                TotalCompleted = 0,
                TotalReleased = 0,
                Type = ""
            };
        }

        public PackageDTO CreateDto(Distribution distribution)
        {
            return new PackageDTO()
            {
                Description = distribution.Description,
                Id = distribution.Id,
                LastModDateTime = DateTime.Now,
                LastModUserId = 0,
                LinkedType = "",
                Name = distribution.Name,
                Status = "",
                TotalCompleted = 0,
                TotalReleased = 0,
                Type = ""
            };
        }

        public ISaveResult CreatePackage(DistributionPackage package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _distributionCreateValidator.Validate, CreatePackage, () =>
            {
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var createdIds = new List<decimal>();
                    decimal packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    createdIds.Add(packageId);
                    package.Documents?.ForEach(doc => createdIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, packageId, userId)));
                    package.Recipients?.ForEach(r => createdIds.Add(r.AddNew(this, packageId, userId)));

                    return createdIds;
                });
            });
        }

        public ISaveResult CreatePackage(ExerciseAcceptancePackage package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _exerciseAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                var exercisePackageCodeId = _documentManagementRepository.GetExercisePackageCodeId(companyId, package.Name);
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, exercisePackageCodeId, userId);
                    return new List<decimal>() { packageId }.Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId))).ToList();
                });
            });
        }

        public ISaveResult CreatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _grantAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                var grantPackageCodeId = _documentManagementRepository.GetGrantPackageCodeId(companyId, package.Name);
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, grantPackageCodeId, userId);
                    return new List<decimal>() { packageId }.Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId))).ToList();
                });
            });
        }

        public ISaveResult CreatePackage(SecurityCertificatePackage package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _securityCertificatePackageCreateValidator.Validate, CreatePackage, () =>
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

        public ISaveResult CreatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _seedCapitalAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    return new List<decimal>() { packageId }.Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId))).ToList();
                });
            });
        }

        public ISaveResult CreatePackage(SignaturePackage package, decimal userId, decimal companyId)
        {
            return ValidateWrapper(package, userId, companyId, _signatureCreateValidator.Validate, CreatePackage, () =>
            {
                return _documentManagementRepository.SaveTransaction(() =>
                {
                    decimal packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    return new List<decimal>() { packageId }.Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId))).ToList();
                });
            });
        }

        public ISaveResult DeletePackage(decimal id, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public (List<PackageDTO> pageData, int filterCount) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto)
        {
            (int totalData, List<IPackage> packages) = _documentManagementRepository.GetPackages(companyId, pageSize, page,
                filter ?? new Dictionary<string, List<string>>(),
                sortDto ?? new SortDTO());

            return (packages.Select(p => p.CreateDto(this)).ToList(), totalData);
        }

        public ISaveResult UpdatePackage(DistributionPackage package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(ExerciseAcceptancePackage package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId)
        {
            throw new NotImplementedException();
        }

        public ISaveResult UpdatePackage(SignaturePackage package, decimal userId, decimal companyId)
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
