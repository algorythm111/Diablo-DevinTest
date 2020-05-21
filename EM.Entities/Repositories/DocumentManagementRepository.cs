using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.Entities.Documents;
using EM.Entities.Documents.Enums;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Entities.Repositories
{
    public class DocumentManagementRepository : SessionInfoRepository, IDocumentManagementRepository
    {
        private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly LookUpCategoryTranslator _lookUpCategoryTranslator;

        public DocumentManagementRepository(IOracleContext databaseContext, LookUpCategoryTranslator lookUpCategoryTranslator) : base(databaseContext)
        {
            _lookUpCategoryTranslator = lookUpCategoryTranslator;
        }

        #region link
        public decimal AddNewLink(BusinessLogic.Documents.Links.EquityHolder link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(Exercise link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(Plan link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(RsAward link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(Security link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(SecurityIssue link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(SeedCapitalIssue link, decimal recipientId, decimal userId)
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

        public decimal AddNewLink(StockOption link, decimal recipientId, decimal userId)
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
        public decimal AddNewPackage(Distribution package, decimal userId)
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
            });

            if (package.Documents != null && package.Documents.Any())
            {
                var categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
                AddNewDocuments(package.Documents, categoryId, package.Id.Value, userId, package.CompanyId);
            }
            return package.Id.Value;
        }

        public decimal AddNewPackage(ExerciseAcceptance package, decimal? exercisePackageCodeId, decimal userId)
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

            if (package.Documents != null && package.Documents.Any())
            {
                var categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "VEXR").CATEGORYID;
                AddNewDocuments(package.Documents, categoryId, package.Id.Value, userId, package.CompanyId);
            }
            return package.Id.Value;
        }

        public decimal AddNewPackage(GrantAcceptance package, decimal? grantPackageCodeId, decimal userId)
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

            if (package.Documents != null && package.Documents.Any())
            {
                var categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "GRNT").CATEGORYID;
                AddNewDocuments(package.Documents, categoryId, package.Id.Value, userId, package.CompanyId);
            }
            return package.Id.Value;
        }

        public decimal AddNewPackage(SeedCapitalAcceptance package, decimal userId)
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

            if (package.Documents != null && package.Documents.Any())
            {
                var categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "GRNT").CATEGORYID;
                AddNewDocuments(package.Documents, categoryId, package.Id.Value, userId, package.CompanyId);
            }
            return package.Id.Value;
        }

        public decimal AddNewPackage(Signature package, decimal userId)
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

            if (package.Documents != null && package.Documents.Any())
            {
                var categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
                AddNewDocuments(package.Documents, categoryId, package.Id.Value, userId, package.CompanyId);
            }
            return package.Id.Value;
        }

        public (int totalData, List<IPackage> packages) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDTO)
        {
            IQueryable<PackageEntity> query = this.GetPackagesQuery(companyId, filter)
                .OrderBy(p => p.Id);
            int count = query.Count();

            switch (sortDTO.SortColumn)
            {
                case "name":
                    query = sortDTO.SortDescending ? query.OrderByDescending(q => q.Name) : query.OrderBy(q => q.Name);
                    break;
                default: break;
            }

            return (count, query.Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .Select(p => null as IPackage)
                        .ToList());
        }

        private IQueryable<PackageEntity> GetPackagesQuery(int companyId, Dictionary<string, List<string>> filter)
        {
            IQueryable<PackageEntity> query = this.context.DOCUMENT_PACKAGES
                .Where(dp => dp.COMPANYID == companyId)
                .Select(dp => new PackageEntity()
                {
                    Description = dp.DESCRIPTION,
                    Id = dp.DOCUMENTPACKAGEID,
                    Name = dp.NAME,
                    DocumentPackageType = dp.DocumentPackageType,
                    Status = dp.DOCUMENT_ENVELOPES.Any(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Pending) ? DocumentPackageStatus.Released : DocumentPackageStatus.PendingRelease,
                    TotalCompleted = dp.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Completed),
                    TotalReleased = dp.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Pending),
                    LinkedType = dp.DOCUMENT_PACKAGE_RECIPIENTS.Select(r => r.DocumentRecipientType).FirstOrDefault(),
                    LastModDateTime = dp.LASTMODDATETIME,
                    LastModUserId = dp.LASTMODUSERID
                });

            if (filter.TryGetValue("name", out List<string> filterValues))
            {
                string name = filterValues.Select(fv => fv.ToUpper()).FirstOrDefault();
                query = query.Where(p => p.Name.ToUpper().Contains(name));
            }

            return query;
        }
        #endregion

        #region recipient
        public decimal AddNewRecipient(CompanyContact recipient, decimal packageId, decimal userId)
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

        public decimal AddNewRecipient(DistributionGroup recipient, decimal packageId, decimal userId)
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

        public decimal AddNewRecipient(Dynamic recipient, decimal packageId, decimal userId)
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

        public decimal AddNewRecipient(BusinessLogic.Documents.Recipients.EquityHolder recipient, decimal packageId, decimal userId)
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

        public ISaveResult SaveTransaction(Func<decimal> work)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    var id = work();
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.Add(id.ToInt());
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
        public decimal AddEnvelope(Envelope envelope, decimal packageId)
        {
            return this.context.DOCUMENT_ENVELOPES.Add(new DOCUMENT_ENVELOPE()
            {
                CREATED = DateTime.Now,
                DOCUMENTENVELOPEID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope.nextval from dual;").First(),
                DocumentEnvelopeStatus = envelope.Status.Convert<DocumentEnvelopeStatus>(),
                EXTERNALID = envelope.ExternalId,
                DOCUMENTPACKAGEID = packageId,
                STATUSLASTMODDATETIME = DateTime.Now
            }).DOCUMENTENVELOPEID;
        }

        public decimal AddEnvelopeDocument(EnvelopeDocument document, decimal envelopeId)
        {
            return this.context.DOCUMENT_ENVELOPE_DOCUMENTS.Add(new DOCUMENT_ENVELOPE_DOCUMENT()
            {
                DOCUMENTENVELOPEDOCUMENTID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope_document.nextval from dual;").First(),
                DOCID = document.DocumentId,
                DOCUMENTENVELOPEID = envelopeId,
                EXTERNALID = document.ExternalId,
                ORDINAL = document.Ordinal
            }).DOCUMENTENVELOPEDOCUMENTID;
        }

        public decimal AddDocumentRecipient(EnvelopeRecipient r, decimal envelopeId)
        {
            return this.context.DOCUMENT_ENVELOPE_RECIPIENTS.Add(new DOCUMENT_ENVELOPE_RECIPIENT()
            {
                BS__LOOKUP_VALUE_DistributionGroup = null,
                COMPANYCONTACTID = null,
                COMPANY_CONTACT = null,
                DISTRIBUTIONGROUPID = null,
                DOCUMENTENVELOPEID = envelopeId,
                DOCUMENTENVELOPERECIPIENTID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope_rcpt.nextval from dual;").First(),
                DocumentEnvelopeRecipientStatus = r.Status.Convert<DocumentEnvelopeRecipientStatus>(),
                DOCUMENTPKGRCPTLINKID = null, // Not sure what this is for yet
                DocumentRecipientAuth = r.Auth.Convert<DocumentRecipientAuth>(),
                DocumentRecipientRole = r.Role.Convert<DocumentRecipientRole>(),
                DocumentRecipientType = r.Type.Convert<DocumentRecipientType>(),
                EMAIL = r.Email,
                EXTERNALID = r.ExternalId,
                FIRSTNAME = r.FirstName,
                LASTNAME = r.LastName,
                ORDINAL = r.Ordinal,
                STATUSLASTMODDATETIME = DateTime.Now

            }).DOCUMENTENVELOPERECIPIENTID;
        }

        #region private
        private void AddNewDocuments(IList<Document> documents, decimal categoryId, decimal packageId, decimal userId, decimal companyId)
        {
            if (documents == null) throw new ArgumentNullException(nameof(documents));
            foreach (var document in documents)
            {
                AddNewParticipantDocument(document, userId, companyId, categoryId);
                context.DOCUMENT_PACKAGE_DOCUMENTS.Add(new DOCUMENT_PACKAGE_DOCUMENT()
                {
                    DOCUMENTPACKAGEID = packageId,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId,
                    DOCID = document.DocId.Value,
                    ORDINAL = document.Ordinal
                });
            }
        }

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
        #endregion

        private enum DocumentPackageStatus
        {
            PendingRelease,
            Released
        }


        private class PackageEntity
        {
            public string Description { get; internal set; }
            public decimal Id { get; internal set; }
            public string Name { get; internal set; }
            public DocumentPackageType DocumentPackageType { get; internal set; }
            public DocumentPackageStatus Status { get; internal set; }
            public int TotalCompleted { get; internal set; }
            public int TotalReleased { get; internal set; }
            public DocumentRecipientType LinkedType { get; internal set; }
            public DateTime LastModDateTime { get; internal set; }
            public decimal? LastModUserId { get; internal set; }
        }
    }
}
