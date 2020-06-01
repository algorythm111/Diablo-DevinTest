using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.Entities.Documents;
using EM.Entities.Documents.Enums;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories
{
    public class DocumentManagementRepository : SessionInfoRepository, IDocumentManagementRepository
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly LookUpCategoryTranslator _lookUpCategoryTranslator;
        private readonly LazyEnumLookup<DocumentPackageType> _packageTypeEnum = new LazyEnumLookup<DocumentPackageType>();
        private readonly LazyEnumLookup<PackageStatus> _packageStatusEnum = new LazyEnumLookup<PackageStatus>();
        private readonly LazyEnumLookup<DocumentRecipientDynamicType> _documentRecipientDynamicTypeEnum = new LazyEnumLookup<DocumentRecipientDynamicType>();
        private readonly LazyEnumNameLookup<DocumentPackageType> _packageTypeName = new LazyEnumNameLookup<DocumentPackageType>();
        private readonly LazyEnumNameLookup<PackageStatus> _packageStatusName = new LazyEnumNameLookup<PackageStatus>();
        private readonly LazyEnumNameLookup<DocumentRecipientDynamicType> _documentRecipientDynamicTypeName = new LazyEnumNameLookup<DocumentRecipientDynamicType>();

        public DocumentManagementRepository(IOracleContext databaseContext, LookUpCategoryTranslator lookUpCategoryTranslator) : base(databaseContext)
        {
            _lookUpCategoryTranslator = lookUpCategoryTranslator;
        }

        #region link
        public decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkEquityHolder()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                EQUITYHOLDERID = link.EquityHolderId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkExercise()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                EXERCISEID = link.ExerciseId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkGrantPackageCode()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                GRANTPACKAGECODEID = link.GrantPackageCodeId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkPlan()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                STOCKOPTIONPLANID = link.StockOptionPlanId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkRsAward()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                RSAWARDID = link.RsAwardId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkSecurity()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                SECURITYID = link.SecurityId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkSecurityIssue()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                SECURITYISSUEID = link.SecurityIssueId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkSeedCapitalIssue()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                SEEDCAPITALISSUANCEID = link.SeedCapitalIssuanceId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkStockOption()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                GRANTID = link.GrantId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }
        #endregion

        #region package
        public decimal AddNewPackage(DistributionPackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.Database.SqlQuery<decimal>("select seq_document_package.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageDistribution()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
                EFFECTIVEDATE = package.EffectiveDate,
                PUBLICTOPARTICIPANTPORTAL = package.PublicToParticipantPortal ? "Y" : "N"
            });

            return package.Id.Value;
        }

        public decimal AddNewPackage(ExerciseAcceptancePackage package, decimal? exercisePackageCodeId, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.Database.SqlQuery<decimal>("select seq_document_package.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageExerciseAcceptance()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                EXERCISEPACKAGECODEID = exercisePackageCodeId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
            });

            return package.Id.Value;
        }

        public decimal AddNewPackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.Database.SqlQuery<decimal>("select seq_document_package.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageGrantAcceptance()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                GRANTPACKAGECODEID = grantPackageCodeId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
            });

            return package.Id.Value;
        }

        public decimal AddNewPackage(SecurityCertificatePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.Database.SqlQuery<decimal>("select seq_document_package.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageSecurityCertificate()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
            });

            return package.Id.Value;
        }

        public decimal AddNewPackage(SeedCapitalAcceptancePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.Database.SqlQuery<decimal>("select seq_document_package.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageSeedCapitalAcceptance()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
            });

            return package.Id.Value;
        }

        public decimal AddNewPackage(SignaturePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.Database.SqlQuery<decimal>("select seq_document_package.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageSignature()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
            });

            return package.Id.Value;
        }
        #endregion

        public decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId)
        {
            decimal categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
            this.AddNewParticipantDocument(document, userId, companyId, categoryId);
            return context.DOCUMENT_PACKAGE_DOCUMENTS.Add(new DOCUMENT_PACKAGE_DOCUMENT()
            {
                DOCUMENTPACKAGEID = packageId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                DOCID = document.DocId.Value,
                ORDINAL = document.Ordinal
            }).DOCID;
        }

        #region recipient
        public decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.Database.SqlQuery<decimal>("select seq_document_package_recipient.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientCompanyContact()
            {
                COMPANYCONTACTID = recipient.CompanyContactId,
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                DocumentRecipientAuth = recipient.Authentication.Convert<DocumentRecipientAuth>(),
                DocumentRecipientRole = recipient.Role.Convert<DocumentRecipientRole>(),
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                ORDINAL = recipient.Ordinal
            });
            return recipient.Id.Value;
        }

        public decimal AddNewRecipient(DistributionGroupRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.Database.SqlQuery<decimal>("select seq_document_package_recipient.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientDistributionGroup()
            {
                DISTRIBUTIONGROUPID = recipient.DistributionGroupId,
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                DocumentRecipientAuth = recipient.Authentication.Convert<DocumentRecipientAuth>(),
                DocumentRecipientRole = recipient.Role.Convert<DocumentRecipientRole>(),
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                ORDINAL = recipient.Ordinal
            });
            return recipient.Id.Value;
        }

        public decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.Database.SqlQuery<decimal>("select seq_document_package_recipient.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientDynamic()
            {
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                DocumentRecipientAuth = recipient.Authentication.Convert<DocumentRecipientAuth>(),
                DocumentRecipientDynamicType = recipient.DynamicType.Convert<DocumentRecipientDynamicType>(),
                DocumentRecipientRole = recipient.Role.Convert<DocumentRecipientRole>(),
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                ORDINAL = recipient.Ordinal
            });
            return recipient.Id.Value;
        }

        public decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.Database.SqlQuery<decimal>("select seq_document_package_recipient.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientEquityHolder()
            {
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                DocumentRecipientAuth = recipient.Authentication.Convert<DocumentRecipientAuth>(),
                DocumentRecipientRole = recipient.Role.Convert<DocumentRecipientRole>(),
                EQUITYHOLDERID = recipient.EquityHolderId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                ORDINAL = recipient.Ordinal
            });
            return recipient.Id.Value;
        }
        #endregion

        public decimal? GetExercisePackageCodeId(decimal companyId, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var lookUpCategoryId = _lookUpCategoryTranslator.translateLookUpCategory(LookupCategory.ExercisePackageCode);
            return context.BS__LOOKUP_VALUES
                .Where(x => x.COMPANYID == companyId
                    && x.LOOKUPCATEGORYID == lookUpCategoryId
                    && x.VALUE != null
                    && x.VALUE.ToUpper() == value.ToUpper())
                .FirstOrDefault()?.LOOKUPID;
        }

        public decimal? GetGrantPackageCodeId(decimal companyId, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var lookUpCategoryId = _lookUpCategoryTranslator.translateLookUpCategory(LookupCategory.GrantPackageCode);
            return context.BS__LOOKUP_VALUES
                .Where(x => x.COMPANYID == companyId
                    && x.LOOKUPCATEGORYID == lookUpCategoryId
                    && x.VALUE != null
                    && x.VALUE.ToUpper() == value.ToUpper())
                .FirstOrDefault()?.LOOKUPID;
        }

        public IEnumerable<string> GetOtherPackageNames(decimal id, decimal companyId)
        {
            return context.DOCUMENT_PACKAGES.Where(x => x.COMPANYID == companyId && x.DOCUMENTPACKAGEID != id).Select(x => x.NAME).AsEnumerable();
        }

        public IEnumerable<string> GetPackageNames(decimal companyId)
        {
            return context.DOCUMENT_PACKAGES.Where(x => x.COMPANYID == companyId).Select(x => x.NAME).AsEnumerable();
        }

        public bool PackageExists(decimal id, decimal companyId)
        {
            return context.DOCUMENT_PACKAGES.Any(x => x.DOCUMENTPACKAGEID == id);
        }

        public ISaveResult SaveTransaction(Func<List<decimal>> work)
        {
            var result = new SaveResult();

            using (DbContextTransaction trans = context.Database.BeginTransaction())
            {
                try
                {
                    List<decimal> ids = work().ToList();
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.AddRange(ids.Select(id => (int)id));
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _log.Error("Save transaction failed", ex);
                    result.Errors.Add("Error during save operation");
                }
            }
            return result;
        }


        /// <summary>
        /// Not fully fleshed out functionality. Quick and dirty for adding envelope for testing GetPackages
        /// </summary>
        /// <param name="envelope"></param>
        /// <param name="packageId"></param>
        /// <returns></returns>
        public decimal AddNewEnvelope(Envelope envelope, decimal packageId)
        {
            return this.context.DOCUMENT_ENVELOPES.Add(new DOCUMENT_ENVELOPE()
            {
                CREATED = DateTime.Now,
                DOCUMENTENVELOPEID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope.nextval from dual").First(),
                DocumentEnvelopeStatus = envelope.Status.Convert<DocumentEnvelopeStatus>(),
                EXTERNALID = envelope.ExternalId,
                DOCUMENTPACKAGEID = packageId,
                STATUSLASTMODDATETIME = DateTime.Now
            }).DOCUMENTENVELOPEID;
        }

        public decimal AddNewEnvelopeDocument(EnvelopeDocument document, decimal envelopeId)
        {
            return this.context.DOCUMENT_ENVELOPE_DOCUMENTS.Add(new DOCUMENT_ENVELOPE_DOCUMENT()
            {
                DOCUMENTENVELOPEDOCUMENTID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope_document.nextval from dual").First(),
                DOCID = document.DocumentId,
                DOCUMENTENVELOPEID = envelopeId,
                EXTERNALID = document.ExternalId,
                ORDINAL = document.Ordinal
            }).DOCUMENTENVELOPEDOCUMENTID;
        }

        #region private
        private void AddNewParticipantDocument(Document document, decimal userId, decimal companyId, decimal categoryId, bool isPublic = false)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            var entity = new EMS_PARTICIPANT_DOCUMENT();
            document.DocId = context.Database.SqlQuery<decimal>("select seq_ems_participant_docs.nextval from dual").FirstOrDefault();
            var counter = GetParticipantDocumentCounter(companyId);
            entity.DOCID = document.DocId.Value;
            entity.DOCNUMBER = counter.NEXTNUMBER;
            entity.COMPANYID = companyId;
            entity.DELETEDFLAG = "N";
            counter.NEXTNUMBER += 1;
            entity.DOCTITLE = document.Name;
            entity.CATEGORYID = categoryId;
            entity.DESCR = document.Description;
            entity.FILENAME = document.FileName;
            if (!string.IsNullOrEmpty(document.ContentType))
            {
                entity.CONTENTTYPE = document.ContentType;
            }
            if (document.ContentLength > 0)
            {
                entity.FILESIZE = document.ContentLength;
            }
            entity.MERGETYPEDOCUMENT = document.UseMergeTags ? "Y" : "N";
            entity.ISRESTRICTED = "N";
            entity.ACCEPTANCEREQUIRED = "N";
            entity.ASOFDATE = DateTime.Now;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.PUBLICFLAG = isPublic ? "Y" : "N";

            if (document.Data != null)
            {
                var documentFile = new EMS_PARTICIPANT_DOCUMENT_FILE();
                documentFile.DOCID = entity.DOCID;
                documentFile.COMPANYID = companyId;
                documentFile.DOCUMENT = document.Data;
                context.EMS_PARTICIPANT_DOCUMENT_FILES.Add(documentFile);
            }
            context.EMS_PARTICIPANT_DOCUMENTS.Add(entity);
        }

        private EMS_PARTICIPANT_DOCUMENT_CNTR GetParticipantDocumentCounter(decimal companyId)
        {
            var entity = context.EMS_PARTICIPANT_DOCUMENT_CNTR.FirstOrDefault(x => x.COMPANYID == companyId);
            if (entity != null) return entity;
            entity = new EMS_PARTICIPANT_DOCUMENT_CNTR();
            entity.COMPANYID = companyId;
            entity.NEXTNUMBER = 1;
            entity.LASTMODUSERID = 0;
            context.EMS_PARTICIPANT_DOCUMENT_CNTR.Add(entity);
            return entity;
        }

        public (int totalData, List<PackageDTO> packages) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto)
        {
            var preReleaseStatus = new List<DocumentEnvelopeStatus>() { DocumentEnvelopeStatus.Processing, DocumentEnvelopeStatus.Voided };
            var packageQuery = this.context.DOCUMENT_PACKAGES.Where(p => p.COMPANYID == companyId);
            var distribution = packageQuery.OfType<DocumentPackageDistribution>()
                .Select(p => new
                {
                    Status = p.EFFECTIVEDATE > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released,
                    PackageType = DocumentPackageType.Distribution,
                    Package = (DOCUMENT_PACKAGE)p,
                });
            var exercise = packageQuery.OfType<DocumentPackageExerciseAcceptance>()
                .Select(p => new
                {
                    Status = p.DOCUMENT_ENVELOPES.Any(e => !preReleaseStatus.Contains(e.DocumentEnvelopeStatus)) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    PackageType = DocumentPackageType.ExerciseAcceptance,
                    Package = (DOCUMENT_PACKAGE)p,
                });
            var grant = packageQuery.OfType<DocumentPackageGrantAcceptance>()
                .Select(p => new
                {
                    Status = p.DOCUMENT_ENVELOPES.Any(e => !preReleaseStatus.Contains(e.DocumentEnvelopeStatus)) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    PackageType = DocumentPackageType.GrantAcceptance,
                    Package = (DOCUMENT_PACKAGE)p,
                });
            var securityCertificate = packageQuery.OfType<DocumentPackageSecurityCertificate>()
                .Select(p => new
                {
                    Status = p.DOCUMENT_ENVELOPES.Any(e => !preReleaseStatus.Contains(e.DocumentEnvelopeStatus)) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    PackageType = DocumentPackageType.SecurityCertificate,
                    Package = (DOCUMENT_PACKAGE)p,
                });
            var seedCapital = packageQuery.OfType<DocumentPackageSeedCapitalAcceptance>()
                .Select(p => new
                {
                    Status = p.DOCUMENT_ENVELOPES.Any(e => !preReleaseStatus.Contains(e.DocumentEnvelopeStatus)) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    PackageType = DocumentPackageType.SeedCapitalAcceptance,
                    Package = (DOCUMENT_PACKAGE)p,
                });
            var signature = packageQuery.OfType<DocumentPackageSignature>()
                .Select(p => new
                {
                    Status = p.DOCUMENT_ENVELOPES.Any(e => !preReleaseStatus.Contains(e.DocumentEnvelopeStatus)) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    PackageType = DocumentPackageType.Signature,
                    Package = (DOCUMENT_PACKAGE)p,
                });

            var query = distribution.Union(exercise).Union(grant).Union(securityCertificate).Union(seedCapital).Union(signature)
                .Select(p => new
                {
                    Package = p.Package,
                    TemplateDocs = p.Package.DOCUMENT_PACKAGE_DOCUMENTS.Count(),
                    Status = p.Status,
                    LinkType = p.Package.DOCUMENT_PACKAGE_RECIPIENTS
                        .OfType<DocumentPackageRecipientDynamic>()
                        .Any() ? p.Package.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().FirstOrDefault().DocumentRecipientDynamicType :
                            (DocumentRecipientDynamicType?)null,
                    TotalCompleted = p.Package.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Completed),
                    TotalReleased = p.Package.DOCUMENT_ENVELOPES.Count(e => !preReleaseStatus.Contains(e.DocumentEnvelopeStatus)),
                    TotalErrors = p.Package.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Error),
                    PackageType = p.PackageType
                });

            if (filter.TryGetValue("name", out List<string> names) && names.Any())
            {
                string name = names.First().ToUpper();
                query = query.Where(q => q.Package.NAME.ToUpper().Contains(name));
            }
            if (filter.TryGetValue("packageType", out List<string> packageTypes) && packageTypes.Any())
            {
                var types = packageTypes.Select(p => _packageTypeEnum.Value[p.ToUpper()]).ToList();
                query = query.Where(q => types.Contains(q.PackageType));
            }
            if (filter.TryGetValue("templateDocumentCounts", out List<string> counts) && counts.Any())
            {
                int docCount = int.Parse(counts.First());
                query = query.Where(q => q.TemplateDocs == docCount);
            }
            if (filter.TryGetValue("status", out List<string> packageStatuses) && packageStatuses.Any())
            {
                var status = packageStatuses.Select(p => _packageStatusEnum.Value[p.ToUpper()]).ToList();
                query = query.Where(q => status.Contains(q.Status));
            }
            if (filter.TryGetValue("totalCompleted", out List<string> completedCounts) && completedCounts.Any())
            {
                int completedCount = int.Parse(completedCounts.First());
                query = query.Where(q => q.TotalCompleted == completedCount);
            }
            if (filter.TryGetValue("totalReleased", out List<string> releasedCounts) && releasedCounts.Any())
            {
                int releasedCount = int.Parse(releasedCounts.First());
                query = query.Where(q => q.TotalReleased == releasedCount);
            }
            if (filter.TryGetValue("totalErrors", out List<string> errorCounts) && errorCounts.Any())
            {
                int errorCount = int.Parse(errorCounts.First());
                query = query.Where(q => q.TotalErrors == errorCount);
            }
            if (filter.TryGetValue("linkedType", out List<string> linkTypes) && linkTypes.Any())
            {
                var types = linkTypes.Select(l => _documentRecipientDynamicTypeEnum.Value[l.ToUpper()]).ToList();
                query = query.Where(q => q.LinkType != null && types.Contains(q.LinkType.Value));
            }

            if (sortDto.SortColumn == nameof(PackageDTO.LinkedType).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.LinkType) : query.OrderBy(q => q.LinkType);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.Name).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.Package.NAME) : query.OrderBy(q => q.Package.NAME);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.PackageType).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.PackageType) : query.OrderBy(q => q.PackageType);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.Status).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.Status) : query.OrderBy(q => q.Status);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TemplateDocumentCounts).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.TemplateDocs) : query.OrderBy(q => q.TemplateDocs);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TotalCompleted).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.TotalCompleted) : query.OrderBy(q => q.TotalCompleted);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TotalErrors).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.TotalErrors) : query.OrderBy(q => q.TotalErrors);
            }
            else if (sortDto.SortColumn == nameof(PackageDTO.TotalReleased).FormatCamelCase())
            {
                query = sortDto.SortDescending ? query.OrderByDescending(q => q.TotalReleased) : query.OrderBy(q => q.TotalReleased);
            }
            else
            {
                query = query.OrderBy(q => q.Package.DOCUMENTPACKAGEID);
            }

            int count = query.Count();
            var qData = query.Skip(pageSize * (page - 1)).Take(pageSize)
                .ToList();
            var data = qData
                .Select(p => this.GetDTO(p.Package, p.LinkType, p.Status, p.TemplateDocs, p.TotalCompleted, p.TotalReleased, p.TotalErrors))
                .ToList();
            return (count, data);
        }

        private PackageDTO GetDTO(DOCUMENT_PACKAGE p, DocumentRecipientDynamicType? linkType, PackageStatus status, int templateDocs, int totalCompleted, int totalReleased, int totalErrors)
        {
            return new PackageDTO()
            {
                Description = p.DESCRIPTION,
                Id = p.DOCUMENTPACKAGEID,
                LastModDateTime = p.LASTMODDATETIME,
                LastModUserId = (int)p.LASTMODUSERID,
                LinkedType = linkType.HasValue ? _documentRecipientDynamicTypeName.Value[linkType.Value] : null,
                Name = p.NAME,
                Status = _packageStatusName.Value[status],
                TotalCompleted = totalCompleted,
                TotalReleased = totalReleased,
                PackageType = _packageTypeName.Value[p.DocumentPackageType],
                TemplateDocumentCounts = templateDocs,
                TotalErrors = totalErrors
            };
        }

        public decimal AddNewEnvelope(int packageId, EnvelopeStatus completed)
        {
            return this.context.DOCUMENT_ENVELOPES.Add(new DOCUMENT_ENVELOPE()
            {
                CREATED = DateTime.Now,
                DOCUMENTENVELOPEID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope.nextval from dual").First(),
                DOCUMENTPACKAGEID = packageId,
                DocumentEnvelopeStatus = completed.Convert<DocumentEnvelopeStatus>(),
                EXTERNALID = $"ext id {Guid.NewGuid()}",
                STATUSLASTMODDATETIME = DateTime.Now
            }).DOCUMENTENVELOPEID;
        }

        public (int totalData, List<T> packages) GetPackages<T>(int companyId, int pageSize, int page,
            Expression<Func<DistributionPackageQuery, T>> distSelector,
            Expression<Func<DocumentPackageQuery, T>> exerciseSelector,
            Expression<Func<DocumentPackageQuery, T>> grantSelector,
            Expression<Func<DocumentPackageQuery, T>> securityCertificateSelector,
            Expression<Func<DocumentPackageQuery, T>> seedCapitalSelector,
            Expression<Func<DocumentPackageQuery, T>> signatureSelector,
            List<Expression<Func<T, bool>>> filters,
            Func<IQueryable<T>, IQueryable<T>> sorter,
            bool sortDescending)
            where T : QueryResult
        {
            var companyPackages = this.context.DOCUMENT_PACKAGES
                .Where(p => p.COMPANYID == companyId)
                .OrderBy(p => p.DOCUMENTPACKAGEID);

            // Query to get distribution packages
            var distPackages = companyPackages.OfType<DocumentPackageDistribution>()
                .Select(d => new DistributionPackageQuery()
                {
                    Description = d.DESCRIPTION,
                    EffectiveDate = d.EFFECTIVEDATE,
                    Id = d.DOCUMENTPACKAGEID,
                    LastModDateTime = d.LASTMODDATETIME,
                    LastModUserId = (int)d.LASTMODUSERID,
                    Name = d.NAME,
                    DynamicRecipients = d.DOCUMENT_PACKAGE_RECIPIENTS
                        .OfType<DocumentPackageRecipientDynamic>()
                        .Select(r => new DynamicRecipientQuery() { DynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType })
                        .AsQueryable(),
                    TemplateDocuments = d.DOCUMENT_PACKAGE_DOCUMENTS.Select(doc => new DocumentQuery()
                    {
                    }).AsQueryable(),
                    Envelopes = d.DOCUMENT_ENVELOPES.Select(e => new EnvelopeQuery()
                    {
                        Status = (EnvelopeStatus)e.DocumentEnvelopeStatus
                    }).AsQueryable()
                }).Select(distSelector);

            // General query to get shared properties
            Expression<Func<DOCUMENT_PACKAGE, DocumentPackageQuery>> getSharedProperties = p => new DocumentPackageQuery()
            {
                Description = p.DESCRIPTION,
                Id = p.DOCUMENTPACKAGEID,
                LastModDateTime = p.LASTMODDATETIME,
                LastModUserId = (int)p.LASTMODUSERID,
                Name = p.NAME,
                DynamicRecipients = p.DOCUMENT_PACKAGE_RECIPIENTS
                        .OfType<DocumentPackageRecipientDynamic>()
                        .Select(r => new DynamicRecipientQuery() { DynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType })
                        .AsQueryable(),
                TemplateDocuments = p.DOCUMENT_PACKAGE_DOCUMENTS.Select(doc => new DocumentQuery()
                {
                }).AsQueryable(),
                Envelopes = p.DOCUMENT_ENVELOPES.Select(e => new EnvelopeQuery()
                {
                    Status = (EnvelopeStatus)e.DocumentEnvelopeStatus
                }).AsQueryable()
            };

            // Query to get exercise acceptance package
            IQueryable<T> exercisePackages = companyPackages.OfType<DocumentPackageExerciseAcceptance>()
                    .Select(getSharedProperties).Select(exerciseSelector);
            // Query to get grant acceptance package
            IQueryable<T> grantPackages = companyPackages.OfType<DocumentPackageGrantAcceptance>()
                    .Select(getSharedProperties).Select(grantSelector);
            // Query to get security certificate package
            IQueryable<T> securityCertPackages = companyPackages.OfType<DocumentPackageSecurityCertificate>()
                    .Select(getSharedProperties).Select(securityCertificateSelector);
            // Query to get seed capital package
            IQueryable<T> seedCapitalPackages = companyPackages.OfType<DocumentPackageSeedCapitalAcceptance>()
                    .Select(getSharedProperties).Select(seedCapitalSelector);
            // Query to get signature package
            IQueryable<T> signaturePackages = companyPackages.OfType<DocumentPackageSignature>()
                    .Select(getSharedProperties).Select(signatureSelector);

            IQueryable<T> query = distPackages
                .Union(exercisePackages)
                .Union(grantPackages)
                .Union(securityCertPackages)
                .Union(seedCapitalPackages)
                .Union(signaturePackages);

            foreach (Expression<Func<T, bool>> filter in filters)
            {
                query = query.Where(filter);
            }

            if (sorter != null)
            {
                query = sorter(query);
            }
            else
            {
                query = query.OrderBy(q => q.Id);
            }

            int count = query.Count();
            var data = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return (count, data);
        }
        #endregion
    }
}
