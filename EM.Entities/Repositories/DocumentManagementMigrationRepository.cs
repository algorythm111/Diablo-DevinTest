using Certent.EM.Logging;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Migrations;
using EM.BusinessLogic.Services.Interfaces;
using EM.DTO.Documents.Enums;
using EM.Entities.Awards;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
using EM.Utilities;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class DocumentManagementMigrationRepository : IDocumentManagementMigrationRepository
    {
        private const string _seq_document_pkg_rcpt_link = "seq_document_pkg_rcpt_link";
        private const string _seq_document_package = "seq_document_package";
        private const string _seq_document_envelope = "seq_document_envelope";
        private const string _seq_document_envelope_event = "seq_document_envelope_event";
        private const string _seq_document_envelope_recipient = "seq_document_envelope_rcpt";
        private const string _seq_document_envelope_document = "seq_document_envelope_document";
        private const string _seq_ems_participant_docs = "seq_ems_participant_docs";
        private const string _seq_document_envelope_recipient_link = "seq_document_envl_rcpt_link";
        private const string _seq_document_package_release = "seq_document_package_release";
        private const string _seq_document_package_recipient = "seq_document_package_recipient";
        private const string _seq_mig_migrated_data = "seq_mig_migrated_data";

        private readonly ILogger<DocumentManagementMigrationRepository> _logger;
        private readonly IMigrationScheduleDal _migrationScheduleDal;
        private readonly IOracleContext _oracleContext;
        private readonly IAppMonitoringEventService _appMonitoringEventService;
        private readonly IFeatureRepository _featureRepository;
        private readonly IDocumentRepository _documentRepository;

        public DocumentManagementMigrationRepository(
            ILogger<DocumentManagementMigrationRepository> logger,
            IMigrationScheduleDal migrationScheduleDal,
            IOracleContext oracleContext,
            IAppMonitoringEventService appMonitoringEventService,
            IFeatureRepository featureRepository,
            IDocumentRepository documentRepository)
        {
            _logger = logger;
            _migrationScheduleDal = migrationScheduleDal;
            _oracleContext = oracleContext;
            _appMonitoringEventService = appMonitoringEventService;
            _featureRepository = featureRepository;
            _documentRepository = documentRepository;
        }

        [Transaction]
        public void MigrateCompanies()
        {
            _logger.LogDebug($"Processing {nameof(this.MigrateCompanies)}");

            // Get list of potential migrations to process
            List<MIG_MIGRATION_SCHEDULE> activeMigrations = _migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                .AsNoTracking()
                .ToList();

            _logger.LogDebug("Processing {migrationCount} migrations", activeMigrations.Count);

            foreach (MIG_MIGRATION_SCHEDULE migration in activeMigrations)
            {
                using (_logger.CreateContext(b => b
                    .WithProperty("MigrationScheduleId", (int)migration.MIGMIGRATIONSCHEDULEID)
                    .WithProperty("CompanyId", (int)migration.COMPANYID)))
                {
                    _logger.LogDebug("Reviewing migration");
                    // Re-get migration as it might have changed during processing (only possible in multi-server scenario)
                    MIG_MIGRATION_SCHEDULE currentMigration = _migrationScheduleDal.GetActiveMigrations(MigrationType.DocumentManagement)
                        .Include(m => m.BS__EMS_COMPANY)
                        .FirstOrDefault(m => m.MIGMIGRATIONSCHEDULEID == migration.MIGMIGRATIONSCHEDULEID);

                    // If no longer active, continue on to next
                    if (currentMigration == null)
                    {
                        _logger.LogDebug("Migration already processed");
                        continue;
                    }

                    DocumentManagementMigrationData documentManagementMigrationData = JsonConvert.DeserializeObject<DocumentManagementMigrationData>(currentMigration.MIGRATIONDATA, new JsonSerializerSettings()
                    {
                        DateFormatString = "yyyy-mm-dd HH:mm:ss zzz"
                    });
                    if (documentManagementMigrationData.MigrationDate > DateTimeOffset.Now)
                    {
                        _logger.LogDebug("Migration not in time frame.");
                        return;
                    }

                    // Lock migration for processing
                    _logger.LogInformation("Locking migration");
                    currentMigration.MIGSTATUS = MigrationStatus.Processing;
                    currentMigration.MIGSTATUSDATETIME = DateTime.Now;
                    _oracleContext.SaveChanges();

                    try
                    {
                        this.ProcessMigration(documentManagementMigrationData, currentMigration);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing migration");
                        currentMigration.MIGSTATUS = MigrationStatus.Error;
                        currentMigration.MIGSTATUSDATETIME = DateTime.Now;
                        _oracleContext.SaveChanges();
                    }
                }
            }
        }

        [Trace]
        private void ProcessMigration(DocumentManagementMigrationData documentManagementMigrationData, MIG_MIGRATION_SCHEDULE migration)
        {
            _logger.LogInformation("Processing migration");

            var aggExecption = new List<Exception>();
            var results = new List<(EMS_PARTICIPANT_DOCUMENT, List<DOCUMENT_PACKAGE>, bool)>();
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            using (System.Data.IDbTransaction transaction = _oracleContext.BeginTransaction())
            {
                _logger.LogInformation("Deleting existing packages");
                this.RemoveExistingPackages(documentManagementMigrationData, migration.COMPANYID);

                _logger.LogInformation("Loading existing documents");
                List<EMS_PARTICIPANT_DOCUMENT> documents = _migrationScheduleDal.GetDocumentsForMigration(migration.COMPANYID)
                    .AsNoTracking()
                    .Include(d => d.EMS_PARTICIPANT_DOCUMENT_LINK)
                    .Include(d => d.EMS_PARTICIPANT_DOCUMENT_CAT)
                    .ToList();
                _logger.LogInformation("Discovered {count} documents", documents.Count);
                _logger.LogInformation("Mapping documents to package");
                var migrationEventServiceWrapper = new MigrationEventServiceWrapper(_appMonitoringEventService, migration);
                foreach (EMS_PARTICIPANT_DOCUMENT document in documents)
                {
                    using (_logger.CreateContext(lb => lb.WithProperty("DocId", (int)document.DOCID)
                        .WithProperty("DocNumber", $"{document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{document.DOCNUMBER:00000000}")))
                    {
                        if (documentManagementMigrationData.IncludedDocuments != null && !documentManagementMigrationData.IncludedDocuments.Contains(document.DOCID))
                        {
                            _logger.LogInformation("Document is not in included list");
                            continue;
                        }
                        if (documentManagementMigrationData.ExcludedDocuments != null && documentManagementMigrationData.ExcludedDocuments.Contains(document.DOCID))
                        {
                            _logger.LogInformation("Document in excluded list");
                            continue;
                        }

                        List<DOCUMENT_PACKAGE> packages = null;
                        try
                        {
                            packages = this.ProcessDocument(document, documents, migrationEventServiceWrapper);
                            _oracleContext.DOCUMENT_PACKAGES.AddRange(packages);
                            _oracleContext.MIG_MIGRATED_DATAS.AddRange(packages.Select(p => new MIG_MIGRATED_DATA()
                            {
                                MIGMIGRATEDDATAID = _oracleContext.GetSequence(_seq_mig_migrated_data).GetNextVal(),
                                MIGMIGRATIONSCHEDULEID = migration.MIGMIGRATIONSCHEDULEID,
                                MIGMIGRATEDDATATYPE = MigratedDataType.DocumentPackage,
                                DOCMGMT_DOCUMENTPACKAGEID = p.DOCUMENTPACKAGEID,
                            }));
                            _oracleContext.MIG_MIGRATED_DATAS.AddRange(packages.SelectMany(p => p.DOCUMENT_PACKAGE_DOCUMENTS).Select(d => new MIG_MIGRATED_DATA()
                            {
                                MIGMIGRATEDDATAID = _oracleContext.GetSequence(_seq_mig_migrated_data).GetNextVal(),
                                MIGMIGRATIONSCHEDULEID = migration.MIGMIGRATIONSCHEDULEID,
                                MIGMIGRATEDDATATYPE = MigratedDataType.DocumentPackageDocument,
                                DOCMGMT_DOC_DOCUMENTPACKAGEID = d.DOCUMENTPACKAGEID,
                                DOCMGMT_DOC_DOCID = d.DOCID
                            }));
                            _oracleContext.MIG_MIGRATED_DATAS.AddRange(packages.SelectMany(p => p.DOCUMENT_ENVELOPES).Select(e => new MIG_MIGRATED_DATA()
                            {
                                MIGMIGRATEDDATAID = _oracleContext.GetSequence(_seq_mig_migrated_data).GetNextVal(),
                                MIGMIGRATIONSCHEDULEID = migration.MIGMIGRATIONSCHEDULEID,
                                MIGMIGRATEDDATATYPE = MigratedDataType.DocumentEnvelope,
                                DOCMGMT_DOCUMENTENVELOPEID = e.DOCUMENTENVELOPEID,
                            }));
                            _oracleContext.SaveChanges();
                            results.Add((document, packages, true));
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error migrating document");
                            results.Add((document, packages, false));
                            aggExecption.Add(ex);
                        }
                    }
                }

                if (aggExecption.Any())
                {
                    transaction.Rollback();
                    migrationEventServiceWrapper.SubmitEvents(results, stopWatch.ElapsedMilliseconds, false);
                    throw new AggregateException("Errors migrating migration", aggExecption);
                }
                else
                {
                    _logger.LogInformation("Enabling document management");
                    if (!_featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, migration.COMPANYID).Enabled)
                    {
                        _featureRepository.EnableFeatureForCompany(FeatureCode.DocumentManagement, migration.COMPANYID);
                    }

                    _logger.LogInformation("Migration complete");
                    migration.MIGSTATUS = MigrationStatus.Completed;
                    migration.MIGSTATUSDATETIME = DateTimeOffset.Now;

                    _oracleContext.SaveChanges();
                    transaction.Commit();
                    migrationEventServiceWrapper.SubmitEvents(results, stopWatch.ElapsedMilliseconds, true);
                }
            }
        }

        [Trace]
        private void RemoveExistingPackages(DocumentManagementMigrationData documentManagementMigrationData, decimal companyId)
        {
            List<DOCUMENT_PACKAGE> packages = _migrationScheduleDal.GetMigratedPackages(companyId)
                .Include(p => p.DOCUMENT_PACKAGE_DOCUMENTS)
                .Include(p => p.DOCUMENT_ENVELOPES)
                .Include($"{nameof(DOCUMENT_PACKAGE.DOCUMENT_ENVELOPES)}.{nameof(DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_DOCUMENTS)}")
                .Include($"{nameof(DOCUMENT_PACKAGE.DOCUMENT_ENVELOPES)}.{nameof(DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_DOCUMENTS)}.{nameof(DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT)}")
                .Include($"{nameof(DOCUMENT_PACKAGE.DOCUMENT_ENVELOPES)}.{nameof(DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_DOCUMENTS)}.{nameof(DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Certificate)}")
                .Include($"{nameof(DOCUMENT_PACKAGE.DOCUMENT_ENVELOPES)}.{nameof(DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_DOCUMENTS)}.{nameof(DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed)}")
                .ToList();

            var migratedDocuments = _migrationScheduleDal.GetMigratedPackageDocuments(companyId)
                .AsNoTracking()
                .ToList();
            var migratedEnvelopes = _migrationScheduleDal.GetMigratedPackageEnvelopes(companyId)
                .AsNoTracking()
                .ToList();

            if ((packages.Any() || migratedDocuments.Any() || migratedEnvelopes.Any()) && !documentManagementMigrationData.AllowRemigration)
            {
                _logger.LogWarning($"Company is already migrated. Set {nameof(documentManagementMigrationData.AllowRemigration)} to true to allow re-migration");
                throw new Exception($"Company {companyId} already migrated");
            }

            var newDocs = packages.SelectMany(p => p.DOCUMENT_PACKAGE_DOCUMENTS
                    .GroupJoin(migratedDocuments,
                    d1 => new { d1.DOCUMENTPACKAGEID, d1.DOCID },
                    d2 => new { d2.DOCUMENTPACKAGEID, d2.DOCID },
                    (d1, d2) => new { d1, d2 = d2.FirstOrDefault() })
                )
                .Where(d => d.d2 == null)
                .ToList();

            if (newDocs.Any())
            {
                _logger.LogError("Cannot migrate a company that contains a new document for a migrated package. {packageDocuments}",
                    newDocs.Select(d => new { d.d1.DOCUMENTPACKAGEID, d.d1.DOCID }));
                throw new Exception($"Cannot migrate company {companyId} due to new docuemnts.");
            }

            var newEnvelopes = packages.SelectMany(p => p.DOCUMENT_ENVELOPES
                    .GroupJoin(migratedEnvelopes,
                    e1 => e1.DOCUMENTENVELOPEID,
                    e2 => e2.DOCUMENTENVELOPEID,
                    (e1, e2) => new { e1, e2 = e2.FirstOrDefault() })
                )
                .Where(e => e.e2 == null)
                .Where(e => e.e1.EnvelopeStatus != EnvelopeStatus.Voided)
                .ToList();
            if (newEnvelopes.Any())
            {
                _logger.LogError("Cannot migrate a company that contains a new non-voided envelope for a migrated package. {packageEnvelopes",
                    newEnvelopes.Select(e => e.e1.DOCUMENTENVELOPEID));
                throw new Exception($"Cannot migrate company {companyId} due to new envelopes.");
            }

            _logger.LogInformation("Deleting {count} projects: {packageIds}", packages.Count, packages.Select(p => p.DOCUMENTPACKAGEID));
            _oracleContext.EMS_PARTICIPANT_DOCUMENTS.RemoveRange(packages.OfType<DocumentPackageGrantAcceptance>()
                .SelectMany(x => x.DOCUMENT_ENVELOPES)
                .SelectMany(x => x.DOCUMENT_ENVELOPE_DOCUMENTS)
                .SelectMany(x => new EMS_PARTICIPANT_DOCUMENT[] { x.EMS_PARTICIPANT_DOCUMENT_Signed, x.EMS_PARTICIPANT_DOCUMENT_Certificate, x.EMS_PARTICIPANT_DOCUMENT })
                .Where(x => x != null));
            _oracleContext.DOCUMENT_ENVELOPE_EVENTS.RemoveRange(packages.SelectMany(p => p.DOCUMENT_ENVELOPES).SelectMany(e => e.DOCUMENT_ENVELOPE_EVENTS));
            _oracleContext.DOCUMENT_ENVELOPE_RCPT_LINKS.RemoveRange(packages.SelectMany(p => p.DOCUMENT_ENVELOPES.SelectMany(e => e.DOCUMENT_ENVELOPE_RECIPIENTS.SelectMany(er => er.DOCUMENT_ENVELOPE_RCPT_LINKS))));
            _oracleContext.DOCUMENT_PACKAGE_DOCUMENTS.RemoveRange(packages.SelectMany(p => p.DOCUMENT_PACKAGE_DOCUMENTS));
            _oracleContext.DOCUMENT_PACKAGES.RemoveRange(packages);
            _oracleContext.SaveChanges();
        }

        [Trace]
        private List<DOCUMENT_PACKAGE> ProcessDocument(EMS_PARTICIPANT_DOCUMENT document, List<EMS_PARTICIPANT_DOCUMENT> allDocuments, MigrationEventServiceWrapper migrationEventServiceWrapper)
        {
            _logger.LogInformation("Processing document");
            //DEVNOTE: Using the document BO instead of the entity because the entity doesn't seem to get all the document links. In the BO links are extracted from a view V_EMS_P_DOC_LINK
            Document documentLtip = _documentRepository.GetDocumentById((int)document.COMPANYID, (int)document.DOCID, type: "LTIP");
            Document documentTypeNull = _documentRepository.GetDocumentById((int)document.COMPANYID, (int)document.DOCID, type: null);

            MigrationPackageType migrationPackageType = this.GetMigrationPackageType(document, documentLtip, documentTypeNull);
            _logger.LogInformation("Migration package type: {migrationPackageType}", migrationPackageType);

            return GetPackages().SelectMany(x => x).ToList();

            IEnumerable<IEnumerable<DOCUMENT_PACKAGE>> GetPackages()
            {
                if (this.Compare(migrationPackageType, MigrationPackageType.CertificateRepresentation))
                {
                    yield return this.ProcessDocumentAsCertificateRepresentation(documentLtip, allDocuments);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.Distribution))
                {
                    yield return this.ProcessDocumentAsDistribution(documentLtip, allDocuments);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.ExerciseAgreement))
                {
                    yield return this.ProcessDocumentAsExerciseAgreement(documentLtip, allDocuments);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.GrantAcceptance))
                {
                    yield return this.ProcessDocumentAsGrantAcceptance(documentLtip, documentTypeNull, allDocuments, migrationEventServiceWrapper);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.SeedCapitalAcceptance))
                {
                    yield return this.ProcessDocumentAsSeedCapitalAcceptance(documentLtip, allDocuments);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.Signature))
                {
                    yield return this.ProcessDocumentAsSignature(documentLtip, allDocuments);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.StandAlone))
                {
                    yield return this.ProcessDocumentAsStandAlone(documentLtip);
                }
                else
                {
                    _logger.LogError("Document was not mappable to a package type");
                    throw new Exception($"Document {document.DOCID} was not mappable to a package type");
                }
            }
        }

        [Trace]
        private MigrationPackageType GetMigrationPackageType(EMS_PARTICIPANT_DOCUMENT document, Document documentLtip, Document documentTypeNull)
        {
            return GetTypes(document, documentLtip).DefaultIfEmpty(MigrationPackageType.Unknown).Aggregate((mpt1, mpt2) => mpt1 & mpt2);

            IEnumerable<MigrationPackageType> GetTypes(EMS_PARTICIPANT_DOCUMENT d, Document bo)
            {
                if (this.IsCertificateRepresentationDocument(documentLtip))
                {
                    yield return MigrationPackageType.CertificateRepresentation;
                }
                if (this.IsDistributionDocument(documentLtip))
                {
                    yield return MigrationPackageType.Distribution;
                }
                if (this.IsExerciseAgreementDocument(documentLtip))
                {
                    yield return MigrationPackageType.ExerciseAgreement;
                }
                if (this.IsGrantAcceptanceDocument(documentLtip, documentTypeNull))
                {
                    yield return MigrationPackageType.GrantAcceptance;
                }
                if (this.IsSeedCapitalAcceptanceDocument(documentLtip))
                {
                    yield return MigrationPackageType.SeedCapitalAcceptance;
                }
                if (this.IsSignatureDocument(documentLtip))
                {
                    yield return MigrationPackageType.Signature;
                }
                if (this.IsStandAloneDocument(documentLtip))
                {
                    yield return MigrationPackageType.StandAlone;
                }
            }
        }

        [Trace]
        private bool IsCertificateRepresentationDocument(Document document)
        {
            // At least one link
            return document != null && document.Links.Any() &&
                // and link is only to security
                (document.Links.All(l =>
                    l.Type.ToLower() == DocumentLinkType.Security ||
                    l.Type.ToLower() == DocumentLinkType.SecurityIssueCertificate) ||
                // Or link is only to security issue
                document.Links.All(l =>
                    l.Type.ToLower() == DocumentLinkType.SecurityType ||
                    l.Type.ToLower() == DocumentLinkType.SecurityCertificate)
                );
        }

        [Trace]
        private bool IsDistributionDocument(Document document)
        {
            if (document == null)
            {
                return false;
            }

            var trueCases =
                (new[] { document.Links.Where(x => x.Type == DocumentLinkType.Plan).Count() >= 1,
                document.Links.Where(x => x.Type == DocumentLinkType.EquityHolder).Count() > 1,
                (document.Links.Where(x => x.Type == DocumentLinkType.Grant).Count() +  document.Links.Where(x => x.Type == DocumentLinkType.RsAward).Count()) > 1,
                document.Links.Where(x => x.Type == DocumentLinkType.Exercise).Count() > 1,
                document.Links.Where(x => x.Type == DocumentLinkType.GrantPackageCode).Count() == 1 })
                .Where(x => x == true);

            if (trueCases.Count() == 1)
            {
                return true;
            }
            if (document.PublicFlag == true && trueCases.Count() == 0)
            {
                return true;
            }

            return false;
        }

        [Trace]
        private bool IsExerciseAgreementDocument(Document document)
        {
            if (document == null)
            {
                return false;
            }

            return document.Links.Count == 1 && document.Links.First().Type == DocumentLinkType.ExercisePackage;
        }

        [Trace]
        private bool IsGrantAcceptanceDocument(Document document, Document documentTypeNull)
        {
            if (document != null || documentTypeNull == null)
            {
                return false;
            }

            return documentTypeNull.Links.Count == 1 && documentTypeNull.Links.First().Type == DocumentLinkType.GrantPackageCode;
        }

        [Trace]
        private bool IsSeedCapitalAcceptanceDocument(Document document)
        {
            return false;
        }

        [Trace]
        private bool IsSignatureDocument(Document document)
        {
            return false;
        }

        [Trace]
        private bool IsStandAloneDocument(Document document)
        {
            // 1 link and it's only to an equity holder, grant, award, or exercise
            if (document == null || document.Links.Count != 1)
            {
                return false;
            }

            return document.Links.All(l => l.Type == DocumentLinkType.EquityHolder ||
            l.Type == DocumentLinkType.Exercise ||
                l.Type == DocumentLinkType.Grant ||
                l.Type == DocumentLinkType.RsAward
            );
        }

        [Trace]
        private bool Compare(MigrationPackageType migrationPackageType, MigrationPackageType expected)
        {
            // Use bitwise comparison to check if migration type is exactly a type
            return migrationPackageType != 0 &&
                (migrationPackageType & (migrationPackageType - 1)) == 0 &&
                migrationPackageType == expected;
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsCertificateRepresentation(Document document, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            RecipientDynamicType? recipientDynamicType = null;
            List<DOCUMENT_PKG_RCPT_LINK> links = new List<DOCUMENT_PKG_RCPT_LINK>();
            if (document.Links.All(l => l.Type.ToLower() == DocumentLinkType.SecurityType || l.Type.ToLower() == DocumentLinkType.SecurityCertificate))
            {
                recipientDynamicType = RecipientDynamicType.LinkedSecurities;
                links.AddRange(document.Links.Select(l => new DocumentPackageRecipientLinkSecurity()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    SECURITYID = l.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                }));
            }
            else if (document.Links.All(l => l.Type.ToLower() == DocumentLinkType.Security || l.Type.ToLower() == DocumentLinkType.SecurityIssueCertificate))
            {
                recipientDynamicType = RecipientDynamicType.LinkedSecurityIssues;
                links.AddRange(document.Links.Select(l => new DocumentPackageRecipientLinkSecurityIssue()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    SECURITYISSUEID = l.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                }));
            }

            yield return new DocumentPackageCertificateRepresentation()
            {
                NAME = this.GetPackageNameFromDocument(document, allDocuments),
                COMPANYID = document.CompanyId,
                DESCRIPTION = document.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = document.EffectiveDate,
                ISDELETED = null,
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = recipientDynamicType.Value,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.Signer,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = links,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                }
            };
        }

        #region ProcessDocumentAsDistributionPackage
        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsDistribution(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)

        {
            if (documentBo.PublicFlag)
            {
                return ProcessAsDistributionWithPublicFlag(documentBo, allDocuments);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.EquityHolder).Count() > 1)
            {
                return ProcessAsDistributionWithEquityHolders(documentBo, allDocuments);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.Grant).Count() + documentBo.Links.Where(x => x.Type == DocumentLinkType.RsAward).Count() > 1)
            {
                return ProcessAsDistributionWithGrants(documentBo, allDocuments);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.GrantPackageCode).Count() == 1)
            {
                return ProcessAsDistributionWithGrantPackageCode(documentBo, allDocuments);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.Plan).Count() >= 1)
            {
                return ProcessAsDistributionWithPlans(documentBo, allDocuments);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.Exercise).Count() > 1)
            {
                return ProcessAsDistributionWithExercise(documentBo, allDocuments);
            }
            else
            {
                _logger.LogError("Document was not mappable to Distribution package type");
                throw new Exception($"Document {documentBo.Id} was not mappable to Distribution package type");
            }
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessAsDistributionWithPublicFlag(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            yield return new DocumentPackageDistribution()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = GetPackageNameFromDocument(documentBo, allDocuments),
                PUBLICTOPARTICIPANTPORTAL = "Y",
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>(),
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessAsDistributionWithEquityHolders(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in documentBo.Links)
            {
                if (docLink.Type == DocumentLinkType.EquityHolder)
                {
                    link = new DocumentPackageRecipientLinkEquityHolder()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        EQUITYHOLDERID = docLink.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            yield return new DocumentPackageDistribution()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = GetPackageNameFromDocument(documentBo, allDocuments),
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedEquityHolders,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = docLinks
                    }
                },
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessAsDistributionWithGrants(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in documentBo.Links)
            {
                if (docLink.Type == DocumentLinkType.RsAward)
                {
                    link = new DocumentPackageRecipientLinkRsAward()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        RSAWARDID = docLink.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                }
                else if (docLink.Type == DocumentLinkType.Grant)
                {
                    link = new DocumentPackageRecipientLinkStockOption()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        GRANTID = docLink.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                }
                docLinks.Add(link);
            }

            yield return new DocumentPackageDistribution()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = GetPackageNameFromDocument(documentBo, allDocuments),
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedGrants,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = docLinks
                    }
                },
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessAsDistributionWithPlans(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in documentBo.Links)
            {
                if (docLink.Type == DocumentLinkType.Plan)
                {
                    link = new DocumentPackageRecipientLinkPlan()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        STOCKOPTIONPLANID = docLink.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            yield return new DocumentPackageDistribution()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = GetPackageNameFromDocument(documentBo, allDocuments),
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedPlans,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = docLinks
                    }
                },
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessAsDistributionWithGrantPackageCode(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in documentBo.Links)
            {
                if (docLink.Type == DocumentLinkType.GrantPackageCode)
                {
                    link = new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        GRANTPACKAGECODEID = docLink.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            yield return new DocumentPackageDistribution()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = GetPackageNameFromDocument(documentBo, allDocuments),
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = docLinks
                    }
                },
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessAsDistributionWithExercise(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in documentBo.Links)
            {
                if (docLink.Type == DocumentLinkType.Exercise)
                {
                    link = new DocumentPackageRecipientLinkExercise()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        EXERCISEID = docLink.Id,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            yield return new DocumentPackageDistribution()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = GetPackageNameFromDocument(documentBo, allDocuments),
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = documentBo.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedTransactions,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = docLinks
                    }
                },
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }
        #endregion

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsExerciseAgreement(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            int exercisePackageCodeId = documentBo.Links.FirstOrDefault().Id;


            DOCUMENT_PACKAGE existingPackage = _migrationScheduleDal.GetMigratedPackages(documentBo.CompanyId)
                .AsNoTracking()
                .OfType<DocumentPackageExerciseAgreement>()
                .Where(d => d.EXERCISEPACKAGECODEID == exercisePackageCodeId)
                .FirstOrDefault();

            if (existingPackage != null)
            {
                yield break;
            }

            decimal packageRecipientId = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal();
            List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments = this.GetExcerciseAgreementPackageDocuments(documentBo.CompanyId, exercisePackageCodeId);
            List<DOCUMENT_PKG_RCPT_LINK> packageLinks = this.GetExcerciseAgreementPackageLinks(documentBo, exercisePackageCodeId);
            List<DOCUMENT_ENVELOPE> envelopes = this.GetExcerciseAgreementPackageEnvelopes(documentBo, exercisePackageCodeId, packageRecipientId);

            yield return new DocumentPackageExerciseAgreement()
            {
                COMPANYID = documentBo.CompanyId,
                DESCRIPTION = documentBo.DocumentDescription,
                EXERCISEPACKAGECODEID = exercisePackageCodeId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = _oracleContext.BS__LOOKUP_VALUES.FirstOrDefault(x => x.LOOKUPID == exercisePackageCodeId).VALUE,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                DOCUMENT_PACKAGE_DOCUMENTS = packageDocuments,
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID =packageRecipientId,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedPlans,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.Signer,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = packageLinks
                    }
                },
                DOCUMENT_ENVELOPES = envelopes
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsGrantAcceptance(Document document, Document documentTypeNull, List<EMS_PARTICIPANT_DOCUMENT> allDocuments, MigrationEventServiceWrapper migrationEventServiceWrapper)
        {
            int gpcId = documentTypeNull.Links.FirstOrDefault().Id;

            DOCUMENT_PACKAGE existingPackage = _migrationScheduleDal.GetGrantPackageCodeLinks()
                .Where(x => x.GRANTPACKAGECODEID == gpcId)
                .Select(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE)
                .Where(x => x.COMPANYID == documentTypeNull.CompanyId && x is DocumentPackageGrantAcceptance)
                .Include(x => x.DOCUMENT_PACKAGE_DOCUMENTS)
                .FirstOrDefault();

            if (existingPackage != null)
            {
                yield break;
            }

            decimal packageRecipientId = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal();
            List<DOCUMENT_PACKAGE_DOCUMENT> packageDocuments = this.GetGrantAcceptancePackageDocuments(documentTypeNull.CompanyId, gpcId);
            int companyId = documentTypeNull.CompanyId;
            List<DOCUMENT_ENVELOPE> envelopes = this.GetGrantAcceptancePackageEnvelopes(companyId, gpcId, packageRecipientId);

            int releasedAward = _oracleContext.EMS_RS_AWARDS.Count(x => x.COMPANYID == companyId && x.GRANTPACKAGECODEID == gpcId && x.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Pending);
            int releasedStocks = _oracleContext.BS__EMS_OPTION_GRANTS.Count(x => x.COMPANYID == companyId && x.GRANTPACKAGECODEID == gpcId && x.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Pending);

            migrationEventServiceWrapper.SubmitEvent(new DocumentManagementGrantAccepantancePackageMigrationEvent()
            {
                DocId = documentTypeNull.Id,
                DocNumber = documentTypeNull.DocumentCode,
                PendingRsAwards = releasedAward,
                PendingStockOptions = releasedStocks,
                GrantPackageCodeId = gpcId
            });

            yield return new DocumentPackageGrantAcceptance()
            {
                COMPANYID = documentTypeNull.CompanyId,
                DESCRIPTION = documentTypeNull.DocumentDescription,
                GRANTPACKAGECODEID = gpcId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = _oracleContext.BS__LOOKUP_VALUES.FirstOrDefault(x => x.LOOKUPID == gpcId).VALUE,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                DOCUMENT_PACKAGE_DOCUMENTS = packageDocuments,
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID =packageRecipientId,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = RecipientDynamicType.LinkedGrantPackageCodes,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.Signer,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                        {
                            new DocumentPackageRecipientLinkGrantPackageCode()
                            {
                                DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                                GRANTPACKAGECODEID = gpcId,
                                LASTMODDATETIME = DateTime.Now,
                                LASTMODUSERID = 0,
                            }
                        }
                    }
                },
                DOCUMENT_ENVELOPES = envelopes
            };
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsSeedCapitalAcceptance(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsSignature(Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private IEnumerable<DOCUMENT_PACKAGE> ProcessDocumentAsStandAlone(Document document)
        {
            bool isDeleted = false;
            RecipientDynamicType recipientDynamicType = default;
            DOCUMENT_PKG_RCPT_LINK link = null;
            DocumentLink docLink = document.Links.FirstOrDefault();

            if (docLink.Type == DocumentLinkType.EquityHolder)
            {
                recipientDynamicType = RecipientDynamicType.LinkedEquityHolders;
                link = new DocumentPackageRecipientLinkEquityHolder()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    EQUITYHOLDERID = docLink.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else if (docLink.Type == DocumentLinkType.Grant)
            {
                recipientDynamicType = RecipientDynamicType.LinkedGrants;
                link = new DocumentPackageRecipientLinkStockOption()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    GRANTID = docLink.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else if (docLink.Type == DocumentLinkType.RsAward)
            {
                recipientDynamicType = RecipientDynamicType.LinkedGrants;
                link = new DocumentPackageRecipientLinkRsAward()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    RSAWARDID = docLink.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else if (docLink.Type == DocumentLinkType.Exercise)
            {
                recipientDynamicType = RecipientDynamicType.LinkedTransactions;
                link = new DocumentPackageRecipientLinkExercise()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    EXERCISEID = docLink.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
                isDeleted = this.ShouldDocumentImportAsDeletedForExerciseLinkType(document);
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid link type for Stand Alone package");
            }

            yield return new DocumentPackageStandAlone()
            {
                COMPANYID = document.CompanyId,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = document.EffectiveDate,
                ISDELETED = isDeleted? "Y" : null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = "Stand Alone",
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.Id,
                        DOCUMENTINDEX = 1,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    }
                },
                DOCUMENT_PACKAGE_RECIPIENTS = new List<DOCUMENT_PACKAGE_RECIPIENT>()
                {
                    new DocumentPackageRecipientDynamic()
                    {
                        DOCUMENTPACKAGERECIPIENTID = _oracleContext.GetSequence(_seq_document_package_recipient).GetNextVal(),
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        RecipientAuth = RecipientAuth.Portal,
                        RecipientDynamicType = recipientDynamicType,
                        RECIPIENTINDEX = 1,
                        RecipientRole = RecipientRole.CarbonCopy,
                        SIGNORDER = 1,
                        DOCUMENT_PKG_RCPT_LINKS = new List<DOCUMENT_PKG_RCPT_LINK>()
                        {
                            link
                        },
                    }
                },
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>()
            };
        }

        [Trace]
        private bool ShouldDocumentImportAsDeletedForExerciseLinkType(Document document)
        {
            DocumentLink docLink = document.Links.FirstOrDefault();
            if (docLink.Type == DocumentLinkType.Exercise)
            {
               var participantDocsCountForExercise =  _migrationScheduleDal.GetViewEmsParticipantDocumentLink(document.CompanyId)
                    .Where(l => l.SOURCETYPE == DocumentLinkType.Exercise && l.SOURCEID == docLink.Id).Count();

                var grantDocsCountForExercise = _oracleContext.EMS_GRANT_DOCUMENTS
                    .Where(g => g.COMPANYID == document.CompanyId && g.EXERCISEID == docLink.Id).Count();

                if (participantDocsCountForExercise == grantDocsCountForExercise)
                {
                    return true;
                }
                else if(participantDocsCountForExercise == 1 && grantDocsCountForExercise == 0)
                {
                    return false;
                }
                else
                {
                    _logger.LogError("Document was not mappable to Exercise package documents (count mismatch)");
                    throw new Exception($"Document {docLink.Id} was not mappable to Exercise package documents (count mismatch)");
                }
            }
            return false;
        }

        [Trace]
        private string GetPackageNameFromDocument(Document document, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            string docName = document.DocumentName;
            decimal companyId = document.CompanyId;
            if (allDocuments.Where(d => d.DOCID != document.Id).Any(d => d.DOCTITLE == docName) ||
                _migrationScheduleDal.GetDocumentPackages(companyId).Any(p => p.NAME == docName && p.ISDELETED != "Y"))
            {
                return $"{docName}{document.DocumentCode}";
            }
            else
            {
                return docName;
            }
        }

        [Trace]
        private List<DOCUMENT_PACKAGE_DOCUMENT> GetExcerciseAgreementPackageDocuments(decimal companyId, decimal exercisePackageCodeId)
        {
            return _migrationScheduleDal.GetEmsParticipantDocuments(companyId)
                .AsNoTracking()
                .Join(_migrationScheduleDal.GetViewEmsParticipantDocumentLink(companyId)
                    .Where(l => l.SOURCEID == exercisePackageCodeId && l.SOURCETYPE == DocumentLinkType.ExercisePackage),
                    d => d.DOCID,
                    l => l.DOCID,
                    (d, l) => new { d, l })
                .ToList()
                .Select((x, index) => new DOCUMENT_PACKAGE_DOCUMENT()
                {
                    DOCID = x.d.DOCID,
                    DOCUMENTINDEX = index + 1,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0
                })
                .ToList();
        }

        private List<DOCUMENT_PKG_RCPT_LINK> GetExcerciseAgreementPackageLinks(Document documentBo, decimal exercisePackageCodeId)
        {
            var links = new List<DOCUMENT_PKG_RCPT_LINK>();
            var plans = _oracleContext.BS__EMS_STOCK_OPTION_PLANS.Where(s => s.EXERCISEPACKAGECODEID == exercisePackageCodeId &&
            s.BS__EMS_SECURITIES.COMPANYID == documentBo.CompanyId).Select(ip =>
              new
              {
                  ip.STOCKOPTIONPLANID
              }).ToList()
                .Select(p =>
                new DocumentPackageRecipientLinkPlan()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    STOCKOPTIONPLANID = p.STOCKOPTIONPLANID,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                }
            );

            links.AddRange(plans.ToList());
            return links;
        }

        private List<DOCUMENT_ENVELOPE> GetExcerciseAgreementPackageEnvelopes(Document documentBo, decimal exercisePackageCodeId, decimal packageRecipientId)
        {
            decimal maxReleaseCount = _migrationScheduleDal.GetDocumentPackageReleases(documentBo.CompanyId).Select(x => x.COUNTER).DefaultIfEmpty(0).Max() + 1;

            EMS_PARTICIPANT_DOCUMENT_CNTR docCounter = _migrationScheduleDal.GetEmsParticipantDocumentCounters(documentBo.CompanyId).FirstOrDefault() ??
                _oracleContext.EMS_PARTICIPANT_DOCUMENT_CNTR.Add(new EMS_PARTICIPANT_DOCUMENT_CNTR()
                {
                    COMPANYID = documentBo.CompanyId,
                    NEXTNUMBER = 1,
                    LASTMODUSERID = 0,
                    LASTMODDATETIME = DateTime.Now
                });

            var grantDocs = _oracleContext.EMS_GRANT_DOCUMENTS
                .Where(g => g.COMPANYID == documentBo.CompanyId)
               .ToList();

            var exercises = _oracleContext.BS__EMS_STOCK_OPTION_EXERCISES
                .Include(g => g.BS__EMS_OPTION_GRANT)
                .Include(g => g.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN)
                .Where(g => g.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.EXERCISEPACKAGECODEID == exercisePackageCodeId
                && g.BS__EMS_OPTION_GRANT.COMPANYID == documentBo.CompanyId)
                .ToList();

            var envelopes = grantDocs
              .Join(exercises,
              x => x.EXERCISEID,
              g => g.EXERCISEID, 
              (x, g) => new { x, g })
              .Where(r => r.g.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.EXERCISEPACKAGECODEID == exercisePackageCodeId)
              .GroupBy(y => y.g)
              .ToList();

            var result = envelopes.Select((x, xIndex) => new DOCUMENT_ENVELOPE()
            {
                DOCUMENTENVELOPEID = _oracleContext.GetSequence(_seq_document_envelope).GetNextVal(),
                EnvelopeStatus =
                x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE != null ? (x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ? EnvelopeStatus.Completed :
                            x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ? EnvelopeStatus.Completed :
                            x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined ? EnvelopeStatus.Declined :
                            x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.None ? EnvelopeStatus.Completed :
                            x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Pending ? EnvelopeStatus.Completed :
                            throw new Exception($"Grant Action Status Code {x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE} is not handled.")):
                        throw new Exception("Could not determine grant type"),
                EXTERNALID = null,
                VENDORURL = null,
                DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                {
                    COMPANYID = documentBo.CompanyId,
                    DOCUMENTPACKAGERELEASEID = _oracleContext.GetSequence(_seq_document_package_release).GetNextVal(),
                    COUNTER = maxReleaseCount + xIndex
                },
                DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>()
                    {
                        new DOCUMENT_ENVELOPE_EVENT()
                        {
                            DOCUMENTENVELOPEEVENTID = _oracleContext.GetSequence(_seq_document_envelope_event).GetNextVal(),
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeEventType = EnvelopeEventType.Created,
                            EnvelopeMessageType = null,
                            PERFORMEDBY = ConstantProvider.SystemUserName,
                            USERID = 0,
                            TIMESTAMP = DateTimeOffset.Now,
                            DOCUMENTENVELOPERECIPIENTID = null,
                            NOTIFICATIONQUEUEID = null,
                            ROLEID = null,
                        },
                        new DOCUMENT_ENVELOPE_EVENT()
                        {
                            DOCUMENTENVELOPEEVENTID = _oracleContext.GetSequence(_seq_document_envelope_event).GetNextVal(),
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeEventType = EnvelopeEventType.Migration,
                            EnvelopeMessageType = null,
                            PERFORMEDBY = ConstantProvider.SystemUserName,
                            USERID = 0,
                            TIMESTAMP = DateTimeOffset.Now,
                            DOCUMENTENVELOPERECIPIENTID = null,
                            NOTIFICATIONQUEUEID = null,
                            ROLEID = null,
                        }
                    },
                    DOCUMENT_ENVELOPE_RECIPIENTS = new List<DOCUMENT_ENVELOPE_RECIPIENT>()
                    {
                        new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENTENVELOPERECIPIENTID = _oracleContext.GetSequence(_seq_document_envelope_recipient).GetNextVal(),
                            DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>(),
                            EMAIL = x.Key.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER != null ? x.Key.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EMAILADDRESS : null,
                            EXTERNALID = null,
                            FIRSTNAME = x.Key.BS__EMS_OPTION_GRANT != null ? x.Key.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.FIRSTNAME : null,
                            LASTNAME =  x.Key.BS__EMS_OPTION_GRANT != null ? x.Key.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.LASTNAME : null,
                            RecipientAuth = RecipientAuth.Portal,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientStatus =  x.Key.BS__EMS_OPTION_GRANT != null ? (x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ? RecipientStatus.Completed :
                                    x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ? RecipientStatus.Completed :
                                    x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined ? RecipientStatus.Declined :
                                    x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Pending ? RecipientStatus.Completed :
                                    x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.None ? RecipientStatus.Completed :
                                    throw new Exception($"Grant Action Status Code {x.Key.BS__EMS_OPTION_GRANT.GRANTACTIONSTATUSCODE} is not handled.")) :
                                throw new Exception("Could not determine grant type"),
                            RecipientType = RecipientType.Dynamic,
                            SIGNORDER = 1,
                            SMSPHONE =x.Key.BS__EMS_OPTION_GRANT != null ? x.Key.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOCATION
                                    .Where(l => l.ASOFDATE <= DateTime.Now && l.LOCATIONTYPECODE == "R")
                                    .OrderByDescending(l => l.ASOFDATE)
                                    .FirstOrDefault()
                                    ?.CELLPHONE : null,
                            VENDORURL = null,
                            DOCUMENT_ENVELOPE_RCPT_LINKS = new List<DOCUMENT_ENVELOPE_RCPT_LINK>()
                            {
                                new DOCUMENT_ENVELOPE_RCPT_LINK()
                                {
                                    DOCUMENTENVELOPERCPTLINKID = _oracleContext.GetSequence(_seq_document_envelope_recipient_link).GetNextVal(),
                                    ENTITYLINKID = x.Key.EXERCISEID,
                                    RecipientLinkType = RecipientLinkType.Exercise,
                                    DOCUMENTPACKAGERECIPIENTID = packageRecipientId,
                                }
                            }
                        }
                    },
                DOCUMENT_ENVELOPE_DOCUMENTS = x.Select((y, yIndex) =>
                {
                    var docId = _oracleContext.GetSequence(_seq_ems_participant_docs).GetNextVal();
                    var file = new EMS_PARTICIPANT_DOCUMENT_FILE()
                    {
                        DOCID = docId,
                        COMPANYID = documentBo.CompanyId,
                        DOCUMENT = y.x?.DOCUMENT ?? y.x.DOCUMENT
                    };
                    var doc = new EMS_PARTICIPANT_DOCUMENT()
                    {
                        DOCID = docId,
                        DOCNUMBER = docCounter.NEXTNUMBER++,
                        COMPANYID = documentBo.CompanyId,
                        DELETEDFLAG = "N",
                        DOCTITLE = y.x.FILENAME,
                        CATEGORYID = 1,
                        DESCR = "",
                        FILENAME = y.x?.FILENAME ?? y.x.FILENAME,
                        CONTENTTYPE = y.x?.CONTENTTYPE ?? y.x.CONTENTTYPE,
                        FILESIZE = 1000,
                        MERGETYPEDOCUMENT = "Y",
                        ISRESTRICTED = "N",
                        ACCEPTANCEREQUIRED = "N",
                        ASOFDATE = DateTime.Now,
                        PUBLICFLAG = "N",
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                        TYPE = null,
                        EMS_PARTICIPANT_DOCUMENT_FILE = file
                    };

                    _oracleContext.EMS_PARTICIPANT_DOCUMENT_FILES.Add(file);

                    return new DOCUMENT_ENVELOPE_DOCUMENT()
                    {
                        CERTIFICATEDOCID = null,
                        EMS_PARTICIPANT_DOCUMENT = doc,
                        DOCUMENTENVELOPEDOCUMENTID = _oracleContext.GetSequence(_seq_document_envelope_document).GetNextVal(),
                        DOCUMENTINDEX = yIndex + 1,
                        EMS_PARTICIPANT_DOCUMENT_Signed = doc,
                        EXTERNALID = null
                    };
                })
                    .ToList()
            }).ToList();

            return result;
        }

        [Trace]
        private List<DOCUMENT_PACKAGE_DOCUMENT> GetGrantAcceptancePackageDocuments(decimal companyId, decimal grantPackageCodeId)
        {
            return _migrationScheduleDal.GetEmsParticipantDocuments(companyId)
                .AsNoTracking()
                .Join(_migrationScheduleDal.GetViewEmsParticipantDocumentLink(companyId)
                    .Where(l => l.SOURCEID == grantPackageCodeId && l.SOURCETYPE == DocumentLinkType.GrantPackageCode),
                    d => d.DOCID,
                    l => l.DOCID,
                    (d, l) => new { d, l })
                .ToList()
                .Select((x, index) => new DOCUMENT_PACKAGE_DOCUMENT()
                {
                    DOCID = x.d.DOCID,
                    DOCUMENTINDEX = index + 1,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0
                })
                .ToList();
        }

        [Trace]
        private List<DOCUMENT_ENVELOPE> GetGrantAcceptancePackageEnvelopes(decimal companyId, decimal grantPackageCodeId, decimal packageRecipientId)
        {
            decimal maxReleaseCount = _migrationScheduleDal.GetDocumentPackageReleases(companyId).Select(x => x.COUNTER).DefaultIfEmpty(0).Max() + 1;

            EMS_PARTICIPANT_DOCUMENT_CNTR docCounter = _migrationScheduleDal.GetEmsParticipantDocumentCounters(companyId).FirstOrDefault() ??
                _oracleContext.EMS_PARTICIPANT_DOCUMENT_CNTR.Add(new EMS_PARTICIPANT_DOCUMENT_CNTR()
                {
                    COMPANYID = companyId,
                    NEXTNUMBER = 1,
                    LASTMODUSERID = 0,
                    LASTMODDATETIME = DateTime.Now
                });

            var links = _migrationScheduleDal.GetEmsParticipantDocuments(companyId)
                .AsNoTracking()
                .Join(_migrationScheduleDal.GetViewEmsParticipantDocumentLink(companyId)
                    .Where(l => l.SOURCEID == grantPackageCodeId && l.SOURCETYPE == DocumentLinkType.GrantPackageCode),
                    d => d.DOCID,
                    l => l.DOCID,
                    (d, l) => new { d, l });

            IQueryable<BS__EMS_OPTION_GRANT> grants = _oracleContext.BS__EMS_OPTION_GRANTS.Where(g => g.COMPANYID == companyId)
                .Where(g => g.GRANTPACKAGECODEID == grantPackageCodeId)
                .Where(g => g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ||
                    g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ||
                    g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined);
            IQueryable<EMS_RS_AWARD> awards = _oracleContext.EMS_RS_AWARDS.Where(g => g.COMPANYID == companyId)
                .Where(g => g.GRANTPACKAGECODEID == grantPackageCodeId)
                .Where(g => g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ||
                    g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ||
                    g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined);

            var envelopes = links
                .Join(grants, x => x.l.SOURCEID, g => g.GRANTPACKAGECODEID, (x, g) => new { x.d, x.l, g, rs = (EMS_RS_AWARD)null, gd = x.d.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.GRANTID == g.GRANTID) })
                .Concat(links
                    .Join(awards, x => x.l.SOURCEID, rs => rs.GRANTPACKAGECODEID,
                        (x, rs) => new { x.d, x.l, g = (BS__EMS_OPTION_GRANT)null, rs, gd = x.d.EMS_GRANT_DOCUMENT.FirstOrDefault(gd => gd.RSAWARDID == rs.RSAWARDID) }))
                .GroupBy(x => new { x.g, x.rs })
                .ToList();

            return envelopes
                .Select((x, xIndex) => new DOCUMENT_ENVELOPE()
                {
                    DOCUMENTENVELOPEID = _oracleContext.GetSequence(_seq_document_envelope).GetNextVal(),
                    EnvelopeStatus = x.Key.g != null ? (x.Key.g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ? EnvelopeStatus.Completed :
                            x.Key.g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ? EnvelopeStatus.Completed :
                            x.Key.g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined ? EnvelopeStatus.Declined :
                            throw new Exception($"Grant Action Status Code {x.Key.g.GRANTACTIONSTATUSCODE} is not handled.")) :
                        x.Key.rs != null ? (x.Key.rs.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ? EnvelopeStatus.Completed :
                            x.Key.rs.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ? EnvelopeStatus.Completed :
                            x.Key.rs.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined ? EnvelopeStatus.Declined :
                            throw new Exception($"Grant Action Status Code {x.Key.rs.GRANTACTIONSTATUSCODE} is not handled.")) :
                        throw new Exception("Could not determine grant type"),
                    EXTERNALID = null,
                    VENDORURL = null,
                    DOCUMENT_PACKAGE_RELEASE = new DOCUMENT_PACKAGE_RELEASE()
                    {
                        COMPANYID = companyId,
                        DOCUMENTPACKAGERELEASEID = _oracleContext.GetSequence(_seq_document_package_release).GetNextVal(),
                        COUNTER = maxReleaseCount + xIndex
                    },
                    DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>()
                    {
                        new DOCUMENT_ENVELOPE_EVENT()
                        {
                            DOCUMENTENVELOPEEVENTID = _oracleContext.GetSequence(_seq_document_envelope_event).GetNextVal(),
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeEventType = EnvelopeEventType.Created,
                            EnvelopeMessageType = null,
                            PERFORMEDBY = ConstantProvider.SystemUserName,
                            USERID = 0,
                            TIMESTAMP = DateTimeOffset.Now,
                            DOCUMENTENVELOPERECIPIENTID = null,
                            NOTIFICATIONQUEUEID = null,
                            ROLEID = null,
                        },
                        new DOCUMENT_ENVELOPE_EVENT()
                        {
                            DOCUMENTENVELOPEEVENTID = _oracleContext.GetSequence(_seq_document_envelope_event).GetNextVal(),
                            EnvelopeEventStatus = EnvelopeEventStatus.Processed,
                            EnvelopeEventType = EnvelopeEventType.Migration,
                            EnvelopeMessageType = null,
                            PERFORMEDBY = ConstantProvider.SystemUserName,
                            USERID = 0,
                            TIMESTAMP = DateTimeOffset.Now,
                            DOCUMENTENVELOPERECIPIENTID = null,
                            NOTIFICATIONQUEUEID = null,
                            ROLEID = null,
                        }
                    },
                    DOCUMENT_ENVELOPE_RECIPIENTS = new List<DOCUMENT_ENVELOPE_RECIPIENT>()
                    {
                        new DOCUMENT_ENVELOPE_RECIPIENT()
                        {
                            DOCUMENTENVELOPERECIPIENTID = _oracleContext.GetSequence(_seq_document_envelope_recipient).GetNextVal(),
                            DOCUMENT_ENVELOPE_EVENTS = new List<DOCUMENT_ENVELOPE_EVENT>(),
                            EMAIL = x.Key.g != null ? x.Key.g.EMS_EQUITYHOLDER.EMAILADDRESS :
                                x.Key.rs != null ? x.Key.rs.EMS_EQUITYHOLDER.EMAILADDRESS :
                                null,
                            EXTERNALID = null,
                            FIRSTNAME = x.Key.g != null ? x.Key.g.EMS_EQUITYHOLDER.FIRSTNAME :
                                x.Key.rs != null ? x.Key.rs.EMS_EQUITYHOLDER.FIRSTNAME :
                                null,
                            LASTNAME =  x.Key.g != null ? x.Key.g.EMS_EQUITYHOLDER.LASTNAME :
                                x.Key.rs != null ? x.Key.rs.EMS_EQUITYHOLDER.LASTNAME :
                                null,
                            RecipientAuth = RecipientAuth.Portal,
                            RECIPIENTINDEX = 1,
                            RecipientRole = RecipientRole.Signer,
                            RecipientStatus =  x.Key.g != null ? (x.Key.g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ? RecipientStatus.Completed :
                                    x.Key.g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ? RecipientStatus.Completed :
                                    x.Key.g.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined ? RecipientStatus.Declined :
                                    throw new Exception($"Grant Action Status Code {x.Key.g.GRANTACTIONSTATUSCODE} is not handled.")) :
                                x.Key.rs != null ? (x.Key.rs.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Accepted ? RecipientStatus.Completed :
                                    x.Key.rs.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Acknowledged ? RecipientStatus.Completed :
                                    x.Key.rs.GRANTACTIONSTATUSCODE == (decimal)GrantActionStatus.Declined ? RecipientStatus.Declined :
                                    throw new Exception($"Grant Action Status Code {x.Key.rs.GRANTACTIONSTATUSCODE} is not handled.")) :
                                throw new Exception("Could not determine grant type"),
                            RecipientType = RecipientType.Dynamic,
                            SIGNORDER = 1,
                            SMSPHONE =x.Key.g != null ? x.Key.g.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOCATION
                                    .Where(l => l.ASOFDATE <= DateTime.Now && l.LOCATIONTYPECODE == "R")
                                    .OrderByDescending(l => l.ASOFDATE)
                                    .FirstOrDefault()
                                    ?.CELLPHONE :
                                x.Key.rs != null ? x.Key.rs.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOCATION
                                        .Where(l => l.ASOFDATE <= DateTime.Now && l.LOCATIONTYPECODE == "R")
                                    .OrderByDescending(l => l.ASOFDATE)
                                    .FirstOrDefault()
                                    ?.CELLPHONE :
                                null,
                            VENDORURL = null,
                            DOCUMENT_ENVELOPE_RCPT_LINKS = new List<DOCUMENT_ENVELOPE_RCPT_LINK>()
                            {
                                new DOCUMENT_ENVELOPE_RCPT_LINK()
                                {
                                    DOCUMENTENVELOPERCPTLINKID = _oracleContext.GetSequence(_seq_document_envelope_recipient_link).GetNextVal(),
                                    ENTITYLINKID = x.Key.g != null ? x.Key.g.GRANTID :
                                        x.Key.rs != null ? x.Key.rs.RSAWARDID :
                                        throw new Exception("Grant and Award cannot both be null"),
                                    RecipientLinkType = x.Key.g != null ? RecipientLinkType.StockOption :
                                        x.Key.rs != null ? RecipientLinkType.RsAward :
                                        throw new Exception("Grant and Award cannot both be null"),
                                    DOCUMENTPACKAGERECIPIENTID = packageRecipientId,
                                }
                            }
                        }
                    },
                    DOCUMENT_ENVELOPE_DOCUMENTS = x.Select((y, yIndex) =>
                    {
                        var docId = _oracleContext.GetSequence(_seq_ems_participant_docs).GetNextVal();
                        var file = new EMS_PARTICIPANT_DOCUMENT_FILE()
                        {
                            DOCID = docId,
                            COMPANYID = companyId,
                            DOCUMENT = y.gd?.DOCUMENT ?? y.d.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT
                        };
                        var doc = new EMS_PARTICIPANT_DOCUMENT()
                        {
                            DOCID = docId,
                            DOCNUMBER = docCounter.NEXTNUMBER++,
                            COMPANYID = companyId,
                            DELETEDFLAG = "N",
                            DOCTITLE = y.d.DOCTITLE,
                            CATEGORYID = y.d.CATEGORYID,
                            DESCR = y.d.DESCR,
                            FILENAME = y.gd?.FILENAME ?? y.d.FILENAME,
                            CONTENTTYPE = y.gd?.CONTENTTYPE ?? y.d.CONTENTTYPE,
                            FILESIZE = y.d.FILESIZE,
                            MERGETYPEDOCUMENT = y.d.MERGETYPEDOCUMENT,
                            ISRESTRICTED = "N",
                            ACCEPTANCEREQUIRED = "N",
                            ASOFDATE = y.d.ASOFDATE,
                            PUBLICFLAG = y.d.PUBLICFLAG,
                            LASTMODDATETIME = DateTime.Now,
                            LASTMODUSERID = 0,
                            TYPE = null,
                            EMS_PARTICIPANT_DOCUMENT_FILE = file
                        };

                        _oracleContext.EMS_PARTICIPANT_DOCUMENT_FILES.Add(file);

                        return new DOCUMENT_ENVELOPE_DOCUMENT()
                        {
                            CERTIFICATEDOCID = null,
                            EMS_PARTICIPANT_DOCUMENT = doc,
                            DOCUMENTENVELOPEDOCUMENTID = _oracleContext.GetSequence(_seq_document_envelope_document).GetNextVal(),
                            DOCUMENTINDEX = yIndex + 1,
                            EMS_PARTICIPANT_DOCUMENT_Signed = doc,
                            EXTERNALID = null
                        };
                    })
                    .ToList()
                })
                .ToList();
        }

        [Flags]
        private enum MigrationPackageType
        {
            Unknown = 1,
            Distribution = 2,
            ExerciseAgreement = 4,
            GrantAcceptance = 8,
            CertificateRepresentation = 16,
            SeedCapitalAcceptance = 32,
            Signature = 64,
            StandAlone = 128
        }

        internal class DocumentManagementMigrationData
        {
            public bool AllowRemigration { get; set; }
            public DateTimeOffset MigrationDate { get; set; }
            public List<decimal> ExcludedDocuments { get; set; }
            public List<decimal> IncludedDocuments { get; set; }
        }

        internal static class DocumentLinkType
        {
            public const string EquityHolder = "equityholder";
            public const string Plan = "plan";
            public const string RsAward = "rsaward";
            public const string Grant = "grant";
            public const string Exercise = "exercise";
            public const string ExercisePackage = "exercisepackage";
            public const string GrantPackageCode = "grantpackage";
            public const string Security = "security";
            public const string SecurityType = "securitytype";
            public const string SecurityIssueCertificate = "securityissuecertificate";
            public const string SecurityCertificate = "securitycertificate";
        }

        private class MigrationEventServiceWrapper
        {
            private readonly IAppMonitoringEventService _appMonitoringEventService;
            private readonly MIG_MIGRATION_SCHEDULE _migration;

            public MigrationEventServiceWrapper(IAppMonitoringEventService appMonitoringEventService, MIG_MIGRATION_SCHEDULE migration)
            {
                _appMonitoringEventService = appMonitoringEventService;
                _migration = migration;
            }

            [Transaction]
            public void SubmitEvent(DocumentManagementMigrationEvent @event)
            {
                @event.CCID = @event.CCID ?? _migration.BS__EMS_COMPANY.CLIENTCOMPANYID;
                @event.CompanyId = (int)_migration.COMPANYID;
                @event.CompanyName = _migration.BS__EMS_COMPANY.COMPANYNAME;
                @event.MigrationScheduleId = (int)_migration.MIGMIGRATIONSCHEDULEID;
                _appMonitoringEventService.SubmitDocumentManagementMigrationEvent(@event).Wait();
            }

            [Transaction]
            public void SubmitEvents(List<(EMS_PARTICIPANT_DOCUMENT, List<DOCUMENT_PACKAGE>, bool)> results, long durationMs, bool success)
            {
                this.SubmitEventsAsync(results, durationMs, success).Wait();
            }

            [Trace]
            private Task SubmitEventsAsync(List<(EMS_PARTICIPANT_DOCUMENT, List<DOCUMENT_PACKAGE>, bool)> results, long durationMs, bool success)
            {
                List<Task> tasks = new List<Task>();
                tasks.Add(_appMonitoringEventService.SubmitDocumentManagementMigrationEvent(new DocumentManagementCompanyDataMigrationEvent()
                {
                    CCID = _migration.BS__EMS_COMPANY.CLIENTCOMPANYID,
                    CompanyId = (int)_migration.COMPANYID,
                    CompanyName = _migration.BS__EMS_COMPANY.COMPANYNAME,
                    DurationMs = durationMs,
                    MigrationScheduleId = (int)_migration.MIGMIGRATIONSCHEDULEID,
                    MigrationSuccess = success,
                    SourceDocumentCount = results.Count,
                }));

                foreach ((EMS_PARTICIPANT_DOCUMENT, List<DOCUMENT_PACKAGE>, bool) result in results)
                {
                    if (result.Item2 == null)
                    {
                        tasks.Add(_appMonitoringEventService.SubmitDocumentManagementDocumentMigrationEvent(new DocumentManagementDocumentMigrationEvent()
                        {
                            MigrationScheduleId = (int)_migration.MIGMIGRATIONSCHEDULEID,
                            DocId = (int)result.Item1.DOCID,
                            PackageType = null,
                            CCID = _migration.BS__EMS_COMPANY.CLIENTCOMPANYID,
                            CompanyId = (int)_migration.COMPANYID,
                            CompanyName = _migration.BS__EMS_COMPANY.COMPANYNAME,
                            Success = false,
                            DocNumber = $"{result.Item1.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{result.Item1.DOCNUMBER:00000000}",
                        }));
                        continue;
                    }

                    foreach (DOCUMENT_PACKAGE package in result.Item2 ?? new List<DOCUMENT_PACKAGE>())
                    {
                        tasks.Add(_appMonitoringEventService.SubmitDocumentManagementDocumentMigrationEvent(new DocumentManagementDocumentMigrationEvent()
                        {
                            MigrationScheduleId = (int)_migration.MIGMIGRATIONSCHEDULEID,
                            DocId = (int)result.Item1.DOCID,
                            PackageType = package.PackageType,
                            CCID = _migration.BS__EMS_COMPANY.CLIENTCOMPANYID,
                            CompanyId = (int)_migration.COMPANYID,
                            CompanyName = _migration.BS__EMS_COMPANY.COMPANYNAME,
                            Success = result.Item3,
                            DocNumber = $"{result.Item1.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{result.Item1.DOCNUMBER:00000000}",
                        }));
                    }
                }

                return Task.WhenAll(tasks.ToArray());
            }
        }
    }
}
