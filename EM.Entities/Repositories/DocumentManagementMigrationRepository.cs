using Certent.EM.Logging;
using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Migrations;
using EM.BusinessLogic.Services.Interfaces;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Migrations;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class DocumentManagementMigrationRepository : IDocumentManagementMigrationRepository
    {
        private const string _ems_participant_document_source_exercise = "exercise";
        private const string _ems_participant_document_source_security = "security";
        private const string _ems_participant_document_source_securitytype = "securitytype";
        private const string _ems_participant_document_source_securityissuecertificate = "securityissuecertificate";
        private const string _ems_participant_document_source_securitycertificate = "securitycertificate";
        private const string _seq_document_pkg_rcpt_link = "seq_document_pkg_rcpt_link";
        private const string _seq_document_package = "seq_document_package";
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
                            packages = this.ProcessDocument(document, documents);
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
                    this.SubmitEvents(migration, results, stopWatch.ElapsedMilliseconds, false);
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
                    this.SubmitEvents(migration, results, stopWatch.ElapsedMilliseconds, true);
                }
            }
        }

        [Trace]
        private void RemoveExistingPackages(DocumentManagementMigrationData documentManagementMigrationData, decimal companyId)
        {
            List<DOCUMENT_PACKAGE> packages = _migrationScheduleDal.GetMigratedPackages(companyId)
                .Include(p => p.DOCUMENT_PACKAGE_DOCUMENTS)
                .Include(p => p.DOCUMENT_ENVELOPES)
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
            _oracleContext.DOCUMENT_PACKAGES.RemoveRange(packages);
            _oracleContext.SaveChanges();
        }

        [Trace]
        private List<DOCUMENT_PACKAGE> ProcessDocument(EMS_PARTICIPANT_DOCUMENT document, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            _logger.LogInformation("Processing document");
            Document documentBo = _documentRepository.GetDocumentById((int)document.COMPANYID, (int)document.DOCID);
            MigrationPackageType migrationPackageType = this.GetMigrationPackageType(document, documentBo);
            _logger.LogInformation("Migration package type: {migrationPackageType}", migrationPackageType);

            return GetPackages().ToList();

            IEnumerable<DOCUMENT_PACKAGE> GetPackages()
            {
                if (this.Compare(migrationPackageType, MigrationPackageType.CertificateRepresentation))
                {
                    yield return this.ProcessDocumentAsCertificateRepresentation(document, documentBo, allDocuments);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.Distribution))
                {
                    yield return this.ProcessDocumentAsDistribution(document, documentBo);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.ExerciseAgreement))
                {
                    yield return this.ProcessDocumentAsExerciseAgreement(document, documentBo);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.GrantAcceptance))
                {
                    yield return this.ProcessDocumentAsGrantAcceptance(document, documentBo);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.SeedCapitalAcceptance))
                {
                    yield return this.ProcessDocumentAsSeedCapitalAcceptance(document, documentBo);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.Signature))
                {
                    yield return this.ProcessDocumentAsSignature(document, documentBo);
                }
                else if (this.Compare(migrationPackageType, MigrationPackageType.StandAlone))
                {
                    yield return this.ProcessDocumentAsStandAlone(document, documentBo);
                }
                else
                {
                    _logger.LogError("Document was not mappable to a package type");
                    throw new Exception($"Document {document.DOCID} was not mappable to a package type");
                }
            }
        }

        [Trace]
        private MigrationPackageType GetMigrationPackageType(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            return GetTypes(document, documentBo).DefaultIfEmpty(MigrationPackageType.Unknown).Aggregate((mpt1, mpt2) => mpt1 & mpt2);

            IEnumerable<MigrationPackageType> GetTypes(EMS_PARTICIPANT_DOCUMENT d, Document bo)
            {
                if (this.IsCertificateRepresentationDocument(d, documentBo))
                {
                    yield return MigrationPackageType.CertificateRepresentation;
                }
                if (this.IsDistributionDocument(document, documentBo))
                {
                    yield return MigrationPackageType.Distribution;
                }
                if (this.IsExerciseAgreementDocument(document, documentBo))
                {
                    yield return MigrationPackageType.ExerciseAgreement;
                }
                if (this.IsGrantAcceptanceDocument(document, documentBo))
                {
                    yield return MigrationPackageType.GrantAcceptance;
                }
                if (this.IsSeedCapitalAcceptanceDocument(document, documentBo))
                {
                    yield return MigrationPackageType.SeedCapitalAcceptance;
                }
                if (this.IsSignatureDocument(document, documentBo))
                {
                    yield return MigrationPackageType.Signature;
                }
                if (this.IsStandAloneDocument(document, documentBo))
                {
                    yield return MigrationPackageType.StandAlone;
                }
            }
        }

        [Trace]
        private bool IsCertificateRepresentationDocument(EMS_PARTICIPANT_DOCUMENT d, Document documentBo)
        {
            // At least one link
            return documentBo.Links.Any() &&
                // and link is only to security
                (documentBo.Links.All(l =>
                    l.Type.ToLower() == _ems_participant_document_source_security ||
                    l.Type.ToLower() == _ems_participant_document_source_securityissuecertificate) ||
                // Or link is only to security issue
                documentBo.Links.All(l =>
                    l.Type.ToLower() == _ems_participant_document_source_securitytype ||
                    l.Type.ToLower() == _ems_participant_document_source_securitycertificate)
                );
        }

        [Trace]
        private bool IsDistributionDocument(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var trueCases =
                (new[] { documentBo.Links.Where(x => x.Type == DocumentLinkType.Plan).Count() >= 1,
                documentBo.Links.Where(x => x.Type == DocumentLinkType.EquityHolder).Count() > 1,
                documentBo.Links.Where(x => x.Type == DocumentLinkType.Grant).Count() > 1,
                documentBo.Links.Where(x => x.Type == DocumentLinkType.RsAward).Count() > 1,
                documentBo.Links.Where(x => x.Type == DocumentLinkType.Excercise).Count() > 1,
                documentBo.Links.Where(x => x.Type == DocumentLinkType.GrantPackageCode).Count() == 1 })
                .Where(x => x == true);

            if (trueCases.Count() == 1)
            {
                return true;
            }
            if (document.PUBLICFLAG == "Y" && trueCases.Count() == 0)
            {
                return true;
            }

            return false;
        }

        [Trace]
        private bool IsExerciseAgreementDocument(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            return false;
        }

        [Trace]
        private bool IsGrantAcceptanceDocument(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            return false;
        }

        [Trace]
        private bool IsSeedCapitalAcceptanceDocument(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            return false;
        }

        [Trace]
        private bool IsSignatureDocument(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            return false;
        }

        [Trace]
        private bool IsStandAloneDocument(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            // 1 link and it's only to an equity holder, grant, award, or exercise
            if (document.EMS_PARTICIPANT_DOCUMENT_LINK.Count != 1)
            {
                return false;
            }

            EMS_PARTICIPANT_DOCUMENT_LINK link = document.EMS_PARTICIPANT_DOCUMENT_LINK.First();
            if (new List<decimal?>()
            {
                    link.EQUITYHOLDERID,
                    link.GRANTID,
                    link.RSAWARDID,
                    link.EXERCISEPACKAGECODEID,
                    link.GRANTPACKAGECODEID,
                    link.PLANID,
                    link.SOURCEID,

            }.Count(d => d.HasValue) != 1)
            {
                return false;
            }

            if (link.EQUITYHOLDERID.HasValue ||
                link.GRANTID.HasValue ||
                link.RSAWARDID.HasValue ||
                (link.SOURCEID.HasValue && link.SOURCETYPE.ToLower() == _ems_participant_document_source_exercise))
            {
                return true;
            }

            return false;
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
        private DOCUMENT_PACKAGE ProcessDocumentAsCertificateRepresentation(EMS_PARTICIPANT_DOCUMENT document, Document documentBo, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            RecipientDynamicType? recipientDynamicType = null;
            List<DOCUMENT_PKG_RCPT_LINK> links = new List<DOCUMENT_PKG_RCPT_LINK>();
            if (documentBo.Links.All(l => l.Type.ToLower() == _ems_participant_document_source_securitytype || l.Type.ToLower() == _ems_participant_document_source_securitycertificate))
            {
                recipientDynamicType = RecipientDynamicType.LinkedSecurities;
                links.AddRange(documentBo.Links.Select(l => new DocumentPackageRecipientLinkSecurity()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    SECURITYID = l.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                }));
            }
            else if (documentBo.Links.All(l => l.Type.ToLower() == _ems_participant_document_source_security || l.Type.ToLower() == _ems_participant_document_source_securityissuecertificate))
            {
                recipientDynamicType = RecipientDynamicType.LinkedSecurityIssues;
                links.AddRange(documentBo.Links.Select(l => new DocumentPackageRecipientLinkSecurityIssue()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    SECURITYISSUEID = l.Id,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                }));
            }

            return new DocumentPackageCertificateRepresentation()
            {
                NAME = this.GetPackageNameFromDocument(document, allDocuments),
                COMPANYID = document.COMPANYID,
                DESCRIPTION = document.DESCR,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = documentBo.EffectiveDate,
                ISDELETED = null,
                DOCUMENT_ENVELOPES = new List<DOCUMENT_ENVELOPE>(),
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessDocumentAsDistribution(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)

        {
            if (document.PUBLICFLAG == "Y")
            {
                return ProcessAsDistributionWithPublicFlag(document, documentBo);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.EquityHolder).Count() > 1)
            {
                return ProcessAsDistributionWithEquityHolders(document, documentBo);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.Grant).Count() > 1)
            {
                return ProcessAsDistributionWithGrants(document, documentBo);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.RsAward).Count() > 1)
            {
                return ProcessAsDistributionWithRsAwards(document, documentBo);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.GrantPackageCode).Count() == 1)
            {
                return ProcessAsDistributionWithGrantPackageCode(document, documentBo);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.Plan).Count() >= 1)
            {
                return ProcessAsDistributionWithPlans(document, documentBo);
            }
            else if (documentBo.Links.Where(x => x.Type == DocumentLinkType.Excercise).Count() > 1)
            {
                return ProcessAsDistributionWithExercise(document, documentBo);
            }
            else
            {
                _logger.LogError("Document was not mappable to Distribution package type");
                throw new Exception($"Document {document.DOCID} was not mappable to Distribution package type");
            }
        }

        private DOCUMENT_PACKAGE ProcessAsDistributionWithPublicFlag(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                PUBLICTOPARTICIPANTPORTAL = "Y",
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessAsDistributionWithEquityHolders(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in document.EMS_PARTICIPANT_DOCUMENT_LINK)
            {
                if (docLink.EQUITYHOLDERID.HasValue)
                {
                    link = new DocumentPackageRecipientLinkEquityHolder()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        EQUITYHOLDERID = docLink.EQUITYHOLDERID.Value,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessAsDistributionWithGrants(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in document.EMS_PARTICIPANT_DOCUMENT_LINK)
            {
                if (docLink.GRANTID.HasValue)
                {
                    link = new DocumentPackageRecipientLinkStockOption()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        GRANTID = docLink.GRANTID.Value,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessAsDistributionWithRsAwards(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in document.EMS_PARTICIPANT_DOCUMENT_LINK)
            {
                if (docLink.RSAWARDID.HasValue)
                {
                    link = new DocumentPackageRecipientLinkRsAward()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        RSAWARDID = docLink.RSAWARDID.Value,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessAsDistributionWithPlans(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in document.EMS_PARTICIPANT_DOCUMENT_LINK)
            {
                if (docLink.PLANID.HasValue)
                {
                    link = new DocumentPackageRecipientLinkPlan()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        STOCKOPTIONPLANID = docLink.PLANID.Value,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessAsDistributionWithGrantPackageCode(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in document.EMS_PARTICIPANT_DOCUMENT_LINK)
            {
                if (docLink.GRANTPACKAGECODEID.HasValue)
                {
                    link = new DocumentPackageRecipientLinkGrantPackageCode()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        GRANTPACKAGECODEID = docLink.GRANTPACKAGECODEID.Value,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessAsDistributionWithExercise(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            var docLinks = new List<DOCUMENT_PKG_RCPT_LINK>();
            DOCUMENT_PKG_RCPT_LINK link = null;

            foreach (var docLink in document.EMS_PARTICIPANT_DOCUMENT_LINK)
            {
                if (docLink.SOURCEID.HasValue && docLink.SOURCETYPE.ToLower() == _ems_participant_document_source_exercise)
                {
                    link = new DocumentPackageRecipientLinkExercise()
                    {
                        DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                        EXERCISEID = docLink.SOURCEID.Value,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = 0,
                    };
                    docLinks.Add(link);
                }
            }

            //TODO: (Change document name to use GetDocumentName function. Does it need to change signatures?)
            return new DocumentPackageDistribution()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = document.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX + document.DOCNUMBER,
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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
        private DOCUMENT_PACKAGE ProcessDocumentAsExerciseAgreement(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private DOCUMENT_PACKAGE ProcessDocumentAsGrantAcceptance(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private DOCUMENT_PACKAGE ProcessDocumentAsSeedCapitalAcceptance(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private DOCUMENT_PACKAGE ProcessDocumentAsSignature(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private DOCUMENT_PACKAGE ProcessDocumentAsStandAlone(EMS_PARTICIPANT_DOCUMENT document, Document documentBo)
        {
            RecipientDynamicType recipientDynamicType = default;
            DOCUMENT_PKG_RCPT_LINK link = null;
            var docLink = document.EMS_PARTICIPANT_DOCUMENT_LINK.FirstOrDefault();

            if (docLink.EQUITYHOLDERID.HasValue)
            {
                recipientDynamicType = RecipientDynamicType.LinkedEquityHolders;
                link = new DocumentPackageRecipientLinkEquityHolder()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    EQUITYHOLDERID = docLink.EQUITYHOLDERID.Value,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else if (docLink.GRANTID.HasValue)
            {
                recipientDynamicType = RecipientDynamicType.LinkedGrants;
                link = new DocumentPackageRecipientLinkStockOption()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    GRANTID = docLink.GRANTID.Value,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else if (docLink.RSAWARDID.HasValue)
            {
                recipientDynamicType = RecipientDynamicType.LinkedGrants;
                link = new DocumentPackageRecipientLinkRsAward()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    RSAWARDID = docLink.RSAWARDID.Value,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else if (docLink.SOURCEID.HasValue && docLink.SOURCETYPE.ToLower() == _ems_participant_document_source_exercise)
            {
                recipientDynamicType = RecipientDynamicType.LinkedTransactions;
                link = new DocumentPackageRecipientLinkExercise()
                {
                    DOCUMENTPKGRCPTLINKID = _oracleContext.GetSequence(_seq_document_pkg_rcpt_link).GetNextVal(),
                    EXERCISEID = docLink.SOURCEID.Value,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = 0,
                };
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid link type for Stand Alone package");
            }

            return new DocumentPackageStandAlone()
            {
                COMPANYID = document.COMPANYID,
                DESCRIPTION = null,
                DOCUMENTPACKAGEID = _oracleContext.GetSequence(_seq_document_package).GetNextVal(),
                EFFECTIVEDATE = DateTimeOffset.Now,
                ISDELETED = null,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = 0,
                NAME = "Stand Alone",
                DOCUMENT_PACKAGE_DOCUMENTS = new List<DOCUMENT_PACKAGE_DOCUMENT>()
                {
                    new DOCUMENT_PACKAGE_DOCUMENT()
                    {
                        DOCID = document.DOCID,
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

        private void SubmitEvents(MIG_MIGRATION_SCHEDULE migration, List<(EMS_PARTICIPANT_DOCUMENT, List<DOCUMENT_PACKAGE>, bool)> results, long durationMs, bool success)
        {
            _appMonitoringEventService.SubmitDocumentManagementMigrationEvent(new DocumentManagementMigrationEvent()
            {
                CCID = migration.BS__EMS_COMPANY.CLIENTCOMPANYID,
                CompanyId = (int)migration.COMPANYID,
                CompanyName = migration.BS__EMS_COMPANY.COMPANYNAME,
                DurationMs = durationMs,
                MigrationScheduleId = (int)migration.MIGMIGRATIONSCHEDULEID,
                MigrationSuccess = success,
                SourceDocumentCount = results.Count,
            });

            foreach ((EMS_PARTICIPANT_DOCUMENT, List<DOCUMENT_PACKAGE>, bool) result in results)
            {
                if (result.Item2 == null)
                {
                    _appMonitoringEventService.SubmitDocumentManagementDocumentMigrationEvent(new DocumentManagementDocumentMigrationEvent()
                    {
                        MigrationScheduleId = (int)migration.MIGMIGRATIONSCHEDULEID,
                        DocId = (int)result.Item1.DOCID,
                        PackageType = null,
                        CCID = migration.BS__EMS_COMPANY.CLIENTCOMPANYID,
                        CompanyId = (int)migration.COMPANYID,
                        CompanyName = migration.BS__EMS_COMPANY.COMPANYNAME,
                        Success = false,
                        DocNumber = $"{result.Item1.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{result.Item1.DOCNUMBER:00000000}",
                    });
                    continue;
                }

                foreach (DOCUMENT_PACKAGE package in result.Item2 ?? new List<DOCUMENT_PACKAGE>())
                {
                    _appMonitoringEventService.SubmitDocumentManagementDocumentMigrationEvent(new DocumentManagementDocumentMigrationEvent()
                    {
                        MigrationScheduleId = (int)migration.MIGMIGRATIONSCHEDULEID,
                        DocId = (int)result.Item1.DOCID,
                        PackageType = package.PackageType,
                        CCID = migration.BS__EMS_COMPANY.CLIENTCOMPANYID,
                        CompanyId = (int)migration.COMPANYID,
                        CompanyName = migration.BS__EMS_COMPANY.COMPANYNAME,
                        Success = result.Item3,
                        DocNumber = $"{result.Item1.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX}{result.Item1.DOCNUMBER:00000000}",
                    });
                }
            }
        }

        private string GetPackageNameFromDocument(EMS_PARTICIPANT_DOCUMENT document, List<EMS_PARTICIPANT_DOCUMENT> allDocuments)
        {
            string docName = document.DOCTITLE;
            decimal companyId = document.COMPANYID;
            if (allDocuments.Where(d => d.DOCID != document.DOCID).Any(d => d.DOCTITLE == document.DOCTITLE) ||
                _oracleContext.DOCUMENT_PACKAGES.Any(p => p.COMPANYID == companyId && p.NAME == docName && p.ISDELETED != "Y"))
            {
                return $"{document.DOCTITLE}{document.DOCNUMBER: 00000000}";
            }
            else
            {
                return document.DOCTITLE;
            }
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

        internal class DocumentLinkType
        {
            public const string EquityHolder = "equityholder";
            public const string Plan = "plan";
            public const string RsAward = "rsaward";
            public const string Grant = "grant";
            public const string Excercise = "exercise";
            public const string GrantPackageCode = "grantpackage";
        }


    }
}
