using EM.BusinessLogic.com.netsuite.webservices;
using EM.BusinessLogic.CompanyContacts;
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
using EM.BusinessLogic.Lookup.Qeries;
using EM.DTO.Documents;
using EM.Entities.Documents;
using EM.Entities.Documents.Enums;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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

        #region envelopes
        public (int filterCount, List<LinkedEquityHolderEnvelopeDTO> envelopes) GetLinkedEquityHolderEnvelopes(int companyId,
           int packageId,
           int pageSize,
           int page)
        {

            var companyPackages = from p in context.DOCUMENT_PACKAGES
                                  where p.DOCUMENTPACKAGEID == packageId && (int)p.COMPANYID == companyId
                                  select p;

            var c1 = companyPackages.ToList();

            var recipients = companyPackages.SelectMany(p => p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>()
                .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>().Select(eqh => new
                {
                    Package = p,
                    Link = eqh
                })));

            var c2 = recipients.ToList();

            var thing = from e in recipients
                        join rEqhCC in (from r in context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientCompanyContact>()
                                        join l in context.EMS_EQUITYHOLDER_LOCATIONS on r.COMPANY_CONTACT.EQUITYHOLDERID equals l.EQUITYHOLDERID into lGroup
                                        from l in lGroup.DefaultIfEmpty()
                                        where r.COMPANY_CONTACT.EQUITYHOLDERID != null
                                        where l.ASOFDATE == null ||
                                            l.ASOFDATE == (from l2 in context.EMS_EQUITYHOLDER_LOCATIONS
                                                           where l2.EQUITYHOLDERID == l.EQUITYHOLDERID && l.LOCATIONTYPECODE == "R" && l2.ASOFDATE < DateTime.Now
                                                           select l2.ASOFDATE).Max()
                                        select new
                                        {
                                            r.DOCUMENTPACKAGEID,
                                            Email = r.COMPANY_CONTACT.EquityHolder.EMAILADDRESS,
                                            CellPhone = l.CELLPHONE,
                                            AuthType = r.DocumentRecipientAuth
                                        }) on e.Package.DOCUMENTPACKAGEID equals rEqhCC.DOCUMENTPACKAGEID into rEqhCCGroup
                        join rCiCC in (from r in context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientCompanyContact>()
                                       where r.COMPANY_CONTACT.CONTACTINFOID != null
                                       select new
                                       {
                                           r.DOCUMENTPACKAGEID,
                                           Email = r.COMPANY_CONTACT.ContactInfo.EMAILADDRESS,
                                           CellPhone = r.COMPANY_CONTACT.ContactInfo.CELLPHONE,
                                           AuthType = r.DocumentRecipientAuth
                                       }) on e.Package.DOCUMENTPACKAGEID equals rCiCC.DOCUMENTPACKAGEID into rCiCCGroup
                        join rEqh in (from r in context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientEquityHolder>()
                                      join l in context.EMS_EQUITYHOLDER_LOCATIONS on r.EQUITYHOLDERID equals l.EQUITYHOLDERID into lGroup
                                      from l in lGroup.DefaultIfEmpty()
                                      where l.ASOFDATE == null ||
                                          l.ASOFDATE == (from l2 in context.EMS_EQUITYHOLDER_LOCATIONS
                                                         where l2.EQUITYHOLDERID == l.EQUITYHOLDERID && l.LOCATIONTYPECODE == "R" && l2.ASOFDATE < DateTime.Now
                                                         select l2.ASOFDATE).Max()
                                      select new
                                      {
                                          r.DOCUMENTPACKAGEID,
                                          Email = r.EMS_EQUITYHOLDER.EMAILADDRESS,
                                          CellPhone = l.CELLPHONE,
                                          AuthType = r.DocumentRecipientAuth
                                      }) on e.Package.DOCUMENTPACKAGEID equals rEqh.DOCUMENTPACKAGEID into rEqhGroup
                        select new
                        {
                            Link = e.Link,
                            e.Package,
                            rEqhCCGroup,
                            rCiCCGroup,
                            rEqhGroup,
                        };

            var t1 = thing.ToList();

            var thing2 = from t in thing
                         join dep in context.BS__LOOKUP_VALUES on OracleFunctions.F_EMS_EQH_LOOKUP_ID(t.Link.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department) equals dep.LOOKUPID
                         join eg in context.BS__LOOKUP_VALUES on OracleFunctions.F_EMS_EQH_LOOKUP_ID(t.Link.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup) equals eg.LOOKUPID
                         join jt in context.BS__LOOKUP_VALUES on OracleFunctions.F_EMS_EQH_LOOKUP_ID(t.Link.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle) equals jt.LOOKUPID
                         join s in context.BS__LOOKUP_VALUES on OracleFunctions.F_EMS_EQH_LOOKUP_ID(t.Link.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode) equals s.LOOKUPID
                         select new
                         {
                             Department = dep.VALUE,
                             ExperienceGroup = eg.VALUE,
                             EquityHolderCode = t.Link.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                             EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(t.Link.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                             FirstName = t.Link.EMS_EQUITYHOLDER.FIRSTNAME,
                             JobTitle = jt.VALUE,
                             HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(t.Link.EQUITYHOLDERID, "A", DateTime.Now),
                             LastName = t.Link.EMS_EQUITYHOLDER.LASTNAME,
                             MiddleName = t.Link.EMS_EQUITYHOLDER.MIDDLENAME,
                             Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(t.Link.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                             Subsidiary = s.VALUE,
                             TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(t.Link.EQUITYHOLDERID, DateTime.Now),
                             PackageStatus = t.rEqhCCGroup.Any(i => string.IsNullOrEmpty(i.Email) || (i.AuthType == DocumentRecipientAuth.SmsTwoFactor && string.IsNullOrEmpty(i.CellPhone))) ||
                                t.rCiCCGroup.Any(i => string.IsNullOrEmpty(i.Email) || (i.AuthType == DocumentRecipientAuth.SmsTwoFactor && string.IsNullOrEmpty(i.CellPhone))) ||
                                t.rEqhGroup.Any(i => string.IsNullOrEmpty(i.Email) || (i.AuthType == DocumentRecipientAuth.SmsTwoFactor && string.IsNullOrEmpty(i.CellPhone))) ? EnvelopeStatus.Invalid : EnvelopeStatus.Released
                         };

            var count = thing2.Count();
            var dtos = thing2.ToList().Select(t => new LinkedEquityHolderEnvelopeDTO()
            {
                Department = t.Department,
                DisplayName = $"{t.LastName}, {t.FirstName} {t.MiddleName}",
                EquityHolderCode = t.EquityHolderCode,
                EquityHolderStatus = t.EquityHolderStatus,
                ExperienceGroup = t.ExperienceGroup,
                FirstName = t.FirstName,
                HireDate = t.HireDate,
                JobTitle = t.JobTitle,
                LastName = t.LastName,
                MiddleName = t.MiddleName,
                Relationship = t.Relationship,
                Status = "",
                StatusDate = DateTime.MinValue,
                Subsidiary = t.Subsidiary,
                TerminationDate = t.TerminationDate
            })
                .ToList();

            return (count, dtos);
        }

        public (int filterCount, List<T> envelopes) GetLinkedEquityHolderEnvelopes<T>(int companyId,
            int packageId,
            int pageSize,
            int page,
            ILinkedEquityHolderQueryContainer<T> queryContainer,
            List<Expression<Func<T, bool>>> filters,
            Func<IQueryable<T>, IQueryable<T>> sorter)
        {
            IQueryable<LinkedEquityHolderQuery> baseQuery = context.DOCUMENT_PACKAGES
                 .Where(p => p.DOCUMENTPACKAGEID == packageId && p.COMPANYID == companyId)
                 .SelectMany(p => p.DOCUMENT_PACKAGE_RECIPIENTS
                    .OfType<DocumentPackageRecipientDynamic>()
                    .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS)
                    .OfType<DocumentPackageRecipientLinkEquityHolder>()
                     .Select(eqh => new LinkedEquityHolderQuery
                     {
                         EquityHolderId = (int)eqh.EQUITYHOLDERID,
                         FirstName = eqh.EMS_EQUITYHOLDER.FIRSTNAME,
                         MiddleName = eqh.EMS_EQUITYHOLDER.MIDDLENAME,
                         LastName = eqh.EMS_EQUITYHOLDER.LASTNAME,
                         EquityHolderCode = eqh.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                         Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(eqh.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                         EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                         HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(eqh.EQUITYHOLDERID, "A", DateTime.Now),
                         TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(eqh.EQUITYHOLDERID, DateTime.Now),
                         JobTitles = eqh.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                             .Where(c => c.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle)
                             .Select(lc => new LookupCategoryQuery
                             {
                                 AsOfDate = lc.ASOFDATE,
                                 Value = lc.BS__LOOKUP_VALUE.VALUE
                             })
                             .AsQueryable(),
                         Departments = eqh.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                             .Where(c => c.LOOKUPCATEGORYID == (int)LookupCategory.Department)
                             .Select(lc => new LookupCategoryQuery
                             {
                                 AsOfDate = lc.ASOFDATE,
                                 Value = lc.BS__LOOKUP_VALUE.VALUE
                             })
                             .AsQueryable(),
                         ExperienceGroups = eqh.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                             .Where(c => c.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup)
                             .Select(lc => new LookupCategoryQuery
                             {
                                 AsOfDate = lc.ASOFDATE,
                                 Value = lc.BS__LOOKUP_VALUE.VALUE
                             })
                             .AsQueryable(),
                         Subsidiaries = eqh.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOOKUP_CATEG
                             .Where(c => c.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode)
                             .Select(lc => new LookupCategoryQuery
                             {
                                 AsOfDate = lc.ASOFDATE,
                                 Value = lc.BS__LOOKUP_VALUE.VALUE
                             })
                             .AsQueryable(),
                         PackageEnvelopes = p.DOCUMENT_ENVELOPES.Select(e => new EnvelopeQuery()
                         {
                             Status = (EnvelopeStatus)(int)e.DocumentEnvelopeStatus,
                             StatusLastModDateTime = e.STATUSLASTMODDATETIME,
                             Recipients = e.DOCUMENT_ENVELOPE_RECIPIENTS.Select(r => new EnvelopeRecipientQuery()
                             {
                                 EquityHolderId = (int)r.EMS_EQUITYHOLDER.EQUITYHOLDERID
                             }).AsQueryable()
                         }).AsQueryable(),
                         PackageCompanyContactRecipients = p.DOCUMENT_PACKAGE_RECIPIENTS
                            .OfType<DocumentPackageRecipientCompanyContact>()
                            .Select(r => new RecipientQuery()
                            {
                                CompanyContact = new CompanyContactQuery()
                                {
                                    CompanyContactInfo = r.COMPANY_CONTACT.ContactInfo == null ? null : new CompanyContactInfoQuery()
                                    {
                                        EmailAddress = r.COMPANY_CONTACT.ContactInfo.EMAILADDRESS,
                                        CellPhone = r.COMPANY_CONTACT.ContactInfo.CELLPHONE
                                    },
                                    EquityHolder = r.COMPANY_CONTACT.EquityHolder == null ? null : new EquityHolderQuery()
                                    {
                                        Id = (int)r.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID,
                                        Email = r.COMPANY_CONTACT.EquityHolder.EMAILADDRESS,
                                        HomeCellPhone = r.COMPANY_CONTACT.EquityHolder.EMS_EQUITYHOLDER_LOCATION.Where(l => l.LOCATIONTYPECODE == "R").Select(l => l.CELLPHONE).FirstOrDefault()
                                    }
                                },
                                AuthType = (RecipientAuth)(int)r.DocumentRecipientAuth
                            }).AsQueryable(),
                         PackageDistributionGroupRecipients = p.DOCUMENT_PACKAGE_RECIPIENTS
                            .OfType<DocumentPackageRecipientDistributionGroup>()
                            .Select(r => new RecipientQuery()
                            {
                                DistributionGroupId = (int)r.BS__LOOKUP_VALUE_DistributionGroup.LOOKUPID,
                                AuthType = (RecipientAuth)(int)r.DocumentRecipientAuth
                            }).AsQueryable(),
                         PackageEquityHolderRecipients = p.DOCUMENT_PACKAGE_RECIPIENTS
                            .OfType<DocumentPackageRecipientEquityHolder>()
                            .Select(r => new RecipientQuery()
                            {
                                EquityHolder = new EquityHolderQuery()
                                {
                                    Id = (int)r.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                                    Email = r.EMS_EQUITYHOLDER.EMAILADDRESS,
                                    HomeCellPhone = r.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_LOCATION.Where(l => l.LOCATIONTYPECODE == "R").Select(l => l.CELLPHONE).FirstOrDefault()
                                },
                                AuthType = (RecipientAuth)(int)r.DocumentRecipientAuth
                            }).AsQueryable(),
                         CompanyContacts = context.COMPANY_CONTACT.Select(cc => new CompanyContactQuery()
                         {
                             DistributionGroups = cc.DistributionGroups.Select(dg => new LookupValueQuery()
                             {
                                 Value = dg.DistGroupLookupValue.VALUE,
                                 Id = (int)dg.DistGroupLookupValue.LOOKUPID
                             })
                         }).AsQueryable()
                     })
                  )
                 .AsQueryable();

            IQueryable<T> query = queryContainer.EnvelopeSelector(baseQuery);

            foreach (Expression<Func<T, bool>> filter in filters)
            {
                query = query.Where(filter);
            }

            query = sorter(query);

            return this.Materialize(query, page, pageSize);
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

        // Dummy method to add envelope for dev tests. 
        private static decimal maxCount = 0;
        public decimal AddNewEnvelope(int packageId, EnvelopeStatus completed)
        {
            DOCUMENT_PACKAGE package = this.context.DOCUMENT_PACKAGES.FirstOrDefault(p => p.DOCUMENTPACKAGEID == packageId);
            if (maxCount == 0)
            {
                maxCount = this.context.DOCUMENT_PACKAGE_RELEASES
                    .Select(r => r.COUNTER)
                    .DefaultIfEmpty(0)
                    .Max();
            }

            var release = new DOCUMENT_PACKAGE_RELEASE()
            {
                COMPANYID = package.COMPANYID,
                COUNTER = ++maxCount,
                DOCUMENTPACKAGERELEASEID = this.context.Database.SqlQuery<decimal>("select seq_document_package_release.nextval from dual").First()
            };
            this.context.DOCUMENT_PACKAGE_RELEASES.Add(release);

            return this.context.DOCUMENT_ENVELOPES.Add(new DOCUMENT_ENVELOPE()
            {
                CREATED = DateTime.Now,
                DOCUMENTENVELOPEID = this.context.Database.SqlQuery<decimal>("select seq_document_envelope.nextval from dual").First(),
                DOCUMENTPACKAGEID = packageId,
                DocumentEnvelopeStatus = completed.Convert<DocumentEnvelopeStatus>(),
                EXTERNALID = $"ext id {Guid.NewGuid()}",
                STATUSLASTMODDATETIME = DateTime.Now,
                DOCUMENT_PACKAGE_RELEASE = release,
                VENDORURL = "Some URL",
                VOIDEDREASON = null
            }).DOCUMENTENVELOPEID;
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
                  .Where(p => p.COMPANYID == companyId && p.ISDELETED != "Y")
                  .OrderBy(p => p.DOCUMENTPACKAGEID);

            if (id.HasValue)
            {
                companyPackages = companyPackages.Where(p => p.DOCUMENTPACKAGEID == id.Value);
            }

            // Query to get distribution packages
            IQueryable<T> distPackages = companyPackages.OfType<DocumentPackageDistribution>()
                .Select(d => new DistributionPackageQuery()
                {
                    CompanyId = d.COMPANYID,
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
                    }).AsQueryable(),
                    PublicToParticipantPortal = d.PUBLICTOPARTICIPANTPORTAL == "Y"
                }).Select(queryContainer.DistSelector);

            // General query to get shared properties
            Expression<Func<DOCUMENT_PACKAGE, DocumentPackageQuery>> getSharedProperties = p => new DocumentPackageQuery()
            {
                CompanyId = p.COMPANYID,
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
                    .Select(getSharedProperties).Select(queryContainer.ExerciseSelector);
            // Query to get grant acceptance package
            IQueryable<T> grantPackages = companyPackages.OfType<DocumentPackageGrantAcceptance>()
                    .Select(getSharedProperties).Select(queryContainer.GrantSelector);
            // Query to get security certificate package
            IQueryable<T> securityCertPackages = companyPackages.OfType<DocumentPackageSecurityCertificate>()
                    .Select(getSharedProperties).Select(queryContainer.SecurityCertificateSelector);
            // Query to get seed capital package
            IQueryable<T> seedCapitalPackages = companyPackages.OfType<DocumentPackageSeedCapitalAcceptance>()
                    .Select(getSharedProperties).Select(queryContainer.SeedCapitalSelector);
            // Query to get signature package
            IQueryable<T> signaturePackages = companyPackages.OfType<DocumentPackageSignature>()
                    .Select(getSharedProperties).Select(queryContainer.SignatureSelector);

            return distPackages
                .Union(exercisePackages)
                .Union(grantPackages)
                .Union(securityCertPackages)
                .Union(seedCapitalPackages)
                .Union(signaturePackages);
        }

        private (int totalCount, List<T> data) Materialize<T>(IQueryable<T> q, int page, int pageSize)
        {
            return (q.Count(), q.Skip((page - 1) * pageSize).Take(pageSize).ToList());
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
    }
}
