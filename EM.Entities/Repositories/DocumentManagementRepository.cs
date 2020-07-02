using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using EM.Entities.Documents;
using EM.Entities.Documents.Enums;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities;
using EM.Utilities.Extensions;
using LinqKit;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;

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
        public decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkCompanyContact()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                COMPANYCONTACTID = link.CompanyContactId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }

        public decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.Database.SqlQuery<decimal>("select seq_document_pkg_rcpt_link.nextval from dual").FirstOrDefault();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkDistributionGroup()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                DISTRIBUTIONGROUPLOOKUPID = link.DistributionGroupId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }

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

        public List<LinkedEquityHolderDetail> GetLinkedEquityHolderDetails(int companyId, int packageId)
        {
            EquityHolderEnumTranslator translator = new EquityHolderEnumTranslator();
            var equityHolderLinks =
             (from rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>()
              where rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId
              join ed in this.context.EMS_EQUITYHOLDER_DATA.Where(ed2 => ed2.ASOFDATE == this.context.EMS_EQUITYHOLDER_DATA
                 .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                 .Max(ed3 => ed3.ASOFDATE)) on rl.EQUITYHOLDERID equals ed.EQUITYHOLDERID
              select new LinkedEquityHolderDetail()
              {
                  LinkId = (int)rl.DOCUMENTPKGRCPTLINKID,
                  Id = (int)rl.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                  FirstName = rl.EMS_EQUITYHOLDER.FIRSTNAME,
                  LastName = rl.EMS_EQUITYHOLDER.LASTNAME,
                  EquityHolderCode = rl.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                  Email = rl.EMS_EQUITYHOLDER.EMAILADDRESS,
                  EquityHolderStatus = ed.STATUSCODE,
                  RelationshipToCompany = ed.RELATIONSHIPTOCOMPANYCODE,
                  HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(rl.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", DateTime.Now),
                  TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(rl.EQUITYHOLDERID, DateTime.Now)
              }).ToList();

            equityHolderLinks.All(eq => { 
                eq.EquityHolderStatus = translator.TranslateEquityHolderStatus(eq.EquityHolderStatus).ToString();
                eq.RelationshipToCompany = translator.TranslateEquityHolderRelationship(eq.RelationshipToCompany).ToString();
                return true; });

            return equityHolderLinks;
        }

        public List<PlanQuery> GetLinkedPlanDetails(int companyId, int packageId)
        {
            var planLinks = (from rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkPlan>()
                             where rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId
                             join sop in this.context.BS__EMS_STOCK_OPTION_PLANS
                             on rl.STOCKOPTIONPLANID equals sop.STOCKOPTIONPLANID
                             select new PlanQuery()
                             {
                                 EffectiveDate = sop.EFFECTIVEDATE,
                                 Id = (int)sop.STOCKOPTIONPLANID,
                                 LinkId = (int)rl.DOCUMENTPKGRCPTLINKID,
                                 PlanName = rl.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                                 SecurityName = rl.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.SECURITYNAME,
                                 SequenceNumber = rl.BS__EMS_STOCK_OPTION_PLAN.SEQUENCENUM
                             }).ToList();

            return planLinks;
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

        public T GetPackage<T>(decimal companyId, decimal id, IDocumentPackageQueryContainer<T> queryContainer)
        {
            T package = this.GetPackagesQuery(companyId, queryContainer, id: id).FirstOrDefault();

            return package;
        }

        public (int totalData, List<T> packages) GetPackages<T>(int companyId, int pageSize, int page,
            IDocumentPackageQueryContainer<T> queryContainer,
            List<Expression<Func<T, bool>>> filters,
            Func<IQueryable<T>, IQueryable<T>> sorter)
        {
            var query = this.GetPackagesQuery(companyId, queryContainer);

            foreach (Expression<Func<T, bool>> filter in filters)
            {
                query = query.Where(filter);
            }

            query = sorter(query);

            return this.Materialize(query, page, pageSize);
        }

        public void DeletePackage(decimal id, decimal companyId)
        {
            DOCUMENT_PACKAGE package = context.DOCUMENT_PACKAGES.FirstOrDefault(p => p.DOCUMENTPACKAGEID == id && p.COMPANYID == companyId);
            package.ISDELETED = "Y";
            context.SaveChanges();
        }
        #endregion

        public decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId)
        {
            decimal categoryId = document.CategoryId;
            if (categoryId == 0)
            {
                categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
            }
            this.AddNewParticipantDocument(document, userId, companyId, categoryId);
            return context.DOCUMENT_PACKAGE_DOCUMENTS.Add(new DOCUMENT_PACKAGE_DOCUMENT()
            {
                DOCUMENTPACKAGEID = packageId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                DOCID = document.DocId.Value,
                DOCUMENTINDEX = document.DocumentIndex
            }).DOCID;
        }

        public List<Document> GetDocuments(int companyId, int packageId)
        {
            var dbDocs = this.context.DOCUMENT_PACKAGE_DOCUMENTS
                .Where(pd => pd.DOCUMENTPACKAGEID == packageId && pd.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .ToList();

            return dbDocs.Select(d => new Document()
            {
                CategoryId = d.EMS_PARTICIPANT_DOCUMENT.CATEGORYID,
                ContentLength = (int?)d.EMS_PARTICIPANT_DOCUMENT.FILESIZE,
                ContentType = d.EMS_PARTICIPANT_DOCUMENT.CONTENTTYPE,
                Data = d.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT,
                Description = d.EMS_PARTICIPANT_DOCUMENT.DESCR,
                FileName = d.EMS_PARTICIPANT_DOCUMENT.FILENAME,
                Id = null,
                Name = d.EMS_PARTICIPANT_DOCUMENT.DOCTITLE,
                UseMergeTags = d.EMS_PARTICIPANT_DOCUMENT.MERGETYPEDOCUMENT == "Y",

                DocId = d.DOCID,
                DocumentIndex = (ushort)d.DOCUMENTINDEX
            }).ToList();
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
                SIGNORDER = recipient.SignOrder,
                RECIPIENTINDEX = recipient.RecipientIndex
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
                SIGNORDER = recipient.SignOrder,
                RECIPIENTINDEX = recipient.RecipientIndex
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
                SIGNORDER = recipient.SignOrder,
                RECIPIENTINDEX = recipient.RecipientIndex
            });
            return recipient.Id.Value;
        }

        public List<T> GetPackageRecipients<T>(int companyId, int packageId, int pageSize, int pageNumber,
            Expression<Func<DyanamicPackageRecipientQuery,T>> dynSelector,
            Expression<Func<EquityHolderRecipientQuery, T>> eqhSelector,
            Expression<Func<EquityHolderRecipientQuery, T>> companyContactEquityHolderSelector,
            Expression<Func<CompanyContactInfoRecipientQuery, T>> ciSelector,
            Func<IQueryable<T>, IQueryable<T>> filterAndSort)
        {
            IQueryable<DOCUMENT_PACKAGE_RECIPIENT> recipients = this.context.DOCUMENT_PACKAGE_RECIPIENTS
                .Where(eqh => eqh.DOCUMENT_PACKAGE.COMPANYID == companyId && eqh.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId);

            IQueryable<T> equityHolderRecipientQuery = (from r in recipients.OfType<DocumentPackageRecipientEquityHolder>()
                                                        join ed in this.context.EMS_EQUITYHOLDER_DATA.Where(ed2 => ed2.ASOFDATE == this.context.EMS_EQUITYHOLDER_DATA
                                                                      .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                                                                      .Max(ed3 => ed3.ASOFDATE)) on r.EQUITYHOLDERID equals ed.EQUITYHOLDERID into edGroup
                                                        from ed in edGroup.DefaultIfEmpty()

                                                        join jt in this.GetEquityHolderLookupCategoryQuery(LookupCategory.JobTitle) on r.EQUITYHOLDERID equals jt.EQUITYHOLDERID into jtGroup
                                                        from jt in jtGroup.DefaultIfEmpty()

                                                        join dep in this.GetEquityHolderLookupCategoryQuery(LookupCategory.Department) on r.EQUITYHOLDERID equals dep.EQUITYHOLDERID into depGroup
                                                        from dep in depGroup.DefaultIfEmpty()

                                                        join eg in this.GetEquityHolderLookupCategoryQuery(LookupCategory.ExperienceGroup) on r.EQUITYHOLDERID equals eg.EQUITYHOLDERID into egGroup
                                                        from eg in egGroup.DefaultIfEmpty()

                                                        join sub in this.GetEquityHolderLookupCategoryQuery(LookupCategory.SubsidiaryCode) on r.EQUITYHOLDERID equals sub.EQUITYHOLDERID into subGroup
                                                        from sub in subGroup.DefaultIfEmpty()

                                                        join loc in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                           .Where(loc1 => loc1.LOCATIONTYPECODE == "R")
                                                           .Where(loc1 => loc1.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                               .Where(loc2 => loc2.LOCATIONTYPECODE == "R")
                                                               .Where(loc2 => loc2.EQUITYHOLDERID == loc1.EQUITYHOLDERID)
                                                               .Where(loc2 => loc2.ASOFDATE <= DateTime.Now)
                                                               .Max(loc2 => loc2.ASOFDATE)) on r.EQUITYHOLDERID equals loc.EQUITYHOLDERID into locGroup
                                                        from loc in locGroup.DefaultIfEmpty()

                                                        select new EquityHolderRecipientQuery()
                                                        {
                                                            AuthType = (RecipientAuth)r.DocumentRecipientAuth,
                                                            EquityHolder = new EquityHolderQuery
                                                            {
                                                                Id = (int)r.EQUITYHOLDERID,
                                                                Department = dep.BS__LOOKUP_VALUE.VALUE,
                                                                EquityHolderCode = r.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                                                                Email = r.EMS_EQUITYHOLDER.EMAILADDRESS,
                                                                EquityHolderStatus = ed.STATUSCODE,
                                                                ExperienceGroup = eg.BS__LOOKUP_VALUE.VALUE,
                                                                FirstName = r.EMS_EQUITYHOLDER.FIRSTNAME,
                                                                HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(r.EQUITYHOLDERID, "A", DateTime.Now),
                                                                HomeCellPhone = loc.CELLPHONE,
                                                                JobTitle = jt.BS__LOOKUP_VALUE.VALUE,
                                                                LastName = r.EMS_EQUITYHOLDER.LASTNAME,
                                                                MiddleName = r.EMS_EQUITYHOLDER.MIDDLENAME,
                                                                RelationshipToCompany = ed.RELATIONSHIPTOCOMPANYCODE,
                                                                Subsidiary = sub.BS__LOOKUP_VALUE.VALUE,
                                                                TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(r.EQUITYHOLDERID, DateTime.Now)
                                                            },
                                                            RecipientIndex = (int)r.RECIPIENTINDEX,
                                                            RecipientRole = (RecipientRole)r.DocumentRecipientRole,
                                                            RecipientType = RecipientType.EquityHolder,
                                                            SignOrder = (int)r.SIGNORDER
                                                        })
                .Select(eqhSelector);

            IQueryable<T> equityHolderContactRecipientQuery = (from r in recipients.OfType<DocumentPackageRecipientCompanyContact>().Where(rep => rep.COMPANY_CONTACT.EquityHolder != null)
                                                               join ed in this.context.EMS_EQUITYHOLDER_DATA.Where(ed2 => ed2.ASOFDATE == this.context.EMS_EQUITYHOLDER_DATA
                                                                             .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                                                                             .Max(ed3 => ed3.ASOFDATE)) on r.COMPANY_CONTACT.EQUITYHOLDERID equals ed.EQUITYHOLDERID into edGroup
                                                               from ed in edGroup.DefaultIfEmpty()

                                                               join jt in this.GetEquityHolderLookupCategoryQuery(LookupCategory.JobTitle) on r.COMPANY_CONTACT.EQUITYHOLDERID equals jt.EQUITYHOLDERID into jtGroup
                                                               from jt in jtGroup.DefaultIfEmpty()

                                                               join dep in this.GetEquityHolderLookupCategoryQuery(LookupCategory.Department) on r.COMPANY_CONTACT.EQUITYHOLDERID equals dep.EQUITYHOLDERID into depGroup
                                                               from dep in depGroup.DefaultIfEmpty()

                                                               join eg in this.GetEquityHolderLookupCategoryQuery(LookupCategory.ExperienceGroup) on r.COMPANY_CONTACT.EQUITYHOLDERID equals eg.EQUITYHOLDERID into egGroup
                                                               from eg in egGroup.DefaultIfEmpty()

                                                               join sub in this.GetEquityHolderLookupCategoryQuery(LookupCategory.SubsidiaryCode) on r.COMPANY_CONTACT.EQUITYHOLDERID equals sub.EQUITYHOLDERID into subGroup
                                                               from sub in subGroup.DefaultIfEmpty()

                                                               join loc in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                                  .Where(loc1 => loc1.LOCATIONTYPECODE == "R")
                                                                  .Where(loc1 => loc1.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                                      .Where(loc2 => loc2.LOCATIONTYPECODE == "R")
                                                                      .Where(loc2 => loc2.EQUITYHOLDERID == loc1.EQUITYHOLDERID)
                                                                      .Where(loc2 => loc2.ASOFDATE <= DateTime.Now)
                                                                      .Max(loc2 => loc2.ASOFDATE)) on r.COMPANY_CONTACT.EQUITYHOLDERID equals loc.EQUITYHOLDERID into locGroup
                                                               from loc in locGroup.DefaultIfEmpty()

                                                               select new EquityHolderRecipientQuery()
                                                               {
                                                                   AuthType = (RecipientAuth)r.DocumentRecipientAuth,
                                                                   EquityHolder = new EquityHolderQuery
                                                                   {
                                                                       Id = (int)r.COMPANY_CONTACT.EQUITYHOLDERID,
                                                                       Department = dep.BS__LOOKUP_VALUE.VALUE,
                                                                       EquityHolderCode = r.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERCODE,
                                                                       Email = r.COMPANY_CONTACT.EquityHolder.EMAILADDRESS,
                                                                       EquityHolderStatus = ed.STATUSCODE,
                                                                       ExperienceGroup = eg.BS__LOOKUP_VALUE.VALUE,
                                                                       FirstName = r.COMPANY_CONTACT.EquityHolder.FIRSTNAME,
                                                                       HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG((decimal)r.COMPANY_CONTACT.EQUITYHOLDERID, "A", DateTime.Now),
                                                                       HomeCellPhone = loc.CELLPHONE,
                                                                       JobTitle = jt.BS__LOOKUP_VALUE.VALUE,
                                                                       LastName = r.COMPANY_CONTACT.EquityHolder.LASTNAME,
                                                                       MiddleName = r.COMPANY_CONTACT.EquityHolder.MIDDLENAME,
                                                                       RelationshipToCompany = ed.RELATIONSHIPTOCOMPANYCODE,
                                                                       Subsidiary = sub.BS__LOOKUP_VALUE.VALUE,
                                                                       TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE((decimal)r.COMPANY_CONTACT.EQUITYHOLDERID, DateTime.Now),
                                                                   },
                                                                   RecipientIndex = (int)r.RECIPIENTINDEX,
                                                                   RecipientRole = (RecipientRole)r.DocumentRecipientRole,
                                                                   RecipientType = RecipientType.CompanyContact,
                                                                   SignOrder = (int)r.SIGNORDER
                                                               })
                .Select(eqhSelector);

            IQueryable<T> ccRecipientQuery = recipients
                .OfType<DocumentPackageRecipientCompanyContact>()
                .Where(cc => cc.COMPANY_CONTACT.ContactInfo != null)
                .Select(cc => new CompanyContactInfoRecipientQuery()
                {
                    AuthType = (RecipientAuth)cc.DocumentRecipientAuth,
                    ContactInfo = new CompanyContactInfoQuery()
                    {
                        EmailAddress = cc.COMPANY_CONTACT.ContactInfo.EMAILADDRESS,
                        CellPhone = cc.COMPANY_CONTACT.ContactInfo.CELLPHONE,
                        FirstName = cc.COMPANY_CONTACT.ContactInfo.FIRSTNAME,
                        LastName = cc.COMPANY_CONTACT.ContactInfo.LASTNAME,
                    },
                    RecipientIndex = (int)cc.RECIPIENTINDEX,
                    RecipientRole = (RecipientRole)cc.DocumentRecipientRole,
                    RecipientType = RecipientType.CompanyContact,
                    SignOrder = (int)cc.SIGNORDER
                })
                .Select(ciSelector);

            IQueryable<T> dynamicRecipientQuery = recipients
                .OfType<DocumentPackageRecipientDynamic>()
                .Select(r => new DyanamicPackageRecipientQuery()
                {
                    AuthType = (RecipientAuth)r.DocumentRecipientAuth,
                    RecipientIndex = (int)r.RECIPIENTINDEX,
                    RecipientRole = (RecipientRole)r.DocumentRecipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = (int)r.SIGNORDER,
                    PackageRecipientId = (int)r.DOCUMENTPACKAGERECIPIENTID,
                    LinkedType = (RecipientDynamicType?)r.DocumentRecipientDynamicType
                })
                .Select(dynSelector);


            return equityHolderRecipientQuery.Union(equityHolderContactRecipientQuery).Union(ccRecipientQuery).Union(dynamicRecipientQuery).ToList();
        }
        #endregion

        #region envelopes
        public (int filterCount, List<T> envelopes) GetPackageLinkedEquityHolders<T>(int companyId,
                   int packageId,
                   Expression<Func<LinkedEquityHolderRecipientQuery, T>> equityHolderSelector,
                   Func<IQueryable<T>, IQueryable<T>> sortAndFilter,
                   int page,
                   int pageSize)
        {
            var linkAndEnvelopes = (from rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>()

                                    where rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId
                                    join ed in this.context.EMS_EQUITYHOLDER_DATA.Where(ed2 => ed2.ASOFDATE == this.context.EMS_EQUITYHOLDER_DATA
                                       .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                                       .Max(ed3 => ed3.ASOFDATE)) on rl.EQUITYHOLDERID equals ed.EQUITYHOLDERID into edGroup
                                    from ed in edGroup.DefaultIfEmpty()

                                    join jt in this.GetEquityHolderLookupCategoryQuery(LookupCategory.JobTitle) on rl.EQUITYHOLDERID equals jt.EQUITYHOLDERID into jtGroup
                                    from jt in jtGroup.DefaultIfEmpty()

                                    join dep in this.GetEquityHolderLookupCategoryQuery(LookupCategory.Department) on rl.EQUITYHOLDERID equals dep.EQUITYHOLDERID into depGroup
                                    from dep in depGroup.DefaultIfEmpty()

                                    join eg in this.GetEquityHolderLookupCategoryQuery(LookupCategory.ExperienceGroup) on rl.EQUITYHOLDERID equals eg.EQUITYHOLDERID into egGroup
                                    from eg in egGroup.DefaultIfEmpty()

                                    join sub in this.GetEquityHolderLookupCategoryQuery(LookupCategory.SubsidiaryCode) on rl.EQUITYHOLDERID equals sub.EQUITYHOLDERID into subGroup
                                    from sub in subGroup.DefaultIfEmpty()

                                    join envR in this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                                       .Where(erl => erl.DocumentRecipientLinkType == DocumentRecipientLinkType.EquityHolder)
                                       .Where(erl => erl.DOCUMENT_PACKAGE_RECIPIENT.DOCUMENTPACKAGEID == packageId)
                                       .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus != DocumentEnvelopeStatus.Voided)
                                       .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                                       on rl.EQUITYHOLDERID equals envR.ENTITYLINKID into envRGroup
                                    from envR in envRGroup.DefaultIfEmpty()

                                    join loc in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                       .Where(loc1 => loc1.LOCATIONTYPECODE == "R")
                                       .Where(loc1 => loc1.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS
                                           .Where(loc2 => loc2.LOCATIONTYPECODE == "R")
                                           .Where(loc2 => loc2.EQUITYHOLDERID == loc1.EQUITYHOLDERID)
                                           .Where(loc2 => loc2.ASOFDATE <= DateTime.Now)
                                           .Max(loc2 => loc2.ASOFDATE)) on rl.EQUITYHOLDERID equals loc.EQUITYHOLDERID into locGroup
                                    from loc in locGroup.DefaultIfEmpty()

                                    select new LinkedEquityHolderRecipientQuery
                                    {
                                        AuthType = (RecipientAuth)rl.DocumentPackageRecipentDynamic.DocumentRecipientAuth,
                                        EquityHolder = new EquityHolderQuery()
                                        {
                                            FirstName = rl.EMS_EQUITYHOLDER.FIRSTNAME,
                                            LastName = rl.EMS_EQUITYHOLDER.LASTNAME,
                                            MiddleName = rl.EMS_EQUITYHOLDER.MIDDLENAME,
                                            EquityHolderCode = rl.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                                            Department = dep.BS__LOOKUP_VALUE.VALUE,
                                            ExperienceGroup = eg.BS__LOOKUP_VALUE.VALUE,
                                            JobTitle = jt.BS__LOOKUP_VALUE.VALUE,
                                            Subsidiary = sub.BS__LOOKUP_VALUE.VALUE,
                                            Email = rl.EMS_EQUITYHOLDER.EMAILADDRESS,
                                            EquityHolderStatus = ed.STATUSCODE,
                                            HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(rl.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", DateTime.Now),
                                            HomeCellPhone = loc.CELLPHONE,
                                            Id = (int)rl.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                                            RelationshipToCompany = ed.RELATIONSHIPTOCOMPANYCODE,
                                            TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(rl.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now)
                                        },
                                        EnvelopeStatus = (EnvelopeStatus?)envR.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus,
                                        EnvelopeStatusLastModDateTime = DbFunctions.TruncateTime(envR.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.STATUSLASTMODDATETIME),
                                        PackageRecipientId = (int)rl.DOCUMENTPACKAGERECIPIENTID,
                                        RecipientIndex = (int)rl.DocumentPackageRecipentDynamic.RECIPIENTINDEX,
                                        RecipientRole = (RecipientRole)rl.DocumentPackageRecipentDynamic.DocumentRecipientRole,
                                        RecipientType = RecipientType.Dynamic,
                                        SignOrder = (int)rl.DocumentPackageRecipentDynamic.SIGNORDER,
                                    }
                        ).Select(equityHolderSelector);

            var voidedEnvelopes = this.context.DOCUMENT_ENVELOPES
                .Where(e => e.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId && e.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Voided)
                .SelectMany(e => e.DOCUMENT_ENVELOPE_RECIPIENTS)
                .Where(r => r.DocumentRecipientType == DocumentRecipientType.Dynamic)
                .Join(this.context.DOCUMENT_ENVELOPE_RCPT_LINKS, r => r.DOCUMENTENVELOPERECIPIENTID, rl => rl.DOCUMENTENVELOPERECIPIENTID,
                    (r, rl) => new { Recipient = r, Link = rl });

            var voidedLinks = (from e in voidedEnvelopes

                               join jt in this.GetEquityHolderLookupCategoryQuery(LookupCategory.JobTitle) on e.Link.ENTITYLINKID equals jt.EQUITYHOLDERID into jtGroup
                               from jt in jtGroup.DefaultIfEmpty()

                               join dep in this.GetEquityHolderLookupCategoryQuery(LookupCategory.Department) on e.Link.ENTITYLINKID equals dep.EQUITYHOLDERID into depGroup
                               from dep in depGroup.DefaultIfEmpty()

                               join eg in this.GetEquityHolderLookupCategoryQuery(LookupCategory.ExperienceGroup) on e.Link.ENTITYLINKID equals eg.EQUITYHOLDERID into egGroup
                               from eg in egGroup.DefaultIfEmpty()

                               join sub in this.GetEquityHolderLookupCategoryQuery(LookupCategory.SubsidiaryCode) on e.Link.ENTITYLINKID equals sub.EQUITYHOLDERID into subGroup
                               from sub in subGroup.DefaultIfEmpty()

                               join loc in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                  .Where(loc1 => loc1.LOCATIONTYPECODE == "R")
                                  .Where(loc1 => loc1.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS
                                      .Where(loc2 => loc2.LOCATIONTYPECODE == "R")
                                      .Where(loc2 => loc2.EQUITYHOLDERID == loc1.EQUITYHOLDERID)
                                      .Where(loc2 => loc2.ASOFDATE <= DateTime.Now)
                                      .Max(loc2 => loc2.ASOFDATE)) on e.Link.ENTITYLINKID equals loc.EQUITYHOLDERID into locGroup
                               from loc in locGroup.DefaultIfEmpty()

                               join eqh in this.context.EMS_EQUITYHOLDERS on e.Link.ENTITYLINKID equals eqh.EQUITYHOLDERID into eqhGroup
                               from eqh in eqhGroup.DefaultIfEmpty()

                               join ed in this.context.EMS_EQUITYHOLDER_DATA.Where(ed2 => ed2.ASOFDATE == this.context.EMS_EQUITYHOLDER_DATA
                                      .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                                      .Max(ed3 => ed3.ASOFDATE)) on e.Link.ENTITYLINKID equals ed.EQUITYHOLDERID into edGroup
                               from ed in edGroup.DefaultIfEmpty()

                               select new LinkedEquityHolderRecipientQuery()
                               {
                                   AuthType = (RecipientAuth)e.Recipient.DocumentRecipientAuth,
                                   EquityHolder = new EquityHolderQuery()
                                   {
                                       FirstName = eqh == null ? e.Recipient.FIRSTNAME : eqh.FIRSTNAME,
                                       LastName = eqh == null ? e.Recipient.LASTNAME : eqh.LASTNAME,
                                       MiddleName = eqh == null ? null : eqh.MIDDLENAME,
                                       EquityHolderCode = eqh.EQUITYHOLDERCODE,
                                       Department = dep.BS__LOOKUP_VALUE.VALUE,
                                       ExperienceGroup = eg.BS__LOOKUP_VALUE.VALUE,
                                       JobTitle = jt.BS__LOOKUP_VALUE.VALUE,
                                       Subsidiary = sub.BS__LOOKUP_VALUE.VALUE,
                                       Email = eqh == null ? e.Recipient.EMAIL : eqh.EMAILADDRESS,
                                       EquityHolderStatus = ed.STATUSCODE,
                                       HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(e.Link.ENTITYLINKID, "A", DateTime.Now),
                                       HomeCellPhone = loc == null ? e.Recipient.SMSPHONE : loc.CELLPHONE,
                                       Id = (int)eqh.EQUITYHOLDERID,
                                       RelationshipToCompany = ed.RELATIONSHIPTOCOMPANYCODE,
                                       TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(e.Link.ENTITYLINKID, DateTime.Now)
                                   },
                                   EnvelopeStatus = (EnvelopeStatus?)e.Recipient.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus,
                                   EnvelopeStatusLastModDateTime = DbFunctions.TruncateTime(e.Recipient.DOCUMENT_ENVELOPE.STATUSLASTMODDATETIME),
                                   PackageRecipientId = (int)e.Link.DOCUMENTPACKAGERECIPIENTID,
                                   RecipientIndex = (int)e.Link.DOCUMENT_PACKAGE_RECIPIENT.RECIPIENTINDEX,
                                   RecipientRole = (RecipientRole)e.Link.DOCUMENT_PACKAGE_RECIPIENT.DocumentRecipientRole,
                                   RecipientType = RecipientType.Dynamic,
                                   SignOrder = (int)e.Link.DOCUMENT_PACKAGE_RECIPIENT.SIGNORDER,
                               })
                              .Select(equityHolderSelector);

            linkAndEnvelopes = sortAndFilter(linkAndEnvelopes.Union(voidedLinks));
            return this.Materialize(linkAndEnvelopes, page, pageSize);
        }

        public (int filterCount, List<T> awardLinks) GetPackageLinkedAwards<T>(int companyId,
            int packageId,
            Expression<Func<LinkedAwardRecipientQuery, T>> selector,
            Func<IQueryable<T>, IQueryable<T>> sortAndFilter,
            int page,
            int pageSize)
        {
            // General sub queries
            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                            .Where(erl => erl.DOCUMENT_PACKAGE_RECIPIENT.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                            .Where(erl => erl.DOCUMENT_PACKAGE_RECIPIENT.DOCUMENT_PACKAGE.COMPANYID == companyId)
                            .Where(erl => erl.DOCUMENT_PACKAGE_RECIPIENT.DOCUMENT_PACKAGE.ISDELETED != "Y");

            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> rsPackageEnvelopeRecipientLinks = packageEnvelopeRecipientLinks.Where(perl => perl.DocumentRecipientLinkType == DocumentRecipientLinkType.RsAward);
            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> soPackageEnvelopeRecipientLinks = packageEnvelopeRecipientLinks.Where(perl => perl.DocumentRecipientLinkType == DocumentRecipientLinkType.StockOption);

            IQueryable<DOCUMENT_PKG_RCPT_LINK> packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");

            // Get Restricted Stock links
            var rsLinks = packageRecpientLinks.OfType<DocumentPackageRecipientLinkRsAward>()
                .LeftJoin(rsPackageEnvelopeRecipientLinks.Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus != DocumentEnvelopeStatus.Voided),
                    prl => prl.EMS_RS_AWARD.RSAWARDID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl, perl });
            var rsVoided = rsPackageEnvelopeRecipientLinks.Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Voided)
                .LeftJoin(packageRecpientLinks.OfType<DocumentPackageRecipientLinkRsAward>(),
                    perl => perl.ENTITYLINKID,
                    prl => prl.EMS_RS_AWARD.RSAWARDID,
                    (perl, prl) => new { prl, perl });
            var rsRecipients = rsLinks.Concat(rsVoided)
                .Select(rs => new
                {
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = rs.prl.EMS_RS_AWARD.AWARDDATE,
                        AwardNumber = rs.prl.EMS_RS_AWARD.AWARDNUMBER,
                        AwardType = rs.prl.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                        GrantPackageCode = this.context.BS__LOOKUP_VALUES.Where(lv => lv.LOOKUPID == rs.prl.EMS_RS_AWARD.GRANTPACKAGECODEID).Max(lv => lv.VALUE),
                        Id = (int)rs.prl.EMS_RS_AWARD.RSAWARDID,
                        PlanName = rs.prl.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                    },
                    rs.prl.DocumentPackageRecipentDynamic.DocumentRecipientAuth,
                    EMS_EQUITYHOLDER = rs.prl.EMS_RS_AWARD.EMS_EQUITYHOLDER,
                    EnvelopeRecipientLink = rs.perl,
                    PackageRecpientId = (int)rs.prl.DOCUMENTPACKAGERECIPIENTID,
                    LinkType = DocumentRecipientLinkType.RsAward,
                    RecipientIndex = (int)rs.prl.DocumentPackageRecipentDynamic.RECIPIENTINDEX,
                    RecipientRole = rs.prl.DocumentPackageRecipentDynamic.DocumentRecipientRole,
                    RecipientType = DocumentRecipientType.Dynamic,
                    SignOrder = (int)rs.prl.DocumentPackageRecipentDynamic.SIGNORDER,
                });

            // Get StockOption links
            var soLinks = packageRecpientLinks.OfType<DocumentPackageRecipientLinkStockOption>()
                .LeftJoin(soPackageEnvelopeRecipientLinks.Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus != DocumentEnvelopeStatus.Voided),
                    prl => prl.BS__EMS_OPTION_GRANT.GRANTID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl, perl });
            var soVoided = soPackageEnvelopeRecipientLinks.Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Voided)
                .LeftJoin(packageRecpientLinks.OfType<DocumentPackageRecipientLinkStockOption>(),
                    perl => perl.ENTITYLINKID,
                    prl => prl.BS__EMS_OPTION_GRANT.GRANTID,
                    (perl, prl) => new { prl, perl });
            var soRecipients = soLinks.Concat(soVoided)
                .Select(so => new
                {
                    AwardQuery = new AwardQuery()
                    {
                        AwardDate = so.prl.BS__EMS_OPTION_GRANT.GRANTDATE,
                        AwardNumber = so.prl.BS__EMS_OPTION_GRANT.GRANTNUMBER,
                        AwardType = so.prl.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                        GrantPackageCode = this.context.BS__LOOKUP_VALUES.Where(lv => lv.LOOKUPID == so.prl.BS__EMS_OPTION_GRANT.GRANTPACKAGECODEID).Max(lv => lv.VALUE),
                        Id = (int)so.prl.BS__EMS_OPTION_GRANT.GRANTID,
                        PlanName = so.prl.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                    },
                    so.prl.DocumentPackageRecipentDynamic.DocumentRecipientAuth,
                    EMS_EQUITYHOLDER = so.prl.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER,
                    EnvelopeRecipientLink = so.perl,
                    PackageRecpientId = (int)so.prl.DOCUMENTPACKAGERECIPIENTID,
                    LinkType = DocumentRecipientLinkType.StockOption,
                    RecipientIndex = (int)so.prl.DocumentPackageRecipentDynamic.RECIPIENTINDEX,
                    RecipientRole = so.prl.DocumentPackageRecipentDynamic.DocumentRecipientRole,
                    RecipientType = DocumentRecipientType.Dynamic,
                    SignOrder = (int)so.prl.DocumentPackageRecipentDynamic.SIGNORDER,
                });

            var query = (from r in soRecipients.Concat(rsRecipients)

                         join ed in this.context.EMS_EQUITYHOLDER_DATA.Where(ed2 => ed2.ASOFDATE == this.context.EMS_EQUITYHOLDER_DATA
                            .Where(ed3 => ed3.EQUITYHOLDERID == ed2.EQUITYHOLDERID && ed3.ASOFDATE <= DateTime.Now)
                            .Max(ed3 => ed3.ASOFDATE)) on r.EMS_EQUITYHOLDER.EQUITYHOLDERID equals ed.EQUITYHOLDERID into edGroup
                         from ed in edGroup.DefaultIfEmpty()

                         join jt in this.GetEquityHolderLookupCategoryQuery(LookupCategory.JobTitle) on r.EMS_EQUITYHOLDER.EQUITYHOLDERID equals jt.EQUITYHOLDERID into jtGroup
                         from jt in jtGroup.DefaultIfEmpty()

                         join dep in this.GetEquityHolderLookupCategoryQuery(LookupCategory.Department) on r.EMS_EQUITYHOLDER.EQUITYHOLDERID equals dep.EQUITYHOLDERID into depGroup
                         from dep in depGroup.DefaultIfEmpty()

                         join eg in this.GetEquityHolderLookupCategoryQuery(LookupCategory.ExperienceGroup) on r.EMS_EQUITYHOLDER.EQUITYHOLDERID equals eg.EQUITYHOLDERID into egGroup
                         from eg in egGroup.DefaultIfEmpty()

                         join sub in this.GetEquityHolderLookupCategoryQuery(LookupCategory.SubsidiaryCode) on r.EMS_EQUITYHOLDER.EQUITYHOLDERID equals sub.EQUITYHOLDERID into subGroup
                         from sub in subGroup.DefaultIfEmpty()

                         join loc in this.context.EMS_EQUITYHOLDER_LOCATIONS
                            .Where(loc1 => loc1.LOCATIONTYPECODE == "R")
                            .Where(loc1 => loc1.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS
                                .Where(loc2 => loc2.LOCATIONTYPECODE == "R")
                                .Where(loc2 => loc2.EQUITYHOLDERID == loc1.EQUITYHOLDERID)
                                .Where(loc2 => loc2.ASOFDATE <= DateTime.Now)
                                .Max(loc2 => loc2.ASOFDATE)) on r.EMS_EQUITYHOLDER.EQUITYHOLDERID equals loc.EQUITYHOLDERID into locGroup
                         from loc in locGroup.DefaultIfEmpty()

                         select new LinkedAwardRecipientQuery()
                         {
                             AuthType = (RecipientAuth)r.DocumentRecipientAuth,
                             AwardQuery = r.AwardQuery,
                             EnvelopeStatus = (EnvelopeStatus?)r.EnvelopeRecipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DocumentEnvelopeStatus,
                             EnvelopeStatusLastModDateTime = r.EnvelopeRecipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.STATUSLASTMODDATETIME,
                             PackageRecipientId = r.PackageRecpientId,
                             LinkType = (RecipientLinkType)r.LinkType,
                             EquityHolder = new EquityHolderQuery()
                             {
                                 FirstName = r.EMS_EQUITYHOLDER.FIRSTNAME,
                                 LastName = r.EMS_EQUITYHOLDER.LASTNAME,
                                 MiddleName = r.EMS_EQUITYHOLDER.MIDDLENAME,
                                 EquityHolderCode = r.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                                 Department = dep.BS__LOOKUP_VALUE.VALUE,
                                 ExperienceGroup = eg.BS__LOOKUP_VALUE.VALUE,
                                 JobTitle = jt.BS__LOOKUP_VALUE.VALUE,
                                 Subsidiary = sub.BS__LOOKUP_VALUE.VALUE,
                                 Email = r.EMS_EQUITYHOLDER.EMAILADDRESS,
                                 EquityHolderStatus = ed.STATUSCODE,
                                 HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(r.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", DateTime.Now),
                                 HomeCellPhone = loc.CELLPHONE,
                                 Id = (int)r.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                                 RelationshipToCompany = ed.RELATIONSHIPTOCOMPANYCODE,
                                 TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(r.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now)
                             },
                             RecipientIndex = r.RecipientIndex,
                             RecipientRole = (RecipientRole)r.RecipientRole,
                             RecipientType = (RecipientType)r.RecipientType,
                             SignOrder = r.SignOrder,
                         })
                        .Select(selector)
                        .AsQueryable();

            query = sortAndFilter(query);
            return this.Materialize(query, page, pageSize);
        }

        public PackageRelease CreateRelease(int companyId)
        {
            int count = this.context.DOCUMENT_PACKAGE_RELEASES.Where(dpr => dpr.COMPANYID == companyId)
                .Max(dpr => (int)dpr.COUNTER) + 1;

            var release = new DOCUMENT_PACKAGE_RELEASE()
            {
                COMPANYID = companyId,
                COUNTER = count,
                DOCUMENTPACKAGERELEASEID = this.context.Database.SqlQuery<decimal>("select seq_document_package_release.nextval from dual").First()
            };
            release = this.context.DOCUMENT_PACKAGE_RELEASES.Add(release);
            this.context.SaveChanges();

            return new PackageRelease()
            {
                CompanyId = (int)release.COMPANYID,
                Counter = (int)release.COUNTER,
                Id = (int)release.DOCUMENTPACKAGERELEASEID
            };
        }

        public Envelope CreateEnvelope(Envelope envelope, int userId)
        {
            DOCUMENT_ENVELOPE documentEnvelope = this.context.DOCUMENT_ENVELOPES.Add(new DOCUMENT_ENVELOPE()
            {
                CREATED = DateTime.Now,
                CREATEDBYUSERID = userId,
                DOCUMENTENVELOPEID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope.nextval from dual").First(),
                DocumentEnvelopeStatus = DocumentEnvelopeStatus.Processing,
                DOCUMENTPACKAGEID = envelope.PackageId,
                DOCUMENTPACKAGERELEASEID = envelope.ReleaseId,
                EXTERNALID = null,
                STATUSLASTMODDATETIME = DateTime.Now,
                VENDORURL = null,
                VOIDEDREASON = null
            });

            return new Envelope()
            {
                Id = (int)documentEnvelope.DOCUMENTENVELOPEID,
                Status = (EnvelopeStatus)documentEnvelope.DocumentEnvelopeStatus,
                PackageId = (int)documentEnvelope.DOCUMENTPACKAGEID,
                ReleaseId = (int)documentEnvelope.DOCUMENTPACKAGERELEASEID,
                ExternalId = documentEnvelope.EXTERNALID,
                VendorUrl = documentEnvelope.VENDORURL,
                VoidedReason = documentEnvelope.VOIDEDREASON
            };
        }

        public EnvelopeDocument CreateEnvelopeDocument(int companyId, int userId, EnvelopeDocument envelopeDocument, Document documentData)
        {
            decimal categoryId = documentData.CategoryId;
            if (categoryId == 0)
            {
                categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
            }
            this.AddNewParticipantDocument(documentData, userId, companyId, categoryId);

            DOCUMENT_ENVELOPE_DOCUMENT document = this.context.DOCUMENT_ENVELOPE_DOCUMENTS.Add(new DOCUMENT_ENVELOPE_DOCUMENT()
            {
                DOCID = documentData.DocId.Value,
                DOCUMENTENVELOPEDOCUMENTID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope_document.nextval from dual").First(),
                DOCUMENTENVELOPEID = envelopeDocument.EnvelopeId,
                EXTERNALID = envelopeDocument.ExternalId,
                ORDINAL = envelopeDocument.DocumentIndex,
                SIGNEDDOCID = null
            });

            return new EnvelopeDocument()
            {
                Id = (int)document.DOCUMENTENVELOPEDOCUMENTID,
                EnvelopeId = (int)document.DOCUMENTENVELOPEID,
                ExternalId = document.EXTERNALID,
                DocumentIndex = (int)document.ORDINAL,
                SignedDocId = (int?)document.SIGNEDDOCID
            };
        }

        public EnvelopeRecipient CreateEnvelopeRecipient(EnvelopeRecipient recipient)
        {
            var envelopeRecipient = this.context.DOCUMENT_ENVELOPE_RECIPIENTS.Add(new DOCUMENT_ENVELOPE_RECIPIENT()
            {
                DOCUMENTENVELOPEID = recipient.EnvelopeId,
                DocumentEnvelopeRecipientStatus = (DocumentEnvelopeRecipientStatus)recipient.RecipientStatus,
                DOCUMENTENVELOPERECIPIENTID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope_rcpt.nextval from dual").First(),
                DocumentRecipientAuth = (DocumentRecipientAuth)recipient.RecipientAuth,
                DocumentRecipientRole = (DocumentRecipientRole)recipient.RecipientRole,
                DocumentRecipientType = (DocumentRecipientType)recipient.RecipientType,
                EMAIL = recipient.Email,
                EXTERNALID = recipient.ExternalId,
                FIRSTNAME = recipient.FirstName,
                LASTNAME = recipient.LastName,
                RECIPIENTINDEX = recipient.RecipientIndex,
                SIGNORDER = recipient.SignOrder,
                SMSPHONE = recipient.SmsPhone,
                STATUSLASTMODDATETIME = DateTime.Now,
            });

            if (recipient.RecipientLinkType.HasValue && recipient.PackageRecipientId.HasValue && recipient.EntityId.HasValue)
            {
                var recipientLink = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.Add(new DOCUMENT_ENVELOPE_RCPT_LINK()
                {
                    DOCUMENTENVELOPERCPTLINKID = this.context.Database.SqlQuery<decimal>("select seq_document_envl_rcpt_link.nextval from dual").First(),
                    DOCUMENTPACKAGERECIPIENTID = recipient.PackageRecipientId.Value,
                    DocumentRecipientLinkType = (DocumentRecipientLinkType)recipient.RecipientLinkType,
                    ENTITYLINKID = recipient.EntityId.Value,
                    DOCUMENT_ENVELOPE_RECIPIENT = envelopeRecipient
                });

                return new EnvelopeRecipient()
                {
                    Id = (int)recipientLink.DOCUMENTENVELOPERECIPIENTID,
                    EnvelopeId = (int)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPEID,
                    PackageRecipientId = (int)recipientLink.DOCUMENTPACKAGERECIPIENTID,
                    RecipientStatus = (RecipientStatus)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DocumentEnvelopeRecipientStatus,
                    RecipientAuth = (RecipientAuth)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DocumentRecipientAuth,
                    RecipientRole = (RecipientRole)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DocumentRecipientRole,
                    RecipientType = (RecipientType)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.DocumentRecipientType,
                    RecipientLinkType = (RecipientLinkType)recipientLink.DocumentRecipientLinkType,
                    Email = recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.EMAIL,
                    SmsPhone = recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.SMSPHONE,
                    FirstName = recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.FIRSTNAME,
                    LastName = recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.LASTNAME,
                    RecipientIndex = (int)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.RECIPIENTINDEX,
                    ExternalId = recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.EXTERNALID,
                    SignOrder = (int)recipientLink.DOCUMENT_ENVELOPE_RECIPIENT.SIGNORDER,
                    EntityId = (int)recipientLink.ENTITYLINKID
                };
            }

            return new EnvelopeRecipient()
            {
                Id = (int)envelopeRecipient.DOCUMENTENVELOPERECIPIENTID,
                EnvelopeId = (int)envelopeRecipient.DOCUMENTENVELOPEID,
                PackageRecipientId = null,
                RecipientStatus = (RecipientStatus)envelopeRecipient.DocumentEnvelopeRecipientStatus,
                RecipientAuth = (RecipientAuth)envelopeRecipient.DocumentRecipientAuth,
                RecipientRole = (RecipientRole)envelopeRecipient.DocumentRecipientRole,
                RecipientType = (RecipientType)envelopeRecipient.DocumentRecipientType,
                RecipientLinkType = null,
                Email = envelopeRecipient.EMAIL,
                SmsPhone = envelopeRecipient.SMSPHONE,
                FirstName = envelopeRecipient.FIRSTNAME,
                LastName = envelopeRecipient.LASTNAME,
                RecipientIndex = (int)envelopeRecipient.RECIPIENTINDEX,
                ExternalId = envelopeRecipient.EXTERNALID,
                SignOrder = (int)envelopeRecipient.SIGNORDER,
                EntityId = null
            };
        }
        #endregion

        public decimal? GetExercisePackageCodeId(decimal companyId, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var lookUpCategoryId = _lookUpCategoryTranslator.translateLookUpCategory(LookupCategory.ExercisePackageCode);
            return context.BS__LOOKUP_VALUES
                .Select(lv => new { lv.COMPANYID, lv.LOOKUPCATEGORYID, lv.VALUE, lv.LOOKUPID })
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
                .Select(lv => new { lv.COMPANYID, lv.LOOKUPCATEGORYID, lv.VALUE, lv.LOOKUPID })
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
            return context.DOCUMENT_PACKAGES
                .Where(x => x.COMPANYID == companyId && x.ISDELETED != "Y")
                .Select(x => x.NAME)
                .AsEnumerable();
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

        private IQueryable<T> GetPackagesQuery<T>(decimal companyId,
            IDocumentPackageQueryContainer<T> queryContainer,
            decimal? id = null)
        {
            IQueryable<DOCUMENT_PACKAGE> companyPackages = this.context.DOCUMENT_PACKAGES
                  .Where(p => p.COMPANYID == companyId)
                  .Where(p => p.ISDELETED != "Y")
                  .Where(p => id == null || p.DOCUMENTPACKAGEID == id);

            Expression<Func<DistributionPackageQuery, T>> distSelector = queryContainer.DistSelector;
            Expression<Func<DocumentPackageQuery, T>> exerSelector = queryContainer.ExerciseSelector;
            Expression<Func<DocumentPackageQuery, T>> grantSelector = queryContainer.GrantSelector;
            Expression<Func<DocumentPackageQuery, T>> secSelector = queryContainer.SecurityCertificateSelector;
            Expression<Func<DocumentPackageQuery, T>> seedSelector = queryContainer.SeedCapitalSelector;
            Expression<Func<DocumentPackageQuery, T>> signSelector = queryContainer.SignatureSelector;

            // General query to get shared properties
            Expression<Func<DOCUMENT_PACKAGE, DocumentPackageQuery>> generalSelector = p => new DocumentPackageQuery()
            {
                CompanyId = p.COMPANYID,
                Description = p.DESCRIPTION,
                Id = p.DOCUMENTPACKAGEID,
                LastModDateTime = p.LASTMODDATETIME,
                LastModUserId = (int)p.LASTMODUSERID,
                Name = p.NAME,
                LinkedType = p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().Select(r => (RecipientDynamicType?)r.DocumentRecipientDynamicType).FirstOrDefault(),
                TotalCompleted = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Completed),
                TotalErrors = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Error),
                TotalReleased = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus != DocumentEnvelopeStatus.Voided),
                TotalEnvelopes = p.DOCUMENT_ENVELOPES.Count(),
                TotalVoided = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Voided),
            };

            // Query to get distribution packages
            IQueryable<T> query = companyPackages
                .AsExpandable()
                .Select(p =>
                    p is DocumentPackageDistribution ? distSelector.Invoke(new DistributionPackageQuery()
                    {
                        CompanyId = p.COMPANYID,
                        Description = p.DESCRIPTION,
                        EffectiveDate = (p as DocumentPackageDistribution).EFFECTIVEDATE,
                        Id = p.DOCUMENTPACKAGEID,
                        LastModDateTime = p.LASTMODDATETIME,
                        LastModUserId = (int)p.LASTMODUSERID,
                        Name = p.NAME,
                        LinkedType = p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().Select(r => (RecipientDynamicType?)r.DocumentRecipientDynamicType).FirstOrDefault(),
                        TotalCompleted = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Completed),
                        TotalErrors = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Error),
                        TotalReleased = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus != DocumentEnvelopeStatus.Voided),
                        TotalVoided = p.DOCUMENT_ENVELOPES.Count(e => e.DocumentEnvelopeStatus == DocumentEnvelopeStatus.Voided),
                        TotalEnvelopes = p.DOCUMENT_ENVELOPES.Count(),
                        PublicToParticipantPortal = (p as DocumentPackageDistribution).PUBLICTOPARTICIPANTPORTAL == "Y"
                    }) :
                        p is DocumentPackageExerciseAcceptance ? exerSelector.Invoke(generalSelector.Invoke(p)) :
                        p is DocumentPackageGrantAcceptance ? grantSelector.Invoke(generalSelector.Invoke(p)) :
                        p is DocumentPackageSecurityCertificate ? secSelector.Invoke(generalSelector.Invoke(p)) :
                        p is DocumentPackageSeedCapitalAcceptance ? seedSelector.Invoke(generalSelector.Invoke(p)) :
                        signSelector.Invoke(generalSelector.Invoke(p))
                    );

            return query;
        }

        private (int totalCount, List<T> data) Materialize<T>(IQueryable<T> q, int page, int pageSize)
        {
            int skipCount = (page - 1) * pageSize;
            return (q.Count(), q.Skip(() => skipCount).Take(() => pageSize).ToList());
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

        private IQueryable<EMS_EQUITYHOLDER_LOOKUP_CATEG> GetEquityHolderLookupCategoryQuery(LookupCategory lookupCategory)
        {
            return this.context.EMS_EQUITYHOLDER_LOOKUP_CATEG
                                       .Where(lc => lc.LOOKUPCATEGORYID == (int)lookupCategory)
                                       .Where(lc => lc.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOOKUP_CATEG
                                           .Where(lc2 => lc2.LOOKUPCATEGORYID == (int)lookupCategory)
                                           .Where(lc2 => lc2.EQUITYHOLDERID == lc.EQUITYHOLDERID && lc2.ASOFDATE <= DateTime.Now)
                                           .Max(lc2 => lc2.ASOFDATE));
        }

        #endregion
    }
}
