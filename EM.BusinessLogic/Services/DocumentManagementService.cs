using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Envelopes.Validation.Interfaces;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.DTO.Documents.PackageLinkDetail;
using EM.DTO.Lookup;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using EM.Utilities;
using EM.Utilities.Extensions;
using EM.Utilities.Interfaces;
using FluentValidation.Results;
using LinqKit;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using DocLib = Certent.EM.DocumentManagement.Abstractions;
using Document = EM.BusinessLogic.Documents.Document;

[assembly: InternalsVisibleTo("EM.Tests")]
[assembly: InternalsVisibleTo("Newtonsoft.Json")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")] // for unit tests
namespace EM.BusinessLogic.Services
{
    public class DocumentManagementService : IDocumentManagementService
    {
        private readonly IDocumentManagementRepository _documentManagementRepository;
        private readonly IDistributionPackageCreateValidator _distributionCreateValidator;
        private readonly IDistributionPackageUpdateValidator _distributionUpgradeValidator;
        private readonly IEnvelopeEventValidator _envelopeEventValidator;
        private readonly IExerciseAgreementPackageCreateValidator _exerciseAgreementCreateValidator;
        private readonly IExerciseAgreementPackageUpdateValidator _exerciseAgreementUpdateValidator;
        private readonly IGrantAcceptancePackageCreateValidator _grantAcceptanceCreateValidator;
        private readonly IGrantAcceptancePackageUpdateValidator _grantAcceptanceUpdateValidator;
        private readonly ICertificateRepresentationPackageCreateValidator _certificateRepresentationPackageCreateValidator;
        private readonly ICertificateRepresentationPackageUpdateValidator _certificateRepresentationPackageUpdateValidator;
        private readonly IPackageDeleteValidator _packageDeleteValidator;
        private readonly ISeedCapitalAcceptancePackageCreateValidator _seedCapitalAcceptanceCreateValidator;
        private readonly ISeedCapitalAcceptancePackageUpdateValidator _seedCapitalAcceptancePackageUpdateValidator;
        private readonly ISignaturePackageCreateValidator _signatureCreateValidator;
        private readonly ISignaturePackageUpdateValidator _signatureUpdateValidator;
        private readonly IStandAlonePackageCreateValidator _standAloneCreateValidator;
        private readonly LazyEnumLookup<AwardType> _awardTypeLookup = new LazyEnumLookup<AwardType>();
        private readonly LazyEnumLookup<EnvelopeEventType> _envelopeEventTypeLookup = new LazyEnumLookup<EnvelopeEventType>();
        private readonly LazyEnumLookup<EnvelopeMessageType> _envelopeMessageTypeLookup = new LazyEnumLookup<EnvelopeMessageType>();
        private readonly LazyEnumLookup<EnvelopeStatus> _envelopeStatusLookup = new LazyEnumLookup<EnvelopeStatus>();
        private readonly LazyEnumLookup<EquityHolderRelationship> _eqhRelationshipLookup = new LazyEnumLookup<EquityHolderRelationship>();
        private readonly LazyEnumLookup<EquityHolderStatus> _eqhStatusLookup = new LazyEnumLookup<EquityHolderStatus>();
        private readonly LazyEnumLookup<ExerciseStatus> _exerciseStatusLookup = new LazyEnumLookup<ExerciseStatus>();
        private readonly LazyEnumLookup<GrantActionSetup> _grantActionSetupLookup = new LazyEnumLookup<GrantActionSetup>();
        private readonly LazyEnumLookup<GrantStatus> _grantStatusTypeLookup = new LazyEnumLookup<GrantStatus>();
        private readonly LazyEnumLookup<PackageStatus> _packageStatusLookup = new LazyEnumLookup<PackageStatus>();
        private readonly LazyEnumLookup<PackageType> _packageTypeLookup = new LazyEnumLookup<PackageType>();
        private readonly LazyEnumLookup<RecipientDynamicType> _recipientDynamicLookup = new LazyEnumLookup<RecipientDynamicType>();
        private readonly LazyEnumLookup<RecipientLinkType> _recipientLinkType = new LazyEnumLookup<RecipientLinkType>();
        private readonly LazyEnumLookup<TransactionType> _transactionTypeLookup = new LazyEnumLookup<TransactionType>();
        private readonly IDocumentPackageQueryContainer<PackageDtoQuery> _getPackageQueryContainer;
        private readonly IEquityHolderEnumTranslator _equityHolderEnumTranslator;
        private readonly IAwardEnumTranslator _grantEnumTranslator;
        private readonly DocLib.IDocMgmtEnvelopeService _envelopeSerivce;
        private readonly IPersistenceHelper _persistenceHelper;
        private readonly IEnvironmentService _environmentService;
        private readonly ICompanyRepository _companyRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly ILogger<DocumentManagementService> _logger;
        private readonly IAwardRepository _awardRepository;
        private readonly ICommunicationRepository _communicationRepository;
        private readonly IExerciseEnumTranslator _exerciseEnumTranslator;
        private readonly ITransactionEnumTranslator _transactionEnumTranslator;
        private readonly IPhoneNumberUtil _phoneNumberUtil;
        private readonly IEmConfiguration _emConfiguration;
        private readonly ICompanyContactService _companyContactService;
        private readonly ISeedCapitalTransactionRepository _seedCapitalTransactionRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        const string envelopeCodePrefix = "ENV";

        public const string TAG_SIGNATURE = "SIGNATURE";
        public const string TAG_SIGNDATE = "SIGNATURE_DATE";
        public const string TAG_SIGNATUREINITIAL = "SIGNATURE_INITIAL";
        public const string TAG_SIGNERNAME = "SIGNATURE_NAME";
        public const string TAG_ACCEPT = "ACCEPT";
        public const string TAG_DECLINE = "DECLINE";

        public DocumentManagementService(
            IDocumentManagementRepository documentManagementRepository,
            IDistributionPackageCreateValidator distributionCreateValidator,
            IDistributionPackageUpdateValidator distributionUpdateValidator,
            IEnvelopeEventValidator envelopeEventValidator,
            IExerciseAgreementPackageCreateValidator exerciseAgreementCreateValidator,
            IExerciseAgreementPackageUpdateValidator exerciseAgreementUpdateValidator,
            IGrantAcceptancePackageCreateValidator grantAcceptanceCreateValidator,
            IGrantAcceptancePackageUpdateValidator grantAcceptanceUpdateValidator,
            ICertificateRepresentationPackageCreateValidator certificateRepresentationPackageCreateValidator,
            ICertificateRepresentationPackageUpdateValidator certificateRepresentationPackageUpdateValidator,
            IPackageDeleteValidator packageDeleteValidator,
            ISeedCapitalAcceptancePackageCreateValidator seedCapitalAcceptanceCreateValidator,
            ISeedCapitalAcceptancePackageUpdateValidator seedCapitalAcceptancePackageUpdateValidator,
            ISignaturePackageCreateValidator signatureCreateValidator,
            ISignaturePackageUpdateValidator signatureUpdateValidator,
            IStandAlonePackageCreateValidator standAlonePackageCreateValidator,
            IEquityHolderEnumTranslator equityHolderEnumTranslator,
            IAwardEnumTranslator awardEnumTranslator,
            DocLib.IDocMgmtEnvelopeService envelopeService,
            IPersistenceHelper persistenceHelper,
            IEnvironmentService environmentService,
            ICompanyRepository companyRepository,
            INotificationRepository notificationRepository,
            ILogger<DocumentManagementService> logger,
            IAwardRepository awardRepository,
            ICommunicationRepository communicationRepository,
            IExerciseEnumTranslator exerciseEnumTranslator,
            ITransactionEnumTranslator transactionEnumTranslator,
            IPhoneNumberUtil phoneNumberUtil,
            IEmConfiguration emConfiguration,
            ICompanyContactService companyContactService,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            IEquityHolderRepository equityHolderRepository)
        {
            _documentManagementRepository = documentManagementRepository;
            _distributionCreateValidator = distributionCreateValidator;
            _distributionUpgradeValidator = distributionUpdateValidator;
            _envelopeEventValidator = envelopeEventValidator;
            _exerciseAgreementCreateValidator = exerciseAgreementCreateValidator;
            _exerciseAgreementUpdateValidator = exerciseAgreementUpdateValidator;
            _grantAcceptanceCreateValidator = grantAcceptanceCreateValidator;
            _grantAcceptanceUpdateValidator = grantAcceptanceUpdateValidator;
            _certificateRepresentationPackageCreateValidator = certificateRepresentationPackageCreateValidator;
            _certificateRepresentationPackageUpdateValidator = certificateRepresentationPackageUpdateValidator;
            _standAloneCreateValidator = standAlonePackageCreateValidator;
            _packageDeleteValidator = packageDeleteValidator;
            _seedCapitalAcceptanceCreateValidator = seedCapitalAcceptanceCreateValidator;
            _seedCapitalAcceptancePackageUpdateValidator = seedCapitalAcceptancePackageUpdateValidator;
            _signatureCreateValidator = signatureCreateValidator;
            _signatureUpdateValidator = signatureUpdateValidator;
            _equityHolderEnumTranslator = equityHolderEnumTranslator;
            _grantEnumTranslator = awardEnumTranslator;
            _envelopeSerivce = envelopeService;
            _persistenceHelper = persistenceHelper;
            _environmentService = environmentService;
            _companyRepository = companyRepository;
            _notificationRepository = notificationRepository;
            _logger = logger;
            _awardRepository = awardRepository;
            _communicationRepository = communicationRepository;
            _exerciseEnumTranslator = exerciseEnumTranslator;
            _transactionEnumTranslator = transactionEnumTranslator;
            _phoneNumberUtil = phoneNumberUtil;
            _emConfiguration = emConfiguration;
            _companyContactService = companyContactService;
            _seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            _equityHolderRepository = equityHolderRepository;

            _getPackageQueryContainer = new PackageQueryContainer<PackageDtoQuery>()
            {
                DistSelector = this.GetDistributionQuery(),
                ExerciseSelector = this.GetDocumentPackagesQuery(PackageType.ExerciseAgreement),
                GrantSelector = this.GetDocumentPackagesQuery(PackageType.GrantAcceptance),
                CertificateRepresentationSelector = this.GetCertificateRepresentationQuery(),
                SeedCapitalSelector = this.GetDocumentPackagesQuery(PackageType.SeedCapitalAcceptance),
                SignatureSelector = this.GetDocumentPackagesQuery(PackageType.Signature),
                StandAloneSelector = this.GetStandAlonePackageQuery()
            };
        }

        #region link
        [Transaction]
        public decimal AddNewLink(BeneficiaryLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(PIURepurchaseLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(RsEventLink rsEventLink, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(rsEventLink, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId)
        {
            return _documentManagementRepository.AddNewLink(link, recipientId, userId);
        }

        [Transaction]
        public List<string> ValidateGrantPackageCodeLinks(int companyId, decimal packageId, string packageType, List<LookupValueDTO> grantPackageCodes)
        {
            List<LookupRecipientLinkQuery> usedLinksList = new List<LookupRecipientLinkQuery>();
            List<string> notAllowedLinks = new List<string>();
            if (_packageTypeLookup.Value[packageType.ToUpper()] == PackageType.GrantAcceptance)
            {
                usedLinksList = _documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageGrantAcceptance(companyId, packageId);
            }
            else if (_packageTypeLookup.Value[packageType.ToUpper()] == PackageType.ExerciseAgreement)
            {
                usedLinksList = _documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageExerciseAgreement(companyId, packageId);
            }
            else if (_packageTypeLookup.Value[packageType.ToUpper()] == PackageType.SeedCapitalAcceptance)
            {
                usedLinksList = _documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageSeedCapital(companyId, packageId);
            }

            foreach (var link in usedLinksList)
            {
                foreach (var newLink in grantPackageCodes)
                {
                    if (link.Value == newLink.Value)
                    {
                        notAllowedLinks.Add(link.Value);
                    }
                }
            }

            return notAllowedLinks;
        }

        [Transaction]
        public List<string> ValidatePlanLinks(int companyId, decimal packageId, string packageType, List<LinkedPlanDetailDTO> plans)
        {
            List<PackageLinkRecipientQuery<PlanQuery>> usedLinksList = new List<PackageLinkRecipientQuery<PlanQuery>>();
            List<string> notAllowedLinks = new List<string>();
            if (_packageTypeLookup.Value[packageType.ToUpper()] == PackageType.ExerciseAgreement)
            {
                usedLinksList = _documentManagementRepository.GetLinkedPlanDetailsNotInPackageExerciseAgreement(companyId, packageId);
            }

            foreach (var link in usedLinksList)
            {
                foreach (var newLink in plans)
                {
                    if (link.LinkedItemQuery.PlanName == newLink.PlanName)
                    {
                        notAllowedLinks.Add(link.LinkedItemQuery.PlanName);
                    }
                }
            }

            return notAllowedLinks;
        }

        [Transaction]
        public List<string> ValidateSecurityLinks(int companyId, decimal packageId, string packageType, List<SecurityDTO> securities)
        {
            List<PackageLinkRecipientQuery<Security>> usedLinksList = new List<PackageLinkRecipientQuery<Security>>();
            List<string> notAllowedLinks = new List<string>();
            if (_packageTypeLookup.Value[packageType.ToUpper()] == PackageType.CertificateRepresentation)
            {
                usedLinksList = _documentManagementRepository.GetLinkedSecurityDetailsNotInPackageCertificateRepresentation(companyId, packageId);
            }

            foreach (var link in usedLinksList)
            {
                foreach (var newLink in securities)
                {
                    if (link.LinkedItemQuery.Id == newLink.Id)
                    {
                        notAllowedLinks.Add(link.LinkedItemQuery.SecurityName);
                    }
                }
            }

            return notAllowedLinks;
        }

        [Transaction]
        public List<string> ValidateSecurityIssueLinks(int companyId, decimal packageId, string packageType, List<SecurityTransactionDTO> securityIssues)
        {
            List<PackageLinkRecipientQuery<SecurityTransaction>> usedLinksList = new List<PackageLinkRecipientQuery<SecurityTransaction>>();
            List<string> notAllowedLinks = new List<string>();
            if (_packageTypeLookup.Value[packageType.ToUpper()] == PackageType.CertificateRepresentation)
            {
                usedLinksList = _documentManagementRepository.GetLinkedSecurityIssueDetailsNotInPackageCertificateRepresentation(companyId, packageId);
            }

            foreach (var link in usedLinksList)
            {
                foreach (var newLink in securityIssues)
                {
                    if (link.LinkedItemQuery.Id == newLink.Id)
                    {
                        notAllowedLinks.Add(link.LinkedItemQuery.CertificateNumber.ToString());
                    }
                }
            }

            return notAllowedLinks;
        }
        #endregion

        #region recipient
        [Transaction]
        public decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }

        [Transaction]
        public decimal UpdateRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.UpdateRecipient(recipient, packageId, userId);
        }

        [Transaction]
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

        [Transaction]
        public decimal UpdateRecipient(DynamicRecipient recipient, decimal packageId, decimal userId)
        {
            var recipientId = _documentManagementRepository.UpdateRecipient(recipient, packageId, userId);
            if (recipient.Links != null)
            {
                foreach (var link in recipient.Links)
                {
                    if (link.Id == null)
                    {
                        link.AddNew(this, recipient.Id.Value, userId);
                    }
                }
            }
            return recipientId;
        }

        [Transaction]
        public decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.AddNewRecipient(recipient, packageId, userId);
        }

        [Transaction]
        public decimal UpdateRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId)
        {
            return _documentManagementRepository.UpdateRecipient(recipient, packageId, userId);
        }
        #endregion

        #region package
        [Transaction]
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
                        document.ContentLength = file.ContentLength;
                        document.Data = buffer;
                    }
                }
            }
        }

        [Transaction]
        public ISaveResult CreatePackage(DistributionPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _distributionCreateValidator.Validate, CreatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var createdIds = new List<decimal>();
                    decimal packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    createdIds.Add(packageId);
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        createdIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, packageId, userId));
                    }
                    foreach (Documents.Recipients.IRecipient r in package.Recipients ?? new Documents.Recipients.IRecipient[0])
                    {
                        createdIds.Add(r.AddNew(this, packageId, userId));
                    }

                    return createdIds;
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult CreatePackage(ExerciseAgreementPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _exerciseAgreementCreateValidator.Validate, CreatePackage, () =>
            {
                var exercisePackageCodeId = _documentManagementRepository.GetExercisePackageCodeId(companyId, package.Name);
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, exercisePackageCodeId, userId);
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult CreatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _grantAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                var grantPackageCodeId = _documentManagementRepository.GetGrantPackageCodeId(companyId, package.Name);
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, grantPackageCodeId, userId);
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult CreatePackage(CertificateRepresentationPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _certificateRepresentationPackageCreateValidator.Validate, CreatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult CreatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _seedCapitalAcceptanceCreateValidator.Validate, CreatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult CreatePackage(SignaturePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _signatureCreateValidator.Validate, CreatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    decimal packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult CreatePackage(StandAlonePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            package.EffectiveDate = DateTimeOffset.Now;
            return ValidateWrapper(package, userId, companyId, _standAloneCreateValidator.Validate, CreatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    decimal packageId = _documentManagementRepository.AddNewPackage(package, userId);
                    return new List<decimal>() { packageId }
                        .Concat(package.Recipients?.Select(r => r.AddNew(this, packageId, userId)))
                        .Concat(package.Documents?.Select(d => _documentManagementRepository.AddNewDocument(d, companyId, packageId, userId)))
                        .ToList();
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public PackageDetailDTO ClonePackage(int packageId, int companyId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            List<Document> documents = _documentManagementRepository.GetDocuments(companyId, packageId);
            List<RecipientQuery> packageRecipients = this.GetPackageRecipients(companyId, packageId);
            List<RecipientQuery> recipientUpdated = new List<RecipientQuery>();
            ushort recipientIndex = 1;
            bool shouldNotRemoveLinks = package.PackageType == PackageType.ExerciseAgreement || package.PackageType == PackageType.GrantAcceptance || package.PackageType == PackageType.SeedCapitalAcceptance;

            package.Id = 0;
            package.Status = PackageStatus.PendingRelease;
            package.Name = ConvertPackageNameToCopy(package.Name, companyId);
            package.EffectiveDate = null;
            foreach (var recipient in packageRecipients)
            {
                recipient.Id = 0;
                if (!recipient.FistName.Equals("Participant Signer", StringComparison.OrdinalIgnoreCase) || shouldNotRemoveLinks)
                {
                    if (!shouldNotRemoveLinks)
                    {
                        recipient.LinkedType = null;
                    }
                    recipient.RecipientIndex = recipientIndex++;
                    recipientUpdated.Add(recipient);
                }
            }
            foreach (var document in documents)
            {
                document.Id = null;
            }

            var packageDetailDto = CreatePackageDetailDto(package, documents, recipientUpdated);

            foreach (var recipient in packageDetailDto.Recipients)
            {
                recipient.Id = null;
            }

            return packageDetailDto;
        }

        [Transaction]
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

        [Transaction]
        public ISaveResult DeleteDocument(int docId, int companyId)
        {
            var results = new DocumentManagementSaveResult();

            try
            {
                return _documentManagementRepository.DeleteDocument(docId, companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete document failed");
                results.Errors.Add("Error during save operation");
            }

            return results;
        }

        [Transaction]
        public (byte[] data, string contentType) GetDocumentPackageDocumentContent(int documentPackageDocumentId, int companyId, RecipientLinkType recipientLinkType, int entityId)
        {
            Document document = _documentManagementRepository.GetDocumentPackageDocument(documentPackageDocumentId, companyId);
            Document mergedDoc = _documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, document, recipientLinkType, entityId, companyId, new Dictionary<string, string>());
            return (mergedDoc.Data, "application/pdf");
        }

        [Transaction]
        public ISaveResult DeleteRecipient(int recId, bool removeAll, int companyId)
        {
            var results = new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                Warnings = new List<string>()
            };

            try
            {
                if (removeAll)
                {
                    results.RecordsChanged = _documentManagementRepository.DeleteAllPackageRecipients(recId, companyId);
                }
                else
                {
                    results.RecordsChanged = _documentManagementRepository.DeleteRecipient(recId, companyId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete recipient failed");
                results.Errors.Add("Error during save operation");
            }

            return results;
        }

        [Transaction]
        public ISaveResult DeleteLinks(List<int> linkIds, bool removeAll, int companyId)
        {
            var results = new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                RecordsChanged = linkIds.Count,
                Warnings = new List<string>()
            };

            try
            {
                _documentManagementRepository.DeleteLinks(linkIds, removeAll, companyId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete link failed");
                results.Errors.Add("Error during save operation");
            }

            return results;
        }

        [Transaction]
        public PackageOptions GetPackageOptions(int companyId)
        {
            return _documentManagementRepository.GetPackageOptions(companyId);
        }

        [Transaction]
        public (List<PackageDTO> pageData, int filterCount) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto)
        {
            return _documentManagementRepository.GetPackages(companyId, pageSize, page, filter, sortDto);
        }

        [Transaction]
        public PackageDTO GetPackageSummary(int companyId, int packageId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            return this.CreateDto(package);
        }

        [Transaction]
        public PackageDetailDTO GetPackageTemplate(int companyId, int packageId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            List<Document> documents = _documentManagementRepository.GetDocuments(companyId, packageId);
            List<RecipientQuery> packageRecipients = this.GetPackageRecipients(companyId, packageId);

            //usefilterand sort to order by
            return CreatePackageDetailDto(package, documents, packageRecipients);
        }

        [Transaction]
        public List<EquityHolderDetailLinkDTO> GetPackageLinkedEquityHolders(int companyId, int packageId)
        {
            List<Equityholders.Queries.LinkedEquityHolderDetail> linkedEquityHolders = _documentManagementRepository.GetPackageLinkedEquityHolderEnvelopesOld(companyId, packageId,
                sel => new Equityholders.Queries.LinkedEquityHolderDetail()
                {
                    LinkId = sel.PackageRecipientLink.PackageRecipientLinkId,
                    FirstName = sel.EquityHolder.FirstName,
                    LastName = sel.EquityHolder.LastName,
                    Id = sel.EquityHolder.Id,
                    Email = sel.EquityHolder.Email,
                    Department = sel.EquityHolder.Department,
                    EquityHolderCode = sel.EquityHolder.EquityHolderCode,
                    EquityHolderStatus = sel.EquityHolder.EquityHolderStatus,
                    RelationshipToCompany = sel.EquityHolder.RelationshipToCompany,
                    HireDate = sel.EquityHolder.HireDate,
                    TerminationDate = sel.EquityHolder.TerminationDate,
                    EnvelopeStatus = sel.PackageEnvelope.EnvelopeStatus
                },
                q => q.Where(d => d.PackageRecipient != null && d.PackageEnvelope.EnvelopeStatus != EnvelopeStatus.Voided).OrderBy(d => d.EquityHolder.Id),
                1,
                int.MaxValue
                ).envelopes;

            List<EquityHolderDetailLinkDTO> dtos =
                 linkedEquityHolders.Select(l => new EquityHolderDetailLinkDTO
                 {
                     EntityId = l.Id,
                     Id = l.LinkId,
                     Type = RecipientLinkType.EquityHolder.ToString(),
                     EquityHolder = new LinkedEquityHolderDetailDTO
                     {
                         Id = l.Id,
                         FirstName = l.FirstName,
                         LastName = l.LastName,
                         DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                         EquityHolderCode = l.EquityHolderCode,
                         EmailAddress = l.Email,
                         EquityHolderCompanyInfo =
                         new LinkedEquityHolderCompanyInfoDTO
                         {
                             HireDate = l.HireDate,
                             Relationship = _equityHolderEnumTranslator.TranslateEquityHolderRelationship(l.RelationshipToCompany).ToString(),
                             Status = _equityHolderEnumTranslator.TranslateEquityHolderStatus(l.EquityHolderStatus).ToString(),
                             TerminationDate = l.TerminationDate
                         }
                     }
                 }).ToList();

            return dtos;
        }

        [Transaction]
        public List<GrantDetailLinkDTO> GetPackageLinkedGrants(int companyId, int packageId)
        {
            List<LinkedEquityHolderAwardQuery> packageGrantQuery = _documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                s => new LinkedEquityHolderAwardQuery
                {
                    Id = s.GrantQuery.Id,
                    GrantNumber = s.GrantQuery.GrantNumber,
                    GrantType = s.GrantQuery.GrantType,
                    GrantDate = s.GrantQuery.GrantDate,
                    GrantStatus = s.GrantQuery.GrantStatus,
                    LinkId = s.PackageRecipientLink.PackageRecipientLinkId,
                    EnvelopeStatus = s.PackageEnvelope.EnvelopeStatus,
                    FirstName = s.EquityHolder.FirstName,
                    LastName = s.EquityHolder.LastName,
                    MiddleName = s.EquityHolder.MiddleName,
                    EquityHolderCode = s.EquityHolder.EquityHolderCode,
                    PlanName = s.GrantQuery.PlanName
                },
                q => q.Where(d => d.PackageRecipient != null && d.PackageEnvelope.EnvelopeStatus != EnvelopeStatus.Voided).OrderBy(d => d.GrantQuery.GrantDate),
                1,
                int.MaxValue).envelopes;

            List<GrantDetailLinkDTO> packageGrants =
                packageGrantQuery.Select(l => new GrantDetailLinkDTO
                {
                    EntityId = l.Id,
                    Id = l.LinkId,
                    Type = RecipientLinkType.RsAward.ToString(),
                    EnvelopeStatus = l.EnvelopeStatus.ToString(),
                    Grant = new LinkedGrantDetailDTO
                    {
                        Id = l.Id,
                        AwardNumber = l.GrantNumber,
                        AwardType = l.GrantType,
                        GrantDate = l.GrantDate,
                        GrantStatus = _grantEnumTranslator.TranslateGrantStatus(l.GrantStatus).ToString(),
                        PlanName = l.PlanName,
                        EquityHolder = new LinkedEquityHolderDetailDTO
                        {
                            DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                            EquityHolderCode = l.EquityHolderCode
                        }
                    }
                }).ToList();

            return packageGrants;
        }

        [Transaction]
        public List<PlanDetailLinkDTO> GetPackageLinkedPlans(int companyId, int packageId)
        {
            List<PackageLinkRecipientQuery<PlanQuery>> linkedPlans = _documentManagementRepository.GetLinkedPlanDetails(companyId, packageId);

            List<PlanDetailLinkDTO> dtos =
                linkedPlans.Select(l => new PlanDetailLinkDTO
                {
                    EntityId = l.LinkedItemQuery.Id,
                    Id = l.Id,
                    Type = RecipientLinkType.Plan.ToString(),
                    Plan = new LinkedPlanDetailDTO
                    {
                        EffectiveDate = l.LinkedItemQuery.EffectiveDate,
                        Id = l.LinkedItemQuery.Id,
                        PlanName = l.LinkedItemQuery.PlanName,
                        SequenceNumber = l.LinkedItemQuery.SequenceNumber,
                        Security = new PlanLinkedSecurityDetailDTO
                        {
                            SecurityName = l.LinkedItemQuery.SecurityName
                        }
                    }

                }).ToList();

            return dtos;
        }

        [Transaction]
        public List<SecurityDetailLinkDTO> GetPackageLinkedSecurities(int companyId, int packageId)
        {
            List<PackageLinkRecipientQuery<Security>> linkedPlans = _documentManagementRepository.GetLinkedSecurityDetails(companyId, packageId);

            List<SecurityDetailLinkDTO> dtos =
                linkedPlans.Select(l => new SecurityDetailLinkDTO
                {
                    EntityId = l.LinkedItemQuery.Id,
                    Id = l.Id,
                    Type = RecipientLinkType.Security.ToString(),
                    Security = new SecurityDTO
                    {
                        Id = l.LinkedItemQuery.Id,
                        SecurityName = l.LinkedItemQuery.SecurityName,
                        TickerSymbol = l.LinkedItemQuery.TickerSymbol,
                        DateCreated = l.LinkedItemQuery.DateCreated,
                        SequenceNumber = l.LinkedItemQuery.SequenceNumber
                    }
                }).ToList();

            return dtos;
        }

        [Transaction]
        public List<SecurityIssueDetailLinkDTO> GetPackageLinkedSecurityIssues(int companyId, int packageId)
        {
            List<PackageLinkRecipientQuery<SecurityTransaction>> linkedPlans = _documentManagementRepository.GetLinkedSecurityIssueDetails(companyId, packageId);

            List<SecurityIssueDetailLinkDTO> dtos =
                linkedPlans.Select(l => new SecurityIssueDetailLinkDTO
                {
                    EntityId = l.LinkedItemQuery.Id,
                    Id = l.Id,
                    Type = RecipientLinkType.SecurityIssue.ToString(),
                    SecurityIssue = new SecurityTransactionDTO
                    {
                        Id = l.LinkedItemQuery.Id,
                        CertificateNumber = l.LinkedItemQuery.CertificateNumber,
                        IssueType = EnumExtensions.GetDescription(l.LinkedItemQuery.IssueType),
                        IssueDate = l.LinkedItemQuery.IssueDate,
                        SharePrice = l.LinkedItemQuery.SharePrice,
                        SharesIssued = l.LinkedItemQuery.SharesIssued,
                        IssueStatus = l.LinkedItemQuery.IssueStatus.ToString(),
                        Security = new SecurityDTO
                        {
                            Id = l.LinkedItemQuery.Security.Id,
                            SecurityName = l.LinkedItemQuery.Security.SecurityName,
                            CertificatePrefix = l.LinkedItemQuery.Security.CertificatePrefix
                        },
                        RegisteredOwner = new DTO.Equityholders.EquityHolderDTO
                        {
                            EquityHolderCode = l.LinkedItemQuery.RegisteredOwner.EquityHolderCode,
                            DisplayName = $"{l.LinkedItemQuery.RegisteredOwner.LastName}, {l.LinkedItemQuery.RegisteredOwner.FirstName} {l.LinkedItemQuery.RegisteredOwner.MiddleName}"
                        }

                    }
                }).ToList();

            return dtos;
        }

        [Transaction]
        public List<LinkedTransactionDetailDTO> GetPackageLinkedTransactions(int companyId, int packageId)
        {
            List<LinkedEquityHolderTransactionQuery> packageGrantQuery = _documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                s => new LinkedEquityHolderTransactionQuery()
                {
                    Id = s.PackageRecipientLink.PackageRecipientLinkId,
                    EntityId = s.TransactionQuery.Id,
                    LinkType = s.PackageRecipientLink != null ? s.PackageRecipientLink.LinkType :
                        s.PackageEnvelopeRecipientLink != null ? s.PackageEnvelopeRecipientLink.LinkType :
                        ((RecipientLinkType?)null).Value,
                    EnvelopeStatus = s.PackageEnvelope.EnvelopeStatus,
                    GrantNumber = s.TransactionQuery.GrantNumber,
                    GrantDate = s.TransactionQuery.GrantDate,
                    FirstName = s.EquityHolder.FirstName,
                    LastName = s.EquityHolder.LastName,
                    MiddleName = s.EquityHolder.MiddleName,
                    EquityHolderCode = s.EquityHolder.EquityHolderCode,
                    AwardTypeString = s.TransactionQuery.AwardTypeString,
                    EventDate = s.TransactionQuery.EventDate,
                    TransactionShares = s.TransactionQuery.TransactionShares,
                    TransactionStatusString = s.TransactionQuery.TransactionStatusString,
                    GrantPrice = s.TransactionQuery.GrantPrice,
                    SequenceNumber = s.TransactionQuery.SequenceNumber,
                    SharesGranted = s.TransactionQuery.SharesGranted,
                    TransactionTypeString = s.TransactionQuery.TransactionTypeString,
                },
                q => q.Where(d => d.PackageRecipient != null && d.PackageEnvelope.EnvelopeStatus != EnvelopeStatus.Voided).OrderBy(d => d.TransactionQuery.GrantDate),
                1,
                int.MaxValue).envelopes;

            List<LinkedTransactionDetailDTO> packageGrants =
                packageGrantQuery.Select(l => new LinkedTransactionDetailDTO
                {
                    EntityId = l.EntityId,
                    EnvelopeStatus = l.EnvelopeStatus.ToString(),
                    Id = l.Id,
                    Type = l.LinkType.ToString(),
                    Transaction = new TransactionDetailLinkDTO()
                    {
                        AwardType = _grantEnumTranslator.TranslateAwardType(l.AwardTypeString).ToString(),
                        EquityHolder = new LinkedEquityHolderDetailDTO()
                        {
                            DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                            EquityHolderCode = l.EquityHolderCode
                        },
                        EventDate = l.EventDate,
                        EventShares = l.TransactionShares,
                        ExerciseStatus = string.IsNullOrEmpty(l.TransactionStatusString) ? null : _exerciseEnumTranslator.TranslateExerciseStatus(l.TransactionStatusString).ToString(),
                        GrantDate = l.GrantDate,
                        GrantNumber = l.GrantNumber,
                        GrantPrice = l.GrantPrice,
                        Id = l.EntityId,
                        IsEvent = l.LinkType == RecipientLinkType.RsEvent,
                        SharesGranted = l.SharesGranted,
                        TransactionType = l.SequenceNumber != null && l.TransactionStatusString != null ? TransactionType.OptionExercise.GetDescription() :
                           !string.IsNullOrEmpty(l.TransactionTypeString) ? _transactionEnumTranslator.TranslateTransactionType(this.GetTransactionCode(l.TransactionTypeString), true).GetDescription() :
                           null,
                    }
                }).ToList();

            return packageGrants;
        }

        [Transaction]
        public List<GrantPackageCodeLinkDTO> GetPackageLinkedGrantPackageCodes(int companyId, int packageId)
        {
            List<LookupRecipientLinkQuery> grantPackageCodes = _documentManagementRepository.GetLinkedGrantPackageCodeDetails(companyId, packageId);

            List<GrantPackageCodeLinkDTO> dtos =
                grantPackageCodes.Select(g => new GrantPackageCodeLinkDTO
                {
                    EntityId = g.Id,
                    Id = g.LinkId,
                    Type = RecipientLinkType.GrantPackageCode.ToString(),
                    GrantPackageCode = new LookupValueDTO()
                    {
                        Description = g.Description,
                        Id = g.Id,
                        Value = g.Value
                    }
                }).ToList();

            return dtos;
        }

        [Transaction]
        public async Task<IList<LinkedBeneficiaryDTO>> GetPackageLinkedBeneficiaries
            (int companyId, int packageId, CancellationToken cancellationToken = default)
        {
            var beneficiaryLinks = await _documentManagementRepository
                .GetPackageLinkedBeneficiaries(companyId, packageId, cancellationToken);

            var dtos = beneficiaryLinks.Select(x => new LinkedBeneficiaryDTO
            {
                RecipientId = x.RecipientId,
                Id = x.LinkId,
                Type = RecipientLinkType.Beneficiary.ToString(),
                LookupValue = new LookupValueDTO()
                {
                    Description = x.Description,
                    Id = x.Id,
                    Value = x.Value
                }
            }).ToList();

            return dtos;
        }

        [Transaction]
        public LookupValueDTO GetPackageLinkedDistributionGroup(int companyId, int packageId)
        {
            LookupRecipientLinkQuery lookupTypeLinkQuery = _documentManagementRepository.GetPackageLinkedDistributionGroup(companyId, packageId);

            LookupValueDTO lookupDTO = new LookupValueDTO()
            {
                Description = lookupTypeLinkQuery.Description,
                Id = lookupTypeLinkQuery.Id,
                Value = lookupTypeLinkQuery.Value
            };
            return lookupDTO;
        }

        [Transaction]
        public ISaveResult UpdatePackage(DistributionPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _distributionUpgradeValidator.Validate, UpdatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var UpdatedIds = new List<decimal>();
                    UpdatedIds.Add(_documentManagementRepository.UpdatePackage(package, userId));
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        if (doc.Id > 0)
                        {
                            UpdatedIds.Add(_documentManagementRepository.UpdateDocument(doc, companyId, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, package.Id.Value, userId));
                        }
                    }

                    foreach (IRecipient r in package.Recipients ?? new IRecipient[0])
                    {
                        if (r.Id > 0)
                        {
                            UpdatedIds.Add(r.Update(this, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(r.AddNew(this, package.Id.Value, userId));
                        }
                    }

                    return UpdatedIds;
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult UpdatePackage(ExerciseAgreementPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _exerciseAgreementUpdateValidator.Validate, UpdatePackage, () =>
            {
                var exercisePackageCodeId = _documentManagementRepository.GetExercisePackageCodeId(companyId, package.Name);
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var UpdatedIds = new List<decimal>();
                    UpdatedIds.Add(_documentManagementRepository.UpdatePackage(package, exercisePackageCodeId, userId));
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        if (doc.Id > 0)
                        {
                            UpdatedIds.Add(_documentManagementRepository.UpdateDocument(doc, companyId, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, package.Id.Value, userId));
                        }
                    }

                    foreach (IRecipient r in package.Recipients ?? new IRecipient[0])
                    {
                        if (r.Id > 0)
                        {
                            UpdatedIds.Add(r.Update(this, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(r.AddNew(this, package.Id.Value, userId));
                        }
                    }

                    return UpdatedIds;
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult UpdatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _grantAcceptanceUpdateValidator.Validate, UpdatePackage, () =>
            {
                var grantPackageCodeId = _documentManagementRepository.GetGrantPackageCodeId(companyId, package.Name);
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var UpdatedIds = new List<decimal>();
                    UpdatedIds.Add(_documentManagementRepository.UpdatePackage(package, grantPackageCodeId, userId));
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        if (doc.Id > 0)
                        {
                            UpdatedIds.Add(_documentManagementRepository.UpdateDocument(doc, companyId, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, package.Id.Value, userId));
                        }
                    }

                    foreach (IRecipient r in package.Recipients ?? new IRecipient[0])
                    {
                        if (r.Id > 0)
                        {
                            UpdatedIds.Add(r.Update(this, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(r.AddNew(this, package.Id.Value, userId));
                        }
                    }

                    return UpdatedIds;
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult UpdatePackage(CertificateRepresentationPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _certificateRepresentationPackageUpdateValidator.Validate, UpdatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var UpdatedIds = new List<decimal>();
                    UpdatedIds.Add(_documentManagementRepository.UpdatePackage(package, userId));
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        if (doc.Id > 0)
                        {
                            UpdatedIds.Add(_documentManagementRepository.UpdateDocument(doc, companyId, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, package.Id.Value, userId));
                        }
                    }

                    foreach (IRecipient r in package.Recipients ?? new IRecipient[0])
                    {
                        if (r.Id > 0)
                        {
                            UpdatedIds.Add(r.Update(this, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(r.AddNew(this, package.Id.Value, userId));
                        }
                    }

                    return UpdatedIds;
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult UpdatePackage(SignaturePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _signatureUpdateValidator.Validate, UpdatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var UpdatedIds = new List<decimal>();
                    UpdatedIds.Add(_documentManagementRepository.UpdatePackage(package, userId));
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        if (doc.Id > 0)
                        {
                            UpdatedIds.Add(_documentManagementRepository.UpdateDocument(doc, companyId, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, package.Id.Value, userId));
                        }
                    }

                    foreach (IRecipient r in package.Recipients ?? new IRecipient[0])
                    {
                        if (r.Id > 0)
                        {
                            UpdatedIds.Add(r.Update(this, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(r.AddNew(this, package.Id.Value, userId));
                        }
                    }

                    return UpdatedIds;
                });

                return saveResult.Add(result);
            });
        }

        [Transaction]
        public ISaveResult UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null)
        {
            return ValidateWrapper(package, userId, companyId, _seedCapitalAcceptancePackageUpdateValidator.Validate, UpdatePackage, () =>
            {
                var result = _documentManagementRepository.SaveTransaction(() =>
                {
                    var UpdatedIds = new List<decimal>();
                    UpdatedIds.Add(_documentManagementRepository.UpdatePackage(package, userId));
                    foreach (Document doc in package.Documents ?? new Document[0])
                    {
                        if (doc.Id > 0)
                        {
                            UpdatedIds.Add(_documentManagementRepository.UpdateDocument(doc, companyId, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(_documentManagementRepository.AddNewDocument(doc, companyId, package.Id.Value, userId));
                        }
                    }

                    foreach (IRecipient r in package.Recipients ?? new IRecipient[0])
                    {
                        if (r.Id > 0)
                        {
                            UpdatedIds.Add(r.Update(this, package.Id.Value, userId));
                        }
                        else
                        {
                            UpdatedIds.Add(r.AddNew(this, package.Id.Value, userId));
                        }
                    }

                    return UpdatedIds;
                });

                return saveResult.Add(result);
            });
        }

        #endregion

        #region envelope
        [Transaction]
        public ISaveResult CreateEnvelopeEvent(decimal envelopeId, EnvelopeEvent envelopeEvent, decimal companyId, decimal? userId = null, decimal? roleId = null)
        {
            if (envelopeEvent.IsValid)
            {
                if (string.IsNullOrWhiteSpace(envelopeEvent.PerformedBy))
                {
                    if (userId.HasValue)
                    {
                        var (firstName, lastName, loginId) = _documentManagementRepository.GetUserName(userId.Value, companyId);
                        envelopeEvent.PerformedBy = JoinFirstAndLastNames(firstName, lastName) ?? loginId;
                    }
                    else
                    {
                        envelopeEvent.PerformedBy = ConstantProvider.SystemUserName;
                    }
                }
                return _documentManagementRepository.AddNewEnvelopeEvent(envelopeEvent, userId, roleId);
            }
            envelopeEvent.EnvelopeId = envelopeId;
            envelopeEvent.CompanyId = companyId;
            ValidationResult result = _envelopeEventValidator.Validate(envelopeEvent);
            envelopeEvent.IsValid = result.IsValid;
            return result.IsValid ? CreateEnvelopeEvent(envelopeId, envelopeEvent, companyId, userId, roleId) : new ResultErrorFactory().GetErrorResult(result);
        }

        [Transaction]
        public (List<EnvelopeEvent> pageData, int totalCount) GetEnvelopeEvents(decimal companyId,
            decimal envelopeId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            (int filterCount, List<EnvelopeEvent> envelopeEvents) = _documentManagementRepository.GetEnvelopeEvents(
                companyId,
                envelopeId,
                this.GetEnvelopeEventSortAndFilter(filters, sortDTO),
                page,
                pageSize);

            return (envelopeEvents, filterCount);
        }

        [Transaction]
        public List<EnvelopeEventDTO> GetEnvelopeEvents(int companyId, int envelopeId)
        {
            return _documentManagementRepository.GetEnvelopeEvents(companyId, envelopeId)
                .Select(ee => new EnvelopeEventDTO()
                {
                    EventType = ee.EventType.ToString(),
                    Message = ee.UserMessage == null ? ee.Message : ee.UserMessage,
                    TimeStamp = ee.TimeStamp,
                    PerformedBy = ee.PerformedBy,
                    EnvelopeRecipientId = (int?)ee.EnvelopeRecipientId
                })
                .ToList();
        }

        [Transaction]
        public (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopes(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filter,
            SortDTO sortDto)
        {
            var result = _documentManagementRepository.GetEquityHolderEnvelopesByEquityHolder(companyId, packageId, pageSize, page, filter, sortDto);
            return (result.envelopes, result.filterCount);
        }

        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedAwardEnvelopes(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            return _documentManagementRepository.GetLinkedGrantsEnvelopesByGrant(companyId, packageId, pageSize, page, filters, sortDTO);
        }

        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedPlanEnvelopes(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            PackageDTO package = _documentManagementRepository.GetPackage(companyId, packageId);
            if (package.PackageType == PackageType.ExerciseAgreement)
            {
                filters = filters ?? new Dictionary<string, List<string>>();
                if (!filters.TryGetValue(nameof(LinkedTransactionEnvelopeDTO.EnvelopeCode).FormatCamelCase(), out List<string> envelopeCode) || !envelopeCode.Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Any())
                {
                    filters[nameof(LinkedTransactionEnvelopeDTO.EnvelopeCode).FormatCamelCase()] = new List<string>() { "E" }; // This ensures envelope exists
                }
                if (!filters.TryGetValue(nameof(LinkedTransactionEnvelopeDTO.LinkType).FormatCamelCase(), out List<string> linkTypes) || !linkTypes.Any(x => _recipientLinkType.Value[x.ToUpper()] == RecipientLinkType.Exercise))
                {
                    filters[nameof(LinkedTransactionEnvelopeDTO.LinkType).FormatCamelCase()] = new List<string>() { RecipientLinkType.Exercise.ToString() }; // This ensures link is for exercises
                }

                (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) = _documentManagementRepository.GetLinkedTransactionsEnvelopesByPlan(companyId, packageId, pageSize, page, filters, sortDTO);
                return (pageData.OfType<LinkedGrantEnvelopeDTO>().ToList(), totalCount);
            }
            else
            {
                (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) = _documentManagementRepository.GetLinkedGrantsEnvelopesByPlan(companyId, packageId, pageSize, page, filters, sortDTO);
                return (pageData.OfType<LinkedGrantEnvelopeDTO>().ToList(), totalCount);
            }
        }

        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantPackageCodeEnvelopes(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            PackageDTO package = _documentManagementRepository.GetPackage(companyId, packageId);
            if (package.PackageType == PackageType.ExerciseAgreement)
            {
                filters = filters ?? new Dictionary<string, List<string>>();
                if (!filters.TryGetValue(nameof(LinkedTransactionEnvelopeDTO.EnvelopeCode), out List<string> envelopeCode) || !envelopeCode.Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Any())
                {
                    filters[nameof(LinkedTransactionEnvelopeDTO.EnvelopeCode)] = new List<string>() { "E" }; // This ensures envelope exists
                }
                if (!filters.TryGetValue(nameof(LinkedTransactionEnvelopeDTO.LinkType), out List<string> linkTypes) || !envelopeCode.Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).Any())
                {
                    filters[nameof(LinkedTransactionEnvelopeDTO.LinkType)] = new List<string>() { RecipientLinkType.Exercise.ToString() }; // This ensures link is for exercises
                }

                (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) = _documentManagementRepository.GetLinkedTransactionsEnvelopesByGrantPackageCode(companyId, packageId, pageSize, page, filters, sortDTO);
                return (pageData.OfType<LinkedGrantEnvelopeDTO>().ToList(), totalCount);
            }
            else
            {
                (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) = _documentManagementRepository.GetLinkedGrantsEnvelopesByGrantPackageCode(companyId, packageId, pageSize, page, filters, sortDTO);
                return (pageData.OfType<LinkedGrantEnvelopeDTO>().ToList(), totalCount);
            }
        }

        public (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedDistributionGroupEnvelopes(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            return _documentManagementRepository.GetLinkedCompanyContactsEnvelopesByDistributionGroup(companyId, packageId, pageSize, page, filters, sortDTO);
        }

        public (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopes(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            return _documentManagementRepository.GetLinkedTransactionEnvelopesByTransaction(companyId, packageId, pageSize, page, filters, sortDTO);
        }

        public (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            return _documentManagementRepository.GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance(companyId, packageId, pageSize, page, filters, sortDTO);
        }

        public (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) GetLinkedNoneEnvelopes(int companyId, int packageId)
        {
            return _documentManagementRepository.GetLinkedNoneEnvelopes(companyId, packageId);
        }

        [Transaction]
        public (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopesOld(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filter,
            SortDTO sortDto)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            Expression<Func<LinkedPackageRecipientQuery, bool>> recipValidator = this.GetLinkedRecipientValidator(package);
            Expression<Func<LinkedPackageRecipientQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);

            (int filterCount, List<LinkedEquityHolderDtoQuery> equityHoldersLinks) = _documentManagementRepository.GetPackageLinkedEquityHolderEnvelopesOld(companyId, packageId,
                s => new LinkedEquityHolderDtoQuery
                {
                    Department = s.EquityHolder.Department,
                    Email = s.EquityHolder.Email,
                    EquityHolderCode = s.EquityHolder.EquityHolderCode,
                    EquityHolderStatus = s.EquityHolder.EquityHolderStatus,
                    ExperienceGroup = s.EquityHolder.ExperienceGroup,
                    FirstName = s.EquityHolder.FirstName,
                    HireDate = s.EquityHolder.HireDate,
                    HomeCellPhone = s.EquityHolder.HomeCellPhone,
                    EquityHolderId = s.EquityHolder.Id,
                    JobTitle = s.EquityHolder.JobTitle,
                    LastName = s.EquityHolder.LastName,
                    MiddleName = s.EquityHolder.MiddleName,
                    RelationshipToCompany = s.EquityHolder.RelationshipToCompany,
                    Subsidiary = s.EquityHolder.Subsidiary,
                    TerminationDate = s.EquityHolder.TerminationDate,
                    Status = envelopeStatusSelector.Invoke(s),
                    StatusDate = envelopeStatusDateSelector.Invoke(s),
                    EnvelopeSequenceNumber = s.PackageEnvelope == null ? null : (int?)s.PackageEnvelope.SequenceNumber,
                    LinkType = s.PackageRecipientLink != null ? s.PackageRecipientLink.LinkType : s.PackageEnvelopeRecipientLink.LinkType,
                    EnvelopeId = s.PackageEnvelope == null ? null : (int?)s.PackageEnvelope.Id
                },
                this.GetlinkedEquityHolderSortAndFilter(filter, sortDto, eqh => envelopeStatusSelector.Invoke(eqh), eqh => envelopeStatusDateSelector.Invoke(eqh)),
                page,
                pageSize);

            var dtos = equityHoldersLinks.Select(l => new LinkedEquityHolderEnvelopeDTO()
            {
                EnvelopeId = l.EnvelopeId,
                Department = l.Department,
                DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                EquityHolderCode = l.EquityHolderCode,
                EntityId = l.EquityHolderId,
                EquityHolderStatus = _equityHolderEnumTranslator.TranslateEquityHolderStatus(l.EquityHolderStatus).ToString(),
                ExperienceGroup = l.ExperienceGroup,
                FirstName = l.FirstName,
                HireDate = l.HireDate,
                JobTitle = l.JobTitle,
                LastName = l.LastName,
                MiddleName = l.MiddleName,
                RelationshipToCompany = _equityHolderEnumTranslator.TranslateEquityHolderRelationship(l.RelationshipToCompany).ToString(),
                Status = l.Status,
                StatusDate = l.StatusDate,
                Subsidiary = l.Subsidiary,
                TerminationDate = l.TerminationDate,
                EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                LinkType = l.LinkType
            })
                .ToList();

            return (dtos, filterCount);
        }

        [Transaction]
        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedAwardEnvelopesOld(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            Expression<Func<LinkedAwardRecipientEnvelopeQuery, bool>> recipValidator = this.GetGrantLinkedRecipientValidator(companyId, package);
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);
            var grantStatusSelector = this.GrantStatusSelector();

            (int filterCount, List<LinkedAwardDtoQuery> awardLinks) = _documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                arq => new LinkedAwardDtoQuery
                {
                    EquityHolderCode = arq.EquityHolder.EquityHolderCode,
                    FirstName = arq.EquityHolder.FirstName,
                    LastName = arq.EquityHolder.LastName,
                    MiddleName = arq.EquityHolder.MiddleName,
                    GrantId = arq.GrantQuery.Id,
                    GrantNumber = arq.GrantQuery.GrantNumber,
                    GrantType = arq.GrantQuery.GrantType,
                    GrantDate = arq.GrantQuery.GrantDate,
                    GrantPackageCode = arq.GrantQuery.GrantPackageCode,
                    PlanName = arq.GrantQuery.PlanName,
                    GrantStatus = grantStatusSelector.Invoke(arq.GrantQuery, arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType).Value,
                    Status = envelopeStatusSelector.Invoke(arq),
                    StatusDate = envelopeStatusDateSelector.Invoke(arq),
                    EnvelopeSequenceNumber = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.SequenceNumber,
                    LinkType = arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType,
                    EnvelopeId = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.Id,
                    PlanId = arq.GrantQuery.PlanId,
                    PlanSequenceNumber = arq.PlanQuery.SequenceNumber
                },
                this.GetLinkedAwardSortAndFilter(filters, sortDTO, g => envelopeStatusSelector.Invoke(g), g => envelopeStatusDateSelector.Invoke(g)),
                page,
                pageSize);

            var dtos = awardLinks.Select(l => new LinkedGrantEnvelopeDTO()
            {
                EnvelopeId = l.EnvelopeId,
                EntityId = l.GrantId,
                GrantNumber = l.GrantNumber,
                DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                EquityHolderCode = l.EquityHolderCode,
                FirstName = l.FirstName,
                LastName = l.LastName,
                MiddleName = l.MiddleName,
                Status = l.Status,
                StatusDate = l.StatusDate,
                GrantType = _grantEnumTranslator.TranslateAwardType(l.GrantType).ToString(),
                GrantDate = l.GrantDate,
                GrantPackageCode = l.GrantPackageCode,
                PlanName = l.PlanName,
                GrantStatus = l.GrantStatus.ToString(),
                EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                LinkType = l.LinkType,
                PlanId = l.PlanId,
                PlanSequenceNumber = l.PlanSequenceNumber,
            })
                .ToList();

            return (dtos, filterCount);
        }

        [Transaction]
        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedPlanEnvelopesOld(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            Expression<Func<LinkedAwardRecipientEnvelopeQuery, bool>> recipValidator = this.GetGrantLinkedRecipientValidator(companyId, package);
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);
            Expression<Func<GrantQuery, RecipientLinkType, GrantStatus?>> grantStatusSelector = this.GrantStatusSelector();
            List<LinkedGrantEnvelopeDTO> dtos = new List<LinkedGrantEnvelopeDTO>();
            int filterCount = 0;

            if (package.PackageType == PackageType.ExerciseAgreement)
            {
                Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionDtoQuery>> selector = arq => new LinkedTransactionDtoQuery()
                {
                    EquityHolderCode = arq.EquityHolder.EquityHolderCode,
                    FirstName = arq.EquityHolder.FirstName,
                    LastName = arq.EquityHolder.LastName,
                    MiddleName = arq.EquityHolder.MiddleName,
                    GrantId = arq.GrantQuery.Id,
                    GrantNumber = arq.GrantQuery.GrantNumber,
                    GrantType = arq.GrantQuery.GrantType,
                    GrantDate = arq.GrantQuery.GrantDate,
                    GrantPackageCode = arq.GrantQuery.GrantPackageCode,
                    PlanName = arq.GrantQuery.PlanName,
                    PlanId = arq.GrantQuery.PlanId,
                    PlanSequenceNumber = arq.PlanQuery.SequenceNumber,
                    GrantStatus = grantStatusSelector.Invoke(arq.GrantQuery, arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType).Value,
                    Status = envelopeStatusSelector.Invoke(arq),
                    StatusDate = envelopeStatusDateSelector.Invoke(arq),
                    EnvelopeSequenceNumber = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.SequenceNumber,
                    LinkType = arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType,
                    EnvelopeId = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.Id,
                    TransactionDate = arq.TransactionQuery.EventDate,
                    TransactionId = arq.TransactionQuery.Id,
                    TransactionSequenceNumber = arq.TransactionQuery.SequenceNumber,
                    TransactionShares = arq.TransactionQuery.TransactionShares,
                    TransactionStatus = arq.TransactionQuery.TransactionStatusString,
                    TransactionType = arq.TransactionQuery.TransactionTypeString,
                };
                Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> filtersAndSort = this.GetExerciseAcceptanceLinkedPlanSortAndFilter(filters, sortDTO, g => envelopeStatusSelector.Invoke(g), g => envelopeStatusDateSelector.Invoke(g));
                (int count, List<LinkedTransactionDtoQuery> awardLinks) = _documentManagementRepository.GetExerciseAcceptancePackageLinkedPlanEnvelopesOld(companyId,
                                            selector, filtersAndSort, page, pageSize, packageId);

                filterCount = count;
                dtos = awardLinks.Select(l => new LinkedTransactionEnvelopeDTO()
                {
                    EnvelopeId = l.EnvelopeId,
                    EntityId = l.GrantId,
                    GrantNumber = l.GrantNumber,
                    DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                    EquityHolderCode = l.EquityHolderCode,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    MiddleName = l.MiddleName,
                    Status = l.Status,
                    StatusDate = l.StatusDate,
                    GrantType = _grantEnumTranslator.TranslateAwardType(l.GrantType).ToString(),
                    GrantDate = l.GrantDate,
                    GrantPackageCode = l.GrantPackageCode,
                    PlanName = l.PlanName,
                    PlanId = l.PlanId,
                    PlanSequenceNumber = l.PlanSequenceNumber,
                    GrantStatus = l.GrantStatus.ToString(),
                    TransactionType = l.TransactionType,
                    TransactionStatus = l.TransactionStatus,
                    TransactionDate = l.TransactionDate,
                    TransactionShares = l.TransactionShares,
                    TransactionSequenceNumber = (int?)l.TransactionSequenceNumber,
                    EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                    TransactionId = l.TransactionId,
                    LinkType = l.LinkType
                }).OfType<LinkedGrantEnvelopeDTO>().ToList();
            }
            else
            {
                (int count, List<LinkedPlanDtoQuery> awardLinks) = _documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                    p => new LinkedPlanDtoQuery
                    {
                        EquityHolderCode = p.EquityHolder.EquityHolderCode,
                        FirstName = p.EquityHolder.FirstName,
                        LastName = p.EquityHolder.LastName,
                        MiddleName = p.EquityHolder.MiddleName,
                        GrantId = p.GrantQuery.Id,
                        GrantNumber = p.GrantQuery.GrantNumber,
                        GrantType = p.GrantQuery.GrantType,
                        GrantDate = p.GrantQuery.GrantDate,
                        PlanName = p.GrantQuery.PlanName,
                        GrantStatus = grantStatusSelector.Invoke(p.GrantQuery, p.PackageRecipientLink != null ? p.PackageRecipientLink.LinkType : p.PackageEnvelopeRecipientLink.LinkType).Value,
                        PlanId = p.PlanQuery.Id,
                        PlanSequenceNumber = p.PlanQuery.SequenceNumber,
                        Status = envelopeStatusSelector.Invoke(p),
                        StatusDate = envelopeStatusDateSelector.Invoke(p),
                        EnvelopeSequenceNumber = p.PackageEnvelope == null ? null : (int?)p.PackageEnvelope.SequenceNumber,
                        GrantPackageCode = p.GrantQuery.GrantPackageCode,
                        LinkType = p.PackageRecipientLink != null ? p.PackageRecipientLink.LinkType : p.PackageEnvelopeRecipientLink.LinkType,
                        EnvelopeId = p.PackageEnvelope == null ? null : (int?)p.PackageEnvelope.Id
                    },
                    this.GetLinkedPlanSortAndFilter(filters, sortDTO, p => envelopeStatusSelector.Invoke(p), p => envelopeStatusDateSelector.Invoke(p)),
                    page,
                    pageSize);
                filterCount = count;
                dtos = awardLinks.Select(l => new LinkedPlanEnvelopeDTO()
                {
                    EnvelopeId = l.EnvelopeId,
                    GrantPackageCode = l.GrantPackageCode,
                    LinkType = l.LinkType,
                    DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                    EquityHolderCode = l.EquityHolderCode,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    MiddleName = l.MiddleName,
                    Status = l.Status,
                    StatusDate = l.StatusDate,
                    GrantDate = l.GrantDate,
                    EntityId = l.GrantId,
                    GrantNumber = l.GrantNumber,
                    GrantType = _grantEnumTranslator.TranslateAwardType(l.GrantType).ToString(),
                    GrantStatus = l.GrantStatus.ToString(),
                    SequenceNumber = l.PlanSequenceNumber,
                    PlanName = l.PlanName,
                    EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                    PlanId = l.PlanId,
                    PlanSequenceNumber = l.PlanSequenceNumber
                }).OfType<LinkedGrantEnvelopeDTO>().ToList();
            }

            return (dtos, filterCount);
        }

        [Transaction]
        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantPackageCodeEnvelopesOld(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            var grantStatusSelector = this.GrantStatusSelector();
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, bool>> recipValidator = this.GetGrantLinkedRecipientValidator(companyId, package);
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);
            List<LinkedGrantEnvelopeDTO> dtos = new List<LinkedGrantEnvelopeDTO>();
            int filterCount = 0;

            if (package.PackageType == PackageType.ExerciseAgreement)
            {
                Expression<Func<LinkedTransactionRecipientEnvelopeQuery, LinkedTransactionDtoQuery>> selector = arq => new LinkedTransactionDtoQuery()
                {
                    EquityHolderCode = arq.EquityHolder.EquityHolderCode,
                    FirstName = arq.EquityHolder.FirstName,
                    LastName = arq.EquityHolder.LastName,
                    MiddleName = arq.EquityHolder.MiddleName,
                    GrantId = arq.GrantQuery.Id,
                    GrantNumber = arq.GrantQuery.GrantNumber,
                    GrantType = arq.GrantQuery.GrantType,
                    GrantDate = arq.GrantQuery.GrantDate,
                    GrantPackageCode = arq.GrantQuery.GrantPackageCode,
                    PlanName = arq.GrantQuery.PlanName,
                    PlanId = arq.GrantQuery.PlanId,
                    PlanSequenceNumber = arq.PlanQuery.SequenceNumber,
                    GrantStatus = grantStatusSelector.Invoke(arq.GrantQuery, arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType).Value,
                    Status = envelopeStatusSelector.Invoke(arq),
                    StatusDate = envelopeStatusDateSelector.Invoke(arq),
                    EnvelopeSequenceNumber = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.SequenceNumber,
                    LinkType = arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType,
                    EnvelopeId = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.Id,
                    TransactionDate = arq.TransactionQuery.EventDate,
                    TransactionId = arq.TransactionQuery.Id,
                    TransactionSequenceNumber = arq.TransactionQuery.SequenceNumber,
                    TransactionShares = arq.TransactionQuery.TransactionShares,
                    TransactionStatus = arq.TransactionQuery.TransactionStatusString,
                    TransactionType = arq.TransactionQuery.TransactionTypeString,
                };
                var filtersAndSort = this.GetExerciseAcceptanceLinkedPackageCodesSortAndFilter(filters, sortDTO, g => envelopeStatusSelector.Invoke(g), g => envelopeStatusDateSelector.Invoke(g));
                (int count, List<LinkedTransactionDtoQuery> awardLinks) = _documentManagementRepository.GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld(companyId,
                                            selector, filtersAndSort, page, pageSize, packageId);

                filterCount = count;
                dtos = awardLinks.Select(l => new LinkedTransactionEnvelopeDTO()
                {
                    EnvelopeId = l.EnvelopeId,
                    EntityId = l.GrantId,
                    GrantNumber = l.GrantNumber,
                    DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                    EquityHolderCode = l.EquityHolderCode,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    MiddleName = l.MiddleName,
                    Status = l.Status,
                    StatusDate = l.StatusDate,
                    GrantType = _grantEnumTranslator.TranslateAwardType(l.GrantType).ToString(),
                    GrantDate = l.GrantDate,
                    GrantPackageCode = l.GrantPackageCode,
                    PlanName = l.PlanName,
                    PlanId = l.PlanId,
                    PlanSequenceNumber = l.PlanSequenceNumber,
                    GrantStatus = l.GrantStatus.ToString(),
                    TransactionType = l.TransactionType,
                    TransactionStatus = l.TransactionStatus,
                    TransactionDate = l.TransactionDate,
                    TransactionShares = l.TransactionShares,
                    TransactionSequenceNumber = (int?)l.TransactionSequenceNumber,
                    EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                    TransactionId = l.TransactionId,
                    LinkType = l.LinkType
                }).OfType<LinkedGrantEnvelopeDTO>().ToList();
            }
            else
            {
                (int count, List<LinkedGrantPackageCodeDtoQuery> awardLinks) = _documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                    arq => new LinkedGrantPackageCodeDtoQuery()
                    {
                        EquityHolderCode = arq.EquityHolder.EquityHolderCode,
                        FirstName = arq.EquityHolder.FirstName,
                        LastName = arq.EquityHolder.LastName,
                        MiddleName = arq.EquityHolder.MiddleName,
                        GrantId = arq.GrantQuery.Id,
                        GrantNumber = arq.GrantQuery.GrantNumber,
                        GrantType = arq.GrantQuery.GrantType,
                        GrantDate = arq.GrantQuery.GrantDate,
                        GrantPackageCode = arq.GrantQuery.GrantPackageCode,
                        PlanName = arq.GrantQuery.PlanName,
                        GrantStatus = grantStatusSelector.Invoke(arq.GrantQuery, arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType).Value,
                        Status = envelopeStatusSelector.Invoke(arq),
                        StatusDate = envelopeStatusDateSelector.Invoke(arq),
                        EnvelopeSequenceNumber = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.SequenceNumber,
                        LinkType = arq.PackageRecipientLink != null ? arq.PackageRecipientLink.LinkType : arq.PackageEnvelopeRecipientLink.LinkType,
                        EnvelopeId = arq.PackageEnvelope == null ? null : (int?)arq.PackageEnvelope.Id,
                        PlanId = arq.PlanQuery.Id,
                        PlanSequenceNumber = arq.PlanQuery.SequenceNumber,
                    },
                    this.GetLinkedPackageCodesSortAndFilter(filters, sortDTO, g => envelopeStatusSelector.Invoke(g), g => envelopeStatusDateSelector.Invoke(g)),
                    page,
                    pageSize);
                filterCount = count;
                dtos = awardLinks.Select(l => new LinkedGrantPackageCodeEnvelopeDTO()
                {
                    EnvelopeId = l.EnvelopeId,
                    EntityId = l.GrantId,
                    GrantNumber = l.GrantNumber,
                    DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                    EquityHolderCode = l.EquityHolderCode,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    MiddleName = l.MiddleName,
                    Status = l.Status,
                    StatusDate = l.StatusDate,
                    GrantType = _grantEnumTranslator.TranslateAwardType(l.GrantType).ToString(),
                    GrantDate = l.GrantDate,
                    GrantPackageCode = l.GrantPackageCode,
                    PlanName = l.PlanName,
                    GrantStatus = l.GrantStatus.ToString(),
                    EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                    LinkType = l.LinkType,
                    PlanId = l.PlanId,
                    PlanSequenceNumber = l.PlanSequenceNumber
                }).OfType<LinkedGrantEnvelopeDTO>().ToList();
            }

            return (dtos, filterCount);
        }

        [Transaction]
        public (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedDistributionGroupEnvelopesOld(int companyID,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyID, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            Expression<Func<LinkedPackageRecipientQuery, bool>> recipValidator = this.GetLinkedRecipientValidator(package);
            Expression<Func<LinkedPackageRecipientQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);

            (int filterCount, List<LinkedDistributionGroupDtoQuery> envelopes) = _documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopesOld(companyID, packageId,
                l => new LinkedDistributionGroupDtoQuery()
                {
                    EquityHolderCode = l.CompanyContactQuery.CompanyContactInfoQuery == null ? l.CompanyContactQuery.EquityHolderQuery.EquityHolderCode : null,
                    FirstName = l.CompanyContactQuery.CompanyContactInfoQuery == null ? l.CompanyContactQuery.EquityHolderQuery.FirstName : l.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                    LastName = l.CompanyContactQuery.CompanyContactInfoQuery == null ? l.CompanyContactQuery.EquityHolderQuery.LastName : l.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                    MiddleName = l.CompanyContactQuery.CompanyContactInfoQuery == null ? l.CompanyContactQuery.EquityHolderQuery.MiddleName : null,
                    Status = envelopeStatusSelector.Invoke(l),
                    StatusDate = envelopeStatusDateSelector.Invoke(l),
                    EnvelopeSequenceNumber = l.PackageEnvelope == null ? null : (int?)l.PackageEnvelope.SequenceNumber,
                    LinkType = l.PackageRecipientLink != null ? l.PackageRecipientLink.LinkType : l.PackageEnvelopeRecipientLink.LinkType,
                    EnvelopeId = l.PackageEnvelope == null ? null : (int?)l.PackageEnvelope.Id,
                    CompanyName = l.CompanyContactQuery.CompanyContactInfoQuery == null ? l.CompanyContactQuery.EquityHolderQuery.CompanyName :
                        l.CompanyContactQuery.CompanyContactInfoQuery.CompanyName,
                    Title = l.CompanyContactQuery.CompanyContactInfoQuery == null ? l.CompanyContactQuery.EquityHolderQuery.JobTitle :
                        l.CompanyContactQuery.CompanyContactInfoQuery.Title,
                    CompanyContactId = l.CompanyContactQuery.Id
                },
                this.GetLinkedDistributionGroupEnvelopeSortAndFilter(filters, sortDTO,
                    l => envelopeStatusSelector.Invoke(l),
                    l => envelopeStatusDateSelector.Invoke(l)),
                page,
                pageSize);

            return (envelopes.Select(e => new LinkedDistributionGroupEnvelopeDTO()
            {
                CompanyName = e.CompanyName,
                DisplayName = $"{e.LastName}, {e.FirstName} {e.MiddleName}".Trim(),
                EntityId = e.CompanyContactId,
                EnvelopeCode = e.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{e.EnvelopeSequenceNumber}" : null,
                EnvelopeId = e.EnvelopeId,
                EquityHolderCode = e.EquityHolderCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                LinkType = e.LinkType,
                MiddleName = e.MiddleName,
                Status = e.Status,
                StatusDate = e.StatusDate,
                Title = e.Title
            }).ToList(), filterCount);
        }

        [Transaction]
        public (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopesOld(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            Expression<Func<LinkedPackageRecipientQuery, bool>> recipValidator = this.GetLinkedRecipientValidator(package);
            Expression<Func<LinkedPackageRecipientQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);
            Expression<Func<GrantQuery, RecipientLinkType, GrantStatus?>> grantStatusSelector = this.GrantStatusSelector();

            (int filterCount, List<LinkedTransactionDtoQuery> awardLinks) = _documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                x => new LinkedTransactionDtoQuery()
                {
                    EnvelopeId = x.PackageEnvelope == null ? null : (int?)x.PackageEnvelope.Id,
                    EnvelopeSequenceNumber = x.PackageEnvelope != null ? x.PackageEnvelope.SequenceNumber : (int?)null,
                    EquityHolderCode = x.EquityHolder.EquityHolderCode,
                    FirstName = x.EquityHolder.FirstName,
                    LastName = x.EquityHolder.LastName,
                    LinkType = x.PackageEnvelopeRecipientLink != null ? x.PackageEnvelopeRecipientLink.LinkType :
                        x.PackageRecipientLink.LinkType,
                    MiddleName = x.EquityHolder.MiddleName,
                    Status = envelopeStatusSelector.Invoke(x),
                    StatusDate = envelopeStatusDateSelector.Invoke(x),

                    GrantNumber = x.GrantQuery.GrantNumber,
                    GrantType = x.GrantQuery.GrantType,
                    GrantDate = x.GrantQuery.GrantDate,
                    TransactionDate = x.TransactionQuery.EventDate,
                    TransactionSequenceNumber = x.TransactionQuery.SequenceNumber,
                    TransactionShares = x.TransactionQuery.TransactionShares,
                    TransactionStatus = x.TransactionQuery.TransactionStatusString,
                    TransactionType = x.TransactionQuery.TransactionTypeString,
                    TransactionId = x.TransactionQuery.Id,
                    GrantId = x.GrantQuery.Id,
                    GrantPackageCode = x.GrantQuery.GrantPackageCode,
                    GrantStatus = grantStatusSelector.Invoke(x.GrantQuery, x.PackageEnvelopeRecipientLink != null ? x.PackageEnvelopeRecipientLink.LinkType : x.PackageRecipientLink.LinkType).Value,
                    PlanId = x.GrantQuery.PlanId,
                    PlanName = x.GrantQuery.PlanName,
                    PlanSequenceNumber = x.PlanQuery.SequenceNumber,
                },
                this.GetLinkedTransactionSortAndFilter(filters, sortDTO, t => envelopeStatusSelector.Invoke(t), g => envelopeStatusDateSelector.Invoke(g)),
                page,
                pageSize);

            var dtos = awardLinks.Select(l => new LinkedTransactionEnvelopeDTO()
            {
                DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                EquityHolderCode = l.EquityHolderCode,
                EntityId = l.TransactionId,
                EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                EnvelopeId = l.EnvelopeId,
                TransactionDate = l.TransactionDate,
                TransactionSequenceNumber = (int?)l.TransactionSequenceNumber,
                TransactionShares = l.TransactionShares,
                TransactionStatus = string.IsNullOrEmpty(l.TransactionStatus) ? null : _exerciseEnumTranslator.TranslateExerciseStatus(l.TransactionStatus).ToString(),
                TransactionType = string.IsNullOrEmpty(l.TransactionType) ? null : _transactionEnumTranslator.TranslateTransactionType(this.GetTransactionCode(l.TransactionType), true).ToString(),
                TransactionId = l.TransactionId,
                PlanId = l.PlanId,
                FirstName = l.FirstName,
                GrantDate = l.GrantDate,
                GrantNumber = l.GrantNumber,
                GrantPackageCode = l.GrantPackageCode,
                GrantStatus = l.GrantStatus.ToString(),
                GrantType = _grantEnumTranslator.TranslateAwardType(l.GrantType).ToString(),
                LastName = l.LastName,
                LinkType = l.LinkType,
                MiddleName = l.MiddleName,
                PlanName = l.PlanName,
                Status = l.Status,
                StatusDate = l.StatusDate,
                PlanSequenceNumber = l.PlanSequenceNumber,
            })
                .ToList();

            return (dtos, filterCount);
        }

        [Transaction]
        public (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, bool>> recipValidator = this.GetSeedCapitalIssuanceLinkedRecipientValidator(companyId, package);
            Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);

            (int filterCount, List<LinkedSeedCapitalIssueDtoQuery> links) = _documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                x => new LinkedSeedCapitalIssueDtoQuery()
                {
                    EnvelopeId = x.PackageEnvelope == null ? null : (int?)x.PackageEnvelope.Id,
                    EnvelopeSequenceNumber = x.PackageEnvelope != null ? x.PackageEnvelope.SequenceNumber : (int?)null,
                    EquityHolderCode = x.EquityHolder.EquityHolderCode,
                    FirstName = x.EquityHolder.FirstName,
                    LastName = x.EquityHolder.LastName,
                    LinkType = x.PackageEnvelopeRecipientLink != null ? x.PackageEnvelopeRecipientLink.LinkType :
                        x.PackageRecipientLink.LinkType,
                    MiddleName = x.EquityHolder.MiddleName,
                    Status = envelopeStatusSelector.Invoke(x),
                    StatusDate = envelopeStatusDateSelector.Invoke(x),
                    SeedCapitalIssuanceId = x.SeedCapitalIssuanceQuery.Id,
                    SecurityName = x.SeedCapitalIssuanceQuery.SecurityName,
                    IssueDate = x.SeedCapitalIssuanceQuery.IssueDate,
                    ConversionSecurityName = x.SeedCapitalIssuanceQuery.ConversionSecurityName,
                    DebtIdNumber = x.SeedCapitalIssuanceQuery.DebtIdNumber,
                    DebtIssued = x.SeedCapitalIssuanceQuery.DebtIssued,
                    GrantPackageCode = x.SeedCapitalIssuanceQuery.GrantPackageCode,
                    GrantActionSetup = x.SeedCapitalIssuanceQuery.GrantActionSetup
                },
                this.GetLinkedSeedCapitalSortAndFilter(filters, sortDTO, x => envelopeStatusSelector.Invoke(x), x => envelopeStatusDateSelector.Invoke(x)),
                page,
                pageSize);

            var dtos = links.Select(l => new LinkedSeedCapitalIssuanceEnvelopeDTO()
            {
                DisplayName = $"{l.LastName}, {l.FirstName} {l.MiddleName}",
                EquityHolderCode = l.EquityHolderCode,
                EntityId = l.SeedCapitalIssuanceId,
                EnvelopeCode = l.EnvelopeSequenceNumber.HasValue ? $"{envelopeCodePrefix}-{l.EnvelopeSequenceNumber}" : null,
                EnvelopeId = l.EnvelopeId,
                FirstName = l.FirstName,
                LastName = l.LastName,
                LinkType = l.LinkType,
                MiddleName = l.MiddleName,
                Status = l.Status,
                StatusDate = l.StatusDate,
                ConversionSecurityName = l.ConversionSecurityName,
                DebtIdNumber = l.DebtIdNumber,
                DebtIssued = l.DebtIssued,
                GrantActionSetup = l.GrantActionSetup.ToString(),
                GrantPackageCode = l.GrantPackageCode,
                IssueDate = l.IssueDate,
                SecurityName = l.SecurityName
            })
            .ToList();

            return (dtos, filterCount);
        }

        [Transaction]
        public (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) GetLinkedNoneEnvelopesOld(int companyId, int packageId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            if (package == null)
            {
                return (null, 0);
            }

            // LinkedNone has no dynamic recipient
            Expression<Func<LinkedPackageRecipientQuery, bool>> recipValidator = x => true;
            Expression<Func<LinkedPackageRecipientQuery, EnvelopeStatus>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(package, recipValidator);
            Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector = this.GetEnvelopeStatusDateSelector(package);
            Expression<Func<int, string, string>> numberFormatter = _persistenceHelper.CreateNumberFormatter();
            Expression<Func<string, string, string>> concat = _persistenceHelper.CreateStringConcatenator();

            (var filterCount, var dtos) = _documentManagementRepository.GetLinkedNoneEnvelopesOld(companyId, packageId,
                 x => new LinkedRecipientEnvelopeDTO()
                 {
                     DisplayName = null,
                     EntityId = packageId,
                     EnvelopeCode = x.PackageEnvelope != null ? concat.Invoke(envelopeCodePrefix, concat.Invoke("-", numberFormatter.Invoke(x.PackageEnvelope.SequenceNumber, null))) : null,
                     EnvelopeId = x.PackageEnvelope != null ? x.PackageEnvelope.Id : (int?)null,
                     EquityHolderCode = null,
                     FirstName = null,
                     LastName = null,
                     LinkType = null,
                     MiddleName = null,
                     Status = envelopeStatusSelector.Invoke(x),
                     StatusDate = envelopeStatusDateSelector.Invoke(x)
                 },
                 q => q.OrderByDescending(x => x.PackageEnvelope.EnvelopeStatusLastModDateTime));

            return (dtos, filterCount);
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseEnvelopes(ReleaseQueueItem model)
        {
            var companyId = model.CompanyId;
            var userId = model.UserId;
            var roleId = model.RoleId;
            var packageId = model.PackageId;
            var recipientDynamicType = model.RecipientDynamicType;

            switch (recipientDynamicType)
            {
                case RecipientDynamicType.LinkedDistributionGroups:
                    var groups = new List<LinkedDistributionGroupEnvelopeDTO>()
                    {
                        new LinkedDistributionGroupEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleaseDistributionGroupEnvelopes(companyId, userId, roleId, packageId, groups);

                case RecipientDynamicType.LinkedEquityHolders:
                    var equityHoldes = new List<LinkedEquityHolderEnvelopeDTO>()
                    {
                        new LinkedEquityHolderEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleaseEquityHolderEnvelopes(companyId, userId, roleId, packageId, equityHoldes);

                case RecipientDynamicType.LinkedGrantPackageCodes:
                    var grantPackageCodes = new List<LinkedGrantPackageCodeEnvelopeDTO>()
                    {
                        new LinkedGrantPackageCodeEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleaseGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, grantPackageCodes);

                case RecipientDynamicType.LinkedGrants:
                    var grants = new List<LinkedGrantEnvelopeDTO>()
                    {
                        new LinkedGrantEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleaseAwardEnvelopes(companyId, userId, roleId, packageId, grants);

                case RecipientDynamicType.LinkedPlans:
                    var plans = new List<LinkedPlanEnvelopeDTO>()
                    {
                        new LinkedPlanEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleasePlanEnvelopes(companyId, userId, roleId, packageId, plans);

                case RecipientDynamicType.LinkedSeedCapitalIssues:
                    var seeds = new List<LinkedSeedCapitalIssuanceEnvelopeDTO>()
                    {
                        new LinkedSeedCapitalIssuanceEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(companyId, userId, roleId, packageId, seeds);

                case RecipientDynamicType.LinkedTransactions:
                    var transactions = new List<LinkedTransactionEnvelopeDTO>()
                    {
                        new LinkedTransactionEnvelopeDTO() { EntityId = model.EntityId, LinkType = model.LinkType }
                    };
                    return await ReleaseTransactionEnvelopes(companyId, userId, roleId, packageId, transactions);

                case RecipientDynamicType.LinkedNone:
                    return await ReleaseLinkedNoneEnvelopes(companyId, userId, roleId, packageId);

                default:
                    throw new InvalidOperationException("Releasing envelopes of this type is not supported.");
            }
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseAwardEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantEnvelopeDTO> linkedAwards)
        {
            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, linkedAwards,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, award) =>
                {
                    var envelopes = _documentManagementRepository.GetLinkedGrantsEnvelopesByGrant(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedRecipientEnvelopeDTO.LinkType).FormatCamelCase(), new List<string>(){ award.LinkType.ToString()} },
                        {nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ award.EntityId.ToString()} },
                    }, null).pageData;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                al => al.Status == EnvelopeStatus.Pending,
                al =>
                {
                    var q = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, x.BeneficiaryLookupId },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, BeneficiaryLookupId = (int?)null },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, BeneficiaryLookupId = (int?)null },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, BeneficiaryLookupId = (int?)null },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .Select(rec => new EnvelopeRecipient()
                    {
                        Email = al.Email,
                        EntityId = al.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = al.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    });

                    return q.First();
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseEquityHolderEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolders)
        {
            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, linkedEquityHolders,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, sel) =>
                {
                    List<LinkedEquityHolderEnvelopeDTO> envelopes = _documentManagementRepository.GetEquityHolderEnvelopesByEquityHolder(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedEquityHolderEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ sel.EntityId.ToString()} }
                    }, null).envelopes;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                eqhLink => eqhLink.Status == EnvelopeStatus.Pending,
                eqhLink =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, x.BeneficiaryLookupId },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, BeneficiaryLookupId = (int?)null },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, BeneficiaryLookupId = (int?)null },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType, BeneficiaryLookupId = (int?)null },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = eqhLink.Email,
                        EntityId = eqhLink.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = eqhLink.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = eqhLink.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = eqhLink.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = eqhLink.SmsPhone,
                    };
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleasePlanEnvelopes(int companyId, int userID, int roleId, int packageId, List<LinkedPlanEnvelopeDTO> linkedPlans)
        {
            return await this.ReleaseEnvelopes(companyId, userID, roleId, packageId, linkedPlans,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, sel) =>
                {
                    var envelopes = _documentManagementRepository.GetLinkedGrantsEnvelopesByPlan(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedRecipientEnvelopeDTO.LinkType).FormatCamelCase(), new List<string>(){ sel.LinkType.ToString()} },
                        {nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ sel.EntityId.ToString()} },
                    }, null).pageData;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                eqhLink => eqhLink.Status == EnvelopeStatus.Pending,
                al =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = al.Email,
                        EntityId = al.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = al.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    };
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantPackageCodeEnvelopeDTO> linkedAwards)
        {
            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, linkedAwards,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, award) =>
                {
                    var envelopes = _documentManagementRepository.GetLinkedGrantsEnvelopesByGrantPackageCode(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedRecipientEnvelopeDTO.LinkType).FormatCamelCase(), new List<string>(){ award.LinkType.ToString()} },
                        {nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ award.EntityId.ToString()} },
                    }, null).pageData;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                eqhLink => eqhLink.Status == EnvelopeStatus.Pending,
                al =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = al.Email,
                        EntityId = al.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = al.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    };
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseDistributionGroupEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedDistributionGroupEnvelopeDTO> linkedDistributionGroupEnvelopes)
        {
            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, linkedDistributionGroupEnvelopes,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, contact) =>
                {
                    var envelopes = _documentManagementRepository.GetLinkedCompanyContactsEnvelopesByDistributionGroup(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedRecipientEnvelopeDTO.LinkType).FormatCamelCase(), new List<string>(){ contact.LinkType.ToString()} },
                        {nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ contact.EntityId.ToString()} },
                    }, null).pageData;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                eqhLink => eqhLink.Status == EnvelopeStatus.Pending,
                al =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = al.Email,
                        EntityId = al.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = al.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    };
                });
        }

        [Transaction]
        public Task<ISaveResult> ReleaseEnvelopeForExercise(int companyId, int userId, int roleId, int exerciseId)
        {
            var saveResult = new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                RecordsChanged = 0,
                Warnings = new List<string>()
            };

            List<LinkedTransactionEnvelopeDTO> links = _documentManagementRepository.GetEnvelopeForExerciseRelease(companyId, exerciseId);

            if (!links.Any())
            {
                saveResult.Errors.Add(DTO.Documents.Enums.ErrorMessages.NoPackageFound.ToString());
                return Task.FromResult(saveResult as ISaveResult);
            }
            else if (links.GroupBy(l => l.PackageId).Skip(1).Any())
            {
                _logger.LogError("Multiple packages reference this exercise. Cannot release envelope (Exercise ID: {exerciseId}).", exerciseId);
                saveResult.Errors.Add("Multiple packages reference this exercise. Cannot release envelope");
                return Task.FromResult(saveResult as ISaveResult);
            }
            else if (links.Any(l => l.Status != EnvelopeStatus.Voided && l.Status != EnvelopeStatus.Pending && l.Status != EnvelopeStatus.Invalid))
            {
                _logger.LogError("Exercise contains existing envelope and cannot be re-released (Exercise ID: {exerciseId}).", exerciseId);
                saveResult.Errors.Add("Exercise contains existing envelope and cannot be re-released");
                return Task.FromResult(saveResult as ISaveResult);
            }

            return this.ReleaseEnvelopes(companyId, userId, roleId, links.First().PackageId, new List<int>() { exerciseId },
                x => RecipientLinkType.Exercise,
                x => exerciseId,
                (p, i) => links.First(),
                l => l.EnvelopeId == null ? (EnvelopeStatus?)null : l.Status,
                l => true, // Hard coded as we are not sending notification for these envelopes, so do not block releasing
                (al, envelope) =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, al.PackageId, int.MaxValue, 1,
                        x => new ReleasePackageRecipientQuery() { PackageRecipientId = x.PackageRecipientId, RecipientIndex = x.RecipientIndex, RecipientRole = x.RecipientRole, SignOrder = x.SignOrder, RecipientType = x.RecipientType, AuthType = x.AuthType, Cell = null, Email = null, EntityId = null, FistName = null, IsValid = true, LastName = null, RecipientLinkType = null },
                        x => new ReleasePackageRecipientQuery() { PackageRecipientId = x.PackageRecipientId, RecipientIndex = x.RecipientIndex, RecipientRole = x.RecipientRole, SignOrder = x.SignOrder, RecipientType = x.RecipientType, AuthType = x.AuthType, Cell = null, Email = null, EntityId = null, FistName = null, IsValid = true, LastName = null, RecipientLinkType = null },
                        x => new ReleasePackageRecipientQuery() { PackageRecipientId = x.PackageRecipientId, RecipientIndex = x.RecipientIndex, RecipientRole = x.RecipientRole, SignOrder = x.SignOrder, RecipientType = x.RecipientType, AuthType = x.AuthType, Cell = null, Email = null, EntityId = null, FistName = null, IsValid = true, LastName = null, RecipientLinkType = null },
                        x => new ReleasePackageRecipientQuery() { PackageRecipientId = x.PackageRecipientId, RecipientIndex = x.RecipientIndex, RecipientRole = x.RecipientRole, SignOrder = x.SignOrder, RecipientType = x.RecipientType, AuthType = x.AuthType, Cell = null, Email = null, EntityId = null, FistName = null, IsValid = true, LastName = null, RecipientLinkType = null },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = !string.IsNullOrWhiteSpace(al.Email) ? al.Email : $"ENV{envelope.Id}.{_emConfiguration.Environment}.no-reply@{_emConfiguration.EmailDomain}",
                        EntityId = al.TransactionId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = RecipientLinkType.Exercise,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    };
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseTransactionEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedTransactionEnvelopeDTO> linkedTransactionEnvelopes)
        {
            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, linkedTransactionEnvelopes,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, dto) =>
                {
                    var envelopes = _documentManagementRepository.GetLinkedTransactionEnvelopesByTransaction(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedRecipientEnvelopeDTO.LinkType).FormatCamelCase(), new List<string>(){ dto.LinkType.ToString()} },
                        {nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ dto.EntityId.ToString()} },
                    }, null).pageData;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                eqhLink => eqhLink.Status == EnvelopeStatus.Pending,
                al =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = al.Email,
                        EntityId = al.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = al.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    };
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedSeedCapitalIssuanceEnvelopeDTO> linkedEnvelopes)
        {
            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, linkedEnvelopes,
                x => x.LinkType.Value,
                x => x.EntityId,
                (package, dto) =>
                {
                    var envelopes = _documentManagementRepository.GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance(companyId, packageId, int.MaxValue, 1, new Dictionary<string, List<string>>()
                    {
                        {nameof(LinkedRecipientEnvelopeDTO.LinkType).FormatCamelCase(), new List<string>(){ dto.LinkType.ToString()} },
                        {nameof(LinkedRecipientEnvelopeDTO.EntityId).FormatCamelCase(), new List<string>(){ dto.EntityId.ToString()} },
                    }, null).pageData;

                    return envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending)
                        ?? envelopes.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid)
                        ?? envelopes.FirstOrDefault();
                },
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x.Status,
                eqhLink => eqhLink.Status == EnvelopeStatus.Pending,
                al =>
                {
                    var rec = _documentManagementRepository.GetPackageRecipients(companyId, packageId, 1, int.MaxValue,
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => new { x.PackageRecipientId, x.RecipientIndex, x.RecipientRole, x.SignOrder, x.RecipientType, x.AuthType },
                        x => x.Where(x1 => x1.RecipientType == RecipientType.Dynamic).OrderBy(x1 => x1.PackageRecipientId))
                    .First();

                    return new EnvelopeRecipient()
                    {
                        Email = al.Email,
                        EntityId = al.EntityId,
                        EnvelopeId = 0,
                        ExternalId = null,
                        FirstName = al.FirstName,
                        RecipientAuth = rec.AuthType,
                        Id = 0,
                        LastName = al.LastName,
                        PackageRecipientId = rec.PackageRecipientId,
                        RecipientIndex = rec.RecipientIndex,
                        RecipientLinkType = al.LinkType,
                        RecipientRole = rec.RecipientRole,
                        RecipientStatus = RecipientStatus.Pending,
                        RecipientType = rec.RecipientType,
                        SignOrder = rec.SignOrder,
                        SmsPhone = al.SmsPhone
                    };
                });
        }

        [Transaction]
        public async Task<ISaveResult> ReleaseLinkedNoneEnvelopes(int companyId, int userId, int roleId, int packageId)
        {
            (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) = this.GetLinkedNoneEnvelopes(companyId, packageId);

            return await this.ReleaseEnvelopes(companyId, userId, roleId, packageId, new List<int>() { packageId },
                x => null,
                x => packageId,
                (package, _) => pageData.FirstOrDefault(x => x.Status == EnvelopeStatus.Pending) ?? pageData.FirstOrDefault(x => x.Status == EnvelopeStatus.Invalid) ?? pageData.FirstOrDefault(),
                x => x?.EnvelopeId == null ? (EnvelopeStatus?)null : x?.Status,
                x => x?.Status == EnvelopeStatus.Pending,
                x => null,
                includeLinkedRecipient: false);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidationsOld(int companyId, int packageId, int equityHolderId)
        {
            LinkedEquityHolderRecipientEnvelopeQuery linkedRecipient = _documentManagementRepository.GetPackageLinkedEquityHolderEnvelopesOld(companyId, packageId,
                   e => e,
                   q => q.Where(e => e.EquityHolder.Id == equityHolderId).OrderBy(e => e),
                   1,
                   1)
               .envelopes
               .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                $"{linkedRecipient.EquityHolder.LastName}, {linkedRecipient.EquityHolder.FirstName}",
                linkedRecipient.EquityHolder.Email,
                new List<Validator<LinkedPackageRecipientQuery>>());
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidations(int companyId, int packageId, int equityHolderId)
        {
            return _documentManagementRepository.GetLinkedEquityHolderEnvelopeValidationsByEquityHolder(companyId, packageId, equityHolderId);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedAwardEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            return _documentManagementRepository.GetLinkedGrantEnvelopeValidationsByGrant(companyId, packageId, grantId, linkType);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedPlanEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            return _documentManagementRepository.GetLinkedGrantEnvelopeValidationsByPlan(companyId, packageId, grantId, linkType);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedGrantPackageCodeEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            return _documentManagementRepository.GetLinkedGrantEnvelopeValidationsByGrantPackageCode(companyId, packageId, grantId, linkType);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidations(int companyId, int packageId, int companyContactId)
        {
            return _documentManagementRepository.GetLinkedDistributionGroupEnvelopeValidations(companyId, packageId, companyContactId);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidations(int companyId, int packageId, int transactionId, RecipientLinkType linkType)
        {
            return _documentManagementRepository.GetLinkedTransactionEnvelopeValidations(companyId, packageId, transactionId, linkType);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(int companyId, int packageId, int securityIssuanceId)
        {
            return _documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(companyId, packageId, securityIssuanceId);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedNoneEnvelopeValidations(int companyId, int packageId)
        {
            return _documentManagementRepository.GetLinkedNoneEnvelopeValidations(companyId, packageId);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedAwardEnvelopeValidationsOld(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            LinkedAwardRecipientEnvelopeQuery linkedRecipient = _documentManagementRepository.GetPackageLinkedAwardEnvelopesOld(companyId, packageId,
                l => l,
                q => q.Where(l => l.GrantQuery.Id == grantId && l.PackageRecipientLink.LinkType == linkType).OrderBy(l => l),
                1,
                1)
            .envelopes
            .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                $"{linkedRecipient.EquityHolder.LastName}, {linkedRecipient.EquityHolder.FirstName}",
                linkedRecipient.EquityHolder.Email,
                this.GetGrantRecipientValidations(companyId, package.PackageType));
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedPlanEnvelopeValidationsOld(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            LinkedPlanRecipientEnvelopeQuery linkedRecipient = _documentManagementRepository.GetPackageLinkedPlanEnvelopesOld(companyId, packageId,
                l => l,
                q => q.Where(l => l.GrantQuery.Id == grantId && l.PackageRecipientLink.LinkType == linkType).OrderBy(l => l),
                1,
                1)
            .envelopes
            .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                $"{linkedRecipient.EquityHolder.LastName}, {linkedRecipient.EquityHolder.FirstName}",
                linkedRecipient.EquityHolder.Email,
                this.GetGrantRecipientValidations(companyId, package.PackageType));
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedGrantPackageCodeEnvelopeValidationsOld(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);

            LinkedGrantPackageCodeRecipientEnvelopeQuery linkedRecipient = _documentManagementRepository.GetPackageLinkedGrantPackageCodeEnvelopesOld(companyId, packageId,
                l => l,
                q => q.Where(l => l.GrantQuery.Id == grantId && l.PackageRecipientLink.LinkType == linkType).OrderBy(l => l),
                1,
                1)
            .envelopes
            .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                $"{linkedRecipient.EquityHolder.LastName}, {linkedRecipient.EquityHolder.FirstName}",
                linkedRecipient.EquityHolder.Email,
                this.GetGrantRecipientValidations(companyId, package.PackageType));
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidationsOld(int companyId, int packageId, int companyContactId)
        {
            var linkedRecipient = _documentManagementRepository.GetPackageLinkedDistributionGroupEnvelopesOld(companyId, packageId,
                l => l,
                q => q.Where(l => l.CompanyContactQuery.Id == companyContactId).OrderBy(l => l),
                1,
                1)
            .envelopes
            .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                linkedRecipient.EquityHolder == null ?
                    $"{linkedRecipient.CompanyContactQuery.CompanyContactInfoQuery.LastName}, {linkedRecipient.CompanyContactQuery.CompanyContactInfoQuery.FirstName}" :
                    $"{linkedRecipient.CompanyContactQuery.EquityHolderQuery.LastName}, {linkedRecipient.CompanyContactQuery.EquityHolderQuery.FirstName}",
                linkedRecipient.EquityHolder == null ?
                    linkedRecipient.CompanyContactQuery.CompanyContactInfoQuery.EmailAddress :
                    linkedRecipient.EquityHolder.Email,
                new List<Validator<LinkedDistributionGroupEnvelopeRecipientQuery>>());
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidationsOld(int companyId, int packageId, int transactionId, RecipientLinkType linkType)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            LinkedTransactionRecipientEnvelopeQuery linkedRecipient = _documentManagementRepository.GetPackageLinkedTransactionEnvelopesOld(companyId, packageId,
                l => l,
                q => q.Where(l => l.TransactionQuery.Id == transactionId && l.PackageRecipientLink.LinkType == linkType).OrderBy(l => l),
                1,
                1)
            .envelopes
            .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                $"{linkedRecipient.EquityHolder.LastName}, {linkedRecipient.EquityHolder.FirstName}",
                linkedRecipient.EquityHolder.Email,
                this.GetGrantRecipientValidations(companyId, package.PackageType));
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(int companyId, int packageId, int securityIssuanceId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            LinkedSeedCapitalIssueRecipientEnvelopeQuery linkedRecipient = _documentManagementRepository.GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(companyId, packageId,
                l => l,
                q => q.Where(l => l.SeedCapitalIssuanceQuery.Id == securityIssuanceId).OrderBy(l => l),
                1,
                1)
            .envelopes
            .Single();

            return this.GetLinkedEnvelopeValidations(companyId, packageId, linkedRecipient,
                $"{linkedRecipient.EquityHolder.LastName}, {linkedRecipient.EquityHolder.FirstName}",
                linkedRecipient.EquityHolder.Email,
                this.GetSeedCapitalIssuanceRecipientValidations(companyId, package.PackageType));
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedNoneEnvelopeValidationsOld(int companyId, int packageId)
        {
            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);
            return this.GetLinkedEnvelopeValidations(companyId, packageId, null,
                null,
                null,
                new List<Validator<LinkedPackageRecipientQuery>>());
        }

        [Transaction]
        public EnvelopeDetailDTO GetEnvelopeDetail(int companyId, int envelopeId)
        {
            var data = _documentManagementRepository.GetEnvelopeDetails(companyId, envelopeId,
                (p, e, events, recipients, linkToCode, _, awardType) => new EnvelopeDetailDtoQuery()
                {
                    PackageId = p.Id,
                    PackageName = p.Name,
                    EntityId = recipients.FirstOrDefault(r => r.RecipientType == RecipientType.Dynamic).EntityId,
                    SequenceNumber = e.SequenceNumber,
                    EnvelopeStatus = e.EnvelopeStatus,
                    StatusDate = events.Max(ee => ee.TimeStamp),
                    CreatedDate = events.Where(ee => ee.EnvelopeEventType == EnvelopeEventType.Created).Max(ee => ee.TimeStamp),
                    LinkType = recipients.FirstOrDefault(r => r.RecipientType == RecipientType.Dynamic).RecipientLinkType,
                    ReleaseDate = events.Where(ee => ee.EnvelopeEventType == EnvelopeEventType.Released).Max(ee => (DateTimeOffset?)ee.TimeStamp),
                    LinkToCode = linkToCode,
                    AwardType = awardType,
                    VendorAccessURL = e.VendorUrl,
                });

            Uri.TryCreate(data.VendorAccessURL, UriKind.Absolute, out Uri vendorAccessURL);

            return new EnvelopeDetailDTO()
            {
                PackageId = data.PackageId,
                PackageName = data.PackageName,
                EntityId = data.EntityId,
                EnvelopeCode = $"{envelopeCodePrefix}-{data.SequenceNumber}",
                EnvelopeStatus = data.EnvelopeStatus.ToString(),
                StatusDate = data.StatusDate,
                CreatedDate = data.CreatedDate,
                LinkType = data.LinkType?.ToString(),
                ReleaseDate = data.ReleaseDate,
                LinkToCode = data.LinkToCode,
                AwardType = data.AwardType,
                VendorAccessURL = vendorAccessURL,
            };
        }

        [Transaction]
        public List<(byte[] data, string fileName, string contentType)> GetDocumentContents(int companyId, List<int> documentIds)
        {
            var data = _documentManagementRepository.GetCompanyDocuments(companyId, documentIds, d => new
            {
                SequenceNumber = (int?)d.PackageEnvelopeQuery.SequenceNumber,
                d.SignedDoc.Data,
                d.SignedDoc.Title,
                d.SignedDoc.ContentType,
                d.SignedDoc.Code,
                d.SignedDoc.Prefix,
                d.SignedDoc.FileName,
            });

            return data.Select(d => (d.Data, d.SequenceNumber.HasValue ?
                $"{envelopeCodePrefix}-{d.SequenceNumber}-{d.Prefix}-{d.Code}-{d.Title}{Path.GetExtension(d.FileName)}" :
                $"{d.Prefix}-{d.Code}-{d.Title}{Path.GetExtension(d.FileName)}",
            d.ContentType)).ToList();
        }

        [Transaction]
        public List<EnvelopeDocumentDTO> GetEnvelopeDocuments(int companyId, int envelopeId)
        {
            return _documentManagementRepository.GetEnvelopeDocuments(companyId, envelopeId, d => new
            {
                Id = d.Id,
                DocId = d.SignedDoc.Id,
                Category = d.SignedDoc.Category,
                Name = d.SignedDoc.Title,
                Prefix = d.SignedDoc.Prefix,
                DocNumber = d.SignedDoc.Code
            })
                .Select(d => new EnvelopeDocumentDTO()
                {
                    Id = d.Id,
                    DocId = d.DocId,
                    Category = d.Category,
                    DocumentCode = $"{d.Prefix}{d.DocNumber:00000000}",
                    Name = d.Name
                }).ToList();
        }

        [Transaction]
        public List<EnvelopeRecipientDTO> GetEnvelopeRecipients(int companyId, int envelopeId)
        {
            return _documentManagementRepository.GetEnvelopeRecipients(companyId, envelopeId, (r, eqhCode, events) => new
            {
                Email = r.Email,
                RecipientIndex = r.RecipientIndex,
                SignerRole = r.RecipientRole,
                Status = r.Status,
                StatusDate = (DateTimeOffset?)events.Max(e => e.TimeStamp),
                r.FirstName,
                r.LastName,
                EquityHolderCode = eqhCode
            })
                .Select(r => new EnvelopeRecipientDTO()
                {
                    DisplayName = $"{r.LastName}, {r.FirstName}",
                    Email = r.Email,
                    EquityHolderCode = r.EquityHolderCode,
                    RecipientIndex = r.RecipientIndex,
                    SignerRole = r.SignerRole.ToString(),
                    Status = r.Status.ToString(),
                    StatusDate = r.StatusDate,
                })
                .ToList();
        }

        [Transaction]
        public ISaveResult VoidEnvelopes(int packageId, List<int> envelopeIds, string userMessage, int companyId, int userId)
        {
            var saveResult = new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                RecordsChanged = 0,
                Warnings = new List<string>(),
                Successful = true
            };

            userMessage = string.IsNullOrWhiteSpace(userMessage) ? null : userMessage;

            foreach (int envelopeId in envelopeIds)
            {
                ISaveResult voidResult = _documentManagementRepository.SaveTransaction(() =>
                {
                    ISaveResult eventResult = this.CreateEnvelopeEvent(envelopeId, new EnvelopeEvent()
                    {
                        CompanyId = companyId,
                        EnvelopeEventStatus = EnvelopeEventStatus.Received,
                        EnvelopeId = envelopeId,
                        EnvelopeRecipientId = null,
                        EventType = EnvelopeEventType.Voided,
                        IsValid = false,
                        Message = null,
                        MessageType = null,
                        NotificationQueueId = null,
                        PerformedBy = null, // will be updated by CreateEnvelopeEvent method
                        TimeStamp = DateTimeOffset.Now,
                        UserMessage = userMessage
                    }, companyId, userId);

                    if (!eventResult.Successful)
                    {
                        return null;
                    }

                    PackageEnvelopeQuery envelope = _documentManagementRepository.GetEnvelopeDetails(companyId, envelopeId,
                          (p, pe, events, recipients, _s, _i, _) => pe);

                    if (envelope == null || envelope.EnvelopeStatus == EnvelopeStatus.Voided)
                    {
                        return null;
                    }

                    _documentManagementRepository.UpdateEnvelope(envelopeId, new Envelope()
                    {
                        ExternalId = envelope.ExternalId,
                        Id = envelope.Id,
                        PackageId = envelope.PackageId,
                        ReleaseId = envelope.ReleaseId,
                        Status = EnvelopeStatus.Voided,
                        VendorUrl = envelope.VendorUrl
                    });

                    return new List<decimal>() { envelope.Id };
                });

                saveResult.RecordsChanged += voidResult.RecordsChanged;
                saveResult.CreatedIds.AddRange(voidResult.CreatedIds);
                saveResult.Errors.AddRange(voidResult.Errors);
                saveResult.Messages.AddRange(voidResult.Messages);
                saveResult.Warnings.AddRange(voidResult.Warnings);
                saveResult.Successful &= voidResult.Successful;
            }

            return saveResult;
        }

        [Transaction]
        public bool AuthorizeRequest(IEnumerable<(string digest, string keyName)> digests, string body)
        {
            var result = _envelopeSerivce.AuthorizeRequest(digests, body);
            if (result == null)
            {
                _logger.LogError("{MethodCall} resulted in a null object.", nameof(_envelopeSerivce.AuthorizeRequest));
            }
            else
            {
                if (!result.Authorized)
                {
                    if (result.Exception == null)
                    {
                        _logger.LogWarning("Request is not authorized. Message: {Message}", result.Message ?? "null");
                    }
                    else
                    {
                        _logger.LogError(result.Exception, "Request is not authorized. Message: {Message}", result.Message ?? "null");
                    }
                }
            }
            return result?.Authorized ?? false;
        }

        [Transaction]
        public ISaveResult ProcessEnvelopeRecipientStatus(decimal companyId, decimal envelopeRecipientId, RecipientStatus recipientStatus, decimal? userId, decimal? roleId)
        {
            var saveResult = new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                RecordsChanged = 0,
                Warnings = new List<string>(),
                Successful = true
            };
            try
            {
                if (!Enum.IsDefined(typeof(RecipientStatus), recipientStatus))
                {
                    _logger.LogError("Recipient status is not defined (Recipient ID: {EnvelopeRecipientId}, Status Integer Value: {StatusIntegerValue}).", envelopeRecipientId, (int)recipientStatus);
                    saveResult.Errors.Add("Invalid document envelope recipient status");
                    saveResult.Successful = false;
                    return saveResult;
                }
                var eventType = EnvelopeEventTypeFromRecipientStatus(recipientStatus);
                if (!eventType.HasValue)
                {
                    _logger.LogError("Unable to resolve envelope event type from recipient status (Recipient ID: {EnvelopeRecipientId}, Status: {RecipientStatus}).", envelopeRecipientId, recipientStatus);
                    saveResult.Errors.Add("Invalid document envelope recipient status");
                    saveResult.Successful = false;
                    return saveResult;
                }
                var recipients = _documentManagementRepository.GetEnvelopeRecipientsByRecipientId(companyId, envelopeRecipientId).ToList();
                if (!recipients.Any(x => x.Id == envelopeRecipientId))
                {
                    _logger.LogError("Document envelope recipient not found (ID: {EnvelopeRecipientId}).", envelopeRecipientId);
                    saveResult.Errors.Add("Document envelope recipient not found");
                    saveResult.Successful = false;
                    return saveResult;
                }
                var envelopeIds = recipients.Select(x => x.EnvelopeId).Distinct().ToList();
                if (envelopeIds.Count != 1)
                {
                    var logMessage = envelopeIds.Count < 1 ? "Document envelope ID not found for recipient (Recipient ID: {EnvelopeRecipientId})." :
                        "More than one document envelope ID found for recipient (Recipient ID: {EnvelopeRecipientId}).";
                    _logger.LogError(logMessage, envelopeRecipientId);
                    saveResult.Errors.Add("Document envelope not found");
                    saveResult.Successful = false;
                    return saveResult;
                }
                var envelope = _documentManagementRepository.GetEnvelope(companyId, envelopeIds[0]);
                if (envelope == null)
                {
                    _logger.LogError("Document envelope not found (ID: {EnvelopeId}, Recipient ID: {EnvelopeRecipientId}).", envelopeIds[0], envelopeRecipientId);
                    saveResult.Errors.Add("Document envelope not found");
                    saveResult.Successful = false;
                    return saveResult;
                }

                var envelopeStatus = GetEnvelopeStatusFromEventType(eventType.Value) ?? envelope.Status;


                var createEventResult = this.CreateEnvelopeEvent(envelope.Id, new EnvelopeEvent()
                {
                    CompanyId = companyId,
                    EnvelopeEventStatus = EnvelopeEventStatus.Received,
                    EnvelopeId = envelope.Id,
                    EnvelopeRecipientId = envelopeRecipientId,
                    EventType = eventType.Value,
                    IsValid = true,
                    MessageType = null,
                    NotificationQueueId = null,
                    PerformedBy = null,
                    UserMessage = null,
                    TimeStamp = DateTimeOffset.Now
                }, companyId, userId, roleId);
                if (createEventResult.CreatedIds != null && createEventResult.CreatedIds.Any()) saveResult.CreatedIds.AddRange(createEventResult.CreatedIds);
                if (createEventResult.Errors != null && createEventResult.Errors.Any()) saveResult.Errors.AddRange(createEventResult.Errors);
                if (createEventResult.Messages != null && createEventResult.Messages.Any()) saveResult.Messages.AddRange(createEventResult.Messages);
                saveResult.RecordsChanged += createEventResult.RecordsChanged;
                saveResult.Successful = createEventResult.Successful;
                if (createEventResult.Warnings != null && createEventResult.Warnings.Any()) saveResult.Warnings.AddRange(createEventResult.Warnings);

                saveResult.RecordsChanged += UpdatedEnvelopeAndRecipientStatus(
                    companyId,
                    envelope,
                    envelopeStatus,
                    recipients,
                    new Dictionary<decimal, RecipientStatus>() { { envelopeRecipientId, recipientStatus } });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected exception (Recipient ID: {EnvelopeRecipientId}).", envelopeRecipientId);
                saveResult.Errors.Add("Error during save operation");
                saveResult.Successful = false;
            }
            return saveResult;
        }

        [Transaction]
        public void ProcessEnvelopeWebhook(string requestBody)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(requestBody))
                {
                    _logger.LogWarning("Request body is null or white space.");
                    return;
                }

                var envelopeInfo = _envelopeSerivce.ExtractEnvelopeInfo(requestBody);
                if (envelopeInfo == null)
                {
                    _logger.LogWarning("{MethodCall} resulted in a null object.", nameof(_envelopeSerivce.ExtractEnvelopeInfo));
                    return;
                }

                if (!string.IsNullOrWhiteSpace(_envelopeSerivce.Origin) && (string.IsNullOrWhiteSpace(envelopeInfo.Origin) || _envelopeSerivce.Origin != envelopeInfo.Origin))
                {
                    _logger.LogWarning("Origin of the webhook received does not match the envelope service origin (Service Origin: {ServiceOrigin}, Webhook Origin: {WebhookOrigin}, External ID: {ExternalId}).",
                        _envelopeSerivce.Origin, envelopeInfo.Origin ?? "null", envelopeInfo.ExternalId ?? "null");
                }

                (Envelope envelope, decimal? companyId) = _documentManagementRepository.GetEnvelope(envelopeInfo.ExternalId);
                if (envelope == null)
                {
                    _logger.LogWarning("Document Envelope not found (External ID: {ExternalId}).", envelopeInfo.ExternalId ?? "null");
                    return;
                }
                if (!companyId.HasValue)
                {
                    _logger.LogError("Company ID is null (Document Envelope ID: {EnvelopeId}).", envelope.Id);
                    return;
                }

                int warnHours = 2;
                if (envelopeInfo.StatusDateTime < DateTimeOffset.Now.AddHours(-warnHours))
                {
                    _logger.LogWarning("{StatusDateTimeLabel} ({StatusDateTime}) is older than {WarnHours} hours (Document Envelope ID: {EnvelopeId}).",
                        nameof(envelopeInfo.StatusDateTime), envelopeInfo.StatusDateTime, warnHours, envelope.Id);
                }

                EnvelopeEventType? eventType;
                if (envelopeInfo.Status.HasValue)
                {
                    eventType = EnvelopeEventTypeFromEnvelopeStatus(envelopeInfo.Status.Value);
                    if (eventType.HasValue)
                    {
                        _documentManagementRepository.AddNewEnvelopeEvent(
                            new EnvelopeEvent()
                            {
                                CompanyId = companyId.Value,
                                EnvelopeEventStatus = EnvelopeEventStatus.Received,
                                EnvelopeId = envelope.Id,
                                EventType = eventType.Value,
                                PerformedBy = ConstantProvider.SystemUserName,
                                TimeStamp = envelopeInfo.StatusDateTime
                            },
                            null,
                            null);
                    }
                }

                if (envelopeInfo?.RecipientInfos != null)
                {
                    foreach (var recipient in envelopeInfo.RecipientInfos
                        .Where(x => !string.IsNullOrWhiteSpace(x.ExternalId))
                        .Join(_documentManagementRepository.GetEnvelopeRecipients(envelope.Id),
                            i => i.ExternalId,
                            r => r.ExternalId,
                            (i, r) => new { r.Id, r.FirstName, r.LastName, i.Status, i.StatusDateTime }))
                    {
                        eventType = EnvelopeEventTypeFromRecipientStatus(recipient.Status);
                        if (eventType.HasValue)
                        {
                            _documentManagementRepository.AddNewEnvelopeEvent(
                                new EnvelopeEvent()
                                {
                                    CompanyId = companyId.Value,
                                    EnvelopeEventStatus = EnvelopeEventStatus.Received,
                                    EnvelopeId = envelope.Id,
                                    EnvelopeRecipientId = recipient.Id,
                                    EventType = eventType.Value,
                                    PerformedBy = JoinFirstAndLastNames(recipient.FirstName, recipient.LastName),
                                    TimeStamp = envelopeInfo.StatusDateTime
                                },
                                null,
                                null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected exception.");
            }
        }

        [Transaction]
        public void ProcessEnvelopeEvents()
        {
            foreach (var envelopeEventCollection in _documentManagementRepository.LockUnprocessedEnvelopeEvents()
                .GroupBy(x => x.DocumentEnvelopeId)
                .Select(x => new { DocumentEnvelopeId = x.Key, Events = x.AsEnumerable(), MinTimeStamp = x.Min(y => y.TimeStamp) })
                .OrderBy(x => x.MinTimeStamp)
                .ThenBy(x => x.DocumentEnvelopeId))
            {
                ProcessEnvelopeEvent(envelopeEventCollection.DocumentEnvelopeId, envelopeEventCollection.Events);
            }
        }

        [Transaction]
        public (int count, List<EnvelopeDocumentLibraryDTO> data) GetDocumentLibraryList(int companyId,
          Dictionary<string, List<string>> filters,
          SortDTO sortDTO,
          int page,
          int pageSize)
        {
            return _documentManagementRepository.GetEnvelopeDocumentLibraryList(companyId, filters, sortDTO, page, pageSize);
        }

        [Trace]
        private void ProcessEnvelopeEvent(decimal documentEnvelopeId, IEnumerable<UnprocessedEnvelopeEvent> events)
        {
            try
            {
                if (events == null)
                {
                    _logger.LogError("Value cannot be null (Parameter Name: {ParameterName}).", nameof(events));
                    return;
                }
                (Envelope envelope, decimal? companyId) = _documentManagementRepository.GetEnvelope(documentEnvelopeId);
                if (envelope == null)
                {
                    _logger.LogError("Document Envelope not found (ID: {EnvelopeId}).", documentEnvelopeId);
                    return;
                }
                if (!companyId.HasValue)
                {
                    _logger.LogError("Unable to determine the company ID for the envelope (Document Envelope ID: {EnvelopeId}).", documentEnvelopeId);
                    return;
                }

                EnvelopeStatus envelopeStatus = envelope.Status;
                EnvelopeStatus originalStatus = envelope.Status;
                bool documentUpdateRequired = false;
                var packageType = new Lazy<PackageType>(() => _documentManagementRepository.GetPackageTypeByEnvelopeId(documentEnvelopeId));
                List<EnvelopeRecipient> recipients = _documentManagementRepository.GetEnvelopeRecipients(envelope.Id).ToList();
                var recipientStatus = recipients.ToDictionary(x => (decimal)x.Id, x => x.RecipientStatus);
                EnvelopeStatus? tempEnvelopeStatus;
                RecipientStatus? tempRecipientStatus;

                #region Evaluate all envelope events
                foreach (var envelopeEvent in events.OrderBy(x => x.TimeStamp))
                {
                    if (!Enum.IsDefined(typeof(EnvelopeEventType), envelopeEvent.EnvelopeEventType))
                    {
                        _logger.LogError("{EnumType} not defined (Integer Value: {IntegerValue}).", nameof(EnvelopeEventType), (int)envelopeEvent.EnvelopeEventType);
                        continue;
                    }

                    documentUpdateRequired = documentUpdateRequired
                        || envelopeEvent.EnvelopeEventType == EnvelopeEventType.Completed
                        || envelopeEvent.EnvelopeEventType == EnvelopeEventType.RecipientApproved
                        || envelopeEvent.EnvelopeEventType == EnvelopeEventType.RecipientSigned;

                    tempEnvelopeStatus = GetEnvelopeStatusFromEventType(envelopeEvent.EnvelopeEventType);
                    if (EnvelopeStatusUpdateRequired(envelopeStatus, tempEnvelopeStatus))
                    {
                        envelopeStatus = tempEnvelopeStatus.Value;
                    }

                    if (envelopeEvent.EnvelopeRecipientId.HasValue)
                    {
                        tempRecipientStatus = GetRecipientStatusFromEventType(envelopeEvent.EnvelopeEventType);
                        if (tempRecipientStatus.HasValue)
                        {
                            if (!recipientStatus.ContainsKey(envelopeEvent.EnvelopeRecipientId.Value))
                            {
                                _logger.LogError("{RecipientIdLabel} not found (Document Envelope ID: {EnvelopeId}, Recipient ID: {RecipientId}).",
                                    nameof(envelopeEvent.EnvelopeRecipientId), envelope.Id, envelopeEvent.EnvelopeRecipientId.Value);
                                continue;
                            }
                            if (EnvelopeRecipientStatusUpdateRequired(recipientStatus[envelopeEvent.EnvelopeRecipientId.Value], tempRecipientStatus))
                            {
                                recipientStatus[envelopeEvent.EnvelopeRecipientId.Value] = tempRecipientStatus.Value;
                            }
                        }
                    }
                    _documentManagementRepository.UpdateEnvelopeEventStatus(envelopeEvent.DocumentEnvelopeEventId, EnvelopeEventStatus.Processed);
                }
                #endregion

                UpdatedEnvelopeAndRecipientStatus(companyId.Value, envelope, envelopeStatus, recipients, recipientStatus);

                #region Check if there are any Pending recipients that need releasing
                if (envelope.Status == EnvelopeStatus.WaitingForOthers)
                {
                    var currentPendingSignOrder = recipients
                        .Where(x => x.RecipientStatus == RecipientStatus.Pending)
                        .Select(x => (int?)x.SignOrder)
                        .Min();
                    if (currentPendingSignOrder.HasValue)
                    {
                        var recipientsBelowCurrentPendingSignOrder = recipients.Where(x => x.SignOrder < currentPendingSignOrder.Value);
                        if (recipientsBelowCurrentPendingSignOrder.Any()
                            && !recipientsBelowCurrentPendingSignOrder.Any(x => x.RecipientStatus != RecipientStatus.Completed && x.RecipientRole != RecipientRole.CarbonCopy))
                        {
                            ReleaseEnvlopeRecipients(
                                   companyId.Value,
                                   envelope.Id,
                                   packageType.Value,
                                   recipients.Where(x => x.SignOrder == currentPendingSignOrder.Value && x.RecipientStatus == RecipientStatus.Pending).ToList(),
                                   null,
                                   null);
                        }
                    }
                }
                #endregion

                this.QueueNotifications(companyId, envelope, recipients, packageType);

                #region Update documents (if required)
                if (documentUpdateRequired)
                {
                    this.UpdateDocumentsFromEnvelopeEvents(envelope, companyId.Value);
                }
                #endregion

                #region Update Linked Items
                // For grant acceptance packages, when completed update grant
                if (envelope.Status == EnvelopeStatus.Completed && originalStatus != EnvelopeStatus.Completed && packageType.Value == PackageType.GrantAcceptance)
                {
                    EnvelopeRecipient dynRecipient = recipients.First(r => r.RecipientType == RecipientType.Dynamic);
                    if (dynRecipient.RecipientLinkType == RecipientLinkType.StockOption)
                    {
                        _communicationRepository.UpdateGrantActionStatusForOption(dynRecipient.EntityId.Value, (int)companyId, 0,
                            _grantEnumTranslator.TranslateGrantActionStatus(GrantActionStatus.Accepted), 0);
                        _awardRepository.ActivatePendingGrant(dynRecipient.EntityId.Value, (int)companyId, 0);
                    }
                    else if (dynRecipient.RecipientLinkType == RecipientLinkType.RsAward)
                    {
                        _communicationRepository.UpdateGrantActionStatusForRs(dynRecipient.EntityId.Value, (int)companyId, 0,
                            _grantEnumTranslator.TranslateGrantActionStatus(GrantActionStatus.Accepted),
                            0);
                        _awardRepository.ActivatePendingRS(dynRecipient.EntityId.Value, (int)companyId, 0);
                    }
                }

                if (events.Any(ee => ee.EnvelopeEventType == EnvelopeEventType.RecipientDeclined) && packageType.Value == PackageType.GrantAcceptance)
                {
                    EnvelopeRecipient dynRecipient = recipients.First(r => r.RecipientType == RecipientType.Dynamic);
                    if (dynRecipient.RecipientLinkType == RecipientLinkType.StockOption)
                    {
                        _communicationRepository.UpdateGrantActionStatusForOption(dynRecipient.EntityId.Value, (int)companyId, 0,
                            _grantEnumTranslator.TranslateGrantActionStatus(GrantActionStatus.Declined), 0);
                    }
                    else if (dynRecipient.RecipientLinkType == RecipientLinkType.RsAward)
                    {
                        _communicationRepository.UpdateGrantActionStatusForRs(dynRecipient.EntityId.Value, (int)companyId, 0,
                            _grantEnumTranslator.TranslateGrantActionStatus(GrantActionStatus.Declined),
                            0);
                    }
                }

                // For seed capial acceptance packages, when completed update seed capital issue
                if (envelope.Status == EnvelopeStatus.Completed && originalStatus != EnvelopeStatus.Completed && packageType.Value == PackageType.SeedCapitalAcceptance)
                {
                    EnvelopeRecipient dynRecipient = recipients.First(r => r.RecipientType == RecipientType.Dynamic);
                    if (dynRecipient.RecipientLinkType == RecipientLinkType.SeedCapitalIssue)
                    {
                        _documentManagementRepository.UpdateSeedCapitalIssuanceStatus((int)companyId, dynRecipient.EntityId.Value, 0,
                            _grantEnumTranslator.TranslateGrantActionStatus(GrantActionStatus.Accepted));
                    }
                }

                if (events.Any(ee => ee.EnvelopeEventType == EnvelopeEventType.RecipientDeclined) && packageType.Value == PackageType.SeedCapitalAcceptance)
                {
                    EnvelopeRecipient dynRecipient = recipients.First(r => r.RecipientType == RecipientType.Dynamic);
                    if (dynRecipient.RecipientLinkType == RecipientLinkType.SeedCapitalIssue)
                    {
                        _documentManagementRepository.UpdateSeedCapitalIssuanceStatus((int)companyId, dynRecipient.EntityId.Value, 0,
                          _grantEnumTranslator.TranslateGrantActionStatus(GrantActionStatus.Declined));
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected exception (Document Envelope ID: {EnvelopeId}).", documentEnvelopeId);
            }
        }

        [Trace]
        private void QueueNotifications(decimal? companyId, Envelope envelope, List<EnvelopeRecipient> recipients, Lazy<PackageType> packageType)
        {
            // Send declined notification if needed
            if (envelope.Status == EnvelopeStatus.Voided
                && recipients.Any(x => x.RecipientRole != RecipientRole.CarbonCopy)
                && packageType.Value != PackageType.ExerciseAgreement
                && !_documentManagementRepository.AnyEnvelopeNotificationsOfType(companyId.Value, envelope.Id, NotificationTypeCode.DocMgmtEnvelopeVoidedExternal, NotificationTypeCode.DocMgmtEnvelopeVoidedPortal))
            {
                this.QueueEnvelopeRecipientNotification(
                    companyId.Value,
                    envelope.Id,
                    recipients
                    .Where(x => x.RecipientStatus != RecipientStatus.Pending)
                    .Select(x => (
                            (x.RecipientAuth == RecipientAuth.Portal ? NotificationTypeCode.DocMgmtEnvelopeVoidedPortal : NotificationTypeCode.DocMgmtEnvelopeVoidedExternal),
                            NotificationQueueType.DocumentEnvelopeRecipientId,
                            (decimal)x.Id))
                        .ToList());
            }
            // Send declined notification if needed
            else if (envelope.Status == EnvelopeStatus.Declined
               && recipients.Any(x => x.RecipientRole != RecipientRole.CarbonCopy)
               && packageType.Value != PackageType.ExerciseAgreement
               && !_documentManagementRepository.AnyEnvelopeNotificationsOfType(companyId.Value, envelope.Id, NotificationTypeCode.DocMgmtEnvelopeDeclinedExternal, NotificationTypeCode.DocMgmtEnvelopeDeclinedPortal))
            {
                this.QueueEnvelopeRecipientNotification(
                    companyId.Value,
                    envelope.Id,
                    recipients
                    .Where(x => x.RecipientStatus != RecipientStatus.Pending)
                    .Select(x => (
                            (x.RecipientAuth == RecipientAuth.Portal ? NotificationTypeCode.DocMgmtEnvelopeDeclinedPortal : NotificationTypeCode.DocMgmtEnvelopeDeclinedExternal),
                            NotificationQueueType.DocumentEnvelopeRecipientId,
                            (decimal)x.Id))
                        .ToList());
            }
            // Send Completed notification if needed
            else if (envelope.Status == EnvelopeStatus.Completed
                && recipients.Any(x => x.RecipientRole != RecipientRole.CarbonCopy)
                && packageType.Value != PackageType.ExerciseAgreement
                && !_documentManagementRepository.AnyEnvelopeCompletedNotifications(companyId.Value, envelope.Id))
            {
                this.QueueEnvelopeRecipientNotification(
                    companyId.Value,
                    envelope.Id,
                    recipients
                        .Select(x => (
                            (x.RecipientAuth == RecipientAuth.Portal ? NotificationTypeCode.DocMgmtEnvelopeCompletedPortal : NotificationTypeCode.DocMgmtEnvelopeCompletedExternal),
                            NotificationQueueType.DocumentEnvelopeRecipientId,
                            (decimal)x.Id))
                        .ToList());
            }
        }

        [Trace]
        private void UpdateDocumentsFromEnvelopeEvents(Envelope envelope, decimal companyId)
        {
            string contentType;
            string fileName;
            var currentDocuments = _documentManagementRepository.GetEnvelopeDocuments(envelope.Id, companyId);
            if (currentDocuments == null || !currentDocuments.Any())
            {
                _logger.LogError("No existing envelope documents found (Document Envelope ID: {EnvelopeId}).", envelope.Id);
                return;
            }
            var certificateDocId = currentDocuments.FirstOrDefault(x => x.CertificateDocId.HasValue && x.CertificateDocId.Value > 0)?.CertificateDocId;
            using (var providerDocuments = _envelopeSerivce.GetEnvelopeDocumentsAsync(envelope.ExternalId).Result)
            {
                if (!providerDocuments.HasDocuments)
                {
                    _logger.LogError("No provider envelope documents found (Document Envelope ID: {EnvelopeId}).", envelope.Id);
                    return;
                }
                _documentManagementRepository.SaveTransaction(() =>
                {
                    var createdIds = new List<decimal>();
                    byte[] documentData = null;
                    if (providerDocuments.HasCertificate)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            providerDocuments.GetCertificate().CopyTo(memoryStream);
                            documentData = memoryStream.ToArray();
                        }
                        if (documentData == null || documentData.Length <= 0)
                        {
                            _logger.LogWarning("Provider envelope certificate document is null or empty (Document Envelope ID: {EnvelopeId}).", envelope.Id);
                        }
                        else
                        {
                            fileName = providerDocuments.GetCertificateFileName();
                            fileName = string.IsNullOrWhiteSpace(fileName) ? null : fileName;
                            contentType = fileName == null ? null : MimeMapping.GetMimeMapping(fileName);
                            if (certificateDocId.HasValue)
                            {
                                _documentManagementRepository.UpdateParticipantDocument(certificateDocId.Value, companyId, documentData, fileName: fileName, contentType: contentType);
                            }
                            else
                            {
                                var document = new Document()
                                {
                                    CategoryId = 0,
                                    ContentLength = documentData?.Length ?? 0,
                                    ContentType = contentType,
                                    Data = documentData,
                                    Description = "Certificate issued after signing has been completed",
                                    DocId = null,
                                    DocumentIndex = 0,
                                    FileName = "SignatureCertificate" + (fileName == null ? string.Empty : Path.GetExtension(fileName)),
                                    Id = null,
                                    Name = "Signature Certificate",
                                    UseMergeTags = false
                                };
                                document = _documentManagementRepository.AddNewParticipantDocument(document, companyId);
                                certificateDocId = document.DocId.ToInt();
                                createdIds.Add(certificateDocId.Value);
                            }
                        }
                    }
                    foreach (var envelopeDocument in currentDocuments)
                    {
                        var envelopeDocumentUpdateRequired = false;
                        if (certificateDocId.HasValue &&
                            (!envelopeDocument.CertificateDocId.HasValue || (envelopeDocument.CertificateDocId.Value != certificateDocId.Value)))
                        {
                            envelopeDocument.CertificateDocId = certificateDocId;
                            envelopeDocumentUpdateRequired = true;
                        }
                        if (!providerDocuments.ContainsDocument(envelopeDocument.ExternalId))
                        {
                            _logger.LogWarning("Provider envelope document not found (Document Envelope Document ID: {EnvelopeDocumentId}).", envelopeDocument.Id);
                            continue;
                        }
                        using (var memoryStream = new MemoryStream())
                        {
                            providerDocuments.GetDocument(envelopeDocument.ExternalId).CopyTo(memoryStream);
                            documentData = memoryStream.ToArray();
                        }
                        if (documentData == null || documentData.Length <= 0)
                        {
                            _logger.LogWarning("Provider envelope document is null or empty (Document Envelope Document ID: {EnvelopeDocumentId}).", envelopeDocument.Id);
                            continue;
                        }
                        fileName = providerDocuments.GetDocumentFileName(envelopeDocument.ExternalId);
                        fileName = string.IsNullOrWhiteSpace(fileName) ? null : fileName;
                        contentType = fileName == null ? null : MimeMapping.GetMimeMapping(fileName);
                        if (envelopeDocument.SignedDocId.HasValue)
                        {
                            _documentManagementRepository.UpdateParticipantDocument(envelopeDocument.SignedDocId.Value, companyId, documentData, fileName: fileName, contentType: contentType);
                        }
                        else
                        {
                            envelopeDocument.SignedDocId = _documentManagementRepository.CloneParticipantDocument(envelopeDocument.DocId, companyId, documentData, fileName: fileName, contentType: contentType).ToInt();
                            createdIds.Add(envelopeDocument.SignedDocId.Value);
                            envelopeDocumentUpdateRequired = true;
                        }
                        if (envelopeDocumentUpdateRequired)
                        {
                            _documentManagementRepository.UpdateEnvelopeDocument(envelopeDocument.Id, envelopeDocument, companyId);
                        }
                    }
                    return createdIds;
                });
            }
        }

        [Trace]
        private int UpdatedEnvelopeAndRecipientStatus(decimal companyId, Envelope envelope, EnvelopeStatus envelopeStatus, List<EnvelopeRecipient> recipients, Dictionary<decimal, RecipientStatus> recipientStatus)
        {
            int recordsUpdated = 0;
            foreach (var recipientId in recipientStatus.Keys)
            {
                var status = recipientStatus[recipientId];
                var recipient = recipients.Single(x => x.Id == recipientId);
                if (recipient.RecipientRole == RecipientRole.CarbonCopy && (status == RecipientStatus.Viewed || status == RecipientStatus.Declined))
                {
                    // A "Viewed" or "Declined" status for a carbon copy recipient should be considered "Complete"
                    status = RecipientStatus.Completed;
                }
                if (EnvelopeRecipientStatusUpdateRequired(recipient.RecipientStatus, status))
                {
                    _documentManagementRepository.UpdateEnvelopeRecipientStatus(recipientId, companyId, status);
                    recipient.RecipientStatus = status;
                    recordsUpdated++;
                    if (recipient.RecipientRole != RecipientRole.CarbonCopy && status == RecipientStatus.Declined)
                    {
                        // A non-carbon copy recipient was updated to "Declined" so the envelope should be updated to "Declined"
                        envelopeStatus = EnvelopeStatus.Declined;
                    }
                }
            }

            if (envelopeStatus == EnvelopeStatus.WaitingForOthers && recipients.All(x => x.RecipientRole == RecipientRole.CarbonCopy || x.RecipientStatus == RecipientStatus.Completed))
            {
                // The envelope is "WaitingForOthers" and all non-carbon copy actions are complete so the envelope should be updated to "Processing"
                envelopeStatus = EnvelopeStatus.Processing;
            }

            if (EnvelopeStatusUpdateRequired(envelope.Status, envelopeStatus))
            {
                _documentManagementRepository.UpdateEnvelopeStatus(envelope.Id, companyId, envelopeStatus);
                recordsUpdated++;
                envelope.Status = envelopeStatus;
            }

            return recordsUpdated;
        }

        [Trace]
        internal virtual async Task<ISaveResult> ReleaseEnvelopes<T1, T2>(int companyId, int userId, int roleId, int packageId,
            List<T1> selectedEnvelopes,
            Func<T1, RecipientLinkType?> linkTypeSelector,
            Func<T1, int> entityIdSelector,
            Func<PackageDtoQuery, T1, T2> linkSelector,
            Func<T2, EnvelopeStatus?> statusSelector,
            Func<T2, bool> validSelector,
            Func<T2, EnvelopeRecipient> envelopeRecipientSelector,
            bool includeLinkedRecipient = true)
        {
            return await ReleaseEnvelopes(companyId, userId, roleId, packageId, selectedEnvelopes, linkTypeSelector, entityIdSelector, linkSelector, statusSelector, validSelector,
                (x, _) => envelopeRecipientSelector(x),
                includeLinkedRecipient);
        }

        [Trace]
        internal virtual async Task<ISaveResult> ReleaseEnvelopes<T1, T2>(int companyId, int userId, int roleId, int packageId,
            List<T1> selectedEnvelopes,
            Func<T1, RecipientLinkType?> linkTypeSelector,
            Func<T1, int> entityIdSelector,
            Func<PackageDtoQuery, T1, T2> linkSelector,
            Func<T2, EnvelopeStatus?> statusSelector,
            Func<T2, bool> validSelector,
            Func<T2, Envelope, EnvelopeRecipient> envelopeRecipientSelector,
            bool includeLinkedRecipient = true)
        {
            _logger.LogInformation("Releasing envelopes for package {packageId}.", packageId);
            var result = new DocumentManagementSaveResult()
            {
                CreatedIds = new List<int>(),
                Errors = new List<string>(),
                Messages = new List<string>(),
                RecordsChanged = 0,
                Warnings = new List<string>(),
                Successful = false
            };

            int alreadyReleasedCount = 0;
            int released = 0;
            int failedRelease = 0;
            string signatureAgreementText = null;

            PackageDtoQuery package = _documentManagementRepository.GetPackage(companyId, packageId, _getPackageQueryContainer);

            if (package != null && package.PackageType == PackageType.ExerciseAgreement)
            {
                var company = _companyRepository.GetCompanyById(companyId);
                signatureAgreementText = company?.ParticipantPortalConfiguration?.OtherSettings?.SignatureAgreementTextForPrivateCompany;
            }

            List<ReleasePackageRecipientQuery> packageRecipients = this.GetPackageStaticReleaseRecipients(companyId, packageId);

            if (packageRecipients.Any(pr => pr.RecipientType != RecipientType.Dynamic && !pr.IsValid))
            {
                result.Warnings.Add("At least one package recipient is invalid. Fix them before releasing.");
                return result;
            }

            List<Document> packageDocuments = _documentManagementRepository.GetDocuments(companyId, packageId);

            Dictionary<string, string> tagReplacements = this.GetVendorReplacementTags(packageRecipients.Select(pr => new DocLib.Models.TagSpec() { RecipientIndex = pr.RecipientIndex }).ToList());

            foreach (T1 selectedEnvelope in selectedEnvelopes)
            {
                T2 t2 = linkSelector(package, selectedEnvelope);

                if (includeLinkedRecipient && t2 == null)
                {
                    _logger.LogInformation("Could not release envelope for entity because entity was not found");
                    ++failedRelease;
                    continue;
                }

                if (includeLinkedRecipient && (statusSelector(t2) != null && statusSelector(t2) != EnvelopeStatus.Pending))
                {
                    _logger.LogInformation("Could not release envelope for entity because envelope was already released");
                    ++alreadyReleasedCount;
                    continue;
                }

                if (includeLinkedRecipient && !validSelector(t2))
                {
                    _logger.LogInformation("Could not release envelope for entity because envelope was invalid");
                    ++failedRelease;
                    continue;
                }

                PackageRelease release = _documentManagementRepository.CreateRelease(companyId);
                var toSendDocs = new List<Document>();
                foreach (Document doc in packageDocuments)
                {
                    if (doc.UseMergeTags && includeLinkedRecipient)
                    {
                        Document mergedDoc = _documentManagementRepository.GetMergedDocument(DocumentFormat.PDF, doc, linkTypeSelector(selectedEnvelope).Value, entityIdSelector(selectedEnvelope), companyId, tagReplacements);
                        mergedDoc.FileName = System.IO.Path.GetFileNameWithoutExtension(mergedDoc.FileName) + ".pdf";
                        toSendDocs.Add(mergedDoc);
                    }
                    else
                    {
                        toSendDocs.Add(doc);
                    }
                }

                ISaveResult envResult = await _documentManagementRepository.SaveTransaction(async () =>
                {
                    Documents.Envelopes.Envelope envelope = _documentManagementRepository.CreateEnvelope(packageId, new Documents.Envelopes.Envelope()
                    {
                        ExternalId = null,
                        Id = 0,
                        PackageId = packageId,
                        ReleaseId = release.Id,
                        Status = EnvelopeStatus.Created,
                        VendorUrl = null,
                    }, userId);

                    EnvelopeRecipient linkRecipient = includeLinkedRecipient ? envelopeRecipientSelector(t2, envelope) : null;
                    _logger.LogInformation("Created envelope {envelopeId} for linked recipient {entityId}, {recipientLinkType}", envelope.Id, linkRecipient?.EntityId, linkRecipient?.RecipientLinkType);

                    this.CreateEnvelopeEvent(envelope.Id, new EnvelopeEvent()
                    {
                        CompanyId = companyId,
                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                        EnvelopeId = envelope.Id,
                        EnvelopeRecipientId = null,
                        EventType = EnvelopeEventType.Created,
                        IsValid = true,
                        Message = null,
                        MessageType = null,
                        NotificationQueueId = null,
                        PerformedBy = null,
                        TimeStamp = DateTimeOffset.Now
                    }, companyId, userId, roleId);

                    if (includeLinkedRecipient)
                    {
                        linkRecipient.EnvelopeId = envelope.Id;
                        linkRecipient = _documentManagementRepository.CreateEnvelopeRecipient(envelope.Id, linkRecipient);
                    }

                    var envelopeDocuments = toSendDocs.Select(mergedDoc => _documentManagementRepository.CreateEnvelopeDocument(companyId, userId, envelope.Id, new EnvelopeDocument()
                    {
                        DocumentIndex = mergedDoc.DocumentIndex,
                        EnvelopeId = envelope.Id,
                        ExternalId = Guid.NewGuid().ToString("N"),
                        Id = 0,
                        SignedDocId = null,
                        DocId = (int)mergedDoc.DocId.Value,
                    }, mergedDoc)).ToList();

                    // This collection must materialize so that database entries are created.
                    List<EnvelopeRecipient> recipients = packageRecipients
                        .Where(pr => pr.RecipientType != RecipientType.Dynamic)
                        .Select(recipient => _documentManagementRepository.CreateEnvelopeRecipient(envelope.Id,
                            new EnvelopeRecipient()
                            {
                                Email = recipient.Email,
                                EntityId = recipient.EntityId,
                                EnvelopeId = envelope.Id,
                                // Initializing ExternalId to GUID so that this step has unique value for each, otherwise database complains.
                                // This value will not be committed as we do not commit unless there is a successful response from vendor
                                // and we update the recipient
                                ExternalId = Guid.NewGuid().ToString("N"),
                                FirstName = recipient.FistName,
                                RecipientAuth = recipient.AuthType,
                                Id = 0,
                                LastName = recipient.LastName,
                                PackageRecipientId = recipient.PackageRecipientId,
                                RecipientIndex = recipient.RecipientIndex,
                                RecipientLinkType = recipient.RecipientLinkType,
                                RecipientRole = recipient.RecipientRole,
                                RecipientStatus = RecipientStatus.Pending,
                                RecipientType = recipient.RecipientType,
                                SignOrder = recipient.SignOrder,
                                SmsPhone = recipient.Cell,
                                VendorUrl = null
                            })).ToList();

                    if (includeLinkedRecipient)
                    {
                        recipients.Add(linkRecipient);
                    }

                    // patch recipient index
                    recipients = recipients.OrderBy(x => x.RecipientIndex).ToList();
                    for (int i = 0; i < recipients.Count; i++)
                    {
                        recipients[i].RecipientIndex = i + 1;
                    }

                    if (recipients.Any(x => x.RecipientRole != RecipientRole.CarbonCopy))
                    {
                        var venderEnvelopeRequest = this.CreateVendorEnvelope(release.Counter, toSendDocs, recipients, signatureAgreementText);
                        _logger.LogInformation("Sending envelope {envelopeId} to vendor.", envelope.Id);
                        DocLib.ISendEnvelopeResult vendorEnvelopeResult = await _envelopeSerivce.SendEnvelopeAsync(venderEnvelopeRequest).ConfigureAwait(false);
                        envelope.ExternalId = vendorEnvelopeResult.ExternalId;
                        envelope.VendorUrl = vendorEnvelopeResult.VendorUrl;
                        envelope.Status = EnvelopeStatus.Released;

                        recipients.Join(vendorEnvelopeResult.Recipients, r => r.RecipientIndex, r => r.Index, (er, vr) => (evenlopeRecipient: er, venderRecipient: vr))
                            .ToList().ForEach(r =>
                            {
                                r.evenlopeRecipient.ExternalId = r.venderRecipient.ExternalId;
                                r.evenlopeRecipient.VendorUrl = r.venderRecipient.VendorUrl;
                            });
                        envelopeDocuments.Join(vendorEnvelopeResult.Documents, d => d.DocumentIndex, d => d.Index, (ed, vd) => (envelopeDocument: ed, venderDocument: vd))
                            .ToList().ForEach(d => d.envelopeDocument.ExternalId = d.venderDocument.ExternalId);

                        _documentManagementRepository.UpdateEnvelope(envelope.Id, envelope);
                        recipients.ForEach(r => _documentManagementRepository.UpdateEnvelopeRecipient(r.Id, r));
                        envelopeDocuments.ForEach(d => _documentManagementRepository.UpdateEnvelopeDocument(d.Id, d, companyId));
                    }

                    this.CreateEnvelopeEvent(envelope.Id, new EnvelopeEvent()
                    {
                        CompanyId = companyId,
                        EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                        EnvelopeId = envelope.Id,
                        EnvelopeRecipientId = null,
                        EventType = EnvelopeEventType.Released,
                        IsValid = true,
                        Message = null,
                        MessageType = null,
                        NotificationQueueId = null,
                        PerformedBy = null,
                        TimeStamp = DateTimeOffset.Now
                    }, companyId, userId, roleId);

                    var firstRecipients = recipients.Where(r => r.SignOrder == recipients.Min(r1 => r1.SignOrder)).ToList();
                    _logger.LogInformation("Releasing first set of recipients: {recipients}", firstRecipients.Select(x => new { x.EntityId, x.RecipientLinkType }));
                    ReleaseEnvlopeRecipients(companyId, envelope.Id, package.PackageType, firstRecipients, userId, roleId);

                    if (recipients.All(x => x.RecipientRole == RecipientRole.CarbonCopy))
                    {
                        envelope.Status = EnvelopeStatus.Completed;
                        _documentManagementRepository.UpdateEnvelope(envelope.Id, envelope);
                        this.CreateEnvelopeEvent(envelope.Id, new EnvelopeEvent()
                        {
                            CompanyId = companyId,
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeId = envelope.Id,
                            EnvelopeRecipientId = null,
                            EventType = EnvelopeEventType.Completed,
                            IsValid = true,
                            Message = null,
                            MessageType = null,
                            NotificationQueueId = null,
                            PerformedBy = null,
                            TimeStamp = DateTimeOffset.Now
                        }, companyId, null, null);
                    }

                    return new List<decimal>() { envelope.Id };
                });

                if (envResult.Successful)
                {
                    _logger.LogInformation("Successfully released envelope {envelopeId}", envResult.CreatedIds.FirstOrDefault());
                    ++released;
                }
                else
                {
                    _logger.LogInformation("Failed to release envelope");
                    ++failedRelease;
                }

                result.CreatedIds.AddRange(envResult.CreatedIds);
                result.Errors.AddRange(envResult.Errors);
                result.Messages.AddRange(envResult.Messages);
                result.RecordsChanged += envResult.RecordsChanged;
                result.Warnings.AddRange(envResult.Warnings);
            }

            //  Call doc mngmt library to submit envelope
            result.Messages.Add($"{released} envelope(s) released, {failedRelease} envelopes unable to be released, {alreadyReleasedCount} envelopes were already released");
            result.Successful = released > 0 && !result.Errors.Any();

            return result;
        }

        [Trace]
        private DocLib.IEnvelope CreateVendorEnvelope(int releaseNumber, List<Document> documents, List<EnvelopeRecipient> recipients, string signatureAgreementText)
        {
#if DEBUG
            var baseUrl = $"http://{_envelopeSerivce.Origin}";
#else
            var baseUrl = $"https://{_envelopeSerivce.Origin}";
#endif
            return new DocLib.Models.Envelope()
            {
                Documents = documents.Select(d =>
                {
                    var extension = Path.GetExtension(d.FileName);
                    var fileName = d.Name + (string.IsNullOrWhiteSpace(extension) ? ".pdf" : extension);
                    return new DocLib.Models.Document()
                    {
                        Data = d.Data,
                        FileExtension = d.ContentType,
                        FileName = fileName,
                        Index = d.DocumentIndex,
                        Name = d.Name
                    } as DocLib.IDocument;
                }).ToList(),
                Name = $"{envelopeCodePrefix}-{releaseNumber}",
                Recipients = recipients.Select((r) =>
                {
                    (int? countryCode, ulong? nationalNumber) = r.RecipientAuth == RecipientAuth.SmsTwoFactor ?
                        _phoneNumberUtil.GetCountryCodeAndNationalNumber("+" + r.SmsPhone) : ((int?)null, (ulong?)null);
                    return new DocLib.Models.Recipient()
                    {
                        Auth = r.RecipientAuth == RecipientAuth.EmailTwoFactor ? DocLib.Enums.RecipientAuth.EmailTwoFactor :
                            r.RecipientAuth == RecipientAuth.SmsTwoFactor ? DocLib.Enums.RecipientAuth.SmsTwoFactor :
                            r.RecipientAuth == RecipientAuth.Portal ? DocLib.Enums.RecipientAuth.None :
                            DocLib.Enums.RecipientAuth.None,
                        CountryCode = countryCode.HasValue ? "+" + countryCode.Value.ToString() : null,
                        Email = r.Email,
                        FirstName = r.FirstName,
                        Index = r.RecipientIndex,
                        LastName = r.LastName,
                        Role = r.RecipientRole == RecipientRole.Approver ? DocLib.Enums.RecipientRole.Approver :
                            r.RecipientRole == RecipientRole.CarbonCopy ? DocLib.Enums.RecipientRole.CarbonCopy :
                            r.RecipientRole == RecipientRole.Reviewer ? DocLib.Enums.RecipientRole.Reviewer :
                            DocLib.Enums.RecipientRole.Signer,
                        SignOrder = r.SignOrder,
                        SmsPhone = nationalNumber.HasValue ? nationalNumber.Value.ToString() : null
                    } as DocLib.IRecipient;
                }).ToList(),
                UrlDecline = baseUrl + "/em/DocumentResult/DocumentDecline?parent=false",
                UrlError = baseUrl + "/em/DocumentResult/DocumentError?parent=false",
                UrlLater = baseUrl + "/em/DocumentResult/DocumentLater?parent=false",
                UrlSuccess = baseUrl + "/em/DocumentResult/DocumentSuccess?parent=false",
                ConfirmationInstruction = signatureAgreementText,
            };
        }

        [Trace]
        private List<LinkedEnvelopeValidationDTO> GetLinkedEnvelopeValidations<T>(int companyId, int packageId, T linkedRecipient,
            string linkedRecipientDisplayName,
            string linkedRecipientEmail,
            List<Validator<T>> dynValidators)
            where T : LinkedPackageRecipientQuery
        {
            List<RecipientQuery> packageRecipients = this.GetPackageRecipients(companyId, packageId)
                .Where(pr => pr.RecipientType != RecipientType.Dynamic)
                .ToList();

            Regex emailValidator = new Regex(ConstantProvider.SimpleEmailRegexPattern);

            List<LinkedEnvelopeValidationDTO> dynValidations = dynValidators.Concat(this.GetDynamicRecipientValidations<T>(s => emailValidator.IsMatch(s ?? string.Empty)))
                .Where(vr => linkedRecipient != null && !vr.Validation.Invoke(linkedRecipient))
                .Select(vr => new LinkedEnvelopeValidationDTO()
                {
                    DisplayName = linkedRecipientDisplayName,
                    RecipientIndex = linkedRecipient.PackageRecipient.RecipientIndex,
                    RecipientRole = linkedRecipient.PackageRecipient.RecipientRole,
                    SignOrder = linkedRecipient.PackageRecipient.SignOrder,
                    ValidationMessage = vr.ValidationMessage(linkedRecipient)
                })
                .ToList();

            List<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(s => emailValidator.IsMatch(s ?? string.Empty))
                .SelectMany(vr => packageRecipients
                    .Where(r => !vr.Validation.Invoke(r))
                    .Select(pr => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = $"{pr.LastName}, {pr.FistName}",
                        RecipientIndex = pr.RecipientIndex,
                        RecipientRole = pr.RecipientRole,
                        SignOrder = pr.SignOrder,
                        ValidationMessage = vr.ValidationMessage(pr)
                    }))
                .ToList();

            var t = new List<(string email, LinkedEnvelopeValidationDTO validation)>();
            if (linkedRecipient != null)
            {
                t.Add((linkedRecipientEmail, new LinkedEnvelopeValidationDTO()
                {
                    DisplayName = linkedRecipientDisplayName,
                    RecipientIndex = linkedRecipient.PackageRecipient.RecipientIndex,
                    RecipientRole = linkedRecipient.PackageRecipient.RecipientRole,
                    SignOrder = linkedRecipient.PackageRecipient.SignOrder,
                    ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                }));
            }

            t.AddRange(packageRecipients.Select(pr => (email: pr.Email, validation: new LinkedEnvelopeValidationDTO()
            {
                DisplayName = $"{pr.LastName}, {pr.FistName}",
                RecipientIndex = pr.RecipientIndex,
                RecipientRole = pr.RecipientRole,
                SignOrder = pr.SignOrder,
                ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
            })));

            List<LinkedEnvelopeValidationDTO> packageValidation = t
                .GroupBy(v => v.email)
                .Where(g => g.Key != null)
                .Where(g => g.Skip(1).Any())
                .SelectMany(g => g.Select(p => p.validation))
                .ToList();

            return dynValidations.Concat(staticValidations)
                .Concat(packageValidation)
                .ToList();
        }
        #endregion

        #region Merge Tags
        [Transaction]
        public Dictionary<string, string> GetVendorReplacementTags(List<IRecipient> recipients)
        {
            return this.GetVendorReplacementTags(recipients.Select(r => new DocLib.Models.TagSpec() { RecipientIndex = r.RecipientIndex }).ToList());
        }

        [Trace]
        private Dictionary<string, string> GetVendorReplacementTags(List<DocLib.Models.TagSpec> tagSpecs)
        {
            Dictionary<string, string> fieldDictionary = new Dictionary<string, string>();
            List<DocLib.ITag> vendorMergeTags = this.GetSignatureMergeTags(tagSpecs);

            foreach (DocLib.ITag tag in vendorMergeTags)
            {
                fieldDictionary.Add(TAG_SIGNATURE + "_" + tag.RecipientIndex, tag.TagSignature);
                fieldDictionary.Add(TAG_SIGNDATE + "_" + tag.RecipientIndex, tag.TagDateSigned);
                fieldDictionary.Add(TAG_SIGNATUREINITIAL + "_" + tag.RecipientIndex, tag.TagSignerInitials);
                fieldDictionary.Add(TAG_SIGNERNAME + "_" + tag.RecipientIndex, tag.TagSignerName);
                fieldDictionary.Add(TAG_ACCEPT + "_" + tag.RecipientIndex, tag.TagAccept);
                fieldDictionary.Add(TAG_DECLINE + "_" + tag.RecipientIndex, tag.TagDecline);

                //This is for backward compatibility for tags that have [[SIGNATURE]], [[SIGNATURE_DATE]]
                if (tag.RecipientIndex == 1)
                {
                    fieldDictionary.Add(TAG_SIGNATURE, tag.TagSignature);
                    fieldDictionary.Add(TAG_SIGNDATE, tag.TagDateSigned);
                    fieldDictionary.Add(TAG_SIGNATUREINITIAL, tag.TagSignerInitials);
                    fieldDictionary.Add(TAG_SIGNERNAME, tag.TagSignerName);
                    fieldDictionary.Add(TAG_ACCEPT, tag.TagAccept);
                    fieldDictionary.Add(TAG_DECLINE, tag.TagDecline);
                }
            }

            return fieldDictionary;
        }

        [Trace]
        private List<DocLib.ITag> GetSignatureMergeTags(IEnumerable<DocLib.ITagSpec> tagSpecs)
        {
            return tagSpecs.Select(t => _envelopeSerivce.GetRecipientTags(t)).ToList();
        }
        #endregion

        #region private
        [Trace]
        private ISaveResult ValidateWrapper<T>(
            T package,
            decimal userId,
            decimal companyId,
            Func<T, ValidationResult> validate,
            Func<T, decimal, decimal, ISaveResult, ISaveResult> createPackage,
            Func<ISaveResult> func) where T : PackageBase
        {
            if (package.IsValid)
            {
                return func();
            }
            package.CompanyId = companyId;
            var saveResult = validate(package).ToSaveResult();
            package.IsValid = saveResult.Successful;
            return saveResult.Successful
                ? createPackage(package, userId, companyId, saveResult)
                : saveResult;
        }

        [Trace]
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
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = PackageType.Distribution,
                Status = d.EffectiveDate != null ? (d.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released) : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = d.PublicToParticipantPortal
            };
        }

        [Trace]
        private Expression<Func<CertificateRepresentationPackageQuery, PackageDtoQuery>> GetCertificateRepresentationQuery()
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = d.EffectiveDate,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = PackageType.CertificateRepresentation,
                Status = d.EffectiveDate != null ? (d.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released) : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }

        [Trace]
        private Expression<Func<StandAlonePackageQuery, PackageDtoQuery>> GetStandAlonePackageQuery()
        {
            return p => new PackageDtoQuery()
            {
                CompanyId = (int)p.CompanyId,
                Description = p.Description,
                EffectiveDate = p.EffectiveDate,
                Id = p.Id,
                LastModDateTime = p.LastModDateTime,
                LastModUserId = p.LastModUserId,
                LinkType = p.LinkedType,
                Name = p.Name,
                PackageType = PackageType.StandAlone,
                // Status should always be released, but if we let them adjust in the future, want to be prepared
                Status = p.EffectiveDate != null ? (p.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released) : PackageStatus.PendingRelease,
                TotalCompleted = p.TotalCompleted,
                TotalErrors = p.TotalErrors,
                TotalReleased = p.TotalReleased,
                TotalEnvelopeCount = p.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }

        [Trace]
        private Expression<Func<DocumentPackageQuery, PackageDtoQuery>> GetDocumentPackagesQuery(PackageType packageType)
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = null,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = packageType,
                Status = d.TotalReleased > 0 ? PackageStatus.Released : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }

        [Trace]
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
                if (filter.TryGetValue(nameof(PackageDTO.EffectiveDate).FormatCamelCase(), out List<string> effctiveDates) && this.TryParseDateFilter(effctiveDates, out DateTimeOffset start, out DateTimeOffset end))
                {
                    yield return dto => start <= dto.EffectiveDate && dto.EffectiveDate <= end;
                }
            }
        }

        [Trace]
        private Func<IQueryable<PackageDtoQuery>, IQueryable<PackageDtoQuery>> GetSort(SortDTO sortDto)
        {
            if (sortDto == null)
            {
                return q => q.OrderBy(d => d.Id);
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

            return q => q.OrderBy(d => d.Id);
        }

        [Trace]
        private PackageDTO CreateDto(PackageDtoQuery package)
        {
            return new PackageDTO()
            {
                Description = package.Description,
                Id = package.Id,
                CompanyId = package.CompanyId,
                LastModDateTime = package.LastModDateTime,
                LastModUserId = package.LastModUserId,
                LinkedType = package.LinkType,
                Name = package.Name,
                PackageType = package.PackageType,
                Status = package.Status,
                TotalCompleted = package.TotalCompleted,
                TotalErrors = package.TotalErrors,
                TotalReleased = package.TotalReleased,
                EffectiveDate = package.EffectiveDate,
                TotalEnvelopeCount = package.TotalEnvelopeCount,
                PublicToParticipantPortal = package.PublicToParticipantPortal
            };
        }

        [Trace]
        private PackageDetailDTO CreatePackageDetailDto(PackageDtoQuery package, List<Document> documents, List<RecipientQuery> packageRecipients)
        {
            var packageDetailDto = new PackageDetailDTO()
            {
                CompanyId = package.CompanyId,
                Description = package.Description,
                EffectiveDate = package.EffectiveDate,
                Id = package.Id,
                LastModDateTime = package.LastModDateTime,
                LastModUserId = package.LastModUserId,
                Name = package.Name,
                PackageType = package.PackageType,
                PublicToParticipantPortal = package.PublicToParticipantPortal,
                Status = package.Status
            };

            packageDetailDto.Documents = documents.Select(d => new DocumentDTO()
            {
                CategoryId = d.CategoryId,
                ContentLength = d.ContentLength ?? 0,
                ContentType = d.ContentType,
                Data = d.Data,
                Description = d.Description,
                DocumentIndex = d.DocumentIndex,
                FileName = d.FileName,
                Id = d.Id,
                Name = d.Name,
                UseMergeTags = d.UseMergeTags
            }).ToList();

            packageDetailDto.Recipients = packageRecipients.Select(r => new RecipientDTO()
            {
                Authentication = r.AuthType.ToString(),
                DynamicType = r.LinkedType.ToString(),
                Email = r.Email,
                EntityId = r.EntityId == null ? 0 : r.EntityId,
                FirstName = r.FistName,
                Id = r.Id,
                LastName = r.LastName,
                Links = null,
                Phone = r.Cell,
                RecipientIndex = (ushort)r.RecipientIndex,
                Role = r.RecipientRole.ToString(),
                SignOrder = (ushort)r.SignOrder,
                Type = r.RecipientType.ToString(),
                IsEquityHolder = r.IsEquityHolder
            }).OrderBy(r => r.RecipientIndex).ToList();

            return packageDetailDto;
        }

        [Trace]
        private bool TryParseDateFilter(List<string> filterVals, out DateTime start, out DateTime end)
        {
            string startStr = filterVals.ElementAtOrDefault(0);
            string endStr = filterVals.ElementAtOrDefault(1);
            start = DateTimeOffset.MinValue.UtcDateTime;
            end = DateTimeOffset.MinValue.UtcDateTime;
            if (string.IsNullOrWhiteSpace(startStr) && string.IsNullOrWhiteSpace(endStr))
            {
                return false;
            }

            start = DateTime.TryParse(startStr, out start) ? start : DateTimeOffset.MinValue.UtcDateTime;
            end = DateTime.TryParse(endStr, out end) ? end : DateTimeOffset.MaxValue.UtcDateTime;

            return true;
        }

        [Trace]
        private bool TryParseDateFilter(List<string> filterVals, out DateTimeOffset start, out DateTimeOffset end)
        {
            string startStr = filterVals.ElementAtOrDefault(0);
            string endStr = filterVals.ElementAtOrDefault(1);
            start = DateTimeOffset.MinValue;
            end = DateTimeOffset.MinValue;
            if (string.IsNullOrWhiteSpace(startStr) && string.IsNullOrWhiteSpace(endStr))
            {
                return false;
            }

            start = DateTimeOffset.TryParse(startStr, out start) ? start : DateTimeOffset.MinValue;
            end = DateTimeOffset.TryParse(endStr, out end) ? end : DateTimeOffset.MaxValue;

            return true;
        }

        [Trace]
        private Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> GetlinkedEquityHolderSortAndFilter(Dictionary<string, List<string>> filterDictionary,
            SortDTO sortDto,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, EnvelopeStatus>> statusSelector,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DateTimeOffset?>> statusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedEquityHolderRecipientEnvelopeQuery> qF = q;
                foreach (Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, bool>> filter in this.GetLinkedEquityHolderFilters(filterDictionary, statusSelector, statusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetLinkedEquityholderSort(sortDto, statusSelector, statusDateSelector)(qF);
            };
        }

        [Trace]
        private List<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, bool>>> GetLinkedEquityHolderFilters(Dictionary<string, List<string>> filter,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, EnvelopeStatus>> statusSelector,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DateTimeOffset?>> statusDateSelector)
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, bool>>> GetFilters()
            {
                if (filter == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.Department), out List<string> departments) && departments.Any())
                {
                    yield return e => departments.Contains(e.EquityHolder.Department);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup), out List<string> experienceGroups) && experienceGroups.Any())
                {
                    yield return e => experienceGroups.Contains(e.EquityHolder.ExperienceGroup);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.HireDate), out List<string> hireDates) && hireDates.Any()
                    && this.TryParseDateFilter(hireDates, out DateTime hireStart, out DateTime hireEnd))
                {
                    yield return e => hireStart <= e.EquityHolder.HireDate && e.EquityHolder.HireDate <= hireEnd;
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.JobTitle), out List<string> jobTitles) && jobTitles.Any())
                {
                    yield return e => jobTitles.Contains(e.EquityHolder.JobTitle);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany), out List<string> relationships) && relationships.Any())
                {
                    var enums = relationships
                        .Select(r => _eqhRelationshipLookup.Value[r.ToUpper()])
                        .Select(r => this._equityHolderEnumTranslator.TranslateEquityHolderRelationship(r))
                        .ToList();
                    yield return e => enums.Contains(e.EquityHolder.RelationshipToCompany);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus), out List<string> equityHolderStatus) && equityHolderStatus.Any())
                {
                    var enums = equityHolderStatus
                        .Select(r => _eqhStatusLookup.Value[r.ToUpper()])
                        .Select(r => this._equityHolderEnumTranslator.TranslateEquityHolderStatus(r))
                        .ToList();
                    yield return e => enums.Contains(e.EquityHolder.EquityHolderStatus);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary), out List<string> subsidiaries) && subsidiaries.Any())
                {
                    yield return e => subsidiaries.Contains(e.EquityHolder.Subsidiary);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate), out List<string> terminationDates) && terminationDates.Any()
                    && this.TryParseDateFilter(terminationDates, out DateTime termStart, out DateTime termEnd))
                {
                    yield return e => termStart <= e.EquityHolder.TerminationDate && e.EquityHolder.TerminationDate <= termEnd;
                }

                foreach (var commonFilter in this.GetGeneralLinkFilters<LinkedEquityHolderRecipientEnvelopeQuery>(filter, statusSelector, statusDateSelector, e => e.EquityHolder.Id))
                {
                    yield return commonFilter;
                }
            }
        }

        [Trace]
        private Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> GetLinkedEquityholderSort(SortDTO sortDto,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            if (sortDto == null)
            {
                return d => d.OrderBy(e => e.EquityHolder.Id);
            }

            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.Department).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.Department) : q.OrderBy(e => e.EquityHolder.Department);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.ExperienceGroup).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.ExperienceGroup) : q.OrderBy(e => e.EquityHolder.ExperienceGroup);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.HireDate).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.HireDate) : q.OrderBy(e => e.EquityHolder.HireDate);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.JobTitle).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.JobTitle) : q.OrderBy(e => e.EquityHolder.JobTitle);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.RelationshipToCompany).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.RelationshipToCompany) : q.OrderBy(e => e.EquityHolder.RelationshipToCompany);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.EquityHolderStatus).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.EquityHolderStatus) : q.OrderBy(e => e.EquityHolder.EquityHolderStatus);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.Subsidiary).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.Subsidiary) : q.OrderBy(e => e.EquityHolder.Subsidiary);
            }
            if (sortDto.SortColumn == nameof(LinkedEquityHolderEnvelopeDTO.TerminationDate).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.TerminationDate) : q.OrderBy(e => e.EquityHolder.TerminationDate);
            }

            var general = this.GetGeneralLinkSort<LinkedEquityHolderRecipientEnvelopeQuery>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector);
            if (general != null)
            {
                return general;
            }

            return q => q.OrderBy(a => a.EquityHolder.Id);
        }

        [Trace]
        private Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>> GetLinkedAwardSortAndFilter(Dictionary<string, List<string>> filterDictionary,
            SortDTO sortDto,
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedAwardRecipientEnvelopeQuery> qF = q;
                foreach (Expression<Func<LinkedAwardRecipientEnvelopeQuery, bool>> filter in this.GetLinkedGrantsFilters<LinkedAwardRecipientEnvelopeQuery>(filterDictionary, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetLinkedGrantsSort<LinkedAwardRecipientEnvelopeQuery>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector)(qF);
            };
        }

        [Trace]
        private List<Expression<Func<T, bool>>> GetLinkedGrantsFilters<T>(Dictionary<string, List<string>> filter,
            Expression<Func<T, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<T, DateTimeOffset?>> envelopeStatusDateSelector)
            where T : LinkedAwardRecipientEnvelopeQuery
        {
            return this.GetLinkedGrantsFilters<T>(filter, envelopeStatusSelector, envelopeStatusDateSelector, x => x.GrantQuery.Id);
        }

        [Trace]
        private List<Expression<Func<T, bool>>> GetLinkedGrantsFilters<T>(Dictionary<string, List<string>> filter,
            Expression<Func<T, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<T, DateTimeOffset?>> envelopeStatusDateSelector,
            Expression<Func<T, int>> entityIdSelector)
            where T : LinkedAwardRecipientEnvelopeQuery
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<T, bool>>> GetFilters()
            {
                if (filter == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filter, nameof(LinkedGrantEnvelopeDTO.GrantDate), out List<string> awardDates) && awardDates.Any() &&
                    this.TryParseDateFilter(awardDates, out DateTime awardDateStart, out DateTime awardDateEnd))
                {
                    yield return q => awardDateStart <= q.GrantQuery.GrantDate && q.GrantQuery.GrantDate <= awardDateEnd;
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedGrantEnvelopeDTO.GrantNumber), out List<string> awardNumbers) && awardNumbers.Any())
                {
                    string awardNumber = awardNumbers.FirstOrDefault()?.ToUpper();
                    yield return q => q.GrantQuery.GrantNumber.ToUpper().Contains(awardNumber);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedGrantEnvelopeDTO.GrantType), out List<string> awardTypes) && awardTypes.Any())
                {
                    var types = awardTypes.Select(at => _awardTypeLookup.Value[at.ToUpper()])
                        .Select(at => _grantEnumTranslator.TranslateAwardType(at))
                        .ToList();

                    yield return q => types.Contains(q.GrantQuery.GrantType);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedGrantEnvelopeDTO.GrantPackageCode), out List<string> grantPackageCodes) && grantPackageCodes.Any())
                {
                    yield return q => grantPackageCodes.Contains(q.GrantQuery.GrantPackageCode);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedGrantEnvelopeDTO.PlanName), out List<string> planNames) && planNames.Any())
                {
                    string planName = planNames.FirstOrDefault()?.ToUpper();
                    yield return q => q.GrantQuery.PlanName.ToUpper().Contains(planName);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedGrantEnvelopeDTO.GrantStatus), out List<string> grantStatus) && grantStatus.Any())
                {
                    var types = grantStatus.Select(gs => _grantStatusTypeLookup.Value[gs.ToUpper()]).ToList();
                    var statusSelector = this.GrantStatusSelector();
                    yield return q => types.Contains(statusSelector.Invoke(q.GrantQuery, q.PackageRecipientLink != null ? q.PackageRecipientLink.LinkType : q.PackageEnvelopeRecipientLink.LinkType).Value);
                }

                foreach (Expression<Func<T, bool>> commonFilter in this.GetGeneralLinkFilters<T>(filter, envelopeStatusSelector, envelopeStatusDateSelector, entityIdSelector))
                {
                    yield return commonFilter;
                }
            }
        }

        [Trace]
        private Func<IQueryable<T>, IOrderedQueryable<T>> GetLinkedGrantsSort<T>(SortDTO sortDto,
            Expression<Func<T, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<T, DateTimeOffset?>> envelopeStatusDateSelector)
            where T : LinkedAwardRecipientEnvelopeQuery
        {
            if (sortDto == null)
            {
                return q => q.OrderBy(a => a.GrantQuery.GrantDate);
            }

            if (sortDto.SortColumn == nameof(LinkedGrantEnvelopeDTO.GrantDate).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.GrantQuery.GrantDate) : q.OrderBy(a => a.GrantQuery.GrantDate);
            }
            if (sortDto.SortColumn == nameof(LinkedGrantEnvelopeDTO.GrantNumber).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.GrantQuery.GrantNumber) : q.OrderBy(a => a.GrantQuery.GrantNumber);
            }
            if (sortDto.SortColumn == nameof(LinkedGrantEnvelopeDTO.GrantType).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.GrantQuery.GrantType) : q.OrderBy(a => a.GrantQuery.GrantType);
            }
            if (sortDto.SortColumn == nameof(LinkedGrantEnvelopeDTO.GrantPackageCode).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.GrantQuery.GrantPackageCode) : q.OrderBy(a => a.GrantQuery.GrantPackageCode);
            }
            if (sortDto.SortColumn == nameof(LinkedGrantEnvelopeDTO.PlanName).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.GrantQuery.PlanName) : q.OrderBy(a => a.GrantQuery.PlanName);
            }
            if (sortDto.SortColumn == nameof(LinkedGrantEnvelopeDTO.GrantStatus).FormatCamelCase())
            {
                Expression<Func<GrantQuery, RecipientLinkType, GrantStatus?>> statusSelector = this.GrantStatusSelector();
                return q => sortDto.SortDescending ? q.OrderByDescending(a => statusSelector.Invoke(a.GrantQuery, a.PackageRecipientLink != null ? a.PackageRecipientLink.LinkType : a.PackageEnvelopeRecipientLink.LinkType)) :
                    q.OrderBy(a => statusSelector.Invoke(a.GrantQuery, a.PackageRecipientLink != null ? a.PackageRecipientLink.LinkType : a.PackageEnvelopeRecipientLink.LinkType));
            }

            Func<IQueryable<T>, IOrderedQueryable<T>> commonSort = this.GetGeneralLinkSort<T>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector);
            if (commonSort != null)
            {
                return commonSort;
            }

            return q => q.OrderBy(a => a.GrantQuery.GrantDate);
        }

        [Trace]
        private Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> GetLinkedPlanSortAndFilter(Dictionary<string, List<string>> filterDictionary, SortDTO sortDto,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedPlanRecipientEnvelopeQuery> qF = q;
                foreach (Expression<Func<LinkedPlanRecipientEnvelopeQuery, bool>> filter in this.GetLinkedPlansFilters(filterDictionary, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetLinkedPlansSort(sortDto, envelopeStatusSelector, envelopeStatusDateSelector)(qF);
            };
        }

        [Trace]
        private Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> GetExerciseAcceptanceLinkedPlanSortAndFilter(Dictionary<string, List<string>> filterDictionary, SortDTO sortDto,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedTransactionRecipientEnvelopeQuery> qF = q;
                qF = qF.Where(x => x.PackageEnvelope != null);

                foreach (Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>> filter in this.GetExerciseAcceptanceLinkedPlansFilters(filterDictionary, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetExerciseAcceptanceLinkedPlansSort(sortDto, envelopeStatusSelector, envelopeStatusDateSelector)(qF);
            };
        }

        [Trace]
        private List<Expression<Func<LinkedPlanRecipientEnvelopeQuery, bool>>> GetLinkedPlansFilters(Dictionary<string, List<string>> filter,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<LinkedPlanRecipientEnvelopeQuery, bool>>> GetFilters()
            {
                if (filter == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filter, nameof(LinkedPlanEnvelopeDTO.SequenceNumber), out List<string> sequenceNumbers) &&
                    sequenceNumbers.Any() &&
                    int.TryParse(sequenceNumbers.First(), out int sequenceNumber))
                {
                    yield return q => q.PlanQuery.SequenceNumber == sequenceNumber;
                }

                foreach (Expression<Func<LinkedPlanRecipientEnvelopeQuery, bool>> commonFilter in this.GetLinkedGrantsFilters<LinkedPlanRecipientEnvelopeQuery>(filter, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    yield return commonFilter;
                }
            }
        }

        [Trace]
        private List<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>>> GetExerciseAcceptanceLinkedPlansFilters(Dictionary<string, List<string>> filter,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>>> GetFilters()
            {
                yield return q => q.PackageEnvelopeRecipientLink.LinkType == RecipientLinkType.Exercise;
                if (filter == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filter, nameof(LinkedTransactionEnvelopeDTO.PlanSequenceNumber), out List<string> sequenceNumbers) &&
                    sequenceNumbers.Any() &&
                    int.TryParse(sequenceNumbers.First(), out int sequenceNumber))
                {
                    yield return q => q.PlanQuery.SequenceNumber == sequenceNumber;
                }

                foreach (Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>> commonFilter in this.GetLinkedGrantsFilters<LinkedTransactionRecipientEnvelopeQuery>(filter, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    yield return commonFilter;
                }
            }
        }

        [Trace]
        private Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> GetLinkedPlansSort(SortDTO sortDto,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            if (sortDto == null)
            {
                return q => q.OrderBy(a => a.GrantQuery.GrantDate);
            }

            if (sortDto.SortColumn == nameof(LinkedPlanEnvelopeDTO.SequenceNumber).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.PlanQuery.SequenceNumber) : q.OrderBy(a => a.PlanQuery.SequenceNumber);
            }

            Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> commonSort = this.GetLinkedGrantsSort<LinkedPlanRecipientEnvelopeQuery>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector);
            if (commonSort != null)
            {
                return commonSort;
            }

            return q => q.OrderBy(a => a.GrantQuery.GrantDate);
        }

        [Trace]
        private Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> GetExerciseAcceptanceLinkedPlansSort(SortDTO sortDto,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            if (sortDto == null)
            {
                return q => q.OrderBy(a => a.GrantQuery.GrantDate);
            }

            if (sortDto.SortColumn == nameof(LinkedTransactionEnvelopeDTO.PlanSequenceNumber).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.PlanQuery.SequenceNumber) : q.OrderBy(a => a.PlanQuery.SequenceNumber);
            }

            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> commonSort = this.GetLinkedGrantsSort<LinkedTransactionRecipientEnvelopeQuery>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector);
            if (commonSort != null)
            {
                return commonSort;
            }

            return q => q.OrderBy(a => a.GrantQuery.GrantDate);
        }

        [Trace]
        private Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> GetLinkedPackageCodesSortAndFilter(Dictionary<string, List<string>> filterDictionary,
            SortDTO sortDto,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery> qF = q;
                foreach (Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, bool>> filter in this.GetLinkedGrantPackageCodesFilters(filterDictionary, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetLinkedGrantPackageCodesSort(sortDto, envelopeStatusSelector, envelopeStatusDateSelector)(qF);
            };
        }

        [Trace]
        private Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> GetExerciseAcceptanceLinkedPackageCodesSortAndFilter(Dictionary<string, List<string>> filterDictionary,
         SortDTO sortDto,
         Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
         Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedTransactionRecipientEnvelopeQuery> qF = q;
                qF = qF.Where(x => x.PackageEnvelope != null);

                foreach (Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>> filter in this.GetExerciseAcceptanceLinkedGrantPackageCodesFilters(filterDictionary, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetExerciseAcceptanceLinkedGrantPackageCodesSort(sortDto, envelopeStatusSelector, envelopeStatusDateSelector)(qF);
            };
        }

        [Trace]
        private List<Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, bool>>> GetLinkedGrantPackageCodesFilters(Dictionary<string, List<string>> filter,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return this.GetLinkedGrantsFilters<LinkedGrantPackageCodeRecipientEnvelopeQuery>(filter, envelopeStatusSelector, envelopeStatusDateSelector).ToList();
        }

        [Trace]
        private List<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>>> GetExerciseAcceptanceLinkedGrantPackageCodesFilters(Dictionary<string, List<string>> filter,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return GetFilters().Concat(this.GetLinkedGrantsFilters<LinkedTransactionRecipientEnvelopeQuery>(filter, envelopeStatusSelector, envelopeStatusDateSelector, x => x.TransactionQuery.Id)).ToList();

            IEnumerable<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>>> GetFilters()
            {
                if (this.TryGetFilterValue(filter, nameof(LinkedTransactionEnvelopeDTO.PlanSequenceNumber), out List<string> sequenceNumbers) && sequenceNumbers.Any() && int.TryParse(sequenceNumbers.First(), out int sequenceNumber))
                {
                    yield return q => q.PlanQuery.SequenceNumber == sequenceNumber;
                }

            }
        }

        [Trace]
        private Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> GetLinkedGrantPackageCodesSort(SortDTO sortDto,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return this.GetLinkedGrantsSort<LinkedGrantPackageCodeRecipientEnvelopeQuery>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector);
        }

        [Trace]
        private Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> GetExerciseAcceptanceLinkedGrantPackageCodesSort(SortDTO sortDto,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return this.GetLinkedGrantsSort<LinkedTransactionRecipientEnvelopeQuery>(sortDto, envelopeStatusSelector, envelopeStatusDateSelector);
        }

        [Trace]
        private Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> GetLinkedDistributionGroupEnvelopeSortAndFilter(Dictionary<string, List<string>> filters,
            SortDTO sortDTO,
            Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return q =>
            {
                IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery> qF = q;
                foreach (Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, bool>> filter in this.GetLinkedDistributionGroupEnvelopeFilters(filters, envelopeStatusSelector, envelopeStatusDateSelector))
                {
                    qF = qF.Where(filter);
                }

                return this.GetLinkedDistributionGroupEnvelopeSort(sortDTO, envelopeStatusSelector, envelopeStatusDateSelector)(qF);
            };
        }

        [Trace]
        private List<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, bool>>> GetLinkedDistributionGroupEnvelopeFilters(Dictionary<string, List<string>> filters,
            Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, bool>>> GetFilters()
            {
                if (filters == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedDistributionGroupEnvelopeDTO.Title), out List<string> titles) && titles.Any())
                {
                    string title = titles.First();
                    yield return q => q.CompanyContactQuery.CompanyContactInfoQuery == null ? q.CompanyContactQuery.EquityHolderQuery.JobTitle == title :
                        q.CompanyContactQuery.CompanyContactInfoQuery.Title == title;
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedDistributionGroupEnvelopeDTO.CompanyName), out List<string> companyNames) && companyNames.Any())
                {
                    string companyName = companyNames.First().ToUpper().Trim();
                    yield return q => q.CompanyContactQuery.CompanyContactInfoQuery == null ? q.CompanyContactQuery.EquityHolderQuery.CompanyName.ToUpper().Contains(companyName) :
                        q.CompanyContactQuery.CompanyContactInfoQuery.CompanyName.ToUpper().Contains(companyName);
                }

                foreach (Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, bool>> commonFilter in this.GetGeneralLinkFilters<LinkedDistributionGroupEnvelopeRecipientQuery>(filters, envelopeStatusSelector, envelopeStatusDateSelector, d => d.CompanyContactQuery.Id))
                {
                    yield return commonFilter;
                }
            }
        }

        [Trace]
        private Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> GetLinkedDistributionGroupEnvelopeSort(SortDTO sortDTO, Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, EnvelopeStatus>> envelopeStatusSelector, Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            if (sortDTO == null)
            {
                return q => q.OrderBy(a => a.CompanyContactQuery.Id);
            }

            if (sortDTO.SortColumn == nameof(LinkedDistributionGroupEnvelopeDTO.CompanyName).FormatCamelCase())
            {
                return q => sortDTO.SortDescending ? q.OrderByDescending(l => l.CompanyContactQuery.CompanyContactInfoQuery == null ?
                       l.CompanyContactQuery.EquityHolderQuery.CompanyName :
                       l.CompanyContactQuery.CompanyContactInfoQuery.CompanyName) :
                    q.OrderBy(l => l.CompanyContactQuery.CompanyContactInfoQuery == null ?
                        l.CompanyContactQuery.EquityHolderQuery.CompanyName :
                        l.CompanyContactQuery.CompanyContactInfoQuery.CompanyName);
            }

            if (sortDTO.SortColumn == nameof(LinkedDistributionGroupEnvelopeDTO.Title).FormatCamelCase())
            {
                return q => sortDTO.SortDescending ? q.OrderByDescending(l => l.CompanyContactQuery.CompanyContactInfoQuery == null ?
                       l.CompanyContactQuery.EquityHolderQuery.JobTitle :
                       l.CompanyContactQuery.CompanyContactInfoQuery.Title) :
                    q.OrderBy(l => l.CompanyContactQuery.CompanyContactInfoQuery == null ?
                        l.CompanyContactQuery.EquityHolderQuery.JobTitle :
                        l.CompanyContactQuery.CompanyContactInfoQuery.Title);
            }

            Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> commonSort = this.GetGeneralLinkSort<LinkedDistributionGroupEnvelopeRecipientQuery>(sortDTO, envelopeStatusSelector, envelopeStatusDateSelector);
            if (commonSort != null)
            {
                return commonSort;
            }

            return q => q.OrderBy(a => a.CompanyContactQuery.Id);
        }

        [Trace]
        private Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> GetLinkedTransactionSortAndFilter(Dictionary<string, List<string>> filters,
            SortDTO sortDTO,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return x => GetSort()(x.Where(GetFilters().DefaultIfEmpty(_ => true).Aggregate((p1, p2) => p1.And(p2))));

            IEnumerable<Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>>> GetFilters()
            {
                if (filters == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedTransactionEnvelopeDTO.TransactionDate), out List<string> eventDates) && this.TryParseDateFilter(eventDates, out DateTime eventDateStart, out DateTime eventDateEnd))
                {
                    yield return q => q.TransactionQuery.EventDate.HasValue && eventDateStart <= q.TransactionQuery.EventDate && q.TransactionQuery.EventDate <= eventDateEnd;
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedTransactionEnvelopeDTO.TransactionSequenceNumber), out List<string> sequenceNumbers) && sequenceNumbers.Any() && int.TryParse(sequenceNumbers.First(), out int sequenceNumber))
                {
                    yield return q => q.TransactionQuery.SequenceNumber == sequenceNumber;
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedTransactionEnvelopeDTO.TransactionShares), out List<string> shares) && shares.Any() && int.TryParse(shares.First(), out int share))
                {
                    yield return q => q.TransactionQuery.TransactionShares == share;
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedTransactionEnvelopeDTO.TransactionStatus), out List<string> eventStatusStrings) && eventStatusStrings.Any())
                {
                    var eventStatus = eventStatusStrings.Select(x => _exerciseEnumTranslator.TranslateExerciseStatus(_exerciseStatusLookup.Value[x.ToUpper()])).ToList();

                    yield return q => eventStatus.Contains(q.TransactionQuery.TransactionStatusString);
                }

                if (this.TryGetFilterValue(filters, nameof(LinkedTransactionEnvelopeDTO.TransactionType), out List<string> transactionTypeStrings) && transactionTypeStrings.Any())
                {
                    var transactionTypes = transactionTypeStrings.Select(ets => _transactionEnumTranslator.TranslateTransactionType(_transactionTypeLookup.Value[ets.ToUpper()], true)).ToList();
                    var rsTransactionTypes = transactionTypeStrings.Select(ets => _transactionEnumTranslator.TranslateTransactionType(_transactionTypeLookup.Value[ets.ToUpper()], true, "EMS_RS_TAXABLE_EVENT")).ToList();
                    yield return q => (q.PackageEnvelopeRecipientLink != null ? q.PackageEnvelopeRecipientLink.LinkType : q.PackageRecipientLink.LinkType) == RecipientLinkType.RsEvent ?
                        rsTransactionTypes.Contains(q.TransactionQuery.TransactionTypeString) :
                        transactionTypes.Contains(q.TransactionQuery.TransactionTypeString);
                }

                foreach (Expression<Func<LinkedTransactionRecipientEnvelopeQuery, bool>> commonFilter in this.GetLinkedGrantsFilters<LinkedTransactionRecipientEnvelopeQuery>(filters, envelopeStatusSelector, envelopeStatusDateSelector, x => x.TransactionQuery.Id))
                {
                    yield return commonFilter;
                }
            }

            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> GetSort()
            {
                if (sortDTO == null)
                {
                    return q => q.OrderBy(a => a.TransactionQuery.Id);
                }

                if (sortDTO.SortColumn == nameof(LinkedTransactionEnvelopeDTO.TransactionDate).FormatCamelCase())
                {
                    return q => sortDTO.SortDescending ? q.OrderByDescending(x => x.TransactionQuery.EventDate) : q.OrderBy(x => x.TransactionQuery.EventDate);
                }

                if (sortDTO.SortColumn == nameof(LinkedTransactionEnvelopeDTO.TransactionSequenceNumber).FormatCamelCase())
                {
                    return q => sortDTO.SortDescending ? q.OrderByDescending(x => x.TransactionQuery.SequenceNumber) : q.OrderBy(x => x.TransactionQuery.SequenceNumber);
                }

                if (sortDTO.SortColumn == nameof(LinkedTransactionEnvelopeDTO.TransactionShares).FormatCamelCase())
                {
                    return q => sortDTO.SortDescending ? q.OrderByDescending(x => x.TransactionQuery.TransactionShares) : q.OrderBy(x => x.TransactionQuery.TransactionShares);
                }

                if (sortDTO.SortColumn == nameof(LinkedTransactionEnvelopeDTO.TransactionStatus).FormatCamelCase())
                {
                    return q => sortDTO.SortDescending ? q.OrderByDescending(x => x.TransactionQuery.TransactionStatusString) : q.OrderBy(x => x.TransactionQuery.TransactionStatusString);
                }

                if (sortDTO.SortColumn == nameof(LinkedTransactionEnvelopeDTO.TransactionType).FormatCamelCase())
                {
                    return q => sortDTO.SortDescending ? q.OrderByDescending(x => x.TransactionQuery.TransactionTypeString) : q.OrderBy(x => x.TransactionQuery.TransactionTypeString);
                }


                Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> commonSort = this.GetLinkedGrantsSort<LinkedTransactionRecipientEnvelopeQuery>(sortDTO, envelopeStatusSelector, envelopeStatusDateSelector);
                if (commonSort != null)
                {
                    return commonSort;
                }

                return q => q.OrderBy(a => a.TransactionQuery.Id);
            }
        }

        [Trace]
        private Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> GetLinkedSeedCapitalSortAndFilter(Dictionary<string, List<string>> filters,
            SortDTO sortDTO,
            Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, DateTimeOffset?>> envelopeStatusDateSelector)
        {
            return x => GetSort()(x.Where(GetFilters().DefaultIfEmpty(_ => true).Aggregate((p1, p2) => p1.And(p2))));

            IEnumerable<Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, bool>>> GetFilters()
            {
                if (filters == null)
                {
                    yield break;
                }

                string conversionName = this.GetStringValue(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.ConversionSecurityName));
                string debtIdNumber = this.GetStringValue(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIdNumber));
                decimal? debtIssued = this.GetNumericValue(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIssued));
                (DateTime? start, DateTime? end) issueDate = this.GetDateValue(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.IssueDate));
                string securityName = this.GetStringValue(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.SecurityName));

                List<GrantActionSetup> grantActionSetup = this.GetListValues(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantActionSetup), x => _grantActionSetupLookup.Value[x.ToUpper()]);
                List<string> grantPackageCode = this.GetListValues(filters, nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantPackageCode), x => x);

                yield return x => conversionName == null || x.SeedCapitalIssuanceQuery.ConversionSecurityName.ToUpper().Contains(conversionName);
                yield return x => debtIdNumber == null || x.SeedCapitalIssuanceQuery.DebtIdNumber.ToUpper().Contains(debtIdNumber);
                yield return x => debtIssued == null || x.SeedCapitalIssuanceQuery.DebtIssued == debtIssued;
                yield return x => (issueDate.start == null && issueDate.end == null) || (issueDate.start <= x.SeedCapitalIssuanceQuery.IssueDate && x.SeedCapitalIssuanceQuery.IssueDate <= issueDate.end);
                yield return x => securityName == null || x.SeedCapitalIssuanceQuery.SecurityName.ToUpper().Contains(securityName);

                if (grantActionSetup != null && grantActionSetup.Any())
                {
                    yield return x => grantActionSetup.Contains(x.SeedCapitalIssuanceQuery.GrantActionSetup);
                }
                if (grantPackageCode != null && grantPackageCode.Any())
                {
                    yield return x => grantPackageCode.Contains(x.SeedCapitalIssuanceQuery.GrantPackageCode);
                }

                foreach (Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, bool>> commonFilter in this.GetGeneralLinkFilters<LinkedSeedCapitalIssueRecipientEnvelopeQuery>(filters, envelopeStatusSelector, envelopeStatusDateSelector, x => x.SeedCapitalIssuanceQuery.Id))
                {
                    yield return commonFilter;
                }
            }

            Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> GetSort()
            {
                if (sortDTO == null)
                {
                    return q => q.OrderBy(a => a.SeedCapitalIssuanceQuery.DebtIdNumber);
                }

                string sortColumn = sortDTO?.SortColumn.FormatCamelCase(true);
                bool sortDescending = sortDTO?.SortDescending ?? false;

                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.ConversionSecurityName))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.ConversionSecurityName) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.ConversionSecurityName);
                }
                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIdNumber))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.DebtIdNumber) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.DebtIdNumber);
                }
                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.DebtIssued))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.DebtIssued) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.DebtIssued);
                }
                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantActionSetup))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.GrantActionSetup) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.GrantActionSetup);
                }
                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.GrantPackageCode))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.GrantPackageCode) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.GrantPackageCode);
                }
                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.IssueDate))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.IssueDate) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.IssueDate);
                }
                if (sortColumn == nameof(LinkedSeedCapitalIssuanceEnvelopeDTO.SecurityName))
                {
                    return q => sortDescending ? q.OrderByDescending(x => x.SeedCapitalIssuanceQuery.SecurityName) : q.OrderBy(x => x.SeedCapitalIssuanceQuery.SecurityName);
                }

                Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> commonSort = this.GetGeneralLinkSort<LinkedSeedCapitalIssueRecipientEnvelopeQuery>(sortDTO, envelopeStatusSelector, envelopeStatusDateSelector);
                if (commonSort != null)
                {
                    return commonSort;
                }

                return q => q.OrderBy(a => a.SeedCapitalIssuanceQuery.DebtIdNumber);
            }
        }

        [Trace]
        private List<Expression<Func<T, bool>>> GetGeneralLinkFilters<T>(Dictionary<string, List<string>> filter,
            Expression<Func<T, EnvelopeStatus>> statusSelector,
            Expression<Func<T, DateTimeOffset?>> statusDateSelector,
            Expression<Func<T, int>> entityIdSelector)
            where T : LinkedPackageRecipientQuery
        {
            return GetFilters().ToList();

            IEnumerable<Expression<Func<T, bool>>> GetFilters()
            {
                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.EnvelopeId), out List<string> envelopeIds) && envelopeIds.Any() && int.TryParse(envelopeIds.First(), out int envelopeId))
                {
                    yield return e => e.PackageEnvelope.Id == envelopeId;
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.EntityId), out List<string> entityIds) && entityIds.Any() && int.TryParse(entityIds.First(), out int entityId))
                {
                    yield return e => entityIdSelector.Invoke(e) == entityId;
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.EquityHolderCode), out List<string> equityHolderCodes) && equityHolderCodes.Any())
                {
                    string code = equityHolderCodes.First().ToUpper();
                    yield return e => e.EquityHolder.EquityHolderCode.ToUpper().Contains(code);
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.Status), out List<string> envelopeStatuses) && envelopeStatuses.Any())
                {
                    var statuses = envelopeStatuses.Select(s => _envelopeStatusLookup.Value[s.ToUpper()])
                        .ToList();
                    yield return e => statuses.Contains(statusSelector.Invoke(e));
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.StatusDate), out List<string> statusDates) && statusDates.Any() &&
                    this.TryParseDateFilter(statusDates, out DateTime statusDateStart, out DateTime statusDateEnd))
                {
                    yield return e => statusDateStart <= statusDateSelector.Invoke(e) && statusDateSelector.Invoke(e) <= statusDateEnd;
                }
                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.DisplayName), out List<string> displayNames) && displayNames.Any())
                {
                    string displayName = displayNames.First().ToUpper();
                    string[] nameParts = displayName.Split(',');
                    string firstPart = nameParts.ElementAtOrDefault(0)?.Trim().ToUpper();
                    string secondPart = nameParts.ElementAtOrDefault(1)?.Trim().ToUpper();
                    string thirdPart = nameParts.ElementAtOrDefault(2)?.Trim().ToUpper();

                    Expression<Func<string, string, string, bool>> nameFilter = (f, m, l) => false;
                    if (thirdPart == null && secondPart == null)
                    {
                        nameFilter = (f, m, l) => l.ToUpper().Contains(firstPart) || f.ToUpper().Contains(firstPart) || m.ToUpper().Contains(firstPart);
                    }
                    else if (thirdPart == null)
                    {
                        nameFilter = (f, m, l) => (l.ToUpper().EndsWith(firstPart) && f.ToUpper().StartsWith(secondPart)) ||
                                 (f.ToUpper().EndsWith(firstPart) && m.ToUpper().StartsWith(secondPart));
                    }
                    else
                    {
                        nameFilter = (f, m, l) => l.ToUpper().EndsWith(firstPart) && f.ToUpper() == secondPart && m.ToUpper().StartsWith(thirdPart);
                    }

                    yield return e => e.EquityHolder == null ?
                        nameFilter.Invoke(e.CompanyContactQuery.CompanyContactInfoQuery.FirstName, "", e.CompanyContactQuery.CompanyContactInfoQuery.LastName) :
                        nameFilter.Invoke(e.EquityHolder.FirstName, e.EquityHolder.MiddleName, e.EquityHolder.LastName);
                }

                if (this.TryGetFilterValue(filter, nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode), out List<string> envelopeCodes) && envelopeCodes.Any())
                {
                    string[] envCodeParts = envelopeCodes.First().Split('-')
                        .Select(s => s.Trim().ToUpper())
                        .ToArray();
                    if (envCodeParts.Length <= 2)
                    {
                        if ((int.TryParse(envCodeParts.ElementAtOrDefault(1), out int code) && envelopeCodePrefix.EndsWith(envCodeParts[0])) ||
                            int.TryParse(envCodeParts.ElementAtOrDefault(0), out code))
                        {
                            yield return q => q.PackageEnvelope.SequenceNumber == code;
                        }
                        else if (envelopeCodePrefix.Contains(envCodeParts[0]))
                        {
                            yield return q => q.PackageEnvelope != null;
                        }
                        else
                        {
                            // They typed an invalid search prefix
                            yield return q => false;
                        }
                    }
                }
            }
        }

        [Trace]
        private Func<IQueryable<T>, IOrderedQueryable<T>> GetGeneralLinkSort<T>(SortDTO sortDto,
            Expression<Func<T, EnvelopeStatus>> envelopeStatusSelector,
            Expression<Func<T, DateTimeOffset?>> envelopeStatusDateSelector)
            where T : LinkedPackageRecipientQuery
        {
            if (sortDto.SortColumn == nameof(LinkedRecipientEnvelopeDTO.DisplayName).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.LastName)
                    .ThenByDescending(e => e.EquityHolder.FirstName)
                    .ThenByDescending(e => e.EquityHolder.MiddleName)
                : q.OrderBy(e => e.EquityHolder.LastName)
                    .ThenBy(e => e.EquityHolder.FirstName)
                    .ThenBy(e => e.EquityHolder.MiddleName);
            }
            if (sortDto.SortColumn == nameof(LinkedRecipientEnvelopeDTO.EquityHolderCode).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EquityHolder.EquityHolderCode) : q.OrderBy(e => e.EquityHolder.EquityHolderCode);
            }
            if (sortDto.SortColumn == nameof(LinkedRecipientEnvelopeDTO.Status).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(envelopeStatusSelector) : q.OrderBy(envelopeStatusSelector);
            }
            if (sortDto.SortColumn == nameof(LinkedRecipientEnvelopeDTO.StatusDate).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(envelopeStatusDateSelector) : q.OrderBy(envelopeStatusDateSelector);
            }
            if (sortDto.SortColumn == nameof(LinkedRecipientEnvelopeDTO.EnvelopeCode).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(a => a.PackageEnvelope.SequenceNumber) : q.OrderBy(a => a.PackageEnvelope.SequenceNumber);
            }

            return null;
        }

        [Trace]
        private Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> GetEnvelopeEventSortAndFilter(Dictionary<string, List<string>> filterDictionary, SortDTO sortDto)
        {
            return q =>
            {
                IQueryable<EnvelopeEvent> qF = q;
                foreach (Expression<Func<EnvelopeEvent, bool>> filter in this.GetEnvelopeEventFilters(filterDictionary))
                {
                    qF = qF.Where(filter);
                }

                return this.GetEnvelopeEventSort(sortDto)(qF);
            };
        }

        [Trace]
        private List<Expression<Func<EnvelopeEvent, bool>>> GetEnvelopeEventFilters(Dictionary<string, List<string>> filter)
        {
            return GetFilters().ToList();
            IEnumerable<Expression<Func<EnvelopeEvent, bool>>> GetFilters()
            {
                if (filter == null)
                {
                    yield break;
                }

                if (this.TryGetFilterValue(filter, nameof(EnvelopeEvent.EventType), out List<string> eventTypes) && eventTypes.Any())
                {
                    var types = eventTypes.Select(x => _envelopeEventTypeLookup.Value[x.ToUpper()]).ToList();
                    yield return q => types.Contains(q.EventType);
                }
                if (this.TryGetFilterValue(filter, nameof(EnvelopeEvent.MessageType), out List<string> messageTypes) && messageTypes.Any())
                {
                    var types = messageTypes.Select(x => _envelopeMessageTypeLookup.Value[x.ToUpper()]).ToList();
                    yield return q => q.MessageType.HasValue && types.Contains(q.MessageType.Value);
                }
                if (this.TryGetFilterValue(filter, nameof(EnvelopeEvent.NotificationQueueId), out List<string> notificationQueueIds) && notificationQueueIds.Any())
                {
                    string id = notificationQueueIds.FirstOrDefault()?.ToUpper();
                    yield return q => q.NotificationQueueId.HasValue && q.NotificationQueueId.Value.ToString().Contains(id);
                }
                if (this.TryGetFilterValue(filter, nameof(EnvelopeEvent.PerformedBy), out List<string> performers) && performers.Any())
                {
                    string performedBy = performers.FirstOrDefault()?.ToUpper();
                    yield return q => q.PerformedBy != null && q.PerformedBy.ToUpper().Contains(performedBy);
                }
                if (this.TryGetFilterValue(filter, nameof(EnvelopeEvent.EnvelopeRecipientId), out List<string> recipientIds) && recipientIds.Any())
                {
                    string id = recipientIds.FirstOrDefault()?.ToUpper();
                    yield return q => q.EnvelopeRecipientId.HasValue && q.EnvelopeRecipientId.Value.ToString().Contains(id);
                }
                if (this.TryGetFilterValue(filter, nameof(EnvelopeEvent.TimeStamp), out List<string> eventDates) && eventDates.Any()
                    && this.TryParseDateFilter(eventDates, out DateTime eventDateStart, out DateTime eventDateEnd))
                {
                    DateTimeOffset start = eventDateStart;
                    DateTimeOffset end = eventDateEnd;
                    yield return q => q.TimeStamp.HasValue && start <= q.TimeStamp.Value && q.TimeStamp.Value <= end;
                }
            }
        }

        [Trace]
        private Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> GetEnvelopeEventSort(SortDTO sortDto)
        {
            if (sortDto == null || string.IsNullOrWhiteSpace(sortDto.SortColumn))
            {
                return q => q.OrderBy(e => e.TimeStamp);
            }

            if (sortDto.SortColumn == nameof(EnvelopeEvent.EventType).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EventType) : q.OrderBy(e => e.EventType);
            }
            if (sortDto.SortColumn == nameof(EnvelopeEvent.Message).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.Message) : q.OrderBy(e => e.Message);
            }
            if (sortDto.SortColumn == nameof(EnvelopeEvent.NotificationQueueId).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.NotificationQueueId) : q.OrderBy(e => e.NotificationQueueId);
            }
            if (sortDto.SortColumn == nameof(EnvelopeEvent.PerformedBy).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.PerformedBy) : q.OrderBy(e => e.PerformedBy);
            }
            if (sortDto.SortColumn == nameof(EnvelopeEvent.EnvelopeRecipientId).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.EnvelopeRecipientId) : q.OrderBy(e => e.EnvelopeRecipientId);
            }
            if (sortDto.SortColumn == nameof(EnvelopeEvent.TimeStamp).FormatCamelCase())
            {
                return q => sortDto.SortDescending ? q.OrderByDescending(e => e.TimeStamp) : q.OrderBy(e => e.TimeStamp);
            }

            return q => q.OrderBy(e => e.TimeStamp);
        }

        [Trace]
        private string GetStringValue(Dictionary<string, List<string>> filter, string property)
        {
            if (!this.TryGetFilterValue(filter, property, out List<string> values) || !values.Any())
            {
                return null;
            }

            string value = values.First().Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value;
        }

        [Trace]
        private decimal? GetNumericValue(Dictionary<string, List<string>> filter, string property)
        {
            if (!this.TryGetFilterValue(filter, property, out List<string> values) || !values.Any())
            {
                return null;
            }

            string value = values.First().Trim().ToUpper();
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return decimal.TryParse(value, out decimal r) ? r : (decimal?)null;
        }

        [Trace]
        private (DateTime? start, DateTime? end) GetDateValue(Dictionary<string, List<string>> filter, string property)
        {
            if (!this.TryGetFilterValue(filter, property, out List<string> values))
            {
                return (null, null);
            }

            if (!this.TryParseDateFilter(values, out DateTime start, out DateTime end))
            {
                return (null, null);
            }

            return (start, end);
        }

        [Trace]
        private List<T> GetListValues<T>(Dictionary<string, List<string>> filter, string property, Func<string, T> convert)
        {
            if (!this.TryGetFilterValue(filter, property, out List<string> values) || !values.Any())
            {
                return null;
            }

            List<T> enums = values.Select(convert).ToList();

            return enums;
        }

        [Trace]
        private bool TryGetFilterValue(Dictionary<string, List<string>> filter, string property, out List<string> values)
        {
            values = null;
            return filter != null && filter.TryGetValue(property.FormatCamelCase(), out values);
        }

        [Trace]
        private bool DoesPackageHaveInvalidStaticRecipients(int companyId, int packageId)
        {
            return this.GetPackageStaticReleaseRecipients(companyId, packageId).Any(r => r.RecipientType != RecipientType.Dynamic && !r.IsValid);
        }

        [Trace]
        private List<RecipientQuery> GetPackageRecipients(int companyId, int packageId)
        {
            return _documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                dyn => new RecipientQuery()
                {
                    AuthType = dyn.AuthType,
                    RecipientRole = dyn.RecipientRole,
                    RecipientType = dyn.RecipientType,
                    Email = null,
                    Cell = null,
                    FistName = "PARTICIPANT SIGNER",
                    LastName = null,
                    IsEquityHolder = false,
                    RecipientIndex = dyn.RecipientIndex,
                    SignOrder = dyn.SignOrder,
                    LinkedType = dyn.LinkedType,
                    Id = dyn.PackageRecipientId,
                    EntityId = dyn.PackageRecipientId
                },
               eqh => new RecipientQuery()
               {
                   AuthType = eqh.AuthType,
                   RecipientRole = eqh.RecipientRole,
                   RecipientType = eqh.RecipientType,
                   Email = eqh.EquityHolder.Email,
                   Cell = eqh.EquityHolder.HomeCellPhone,
                   FistName = eqh.EquityHolder.FirstName,
                   LastName = eqh.EquityHolder.LastName,
                   IsEquityHolder = true,
                   RecipientIndex = eqh.RecipientIndex,
                   SignOrder = eqh.SignOrder,
                   LinkedType = null,
                   Id = eqh.PackageRecipientId,
                   EntityId = eqh.EquityHolder.Id
               },
               ccEqh => new RecipientQuery()
               {
                   AuthType = ccEqh.AuthType,
                   RecipientRole = ccEqh.RecipientRole,
                   RecipientType = ccEqh.RecipientType,
                   Email = ccEqh.CompanyContactQuery.EquityHolderQuery.Email,
                   Cell = ccEqh.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                   FistName = ccEqh.CompanyContactQuery.EquityHolderQuery.FirstName,
                   LastName = ccEqh.CompanyContactQuery.EquityHolderQuery.LastName,
                   IsEquityHolder = true,
                   RecipientIndex = ccEqh.RecipientIndex,
                   SignOrder = ccEqh.SignOrder,
                   LinkedType = null,
                   Id = ccEqh.PackageRecipientId,
                   EntityId = ccEqh.CompanyContactQuery.Id

               },
               ccCi => new RecipientQuery()
               {
                   AuthType = ccCi.AuthType,
                   RecipientRole = ccCi.RecipientRole,
                   RecipientType = ccCi.RecipientType,
                   Email = ccCi.CompanyContactQuery.CompanyContactInfoQuery.EmailAddress,
                   Cell = ccCi.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                   FistName = ccCi.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                   LastName = ccCi.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                   IsEquityHolder = false,
                   RecipientIndex = ccCi.RecipientIndex,
                   SignOrder = ccCi.SignOrder,
                   LinkedType = null,
                   Id = ccCi.PackageRecipientId,
                   EntityId = ccCi.CompanyContactQuery.Id
               },
               q => q.OrderBy(d => d.RecipientIndex));
        }

        [Trace]
        private List<Validator<RecipientQuery>> GetStaticRecipientValidations(Expression<Func<string, bool>> emailValidator)
        {
            return GetValidationsInner().ToList();
            IEnumerable<Validator<RecipientQuery>> GetValidationsInner()
            {
                // Equity Holder
                yield return new Validator<RecipientQuery>()
                {
                    Validation = p => p.RecipientType == RecipientType.EquityHolder ? p.AuthType == RecipientAuth.Portal : true,
                    ValidationMessage = r => "Invalid authentication type. Participant Portal must be used for this recipient."
                };

                yield return new Validator<RecipientQuery>()
                {
                    Validation = p => emailValidator.Invoke(p.Email),
                    ValidationMessage = r => $"Invalid email. Valid email required for {r.AuthType}."
                };
            }
        }

        [Trace]
        private List<Validator<T>> GetDynamicRecipientValidations<T>(Expression<Func<string, bool>> emailValidator)
            where T : LinkedPackageRecipientQuery
        {
            return GetValidationsInner().ToList();
            IEnumerable<Validator<T>> GetValidationsInner()
            {
                yield return new Validator<T>()
                {
                    Validation = r =>
                    (r.PackageRecipientLink.LinkType == RecipientLinkType.CompanyContact || r.PackageRecipientLink.LinkType == RecipientLinkType.DistributionGroup) ?
                        emailValidator.Invoke(r.CompanyContactQuery.EquityHolderQuery == null ?
                            r.CompanyContactQuery.CompanyContactInfoQuery.EmailAddress : r.CompanyContactQuery.EquityHolderQuery.Email) :
                        true,
                    ValidationMessage = r => $"Invalid email. Valid email required for {r.CompanyContactQuery.RecipientAuth}."
                };
                yield return new Validator<T>()
                {
                    Validation = r => (r.PackageRecipientLink.LinkType != RecipientLinkType.CompanyContact && r.PackageRecipientLink.LinkType != RecipientLinkType.DistributionGroup) ?
                        r.PackageRecipient.AuthType == RecipientAuth.Portal : true,
                    ValidationMessage = r => "Invalid authentication type. Participant Portal must be used for this recipient."
                };
                yield return new Validator<T>()
                {
                    Validation = r => (r.PackageRecipientLink.LinkType != RecipientLinkType.CompanyContact && r.PackageRecipientLink.LinkType != RecipientLinkType.DistributionGroup) ?
                        emailValidator.Invoke(r.EquityHolder.Email) : true,
                    ValidationMessage = r => $"Invalid email. Valid email required for {r.PackageRecipient.AuthType}."
                };
            }
        }

        [Trace]
        private List<Validator<LinkedAwardRecipientEnvelopeQuery>> GetGrantRecipientValidations(int companyId, PackageType packageType)
        {
            return getValidations().ToList();

            IEnumerable<Validator<LinkedAwardRecipientEnvelopeQuery>> getValidations()
            {
                if (packageType == PackageType.GrantAcceptance)
                {
                    Companies.CompanyExtendedShallow compExtended = _companyRepository.GetCompanyExtendedById(companyId);
                    if (!compExtended.ParticipantPortalConfiguration.OtherSettings.EnableGrantAcceptance)
                    {
                        yield return new Validator<LinkedAwardRecipientEnvelopeQuery>()
                        {
                            Validation = x => false,
                            ValidationMessage = x => "Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                        };
                    }
                    yield return new Validator<LinkedAwardRecipientEnvelopeQuery>()
                    {
                        Validation = x => x.GrantQuery.GrantActionSetup != GrantActionSetup.None,
                        ValidationMessage = x => @"Grant Action Setup is ""None""."
                    };
                }
            }
        }

        [Trace]
        private List<Validator<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> GetSeedCapitalIssuanceRecipientValidations(int companyId, PackageType packageType)
        {
            return getValidations().ToList();

            IEnumerable<Validator<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> getValidations()
            {
                if (packageType == PackageType.SeedCapitalAcceptance)
                {
                    Companies.CompanyExtendedShallow compExtended = _companyRepository.GetCompanyExtendedById(companyId);
                    if (!compExtended.ParticipantPortalConfiguration.OtherSettings.EnableGrantAcceptance)
                    {
                        yield return new Validator<LinkedSeedCapitalIssueRecipientEnvelopeQuery>()
                        {
                            Validation = x => false,
                            ValidationMessage = x => "Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                        };
                    }
                    yield return new Validator<LinkedSeedCapitalIssueRecipientEnvelopeQuery>()
                    {
                        Validation = x => x.SeedCapitalIssuanceQuery.GrantActionSetup != GrantActionSetup.None,
                        ValidationMessage = x => @"Grant Action Setup is ""None""."
                    };
                }
            }
        }

        [Trace]
        private Expression<Func<T, bool>> CompilePredicates<T>(List<Expression<Func<T, bool>>> predicates)
        {
            var agg = PredicateBuilder.True<T>();

            foreach (Expression<Func<T, bool>> pred in predicates)
            {
                agg = agg.And(pred);
            }
            return agg;
        }

        [Trace]
        private List<ReleasePackageRecipientQuery> GetPackageStaticReleaseRecipients(int companyId, int packageId)
        {
            Expression<Func<string, bool>> emailValidator = _persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern);

            Expression<Func<RecipientQuery, bool>> validator = this.GetStaticRecipientValidations(emailValidator)
                .Select(v => v.Validation)
                .Aggregate((v1, v2) => v1.And(v2));

            return _documentManagementRepository.GetPackageRecipients(companyId, packageId, int.MaxValue, 1,
                 dyn => new ReleasePackageRecipientQuery()
                 {
                     AuthType = dyn.AuthType,
                     RecipientRole = dyn.RecipientRole,
                     RecipientType = dyn.RecipientType,
                     RecipientLinkType = null,
                     Email = (string)null,
                     Cell = (string)null,
                     FistName = (string)null,
                     LastName = (string)null,
                     RecipientIndex = dyn.RecipientIndex,
                     SignOrder = dyn.SignOrder,
                     PackageRecipientId = dyn.PackageRecipientId,
                     EntityId = null,
                     IsValid = true
                 },
                 eqh => new ReleasePackageRecipientQuery()
                 {
                     AuthType = eqh.AuthType,
                     RecipientRole = eqh.RecipientRole,
                     RecipientType = eqh.RecipientType,
                     RecipientLinkType = RecipientLinkType.EquityHolder,
                     Email = eqh.EquityHolder.Email,
                     Cell = eqh.EquityHolder.HomeCellPhone,
                     FistName = eqh.EquityHolder.FirstName,
                     LastName = eqh.EquityHolder.LastName,
                     RecipientIndex = eqh.RecipientIndex,
                     SignOrder = eqh.SignOrder,
                     PackageRecipientId = eqh.PackageRecipientId,
                     EntityId = eqh.EquityHolder.Id,
                     IsValid = validator.Invoke(new RecipientQuery()
                     {
                         AuthType = eqh.AuthType,
                         Cell = eqh.EquityHolder.HomeCellPhone,
                         Email = eqh.EquityHolder.Email,
                         FistName = eqh.EquityHolder.FirstName,
                         Id = eqh.PackageRecipientId,
                         LastName = eqh.EquityHolder.LastName,
                         LinkedType = null,
                         RecipientIndex = eqh.RecipientIndex,
                         RecipientRole = eqh.RecipientRole,
                         RecipientType = eqh.RecipientType,
                         SignOrder = eqh.SignOrder,
                     })
                 },
                 ccEqh => new ReleasePackageRecipientQuery()
                 {
                     AuthType = ccEqh.AuthType,
                     RecipientRole = ccEqh.RecipientRole,
                     RecipientType = ccEqh.RecipientType,
                     RecipientLinkType = RecipientLinkType.CompanyContact,
                     Email = ccEqh.CompanyContactQuery.EquityHolderQuery.Email,
                     Cell = ccEqh.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                     FistName = ccEqh.CompanyContactQuery.EquityHolderQuery.FirstName,
                     LastName = ccEqh.CompanyContactQuery.EquityHolderQuery.LastName,
                     RecipientIndex = ccEqh.RecipientIndex,
                     SignOrder = ccEqh.SignOrder,
                     PackageRecipientId = ccEqh.PackageRecipientId,
                     EntityId = ccEqh.CompanyContactQuery.Id,
                     IsValid = validator.Invoke(new RecipientQuery()
                     {
                         AuthType = ccEqh.AuthType,
                         Cell = ccEqh.CompanyContactQuery.EquityHolderQuery.HomeCellPhone,
                         Email = ccEqh.CompanyContactQuery.EquityHolderQuery.Email,
                         FistName = ccEqh.CompanyContactQuery.EquityHolderQuery.FirstName,
                         Id = ccEqh.PackageRecipientId,
                         LastName = ccEqh.CompanyContactQuery.EquityHolderQuery.LastName,
                         LinkedType = null,
                         RecipientIndex = ccEqh.RecipientIndex,
                         RecipientRole = ccEqh.RecipientRole,
                         RecipientType = ccEqh.RecipientType,
                         SignOrder = ccEqh.SignOrder,
                     })
                 },
                 ccCi => new ReleasePackageRecipientQuery()
                 {
                     AuthType = ccCi.AuthType,
                     RecipientRole = ccCi.RecipientRole,
                     RecipientType = ccCi.RecipientType,
                     RecipientLinkType = RecipientLinkType.CompanyContact,
                     Email = ccCi.CompanyContactQuery.CompanyContactInfoQuery.EmailAddress,
                     Cell = ccCi.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                     FistName = ccCi.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                     LastName = ccCi.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                     RecipientIndex = ccCi.RecipientIndex,
                     SignOrder = ccCi.SignOrder,
                     PackageRecipientId = ccCi.PackageRecipientId,
                     EntityId = ccCi.CompanyContactQuery.Id,
                     IsValid = validator.Invoke(new RecipientQuery()
                     {
                         AuthType = ccCi.AuthType,
                         Cell = ccCi.CompanyContactQuery.CompanyContactInfoQuery.CellPhone,
                         Email = ccCi.CompanyContactQuery.CompanyContactInfoQuery.EmailAddress,
                         FistName = ccCi.CompanyContactQuery.CompanyContactInfoQuery.FirstName,
                         Id = ccCi.PackageRecipientId,
                         LastName = ccCi.CompanyContactQuery.CompanyContactInfoQuery.LastName,
                         LinkedType = null,
                         RecipientIndex = ccCi.RecipientIndex,
                         RecipientRole = ccCi.RecipientRole,
                         RecipientType = ccCi.RecipientType,
                         SignOrder = ccCi.SignOrder,
                     })
                 },
                 q => q.OrderBy(d => d.RecipientIndex));
        }

        [Trace]
        private Expression<Func<LinkedAwardRecipientEnvelopeQuery, bool>> GetGrantLinkedRecipientValidator(int companyId, PackageDtoQuery package)
        {
            Expression<Func<LinkedPackageRecipientQuery, bool>> general = this.GetLinkedRecipientValidator(package);
            return this.GetGrantRecipientValidations(companyId, package.PackageType)
                .Select(v => v.Validation)
                .DefaultIfEmpty(x => true)
                .Aggregate((v1, v2) => v1.And(v2))
                .And(x => general.Invoke(x));
        }

        [Trace]
        private Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, bool>> GetSeedCapitalIssuanceLinkedRecipientValidator(int companyId, PackageDtoQuery package)
        {
            Expression<Func<LinkedPackageRecipientQuery, bool>> general = this.GetLinkedRecipientValidator(package);
            return this.GetSeedCapitalIssuanceRecipientValidations(companyId, package.PackageType)
                .Select(v => v.Validation)
                .DefaultIfEmpty(x => true)
                .Aggregate((v1, v2) => v1.And(v2))
                .And(x => general.Invoke(x));
        }

        [Trace]
        private Expression<Func<LinkedPackageRecipientQuery, bool>> GetLinkedRecipientValidator(PackageDtoQuery package)
        {
            if (package.PackageType == PackageType.Distribution)
            {
                return l => true;
            }
            Expression<Func<string, bool>> emailValidator = _persistenceHelper.CreateRegexSelector(ConstantProvider.SimpleEmailRegexPattern);
            return this.GetDynamicRecipientValidations<LinkedPackageRecipientQuery>(emailValidator)
                .Select(v => v.Validation)
                .Aggregate((v1, v2) => v1.And(v2));
        }

        [Trace]
        private Expression<Func<LinkedPackageRecipientQuery, DateTimeOffset?>> GetEnvelopeStatusDateSelector(PackageDtoQuery package)
        {
            if (package.PackageType == PackageType.Distribution)
            {
                if (package.EffectiveDate == null || package.EffectiveDate >= DateTimeOffset.Now)
                {
                    return arq => null;
                }
                else
                {
                    return arq => package.EffectiveDate;
                }
            }

            return arq => arq.PackageEnvelope == null ? null : (DateTimeOffset?)arq.PackageEnvelope.EnvelopeStatusLastModDateTime;
        }

        [Trace]
        private Expression<Func<T, EnvelopeStatus>> GetEnvelopeStatusSelector<T>(PackageDtoQuery package, Expression<Func<T, bool>> recipValidator)
            where T : LinkedPackageRecipientQuery
        {
            if (package.PackageType == PackageType.Distribution)
            {
                return r => package.EffectiveDate <= DateTimeOffset.Now ? EnvelopeStatus.Released : EnvelopeStatus.Pending;
            }

            bool hasInvalidRecipients = this.DoesPackageHaveInvalidStaticRecipients(package.CompanyId, (int)package.Id);

            return r => r.PackageEnvelope != null ?
                r.PackageEnvelope.EnvelopeStatus :
                hasInvalidRecipients ?
                    EnvelopeStatus.Invalid :
                    recipValidator.Invoke(r) ?
                        EnvelopeStatus.Pending :
                        EnvelopeStatus.Invalid;
        }

        [Trace]
        private void ReleaseEnvlopeRecipients(decimal companyId, decimal envelopeId, PackageType packageType, List<EnvelopeRecipient> recipients, decimal? userId, decimal? roleId)
        {
            if (recipients == null) throw new ArgumentNullException(nameof(recipients));
            var toNotify = new List<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)>();
            bool portal;
            NotificationTypeCode typeCode;
            bool viewer;
            foreach (EnvelopeRecipient recipient in recipients)
            {
                if (recipient.EnvelopeId != envelopeId) throw new InvalidOperationException($"The document envelope ID ({recipient.EnvelopeId}) associated to the recipient ({recipient.Id}) does not match given envelope ID ({envelopeId}).");
                this.CreateEnvelopeEvent(envelopeId, new EnvelopeEvent()
                {
                    CompanyId = companyId,
                    EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                    EnvelopeId = envelopeId,
                    EnvelopeRecipientId = recipient.Id,
                    EventType = EnvelopeEventType.Released,
                    IsValid = true,
                    NotificationQueueId = null,
                    PerformedBy = null,
                    TimeStamp = DateTimeOffset.Now
                }, companyId, null, null);

                _documentManagementRepository.UpdateEnvelopeRecipientStatus(recipient.Id, companyId, RecipientStatus.Released);

                if (packageType != PackageType.ExerciseAgreement)
                {
                    if (packageType == PackageType.GrantAcceptance && recipient.RecipientType == RecipientType.Dynamic)
                    {
                        toNotify.Add((NotificationTypeCode.DocMgmtGrantAcceptSignerPortal, NotificationQueueType.DocumentEnvelopeRecipientId, recipient.Id));
                    }
                    else if (packageType == PackageType.SeedCapitalAcceptance && recipient.RecipientType == RecipientType.Dynamic)
                    {
                        toNotify.Add((NotificationTypeCode.DocMgmtSeedCapAcceptSignerPortal, NotificationQueueType.DocumentEnvelopeRecipientId, recipient.Id));
                    }
                    else
                    {
                        portal = recipient.RecipientAuth == RecipientAuth.Portal;
                        viewer = recipient.RecipientRole == RecipientRole.CarbonCopy;
                        typeCode = portal ? (viewer ? NotificationTypeCode.DocMgmtViewerPortal : NotificationTypeCode.DocMgmtSignerPortal)
                            : (viewer ? NotificationTypeCode.DocMgmtViewerExternal : NotificationTypeCode.DocMgmtSignerExternal);
                        toNotify.Add((typeCode, NotificationQueueType.DocumentEnvelopeRecipientId, recipient.Id));
                    }
                }

                if (packageType == PackageType.GrantAcceptance && recipient.RecipientType == RecipientType.Dynamic)
                {
                    _documentManagementRepository.UpdateGrantAward(companyId, recipient.EntityId.Value, recipient.RecipientLinkType.Value, userId);
                }
                if (packageType == PackageType.SeedCapitalAcceptance && recipient.RecipientType == RecipientType.Dynamic)
                {
                    _documentManagementRepository.UpdateSeedCapitalIssuance(companyId, recipient.EntityId.Value, userId);
                }
            }
            QueueEnvelopeRecipientNotification(companyId, envelopeId, toNotify);
        }

        [Trace]
        private void QueueEnvelopeRecipientNotification(
            decimal companyId,
            decimal envelopeId,
            List<(NotificationTypeCode notificationTypeCode, NotificationQueueType notificationQueueType, decimal entityId)> notificationInfos)
        {
            if (notificationInfos.Any())
            {
                foreach (var (entityId, queueid, successful) in _notificationRepository.QueueNotification(companyId, notificationInfos, true))
                {
                    if (successful)
                    {
                        this.CreateEnvelopeEvent(envelopeId, new EnvelopeEvent()
                        {
                            CompanyId = companyId,
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeId = envelopeId,
                            EnvelopeRecipientId = entityId,
                            EventType = EnvelopeEventType.NotificationQueueIdCreated,
                            IsValid = true,
                            NotificationQueueId = queueid,
                            PerformedBy = null,
                            TimeStamp = DateTimeOffset.Now
                        }, companyId, null, null);
                    }
                    else
                    {
                        this.CreateEnvelopeEvent(envelopeId, new EnvelopeEvent()
                        {
                            CompanyId = companyId,
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeId = envelopeId,
                            EnvelopeRecipientId = entityId,
                            EventType = EnvelopeEventType.RecipientError,
                            IsValid = true,
                            MessageType = EnvelopeMessageType.NotificationQueueError,
                            PerformedBy = null,
                            TimeStamp = DateTimeOffset.Now
                        }, companyId, null, null);
                    }
                }
            }
        }

        [Trace]
        private string JoinFirstAndLastNames(string firstName, string lastName)
        {
            var result = string.IsNullOrWhiteSpace(firstName) ? lastName?.Trim() : (string.IsNullOrWhiteSpace(lastName) ? firstName.Trim() : string.Join(" ", firstName.Trim(), lastName.Trim()));
            return string.IsNullOrWhiteSpace(result) ? null : result;
        }

        [Trace]
        private EnvelopeEventType? EnvelopeEventTypeFromEnvelopeStatus(DocLib.Enums.EnvelopeStatus status)
        {
            switch (status)
            {
                case DocLib.Enums.EnvelopeStatus.Completed: return EnvelopeEventType.Completed;
                case DocLib.Enums.EnvelopeStatus.Declined: return EnvelopeEventType.Completed;
                case DocLib.Enums.EnvelopeStatus.Deleted: return EnvelopeEventType.DeletedAtVendor;
                case DocLib.Enums.EnvelopeStatus.Error: return EnvelopeEventType.Error;
                default: return null;
            }
        }

        [Trace]
        private EnvelopeEventType? EnvelopeEventTypeFromRecipientStatus(DocLib.Enums.RecipientStatus status)
        {
            switch (status)
            {
                case DocLib.Enums.RecipientStatus.Completed: return EnvelopeEventType.RecipientSigned;
                case DocLib.Enums.RecipientStatus.Declined: return EnvelopeEventType.RecipientDeclined;
                case DocLib.Enums.RecipientStatus.Error: return EnvelopeEventType.RecipientError;
                case DocLib.Enums.RecipientStatus.Viewed: return EnvelopeEventType.RecipientViewed;
                case DocLib.Enums.RecipientStatus.Released: return EnvelopeEventType.Released;
                default: return null;
            }
        }

        [Trace]
        private EnvelopeEventType? EnvelopeEventTypeFromRecipientStatus(RecipientStatus status)
        {
            switch (status)
            {
                case RecipientStatus.Completed: return EnvelopeEventType.RecipientSigned;
                case RecipientStatus.Declined: return EnvelopeEventType.RecipientDeclined;
                case RecipientStatus.Error: return EnvelopeEventType.RecipientError;
                case RecipientStatus.Viewed: return EnvelopeEventType.RecipientViewed;
                case RecipientStatus.Released: return EnvelopeEventType.Released;
                default: return null;
            }
        }

        [Trace]
        private EnvelopeStatus? GetEnvelopeStatusFromEventType(EnvelopeEventType eventType)
        {
            switch (eventType)
            {
                case EnvelopeEventType.Completed:
                case EnvelopeEventType.DeletedAtVendor:
                    return EnvelopeStatus.Completed;
                case EnvelopeEventType.Error:
                case EnvelopeEventType.RecipientError:
                    return EnvelopeStatus.Error;
                case EnvelopeEventType.RecipientApproved:
                case EnvelopeEventType.RecipientSigned:
                    return EnvelopeStatus.WaitingForOthers;
                default:
                    return null;
            }
        }

        [Trace]
        private RecipientStatus? GetRecipientStatusFromEventType(EnvelopeEventType eventType)
        {
            switch (eventType)
            {
                case EnvelopeEventType.RecipientApproved:
                case EnvelopeEventType.RecipientSigned:
                    return RecipientStatus.Completed;
                case EnvelopeEventType.RecipientDeclined:
                    return RecipientStatus.Declined;
                case EnvelopeEventType.RecipientError:
                    return RecipientStatus.Error;
                default:
                    return null;
            }
        }

        [Trace]
        private bool EnvelopeStatusUpdateRequired(EnvelopeStatus currentStatus, EnvelopeStatus? newStatus)
        {
            if (currentStatus == EnvelopeStatus.Voided || !newStatus.HasValue) return false;
            switch (newStatus.Value)
            {
                case EnvelopeStatus.Completed: return currentStatus != EnvelopeStatus.Completed && currentStatus != EnvelopeStatus.Declined;
                case EnvelopeStatus.Declined: return currentStatus != EnvelopeStatus.Completed && currentStatus != EnvelopeStatus.Declined;
                case EnvelopeStatus.Error:
                    return currentStatus != EnvelopeStatus.Completed && currentStatus != EnvelopeStatus.Declined && currentStatus != EnvelopeStatus.Error;
                case EnvelopeStatus.Processing:
                    return currentStatus != EnvelopeStatus.Completed && currentStatus != EnvelopeStatus.Declined && currentStatus != EnvelopeStatus.Processing;
                case EnvelopeStatus.WaitingForOthers:
                    return currentStatus != EnvelopeStatus.Completed && currentStatus != EnvelopeStatus.Declined && currentStatus != EnvelopeStatus.WaitingForOthers;
                default: return false;
            }
        }

        [Trace]
        private bool EnvelopeRecipientStatusUpdateRequired(RecipientStatus currentStatus, RecipientStatus? newStatus)
        {
            if (!newStatus.HasValue) return false;
            switch (newStatus.Value)
            {
                case RecipientStatus.Completed: return currentStatus != RecipientStatus.Completed && currentStatus != RecipientStatus.Declined;
                case RecipientStatus.Declined: return currentStatus != RecipientStatus.Completed && currentStatus != RecipientStatus.Declined;
                case RecipientStatus.Error:
                    return currentStatus != RecipientStatus.Completed && currentStatus != RecipientStatus.Declined && currentStatus != RecipientStatus.Error;
                case RecipientStatus.Released: return currentStatus == RecipientStatus.Pending;
                case RecipientStatus.Viewed: return currentStatus != RecipientStatus.Completed && currentStatus != RecipientStatus.Declined && currentStatus != RecipientStatus.Viewed;
                default: return false;
            }
        }

        [Trace]
        private Expression<Func<GrantQuery, RecipientLinkType, GrantStatus?>> GrantStatusSelector()
        {
            Expression<Func<GrantQuery, RecipientLinkType, decimal>> balanceSelector = _documentManagementRepository.GetSharesBalanceSelector(DateTime.Now);

            Expression<Func<string, decimal, GrantStatus?>> subSelector = (status, shareBalance) =>
                shareBalance > 0 && status != "R" && status != "P" ? GrantStatus.Active :
                shareBalance <= 0 && status != "R" && status != "P" ? GrantStatus.Inactive :
                status == "V" ? GrantStatus.Replaced :
                status == "R" ? GrantStatus.Repriced :
                status == "P" ? GrantStatus.Pending :
                status == "C" ? GrantStatus.Cancelled :
                status == "A" ? GrantStatus.Active :
                status == "X" ? GrantStatus.Terminated :
                status == "I" ? GrantStatus.Inactive :
                (GrantStatus?)null;

            return (aq, link) => subSelector.Invoke(aq.GrantStatus, balanceSelector.Invoke(aq, link));
        }

        [Trace]
        private string ConvertPackageNameToCopy(string name, int companyId)
        {
            const string copyString = " - Copy";
            int count = 2;
            var packageNames = _documentManagementRepository.GetPackageNames(companyId).Where(x => x.Contains(name));
            var nameCopy = name.Length + copyString.Length > 100
                                ? name.Substring(0, name.Length - copyString.Length) + copyString
                                : name + copyString;

            while (packageNames.Any(x => x.Equals(nameCopy)))
            {
                string tempCopyString = copyString + " " + count;
                nameCopy = name.Length + tempCopyString.Length > 100
                                ? name.Substring(0, name.Length - tempCopyString.Length) + tempCopyString
                                : name + tempCopyString;
                count++;
            }

            return nameCopy;
        }

        [Trace]
        private string GetTransactionCode(string transactionCode)
        {
            switch (transactionCode)
            {
                case "83b":
                    return "83bElection";
                case "NV":
                    return "FullRSTax";
                case "DV":
                    return "RSTaxAtDeferral";
                case "DR":
                    return "RSTaxAtRelease";
                case "RSUREDate":
                    return "RSUREDate";
                case "RSUREVestWRel":
                    return "RSUREVestWRel";
                case "RSUREVestWDef":
                    return "RSUREVestWDef";
                default:
                    return transactionCode;
            }
        }
        #endregion

        [Transaction]
        public async Task<ISaveResult> QueueEnvelopeRelease(ReleaseSubmission model, CancellationToken cancellationToken = default)
        {
            var result = await _documentManagementRepository.AddReleaseSubmission(model, cancellationToken);

            if (result.Successful)
            {
                var jobId = $"{nameof(IDocumentManagementService)}.{nameof(ProcessEnvelopeReleaseQueue)}";
                Hangfire.RecurringJob.Trigger(jobId);
            }

            return result;
        }

        [Transaction]
        public void ProcessEnvelopeReleaseQueue()
        {
            while (_documentManagementRepository.GetFirstEnvelopeReleaseItem() is var model && model != null)
            {
                try
                {
                    _documentManagementRepository.SetEnvelopeReleaseQueueStatus(model.Id, QueueStatus.InProgress);
                    var result = ReleaseEnvelopes(model).Result;

                    // Remove queue item regardless of release result.
                    // It's user responsibility to requeue the item if it failed.
                    // Business logic preserved.
                    _documentManagementRepository.DeleteEnvelopeReleaseQueue(model.Id);
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Fatal error processing envelope release {id}", model.Id);

                    // User is responsible to requeue the item after fatal error
                    _documentManagementRepository.SetEnvelopeReleaseQueueStatus(model.Id, QueueStatus.Error);
                }
            }
        }

        private class DocumentManagementSaveResult : ISaveResult
        {
            public bool Successful { get; set; }
            public IList<string> Errors { get; set; }
            public IList<string> Messages { get; set; }
            public IList<string> Warnings { get; set; }
            public int RecordsChanged { get; set; }
            public List<int> CreatedIds { get; set; }
        }

        internal class RecipientQuery
        {
            public RecipientAuth AuthType { get; set; }
            public string Email { get; set; }
            public string Cell { get; set; }
            public RecipientRole RecipientRole { get; internal set; }
            public RecipientType RecipientType { get; internal set; }
            public string FistName { get; internal set; }
            public string LastName { get; internal set; }
            public int RecipientIndex { get; internal set; }
            public int SignOrder { get; internal set; }
            public bool IsEquityHolder { get; set; }
            public RecipientDynamicType? LinkedType { get; set; }
            public decimal? EntityId { get; set; }
            public decimal Id { get; set; }
        }

        internal class LinkedRecipientQueryBase
        {
            public int? EnvelopeId { get; set; }
            public int? EnvelopeSequenceNumber { get; set; }
            public string EquityHolderCode { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string MiddleName { get; set; }
            public EnvelopeStatus Status { get; set; }
            public DateTimeOffset? StatusDate { get; set; }
            public RecipientLinkType LinkType { get; set; }
        }

        internal class LinkedEquityHolderDtoQuery : LinkedRecipientQueryBase
        {
            public string Department { get; set; }
            public string Email { get; set; }
            public int EquityHolderId { get; set; }
            public string EquityHolderStatus { get; set; }
            public string ExperienceGroup { get; set; }
            public DateTime? HireDate { get; set; }
            public string HomeCellPhone { get; set; }
            public string JobTitle { get; set; }
            public string RelationshipToCompany { get; set; }
            public string Subsidiary { get; set; }
            public DateTime? TerminationDate { get; set; }
        }

        internal class LinkedAwardDtoQuery : LinkedRecipientQueryBase
        {
            public DateTime? GrantDate { get; set; }
            public int GrantId { get; set; }
            public string GrantNumber { get; set; }
            public string GrantPackageCode { get; set; }
            public GrantStatus GrantStatus { get; set; }
            public string GrantType { get; set; }
            public int PlanId { get; set; }
            public string PlanName { get; set; }
            public decimal? PlanSequenceNumber { get; set; }
        }

        internal class LinkedPlanDtoQuery : LinkedAwardDtoQuery
        {
            public int PlanId { get; set; }
            public decimal? PlanSequenceNumber { get; set; }
        }

        internal class LinkedGrantPackageCodeDtoQuery : LinkedAwardDtoQuery { }

        internal class LinkedDistributionGroupDtoQuery : LinkedRecipientQueryBase
        {
            public string CompanyName { get; set; }
            public string Title { get; set; }
            public int CompanyContactId { get; set; }
        }

        internal class LinkedTransactionDtoQuery : LinkedAwardDtoQuery
        {
            public string TransactionType { get; set; }
            public string TransactionStatus { get; set; }
            public DateTime? TransactionDate { get; set; }
            public decimal? TransactionShares { get; set; }
            public decimal? TransactionSequenceNumber { get; set; }
            public int TransactionId { get; internal set; }
        }

        internal class LinkedSeedCapitalIssueDtoQuery : LinkedRecipientQueryBase
        {
            public int SeedCapitalIssuanceId { get; set; }
            public string ConversionSecurityName { get; set; }
            public string DebtIdNumber { get; set; }
            public decimal DebtIssued { get; set; }
            public GrantActionSetup GrantActionSetup { get; set; }
            public string SecurityName { get; set; }
            public DateTime IssueDate { get; set; }
            public string GrantPackageCode { get; set; }
        }

        internal class ReleasePackageRecipientQuery
        {
            public RecipientAuth AuthType { get; set; }
            public RecipientRole RecipientRole { get; set; }
            public RecipientType RecipientType { get; set; }
            public string Email { get; set; }
            public string Cell { get; set; }
            public string FistName { get; set; }
            public string LastName { get; set; }
            public int RecipientIndex { get; set; }
            public int SignOrder { get; set; }
            public bool IsValid { get; set; }
            public RecipientLinkType? RecipientLinkType { get; set; }
            public int? PackageRecipientId { get; set; }
            public int? EntityId { get; set; }
        }

        internal class ReleaseLinkedRecipientQuery
        {
            public RecipientAuth AuthType { get; set; }
            public EnvelopeStatus? EnvelopeStatus { get; set; }
            public RecipientRole RecipientRole { get; set; }
            public RecipientType RecipientType { get; set; }
            public string Email { get; set; }
            public string CellPhone { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int RecipientIndex { get; set; }
            public int SignOrder { get; set; }
            public int? PackageRecipientId { get; set; }
            public bool IsValid { get; set; }
        }

        internal class ReleaseLinkedEquityHolderRecipientQuery : ReleaseLinkedRecipientQuery
        {
            public int EquityHolderId { get; set; }
        }

        internal class ReleaseLinkedAwardRecipientQuery : ReleaseLinkedRecipientQuery
        {
            public int AwardId { get; set; }
            public string AwardType { get; set; }
            public RecipientLinkType LinkType { get; set; }
        }

        internal class ReleaseLinkedTransactionRecipientQuery : ReleaseLinkedAwardRecipientQuery
        {
            public int TransactionId { get; set; }
            public int PackageId { get; set; }
        }

        internal class ReleaseCompanyContactRecipientQuery : ReleaseLinkedRecipientQuery
        {
            public int CompanyContactId { get; set; }
        }

        internal class ReleaseLinkedSeedCapitalIssuanceRecipientQuery : ReleaseLinkedRecipientQuery
        {
            public int SeedCapitalIssuanceId { get; set; }
        }

        internal class EnvelopeDetailDtoQuery
        {
            public int PackageId { get; set; }
            public string PackageName { get; set; }
            public int? EntityId { get; set; }
            public int SequenceNumber { get; set; }
            public EnvelopeStatus EnvelopeStatus { get; set; }
            public DateTimeOffset StatusDate { get; set; }
            public DateTimeOffset CreatedDate { get; set; }
            public RecipientLinkType? LinkType { get; set; }
            public DateTimeOffset? ReleaseDate { get; set; }
            public string LinkToCode { get; set; }
            public string AwardType { get; set; }
            public string VendorAccessURL { get; set; }
        }

        private class Validator<T>
        {
            public Expression<Func<T, bool>> Validation { get; set; }
            public Func<T, string> ValidationMessage { get; set; }
        }
    }
}
