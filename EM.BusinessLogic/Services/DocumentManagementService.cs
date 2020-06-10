using AutoMapper;
using AutoMapper.QueryableExtensions.Impl;
using ComponentSpace.SAML2.Protocols;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Utilities;
using EM.Utilities.Extensions;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;

[assembly: InternalsVisibleTo("EM.Tests")]
[assembly: InternalsVisibleTo("Newtonsoft.Json")]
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
        private readonly LazyEnumLookup<RecipientDynamicType> _recipientDynamicLookup = new LazyEnumLookup<RecipientDynamicType>();
        private readonly LazyEnumLookup<PackageType> _packageTypeLookup = new LazyEnumLookup<PackageType>();
        private readonly LazyEnumLookup<PackageStatus> _packageStatusLookup = new LazyEnumLookup<PackageStatus>();
        private readonly IDocumentPackageQueryContainer<PackageDtoQuery> _getPackageQueryContainer;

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
            _getPackageQueryContainer = new PackageQueryContainer()
            {
                DistSelector = this.GetDistributionQuery(),
                ExerciseSelector = this.GetDocumentPackagesQuery(PackageType.ExerciseAcceptance),
                GrantSelector = this.GetDocumentPackagesQuery(PackageType.GrantAcceptance),
                SecurityCertificateSelector = this.GetDocumentPackagesQuery(PackageType.SecurityCertificate),
                SeedCapitalSelector = this.GetDocumentPackagesQuery(PackageType.SeedCapitalAcceptance),
                SignatureSelector = this.GetDocumentPackagesQuery(PackageType.Signature),
            };
        }

        #region link
        public decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }
        public decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }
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
                            DocumentIndex = (ushort)(documents.Select(x => x.DocumentIndex).DefaultIfEmpty().Max() + 1)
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
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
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
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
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
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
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
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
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
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });
            });
        }

        public ISaveResult DeletePackage(decimal id, decimal companyId)
        {
            PackageDtoQuery query = _documentManagementRepository.GetPackage(companyId, id, _getPackageQueryContainer);
            ValidationResult validationResult = _packageDeleteValidator.Validate(this.CreateDto(query));
            if (!validationResult.IsValid)
            {
                return new DocumentManagementSaveResult()
                {
                    CreatedIds = new List<int>(),
                    Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList(),
                    Messages = new List<string>(),
                    RecordsChanged = 0,
                    Warnings = new List<string>()
                };
            }
            _documentManagementRepository.DeletePackage(id, companyId);
            return new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                RecordsChanged = 1,
                Warnings = new List<string>()
            };
        }

        public (List<PackageDTO> pageData, int filterCount) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto)
        {
            (int totalData, List<PackageDtoQuery> packageQuery) = _documentManagementRepository.GetPackages(companyId, pageSize, page,
                _getPackageQueryContainer,
                this.GetFilters(filter),
                this.GetSort(sortDto));

            var packages = packageQuery.Select(p => this.CreateDto(p)).ToList();

            return (packages, totalData);
        }

        public PackageDTO GetPackageSummary(int companyId, int packageId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);

            return this.CreateDto(package);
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

        #region envelop
        public (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopes(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filter,
            SortDTO sortDto)
        {
            List<Expression<Func<LinkedEquityHolderEnvelopeDTO, bool>>> filters = this.GetLinkedEquityHolderFilters(filter);
            Func<IQueryable<LinkedEquityHolderEnvelopeDTO>, IQueryable<LinkedEquityHolderEnvelopeDTO>> sorter = this.GetLinkedEquityHolderSort(sortDto);

            (int filterCount, var envelopes) = _documentManagementRepository.GetLinkedEquityHolderEnvelopes(companyId, packageId,
                e => new
                {
                    PackageId = e.Package.Id,
                    PackageEffectiveDate = (DateTime?)e.Package.EffectiveDate,
                    Department = e.LinkedEquityHolderRecipient.EquityHolder.Department,
                    EquityHolderCode = e.LinkedEquityHolderRecipient.EquityHolder.EquityHolderCode,
                    EquityHolderId = e.LinkedEquityHolderRecipient.EquityHolder.Id,
                    EquityHolderStatus = e.LinkedEquityHolderRecipient.EquityHolder.EquityHolderStatus,
                    ExperienceGroup = e.LinkedEquityHolderRecipient.EquityHolder.ExperienceGroup,
                    FirstName = e.LinkedEquityHolderRecipient.EquityHolder.FirstName,
                    HireDate = e.LinkedEquityHolderRecipient.EquityHolder.HireDate,
                    JobTitle = e.LinkedEquityHolderRecipient.EquityHolder.JobTitle,
                    LastName = e.LinkedEquityHolderRecipient.EquityHolder.LastName,
                    MiddleName = e.LinkedEquityHolderRecipient.EquityHolder.MiddleName,
                    Relationship = e.LinkedEquityHolderRecipient.EquityHolder.Relationship,
                    Subsidiary = e.LinkedEquityHolderRecipient.EquityHolder.Subsidiary,
                    TerminationDate = e.LinkedEquityHolderRecipient.EquityHolder.TerminationDate,
                    e.Envelopes,
                    e.EquityHolderRecipients,
                    e.ContactRecipients,
                    e.EquityHolderContactRecipients
                },
                e => new
                {
                    PackageId = e.Package.Id,
                    PackageEffectiveDate = (DateTime?)null,
                    Department = e.LinkedEquityHolderRecipient.EquityHolder.Department,
                    EquityHolderCode = e.LinkedEquityHolderRecipient.EquityHolder.EquityHolderCode,
                    EquityHolderId = e.LinkedEquityHolderRecipient.EquityHolder.Id,
                    EquityHolderStatus = e.LinkedEquityHolderRecipient.EquityHolder.EquityHolderStatus,
                    ExperienceGroup = e.LinkedEquityHolderRecipient.EquityHolder.ExperienceGroup,
                    FirstName = e.LinkedEquityHolderRecipient.EquityHolder.FirstName,
                    HireDate = e.LinkedEquityHolderRecipient.EquityHolder.HireDate,
                    JobTitle = e.LinkedEquityHolderRecipient.EquityHolder.JobTitle,
                    LastName = e.LinkedEquityHolderRecipient.EquityHolder.LastName,
                    MiddleName = e.LinkedEquityHolderRecipient.EquityHolder.MiddleName,
                    Relationship = e.LinkedEquityHolderRecipient.EquityHolder.Relationship,
                    Subsidiary = e.LinkedEquityHolderRecipient.EquityHolder.Subsidiary,
                    TerminationDate = e.LinkedEquityHolderRecipient.EquityHolder.TerminationDate,
                    e.Envelopes,
                    e.EquityHolderRecipients,
                    e.ContactRecipients,
                    e.EquityHolderContactRecipients
                },
                q => q.OrderBy(e => e.EquityHolderId));

            var dtos = envelopes.GroupBy(e => new { PackageId = e.PackageId, EquityHolderId = e.EquityHolderId })
                 .Select(eg => new LinkedEquityHolderEnvelopeDTO()
                 {
                     Department = eg.First().Department,
                     DisplayName = $"{eg.First().LastName}, {eg.First().FirstName} {eg.First().MiddleName}",
                     EquityHolderCode = eg.First().EquityHolderCode,
                     EquityHolderId = eg.First().EquityHolderId,
                     EquityHolderStatus = eg.First().EquityHolderStatus,
                     ExperienceGroup = eg.First().ExperienceGroup,
                     FirstName = eg.First().FirstName,
                     HireDate = eg.First().HireDate,
                     JobTitle = eg.First().JobTitle,
                     LastName = eg.First().LastName,
                     MiddleName = eg.First().MiddleName,
                     Relationship = eg.First().Relationship,
                     Status = "",
                     StatusDate = null,
                     Subsidiary = eg.First().Subsidiary,
                     TerminationDate = eg.First().TerminationDate
                 }).ToList();

            return (dtos, dtos.Count);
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

        private Expression<Func<EnvelopeQuery, bool>> GetEnvelopesCompleteQuery() => e => e.Status == EnvelopeStatus.Completed;
        private Expression<Func<EnvelopeQuery, bool>> GetEnvelopesErroredQuery() => e => e.Status == EnvelopeStatus.Error;
        private Expression<Func<EnvelopeQuery, bool>> GetEnvelopesReleasedQuery() => e => e.Status != EnvelopeStatus.Processing && e.Status != EnvelopeStatus.Voided;

        private Expression<Func<DistributionPackageQuery, PackageDtoQuery>> GetDistributionQuery()
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = d.EffectiveDate,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.DynamicRecipients.Any() ? d.DynamicRecipients.FirstOrDefault().DynamicType : (RecipientDynamicType?)null,
                Name = d.Name,
                PackageType = PackageType.Distribution,
                Status = d.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released,
                TemplateDocumentCounts = d.TemplateDocuments.Count(),
                TotalCompleted = d.Envelopes.Count(this.GetEnvelopesCompleteQuery()),
                TotalErrors = d.Envelopes.Count(this.GetEnvelopesErroredQuery()),
                TotalReleased = d.Envelopes.Count(this.GetEnvelopesReleasedQuery()),
                TotalEnvelopeCount = d.Envelopes.Count(),
                PublicToParticipantPortal = d.PublicToParticipantPortal
            };
        }

        private Expression<Func<DocumentPackageQuery, PackageDtoQuery>> GetDocumentPackagesQuery(PackageType packageType)
        {
            return o => new PackageDtoQuery()
            {
                CompanyId = (int)o.CompanyId,
                Description = o.Description,
                EffectiveDate = null,
                Id = o.Id,
                LastModDateTime = o.LastModDateTime,
                LastModUserId = o.LastModUserId,
                LinkType = o.DynamicRecipients.Any() ? o.DynamicRecipients.FirstOrDefault().DynamicType : (RecipientDynamicType?)null,
                Name = o.Name,
                PackageType = packageType,
                Status = o.Envelopes.Any(this.GetEnvelopesReleasedQuery()) ? PackageStatus.Released : PackageStatus.PendingRelease,
                TemplateDocumentCounts = o.TemplateDocuments.Count(),
                TotalCompleted = o.Envelopes.Count(this.GetEnvelopesCompleteQuery()),
                TotalErrors = o.Envelopes.Count(this.GetEnvelopesErroredQuery()),
                TotalReleased = o.Envelopes.Count(this.GetEnvelopesReleasedQuery()),
                TotalEnvelopeCount = o.Envelopes.Count(),
                PublicToParticipantPortal = null
            };
        }

        private List<Expression<Func<PackageDtoQuery, bool>>> GetFilters(Dictionary<string, List<string>> filter)
        {
            return filtersEnumerable().ToList();

            IEnumerable<Expression<Func<PackageDtoQuery, bool>>> filtersEnumerable()
            {
                if (filter == null)
                {
                    yield break;
                }

                if (filter.TryGetValue(nameof(PackageDTO.Name).FormatCamelCase(), out List<string> names) && names.Any())
                {
                    string name = names.First().ToUpper();
                    yield return dto => dto.Name.ToUpper().Contains(name);
                }
                if (filter.TryGetValue(nameof(PackageDTO.LinkedType).FormatCamelCase(), out List<string> linkedTypes) && linkedTypes.Any())
                {
                    var types = linkedTypes.Select(t => t.ToUpper())
                        .Where(t => _recipientDynamicLookup.Value.ContainsKey(t))
                        .Select(t => _recipientDynamicLookup.Value[t])
                        .ToList();
                    yield return dto => types.Contains(dto.LinkType.Value);
                }
                if (filter.TryGetValue(nameof(PackageDTO.PackageType).FormatCamelCase(), out List<string> packageTypes) && packageTypes.Any())
                {
                    var types = packageTypes.Select(t => t.ToUpper())
                        .Where(t => _packageTypeLookup.Value.ContainsKey(t))
                        .Select(t => _packageTypeLookup.Value[t])
                        .ToList();
                    yield return dto => types.Contains(dto.PackageType);
                }
                if (filter.TryGetValue(nameof(PackageDTO.Status).FormatCamelCase(), out List<string> statuses) && statuses.Any())
                {
                    var status = statuses.Select(t => t.ToUpper())
                        .Where(t => _packageStatusLookup.Value.ContainsKey(t))
                        .Select(t => _packageStatusLookup.Value[t])
                        .ToList();
                    yield return dto => status.Contains(dto.Status);
                }
                if (filter.TryGetValue(nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase(), out List<string> docCount) &&
                    docCount.Any() &&
                    int.TryParse(docCount.First(), out int count))
                {
                    yield return dto => dto.TemplateDocumentCounts == count;
                }
                if (filter.TryGetValue(nameof(PackageDTO.TotalCompleted).FormatCamelCase(), out List<string> completedCounts) &&
                    completedCounts.Any() &&
                    int.TryParse(completedCounts.First(), out int completed))
                {
                    yield return dto => dto.TotalCompleted == completed;
                }
                if (filter.TryGetValue(nameof(PackageDTO.TotalReleased).FormatCamelCase(), out List<string> releasedCount) &&
                    releasedCount.Any()
                    && int.TryParse(releasedCount.First(), out int release))
                {
                    yield return dto => dto.TotalReleased == release;
                }
                if (filter.TryGetValue(nameof(PackageDTO.TotalErrors).FormatCamelCase(), out List<string> erroredCount) &&
                    erroredCount.Any() &&
                    int.TryParse(erroredCount.First(), out int error))
                {
                    yield return dto => dto.TotalErrors == error;
                }
                if (filter.TryGetValue(nameof(PackageDTO.EffectiveDate).FormatCamelCase(), out List<string> effctiveDates) && effctiveDates.Any())
                {
                    string startStr = effctiveDates.ElementAtOrDefault(0);
                    string endStr = effctiveDates.ElementAtOrDefault(1);
                    DateTime start, end;
                    start = string.IsNullOrEmpty(startStr) ? DateTime.MinValue : DateTime.TryParse(startStr, out start) ? start : DateTime.MinValue;
                    end = string.IsNullOrEmpty(endStr) ? DateTime.MaxValue : DateTime.TryParse(endStr, out end) ? end : DateTime.MaxValue;

                    yield return dto => start <= dto.EffectiveDate && dto.EffectiveDate <= end;
                }
            }
        }

        private Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>> GetSort(SortDTO sortDto)
        {
            if (sortDto == null)
            {
                return null;
            }

            if (sortDto.SortColumn == nameof(PackageDTO.Name).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.LinkedType).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.LinkType) : q.OrderBy(p => p.LinkType);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.PackageType).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.PackageType) : q.OrderBy(p => p.PackageType);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.Status).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.Status) : q.OrderBy(p => p.Status);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.TemplateDocumentCounts) : q.OrderBy(p => p.TemplateDocumentCounts);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.TotalCompleted).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.TotalCompleted) : q.OrderBy(p => p.TotalCompleted);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.TotalReleased).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.TotalReleased) : q.OrderBy(p => p.TotalReleased);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.TotalErrors).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.TotalErrors) : q.OrderBy(p => p.TotalErrors);
            }
            if (sortDto.SortColumn == nameof(PackageDTO.EffectiveDate).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(p => p.EffectiveDate) : q.OrderBy(p => p.EffectiveDate);
            }

            return null;
        }

        private PackageDTO CreateDto(PackageDtoQuery package)
        {
            return new PackageDTO()
            {
                Description = package.Description,
                Id = package.Id,
                CompanyId = package.CompanyId,
                LastModDateTime = package.LastModDateTime,
                LastModUserId = package.LastModUserId,
                LinkedType = package.LinkType.HasValue ? package.LinkType.Value.ToString() : null,
                Name = package.Name,
                PackageType = package.PackageType.ToString(),
                Status = package.Status.ToString(),
                TemplateDocumentCounts = package.TemplateDocumentCounts,
                TotalCompleted = package.TotalCompleted,
                TotalErrors = package.TotalErrors,
                TotalReleased = package.TotalReleased,
                EffectiveDate = package.EffectiveDate,
                TotalEnvelopeCount = package.TotalEnvelopeCount,
                PublicToParticipantPortal = package.PublicToParticipantPortal
            };
        }

        private Func<IQueryable<LinkedEquityHolderEnvelopeDTO>, IQueryable<LinkedEquityHolderEnvelopeDTO>> GetLinkedEquityHolderSort(SortDTO sortDto)
        {
            if (sortDto == null)
            {
                return d => d.OrderBy(e => e.DisplayName);
            }

            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.Department))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.Department) : q.OrderBy(e => e.Department);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.DisplayName))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.DisplayName) : q.OrderBy(e => e.DisplayName);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolderCode) : q.OrderBy(e => e.EquityHolderCode);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.ExperienceGroup) : q.OrderBy(e => e.ExperienceGroup);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.HireDate))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.HireDate) : q.OrderBy(e => e.HireDate);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.JobTitle))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.JobTitle) : q.OrderBy(e => e.JobTitle);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.Relationship))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.Relationship) : q.OrderBy(e => e.Relationship);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolderStatus) : q.OrderBy(e => e.EquityHolderStatus);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.Subsidiary) : q.OrderBy(e => e.Subsidiary);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate))
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.TerminationDate) : q.OrderBy(e => e.TerminationDate);
            }

            return null;
        }

        private List<Expression<Func<LinkedEquityHolderEnvelopeDTO, bool>>> GetLinkedEquityHolderFilters(Dictionary<string, List<string>> filter)
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<LinkedEquityHolderEnvelopeDTO, bool>>> GetFilters()
            {
                if (filter == null)
                {
                    yield break;
                }

                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.Department), out List<string> departments) && departments.Any())
                {
                    yield return e => departments.Contains(e.Department);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderCode), out List<string> equityHolderCodes) && equityHolderCodes.Any())
                {
                    string code = equityHolderCodes.First().ToUpper();
                    yield return e => e.EquityHolderCode.ToUpper().Contains(code);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup), out List<string> experienceGroups) && experienceGroups.Any())
                {
                    yield return e => experienceGroups.Contains(e.ExperienceGroup);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.DisplayName), out List<string> displayNames) && displayNames.Any())
                {
                    string displayName = displayNames.First().ToUpper();
                    yield return e => e.DisplayName.ToUpper().Contains(displayName);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.HireDate), out List<string> hireDates) && hireDates.Any())
                {
                    (DateTime start, DateTime end) = this.ParseDateFilter(hireDates);
                    yield return e => start <= e.HireDate && e.HireDate <= end;
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.JobTitle), out List<string> jobTitles) && jobTitles.Any())
                {
                    yield return e => jobTitles.Contains(e.JobTitle);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.Relationship), out List<string> relationships) && relationships.Any())
                {
                    yield return e => relationships.Contains(e.Relationship);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus), out List<string> statuses) && statuses.Any())
                {
                    yield return e => statuses.Contains(e.EquityHolderStatus);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary), out List<string> subsidiaries) && subsidiaries.Any())
                {
                    yield return e => subsidiaries.Contains(e.Subsidiary);
                }
                if (TryGet(nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate), out List<string> terminationDates) && terminationDates.Any())
                {
                    (DateTime start, DateTime end) = this.ParseDateFilter(terminationDates);
                    yield return e => start <= e.TerminationDate && e.TerminationDate <= end;
                }
            }

            bool TryGet(string property, out List<string> values)
            {
                return filter.TryGetValue(property.FormatCamelCase(), out values);
            }
        }

        //private Func<IQueryable<LinkedEquityHolderQuery>, IQueryable<LinkedEquityHolderEnvelopeDTO>> GetLinkedEnvelopesQuery(PackageDtoQuery package)
        //{
        //    Expression<Func<EnvelopeQuery, EnvelopeQueryDto>> envelopeQuery = this.GetEnvelopeQuery();
        //    return query => query
        //    .Select(eq => new
        //    {
        //        Query = eq,
        //        DistributionRecipients = eq.CompanyContacts.SelectMany(cc => cc.DistributionGroups.Select(dg => new
        //        {
        //            CompanyContact = cc,
        //            DistributionGroupId = dg.Id,
        //        }))
        //        .Join(eq.PackageDistributionGroupRecipients, cc => cc.DistributionGroupId, r => r.DistributionGroupId, (cc, r) => new
        //        {
        //            CompanyContact = cc.CompanyContact,
        //            AuthType = r.AuthType
        //        })
        //        .AsQueryable()
        //    })
        //    .Select(eq => new
        //    {
        //        EquityHolderId = eq.Query.EquityHolderId,
        //        FirstName = eq.Query.FirstName,
        //        MiddleName = eq.Query.MiddleName,
        //        LastName = eq.Query.LastName,
        //        EquityHolderCode = eq.Query.EquityHolderCode,
        //        HireDate = eq.Query.HireDate,
        //        Relationship = eq.Query.Relationship,
        //        EquityHolderStatus = eq.Query.EquityHolderStatus,
        //        DisplayName = eq.Query.LastName + ", " + eq.Query.FirstName + " " + eq.Query.MiddleName,
        //        Department = eq.Query.Departments.FirstOrDefault(d => d.AsOfDate == eq.Query.Departments.Where(d1 => d1.AsOfDate < DateTime.Now).Max(d1 => d1.AsOfDate)).Value,
        //        ExperienceGroup = eq.Query.ExperienceGroups.FirstOrDefault(eg => eg.AsOfDate == eq.Query.ExperienceGroups.Where(eg1 => eg1.AsOfDate < DateTime.Now).Max(d1 => d1.AsOfDate)).Value,
        //        JobTitle = eq.Query.JobTitles.FirstOrDefault(d => d.AsOfDate == eq.Query.JobTitles.Where(d1 => d1.AsOfDate < DateTime.Now).Max(d1 => d1.AsOfDate)).Value,
        //        Subsidiary = eq.Query.Subsidiaries.FirstOrDefault(d => d.AsOfDate == eq.Query.Subsidiaries.Where(d1 => d1.AsOfDate < DateTime.Now).Max(d1 => d1.AsOfDate)).Value,
        //        TerminationDate = eq.Query.TerminationDate,
        //        PackageRecipients = eq.Query.PackageCompanyContactRecipients.Select(cr => new
        //        {
        //            Email = cr.CompanyContact.CompanyContactInfo == null ? cr.CompanyContact.EquityHolder.Email : cr.CompanyContact.CompanyContactInfo.EmailAddress,
        //            Cell = cr.CompanyContact.CompanyContactInfo == null ? cr.CompanyContact.EquityHolder.HomeCellPhone : cr.CompanyContact.CompanyContactInfo.CellPhone,
        //            AuthType = cr.AuthType,
        //        }).Union(eq.Query.PackageEquityHolderRecipients.Select(eqr => new
        //        {
        //            Email = eqr.EquityHolder.Email,
        //            Cell = eqr.EquityHolder.HomeCellPhone,
        //            AuthType = eqr.AuthType
        //        })).Union(eq.DistributionRecipients.Select(dr => new
        //        {
        //            Email = dr.CompanyContact.CompanyContactInfo == null ? dr.CompanyContact.EquityHolder.Email : dr.CompanyContact.CompanyContactInfo.EmailAddress,
        //            Cell = dr.CompanyContact.CompanyContactInfo == null ? dr.CompanyContact.EquityHolder.HomeCellPhone : dr.CompanyContact.CompanyContactInfo.CellPhone,
        //            AuthType = dr.AuthType
        //        })).AsQueryable(),
        //        PackageEnvelopeRecipients = eq.Query.PackageEnvelopes.SelectMany(e => e.Recipients.Select(r => new
        //        {
        //            e.Status,
        //            e.StatusLastModDateTime,
        //            r.EquityHolderId
        //        })).AsQueryable()
        //    })
        //    .Select(a => new LinkedEquityHolderEnvelopeQueryDTO()
        //    {
        //        Department = a.Department,
        //        DisplayName = a.DisplayName,
        //        EnvelopeStatus = package.PackageType == PackageType.Distribution ?
        //            package.EffectiveDate > DateTime.Now ? EnvelopeStatus.Pending : EnvelopeStatus.Released :
        //            a.PackageEnvelopeRecipients.Any(per => per.EquityHolderId == a.EquityHolderId) ?
        //                a.PackageEnvelopeRecipients.Where(per => per.EquityHolderId == a.EquityHolderId).OrderBy(per => per.Status == EnvelopeStatus.Voided ? 1 : 0).FirstOrDefault().Status :
        //                a.PackageRecipients.Any(pr => string.IsNullOrEmpty(pr.Email) || (pr.AuthType == RecipientAuth.SmsTwoFactor && string.IsNullOrEmpty(pr.Cell))) ? EnvelopeStatus.Invalid : EnvelopeStatus.Pending,
        //        EquityHolderCode = a.EquityHolderCode,
        //        EquityHolderStatus = a.EquityHolderStatus,
        //        ExperienceGroup = a.ExperienceGroup,
        //        FirstName = a.FirstName,
        //        HireDate = a.HireDate,
        //        JobTitle = a.JobTitle,
        //        LastName = a.LastName,
        //        MiddleName = a.MiddleName,
        //        Relationship = a.Relationship,
        //        //Status = a.EquityHolderStatus
        //        StatusDate = package.PackageType == PackageType.Distribution ?
        //            package.EffectiveDate > DateTime.Now ? null : package.EffectiveDate :
        //            a.PackageEnvelopeRecipients.Any() ? (DateTime?)a.PackageEnvelopeRecipients.Max(per => per.StatusLastModDateTime) : null,
        //        Subsidiary = a.Subsidiary,
        //        TerminationDate = a.TerminationDate
        //    }).AsQueryable();
        //}

        private (DateTime start, DateTime end) ParseDateFilter(List<string> filterVals)
        {
            string startStr = filterVals.ElementAtOrDefault(0);
            string endStr = filterVals.ElementAtOrDefault(1);
            DateTime start, end;
            start = DateTime.TryParse(startStr, out start) ? start : DateTime.MinValue;
            end = DateTime.TryParse(endStr, out end) ? end : DateTime.MaxValue;

            return (start, end);
        }
        #endregion

        private class DocumentManagementSaveResult : ISaveResult
        {
            public bool Successful { get; }
            public IList<string> Errors { get; set; }
            public IList<string> Messages { get; set; }
            public IList<string> Warnings { get; set; }
            public int RecordsChanged { get; set; }
            public List<int> CreatedIds { get; set; }
        }

        private class PackageQueryContainer : IDocumentPackageQueryContainer<PackageDtoQuery>
        {
            public Expression<Func<DistributionPackageQuery, PackageDtoQuery>> DistSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> ExerciseSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> GrantSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> SecurityCertificateSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> SeedCapitalSelector { get; set; }
            public Expression<Func<DocumentPackageQuery, PackageDtoQuery>> SignatureSelector { get; set; }
        }

        internal class PackageDtoQuery
        {
            public int CompanyId { get; set; }
            public string Description { get; set; }
            public DateTime LastModDateTime { get; set; }
            public int LastModUserId { get; set; }
            public string Name { get; set; }
            public PackageType PackageType { get; set; }
            public PackageStatus Status { get; set; }
            public int TemplateDocumentCounts { get; set; }
            public int TotalCompleted { get; set; }
            public int TotalErrors { get; set; }
            public int TotalReleased { get; set; }
            public RecipientDynamicType? LinkType { get; set; }
            public DateTime? EffectiveDate { get; set; }
            public int TotalEnvelopeCount { get; set; }
            public bool? PublicToParticipantPortal { get; set; }
            public decimal Id { get; set; }
        }
    }
}
