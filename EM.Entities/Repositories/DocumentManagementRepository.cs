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
            if(categoryId == 0)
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
        #endregion

        #region envelopes

        public (int filterCount, List<T> envelopes) GetLinkedEquityHolderEnvelopes<T>(int companyId,
                   int packageId,
                   Expression<Func<LinkedEquityHolderQuery<DistributionPackageQuery>, T>> linkedEquityHolderEnvelopeRecipientSelectorDistPackage,
                   Expression<Func<LinkedEquityHolderQuery<DocumentPackageQuery>, T>> linkedEquityHolderEnvelopeRecipientSelectorOtherPackage,
                   Func<IQueryable<T>, IQueryable<T>> sortAndFilter)
        {

            var q = from p in this.context.DOCUMENT_PACKAGES
                    join dr in this.context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>() on p.DOCUMENTPACKAGEID equals dr.DOCUMENTPACKAGEID
                    join rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>() on dr.DOCUMENTPACKAGERECIPIENTID equals rl.DOCUMENTPACKAGERECIPIENTID

                    join eqh1 in this.context.EMS_EQUITYHOLDERS on rl.EQUITYHOLDERID equals eqh1.EQUITYHOLDERID
                    join eql1 in this.context.EMS_EQUITYHOLDER_LOCATIONS.Where(l => l.ASOFDATE == (from l2 in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                                                                   where l2.EQUITYHOLDERID == l.EQUITYHOLDERID &&
                                                                                                   l2.ASOFDATE <= DateTime.Now &&
                                                                                                   l2.LOCATIONTYPECODE == l.LOCATIONTYPECODE
                                                                                                   select l2.ASOFDATE).Max()) on eqh1.EQUITYHOLDERID equals eql1.EQUITYHOLDERID into eql1Group
                    from eql1 in eql1Group.DefaultIfEmpty()

                    join r in this.context.DOCUMENT_PACKAGE_RECIPIENTS.Where(r1 => !(r1 is DocumentPackageRecipientDynamic)) on p.DOCUMENTPACKAGEID equals r.DOCUMENTPACKAGEID into rGroup
                    from r in rGroup

                    join eqh2 in this.context.EMS_EQUITYHOLDERS on (r as DocumentPackageRecipientEquityHolder).EQUITYHOLDERID equals eqh2.EQUITYHOLDERID into eqh2Group
                    from eqh2 in eqh2Group.DefaultIfEmpty()
                    join eql2 in this.context.EMS_EQUITYHOLDER_LOCATIONS.Where(l => l.ASOFDATE == (from l2 in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                                                                   where l2.EQUITYHOLDERID == l.EQUITYHOLDERID &&
                                                                                                   l2.ASOFDATE <= DateTime.Now &&
                                                                                                   l2.LOCATIONTYPECODE == l.LOCATIONTYPECODE
                                                                                                   select l2.ASOFDATE).Max()) on eqh2.EQUITYHOLDERID equals eql2.EQUITYHOLDERID into eql2Group
                    from eql2 in eql2Group.DefaultIfEmpty()

                    join eqh3 in this.context.EMS_EQUITYHOLDERS on (r as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EQUITYHOLDERID equals eqh3.EQUITYHOLDERID into eqh3Group
                    from eqh3 in eqh3Group.DefaultIfEmpty()
                    join eql3 in this.context.EMS_EQUITYHOLDER_LOCATIONS.Where(l => l.ASOFDATE == (from l2 in this.context.EMS_EQUITYHOLDER_LOCATIONS
                                                                                                   where l2.EQUITYHOLDERID == l.EQUITYHOLDERID &&
                                                                                                   l2.ASOFDATE <= DateTime.Now &&
                                                                                                   l2.LOCATIONTYPECODE == l.LOCATIONTYPECODE
                                                                                                   select l2.ASOFDATE).Max()) on eqh3.EQUITYHOLDERID equals eql3.EQUITYHOLDERID into eql3Group
                    from eql3 in eql3Group.DefaultIfEmpty()

                    join ci in this.context.BS__EMS_CONTACT_INFO on (r as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.CONTACTINFOID equals ci.CONTACTINFOID into ciGroup
                    from ci in ciGroup.DefaultIfEmpty()

                    join e in this.context.DOCUMENT_ENVELOPES on p.DOCUMENTPACKAGEID equals e.DOCUMENTPACKAGEID into eGroup
                    from e in eGroup.DefaultIfEmpty()

                    join er in this.context.DOCUMENT_ENVELOPE_RECIPIENTS on e.DOCUMENTENVELOPEID equals er.DOCUMENTENVELOPEID into erGroup
                    from er in erGroup.DefaultIfEmpty()

                    where p.DOCUMENTPACKAGEID == packageId &&
                    p.COMPANYID == companyId &&
                    (eql1 == null || eql1.LOCATIONTYPECODE == "R") &&
                    (eql2 == null || eql2.LOCATIONTYPECODE == "R") &&
                    (eql3 == null || eql3.LOCATIONTYPECODE == "R")
                    select new
                    {
                        Package = p,
                        LinkedEquityHolder = new
                        {
                            EquityHolder = eqh1,
                            Location = eql1,
                            AuthType = (RecipientAuth)dr.DocumentRecipientAuth
                        },
                        EquityHolderRecipient = new
                        {
                            EquityHolder = eqh2,
                            Location = eql2,
                            AuthType = (RecipientAuth)r.DocumentRecipientAuth
                        },
                        EquityHolderContactRecipient = new
                        {
                            EquityHolder = eqh3,
                            Location = eql3,
                            AuthType = (RecipientAuth)r.DocumentRecipientAuth
                        },
                        CompanyContact = new
                        {
                            ContactInfo = ci,
                            AuthType = (RecipientAuth)r.DocumentRecipientAuth
                        },
                        Envelope = e,
                        EnvelopeRecipient = er
                    };

            var data = q
                .Select(a => new
                {
                    Package = a.Package,
                    LinkedEquityHolder = new
                    {
                        Id = (int)a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID,
                        //Department = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department)).VALUE,
                        EquityHolderCode = a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERCODE,
                        //EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                        //ExperienceGroup = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup)).VALUE,
                        FirstName = a.LinkedEquityHolder.EquityHolder.FIRSTNAME,
                        //JobTitle = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle)).VALUE,
                        //HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, "A", DateTime.Now),
                        LastName = a.LinkedEquityHolder.EquityHolder.LASTNAME,
                        MiddleName = a.LinkedEquityHolder.EquityHolder.MIDDLENAME,
                        //Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                        //Subsidiary = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode)).VALUE,
                        //TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(a.LinkedEquityHolder.EquityHolder.EQUITYHOLDERID, DateTime.Now),
                        Email = a.LinkedEquityHolder.EquityHolder.EMAILADDRESS,
                        HomeCellPhone = a.LinkedEquityHolder.Location.CELLPHONE,
                        AuthType = a.LinkedEquityHolder.AuthType,
                    },
                    EquityHolderRecipient = new
                    {
                        Id = (int?)a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID,
                        //Department = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department)).VALUE,
                        EquityHolderCode = a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERCODE,
                        //EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                        //ExperienceGroup = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup)).VALUE,
                        FirstName = a.EquityHolderRecipient.EquityHolder.FIRSTNAME,
                        //JobTitle = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle)).VALUE,
                        //HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, "A", DateTime.Now),
                        LastName = a.EquityHolderRecipient.EquityHolder.LASTNAME,
                        MiddleName = a.EquityHolderRecipient.EquityHolder.MIDDLENAME,
                        //Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                        //Subsidiary = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode)).VALUE,
                        //TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(a.EquityHolderRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now),
                        Email = a.EquityHolderRecipient.EquityHolder.EMAILADDRESS,
                        HomeCellPhone = a.EquityHolderRecipient.Location.CELLPHONE,
                        AuthType = a.EquityHolderRecipient.AuthType,
                    },
                    EquityHolderContactRecipient = new
                    {
                        Id = (int?)a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID,
                        //Department = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department)).VALUE,
                        EquityHolderCode = a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERCODE,
                        //EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                        //ExperienceGroup = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup)).VALUE,
                        FirstName = a.EquityHolderContactRecipient.EquityHolder.FIRSTNAME,
                        //JobTitle = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle)).VALUE,
                        //HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, "A", DateTime.Now),
                        LastName = a.EquityHolderContactRecipient.EquityHolder.LASTNAME,
                        MiddleName = a.EquityHolderContactRecipient.EquityHolder.MIDDLENAME,
                        //Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                        //Subsidiary = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode)).VALUE,
                        //TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(a.EquityHolderContactRecipient.EquityHolder.EQUITYHOLDERID, DateTime.Now),
                        Email = a.EquityHolderContactRecipient.EquityHolder.EMAILADDRESS,
                        HomeCellPhone = a.EquityHolderContactRecipient.Location.CELLPHONE,
                        AuthType = a.EquityHolderContactRecipient.AuthType,
                    },
                    CompanyContact = new
                    {
                        Id = (int?)a.CompanyContact.ContactInfo.CONTACTINFOID,
                        HomeCellPhone = a.CompanyContact.ContactInfo.CELLPHONE,
                        Email = a.CompanyContact.ContactInfo.EMAILADDRESS,
                        AuthType = a.CompanyContact.AuthType,
                    }
                })
                .ToList();

            var baseQuery = this.context.DOCUMENT_PACKAGES
                .Where(p => p.DOCUMENTPACKAGEID == packageId && p.COMPANYID == companyId)
                .SelectMany(p => p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>()
                    .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>().Select(rl => new
                    {
                        Package = p,
                        Recipient = r,
                        Link = rl,
                        EquityHolder = rl.EMS_EQUITYHOLDER
                    })))
                .GroupJoin(context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientEquityHolder>(),
                    a => a.Package.DOCUMENTPACKAGEID,
                    r => r.DOCUMENTPACKAGEID,
                    (a, r) => new
                    {
                        a.Package,
                        a.Recipient,
                        a.Link,
                        a.EquityHolder,
                        EquityHolderRecipients = r
                    })
                .GroupJoin(context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientCompanyContact>()
                    .Where(cc => cc.COMPANY_CONTACT.EquityHolder != null),
                    a => a.Package.DOCUMENTPACKAGEID,
                    r => r.DOCUMENTPACKAGEID,
                    (a, r) => new
                    {
                        a.Package,
                        a.Recipient,
                        a.Link,
                        a.EquityHolder,
                        a.EquityHolderRecipients,
                        CompanyContactEquityHolders = r
                    })
                .GroupJoin(context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientCompanyContact>()
                    .Where(cc => cc.COMPANY_CONTACT.ContactInfo != null),
                    a => a.Package.DOCUMENTPACKAGEID,
                    r => r.DOCUMENTPACKAGEID,
                    (a, r) => new
                    {
                        a.Package,
                        a.Recipient,
                        a.Link,
                        a.EquityHolder,
                        a.EquityHolderRecipients,
                        a.CompanyContactEquityHolders,
                        CompanyContactContactInfos = r
                    })
                .GroupJoin(context.DOCUMENT_ENVELOPES,
                    a => a.Package.DOCUMENTPACKAGEID,
                    e => e.DOCUMENTPACKAGEID,
                    (a, e) => new
                    {
                        a.Package,
                        a.Recipient,
                        a.Link,
                        a.EquityHolder,
                        a.EquityHolderRecipients,
                        a.CompanyContactEquityHolders,
                        a.CompanyContactContactInfos,
                        Envelopes = e.GroupJoin(context.DOCUMENT_ENVELOPE_RECIPIENTS,
                            e1 => e1.DOCUMENTENVELOPEID,
                            er => er.DOCUMENTENVELOPEID,
                            (e1, er) => new
                            {
                                Envelope = e1,
                                Recipient = er
                            })
                    })
                .Select(a => new
                {
                    Package = a.Package,
                    LinkedEquityHolderRecipient = new EquityHolderRecipientQuery
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Id = (int)a.EquityHolder.EQUITYHOLDERID,
                            Department = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department)).VALUE,
                            EquityHolderCode = a.EquityHolder.EQUITYHOLDERCODE,
                            EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(a.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                            ExperienceGroup = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup)).VALUE,
                            FirstName = a.EquityHolder.FIRSTNAME,
                            JobTitle = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle)).VALUE,
                            HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(a.EquityHolder.EQUITYHOLDERID, "A", DateTime.Now),
                            LastName = a.EquityHolder.LASTNAME,
                            MiddleName = a.EquityHolder.MIDDLENAME,
                            Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(a.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                            Subsidiary = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(a.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode)).VALUE,
                            TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(a.EquityHolder.EQUITYHOLDERID, DateTime.Now),
                            Email = a.EquityHolder.EMAILADDRESS,
                            HomeCellPhone = this.context.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(l => l.EQUITYHOLDERID == a.EquityHolder.EQUITYHOLDERID &&
                                l.LOCATIONTYPECODE == "R" &&
                                l.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS.Where(l2 => l2.EQUITYHOLDERID == a.EquityHolder.EQUITYHOLDERID && l2.LOCATIONTYPECODE == "R").Max(l2 => l2.ASOFDATE))
                                .CELLPHONE,
                        },
                        AuthType = (RecipientAuth)a.Recipient.DocumentRecipientAuth
                    },
                    EquityHolderRecipients = a.EquityHolderRecipients.Select(eqh => new EquityHolderRecipientQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Id = (int)eqh.EQUITYHOLDERID,
                            Department = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department)).VALUE,
                            EquityHolderCode = eqh.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                            EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                            ExperienceGroup = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup)).VALUE,
                            FirstName = eqh.EMS_EQUITYHOLDER.FIRSTNAME,
                            JobTitle = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle)).VALUE,
                            HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", DateTime.Now),
                            LastName = eqh.EMS_EQUITYHOLDER.LASTNAME,
                            MiddleName = eqh.EMS_EQUITYHOLDER.MIDDLENAME,
                            Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                            Subsidiary = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode)).VALUE,
                            TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now),
                            Email = a.EquityHolder.EMAILADDRESS,
                            HomeCellPhone = this.context.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(l => l.EQUITYHOLDERID == a.EquityHolder.EQUITYHOLDERID &&
                                l.LOCATIONTYPECODE == "R" &&
                                l.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS.Where(l2 => l2.EQUITYHOLDERID == a.EquityHolder.EQUITYHOLDERID && l2.LOCATIONTYPECODE == "R").Max(l2 => l2.ASOFDATE))
                                .CELLPHONE,
                        },
                        AuthType = (RecipientAuth)eqh.DocumentRecipientAuth
                    }).AsQueryable(),
                    EquityHolderContacts = a.CompanyContactEquityHolders.Select(eqh => new EquityHolderRecipientQuery()
                    {
                        EquityHolder = new EquityHolderQuery()
                        {
                            Id = (int)eqh.COMPANY_CONTACT.EQUITYHOLDERID,
                            Department = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.Department)).VALUE,
                            EquityHolderCode = eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERCODE,
                            EquityHolderStatus = OracleFunctions.F_EMS_EQH_LAST_VAL(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                            ExperienceGroup = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.ExperienceGroup)).VALUE,
                            FirstName = eqh.COMPANY_CONTACT.EquityHolder.FIRSTNAME,
                            JobTitle = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.JobTitle)).VALUE,
                            HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, "A", DateTime.Now),
                            LastName = eqh.COMPANY_CONTACT.EquityHolder.LASTNAME,
                            MiddleName = eqh.COMPANY_CONTACT.EquityHolder.MIDDLENAME,
                            Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now, "RELATIONSHIPTOCOMPANYCODE"),
                            Subsidiary = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now, (int)LookupCategory.SubsidiaryCode)).VALUE,
                            TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(eqh.COMPANY_CONTACT.EquityHolder.EQUITYHOLDERID, DateTime.Now),
                            Email = a.EquityHolder.EMAILADDRESS,
                            HomeCellPhone = this.context.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(l => l.EQUITYHOLDERID == a.EquityHolder.EQUITYHOLDERID &&
                                l.LOCATIONTYPECODE == "R" &&
                                l.ASOFDATE == this.context.EMS_EQUITYHOLDER_LOCATIONS.Where(l2 => l2.EQUITYHOLDERID == a.EquityHolder.EQUITYHOLDERID && l2.LOCATIONTYPECODE == "R").Max(l2 => l2.ASOFDATE))
                                .CELLPHONE,
                        },
                        AuthType = (RecipientAuth)eqh.DocumentRecipientAuth
                    }).AsQueryable(),
                    Contacts = a.CompanyContactContactInfos.Select(ci => new CompanyContactInfoRecipientQuery()
                    {
                        ContactInfo = new CompanyContactInfoQuery()
                        {
                            CellPhone = ci.COMPANY_CONTACT.ContactInfo.CELLPHONE,
                            EmailAddress = ci.COMPANY_CONTACT.ContactInfo.EMAILADDRESS,
                        },
                        AuthType = (RecipientAuth)ci.DocumentRecipientAuth
                    }).AsQueryable(),
                    Envelopes = a.Envelopes.Select(e => new EnvelopeQuery()
                    {
                        Recipients = e.Recipient.Select(r => new EnvelopeRecipientQuery()
                        {
                            EquityHolderId = (int)r.EQUITYHOLDERID,
                            //RecipientDynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType
                        }).AsQueryable(),
                        Status = (EnvelopeStatus)e.Envelope.DocumentEnvelopeStatus,
                        StatusLastModDateTime = e.Envelope.STATUSLASTMODDATETIME
                    }).AsQueryable()
                });

            var query = baseQuery.Where(a => a.Package is DocumentPackageDistribution)
                .Select(a => new LinkedEquityHolderQuery<DistributionPackageQuery>()
                {
                    Package = new DistributionPackageQuery()
                    {
                        CompanyId = a.Package.COMPANYID,
                        Description = a.Package.DESCRIPTION,
                        EffectiveDate = (a.Package as DocumentPackageDistribution).EFFECTIVEDATE,
                        Id = a.Package.DOCUMENTPACKAGEID,
                        LastModDateTime = a.Package.LASTMODDATETIME,
                        LastModUserId = (int)a.Package.LASTMODUSERID,
                        Name = a.Package.NAME,
                        DynamicRecipients = a.Package.DOCUMENT_PACKAGE_RECIPIENTS
                            .OfType<DocumentPackageRecipientDynamic>()
                            .Select(r => new DynamicRecipientQuery() { DynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType })
                            .AsQueryable(),
                        TemplateDocuments = a.Package.DOCUMENT_PACKAGE_DOCUMENTS.Select(doc => new DocumentQuery()
                        {
                        }).AsQueryable(),
                        Envelopes = a.Package.DOCUMENT_ENVELOPES.Select(e => new EnvelopeQuery()
                        {
                            Recipients = e.DOCUMENT_ENVELOPE_RECIPIENTS.Select(r => new EnvelopeRecipientQuery()
                            {
                                EquityHolderId = (int)r.EQUITYHOLDERID,
                                //RecipientDynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType
                            }).AsQueryable(),
                            Status = (EnvelopeStatus)e.DocumentEnvelopeStatus,
                            StatusLastModDateTime = e.STATUSLASTMODDATETIME
                        }).AsQueryable(),
                        PublicToParticipantPortal = (a.Package as DocumentPackageDistribution).PUBLICTOPARTICIPANTPORTAL == "Y"
                    },
                    ContactRecipients = a.Contacts,
                    Envelopes = a.Envelopes,
                    EquityHolderContactRecipients = a.EquityHolderContacts,
                    EquityHolderRecipients = a.EquityHolderRecipients,
                    LinkedEquityHolderRecipient = a.LinkedEquityHolderRecipient
                })
                .Select(linkedEquityHolderEnvelopeRecipientSelectorDistPackage)
                .Concat(baseQuery.Where(a => !(a.Package is DocumentPackageDistribution))
                .Select(a => new LinkedEquityHolderQuery<DocumentPackageQuery>()
                {
                    Package = new DocumentPackageQuery()
                    {
                        CompanyId = a.Package.COMPANYID,
                        Description = a.Package.DESCRIPTION,
                        Id = a.Package.DOCUMENTPACKAGEID,
                        LastModDateTime = a.Package.LASTMODDATETIME,
                        LastModUserId = (int)a.Package.LASTMODUSERID,
                        Name = a.Package.NAME,
                        DynamicRecipients = a.Package.DOCUMENT_PACKAGE_RECIPIENTS
                            .OfType<DocumentPackageRecipientDynamic>()
                            .Select(r => new DynamicRecipientQuery() { DynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType })
                            .AsQueryable(),
                        TemplateDocuments = a.Package.DOCUMENT_PACKAGE_DOCUMENTS.Select(doc => new DocumentQuery()
                        {
                        }).AsQueryable(),
                        Envelopes = a.Package.DOCUMENT_ENVELOPES.Select(e => new EnvelopeQuery()
                        {
                            Recipients = e.DOCUMENT_ENVELOPE_RECIPIENTS.Select(r => new EnvelopeRecipientQuery()
                            {
                                EquityHolderId = (int)r.EQUITYHOLDERID,
                                //RecipientDynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType
                            }).AsQueryable(),
                            Status = (EnvelopeStatus)e.DocumentEnvelopeStatus,
                            StatusLastModDateTime = e.STATUSLASTMODDATETIME
                        }).AsQueryable()
                    },
                    ContactRecipients = a.Contacts,
                    Envelopes = a.Envelopes,
                    EquityHolderContactRecipients = a.EquityHolderContacts,
                    EquityHolderRecipients = a.EquityHolderRecipients,
                    LinkedEquityHolderRecipient = a.LinkedEquityHolderRecipient
                })
                .Select(linkedEquityHolderEnvelopeRecipientSelectorOtherPackage));

            return this.Materialize(query, 1, int.MaxValue);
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
                        Recipients = e.DOCUMENT_ENVELOPE_RECIPIENTS.Select(r => new EnvelopeRecipientQuery()
                        {
                            EquityHolderId = (int)r.EQUITYHOLDERID,
                            //RecipientDynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType
                        }).AsQueryable(),
                        Status = (EnvelopeStatus)e.DocumentEnvelopeStatus,
                        StatusLastModDateTime = e.STATUSLASTMODDATETIME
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
                    Recipients = e.DOCUMENT_ENVELOPE_RECIPIENTS.Select(r => new EnvelopeRecipientQuery()
                    {
                        EquityHolderId = (int)r.EQUITYHOLDERID,
                        //RecipientDynamicType = (RecipientDynamicType)r.DocumentRecipientDynamicType
                    }).AsQueryable(),
                    Status = (EnvelopeStatus)e.DocumentEnvelopeStatus,
                    StatusLastModDateTime = e.STATUSLASTMODDATETIME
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
