using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Translators;
using EM.BusinessLogic.Taxes;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Functions;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace EM.Entities.DataAccess
{
    public class DocumentManagementDal : IDocumentManagementDal
    {
        private readonly IOracleContext _context;
        private readonly Expression<Func<string, string, string>> _f_concat;
        private readonly Expression<Func<decimal, string, string>> _f_to_char;
        private readonly Lazy<Expression<Func<string, string>>> _awardTypeEnumStringTranslator;
        private readonly Lazy<Expression<Func<string, AwardType?>>> _awardTypeEnumTranslator;


        public DocumentManagementDal(IOracleContext oracleContext,
            IOracleFunctions oracleFunctions,
            IAwardEnumTranslator awardEnumTranslator)
        {
            _context = oracleContext;
            _f_concat = oracleFunctions.F_CONCAT;
            _f_to_char = oracleFunctions.F_TO_CHAR;
            _awardTypeEnumStringTranslator = new Lazy<Expression<Func<string, string>>>(() => this.GetAwardTypeEnumStringTranslator(awardEnumTranslator));
            _awardTypeEnumTranslator = new Lazy<Expression<Func<string, AwardType?>>>(() => this.GetAwardTypeEnumTranslator(awardEnumTranslator));
        }

        [Transaction]
        public IQueryable<DocumentEnvelopeRecipientLinkDocumentDatas> GetEnvelopeRecipientLinkDocumentDatas(decimal companyId)
        {
            return (from erl in this.GetPackages((int)companyId, false).SelectMany(p => p.DOCUMENT_ENVELOPES.SelectMany(e => e.DOCUMENT_ENVELOPE_RECIPIENTS.SelectMany(er => er.DOCUMENT_ENVELOPE_RCPT_LINKS)))
                    join eqh in this._context.EMS_EQUITYHOLDERS on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.EquityHolder, EntityId = eqh.EQUITYHOLDERID } into eqhGroup
                    from eqh in eqhGroup.DefaultIfEmpty()
                    join cc in this._context.COMPANY_CONTACT on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.CompanyContact, EntityId = cc.ID } into ccGroup
                    from cc in ccGroup.DefaultIfEmpty()
                    join exer in this._context.BS__EMS_STOCK_OPTION_EXERCISES on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.Exercise, EntityId = exer.EXERCISEID } into exerGroup
                    from exer in exerGroup.DefaultIfEmpty()
                    join rs in this._context.EMS_RS_AWARDS on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.RsAward, EntityId = rs.RSAWARDID } into rsGroup
                    from rs in rsGroup.DefaultIfEmpty()
                    join so in this._context.BS__EMS_OPTION_GRANTS on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.StockOption, EntityId = so.GRANTID } into soGroup
                    from so in soGroup.DefaultIfEmpty()
                    join rste in this._context.EMS_RS_TAXABLE_EVENTS on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.RsEvent, EntityId = rste.RSTAXABLEEVENTID } into rsteGroup
                    from rste in rsteGroup.DefaultIfEmpty()
                    join piu in this._context.EMS_STOCK_REPURCHASES on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.PIURepurchase, EntityId = piu.ID } into piuGroup
                    from piu in piuGroup.DefaultIfEmpty()
                    join seed in this._context.EMS_SEEDCAPITAL_SEC_ISSUE on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.SeedCapitalIssue, EntityId = seed.ID } into seedGroup
                    from seed in seedGroup.DefaultIfEmpty()
                    join sec in this._context.BS__EMS_SECURITY_ISSUES on new { LinkType = erl.RecipientLinkType, EntityId = erl.ENTITYLINKID }
                       equals new { LinkType = RecipientLinkType.Security, EntityId = sec.SECURITYISSUEID } into secGroup
                    from sec in secGroup.DefaultIfEmpty()

                    from doc in erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_DOCUMENTS

                    select new DocumentEnvelopeRecipientLinkDocumentDatas()
                    {
                        BS__EMS_OPTION_GRANT = so,
                        BS__EMS_SECURITY_ISSUE = sec,
                        BS__EMS_STOCK_OPTION_EXERCISE = exer,
                        COMPANY_CONTACT = cc,
                        DOCUMENT_ENVELOPE_DOCUMENT = doc,
                        DOCUMENT_ENVELOPE_RCPT_LINK = erl,
                        EMS_EQUITYHOLDER = eqh,
                        EMS_RS_AWARD = rs,
                        EMS_RS_TAXABLE_EVENT = rste,
                        EMS_SEEDCAPITAL_SECURITY_ISSUE = seed,
                        EMS_STOCK_REPURCHASE = piu,
                    });
        }

        [Transaction]
        public IQueryable<DocumentPackageRecipientDocumentDatas> GetPackageRecipientLinkDocumentDatas(decimal companyId)
        {
            return this.GetPackages((int)companyId, false)
                .SelectMany(p => p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>())
                .LeftJoin(_context.DOCUMENT_PKG_RCPT_LINKS, x => x.DOCUMENTPACKAGERECIPIENTID, x => x.DOCUMENTPACKAGERECIPIENTID, (x1, x2) => new { x1, x2 })
                .SelectMany(x => x.x1.DOCUMENT_PACKAGE.DOCUMENT_PACKAGE_DOCUMENTS
                    .Select(doc => new DocumentPackageRecipientDocumentDatas()
                    {
                        DOCUMENT_PACKAGE_DOCUMENT = doc,
                        DOCUMENT_PKG_RCPT_LINK = x.x2
                    }));
        }

        [Transaction]
        public IQueryable<DOCUMENT_PACKAGE> GetPackages(int companyId, bool includeDeleted)
        {
            return _context.DOCUMENT_PACKAGES
                .Where(x => x.COMPANYID == companyId)
                .Where(x => includeDeleted || x.ISDELETED != "Y");
        }

        [Transaction]
        public Expression<Func<DOCUMENT_PACKAGE, PackageType>> PackageTypeSelector() =>
            p => p is DocumentPackageDistribution ? PackageType.Distribution :
                p is DocumentPackageExerciseAgreement ? PackageType.ExerciseAgreement :
                p is DocumentPackageGrantAcceptance ? PackageType.GrantAcceptance :
                p is DocumentPackageCertificateRepresentation ? PackageType.CertificateRepresentation :
                p is DocumentPackageSeedCapitalAcceptance ? PackageType.SeedCapitalAcceptance :
                p is DocumentPackageSignature ? PackageType.Signature :
                p is DocumentPackageStandAlone ? PackageType.StandAlone :
                ((PackageType?)null).Value;

        [Transaction]
        public Expression<Func<DOCUMENT_PKG_RCPT_LINK, RecipientLinkType>> PackageRecipientLinkTypeSelector() =>
            prl => prl is DocumentPackageRecipientLinkCompanyContact ? RecipientLinkType.CompanyContact :
                    prl is DocumentPackageRecipientLinkDistributionGroup ? RecipientLinkType.DistributionGroup :
                    prl is DocumentPackageRecipientLinkEquityHolder ? RecipientLinkType.EquityHolder :
                    prl is DocumentPackageRecipientLinkExercise ? RecipientLinkType.Exercise :
                    prl is DocumentPackageRecipientLinkGrantPackageCode ? RecipientLinkType.GrantPackageCode :
                    prl is DocumentPackageRecipientLinkPlan ? RecipientLinkType.Plan :
                    prl is DocumentPackageRecipientLinkRsAward ? RecipientLinkType.RsAward :
                    prl is DocumentPackageRecipientLinkSecurity ? RecipientLinkType.Security :
                    prl is DocumentPackageRecipientLinkSecurityIssue ? RecipientLinkType.SecurityIssue :
                    prl is DocumentPackageRecipientLinkSeedCapitalIssue ? RecipientLinkType.SeedCapitalIssue :
                    prl is DocumentPackageRecipientLinkStockOption ? RecipientLinkType.StockOption :
                    prl is DocumentPackageRecipientLinkRsEvent ? RecipientLinkType.RsEvent :
                    prl is DocumentPackageRecipientLinkPIURepurchase ? RecipientLinkType.PIURepurchase :
                    ((RecipientLinkType?)null).Value;

        [Transaction]
        public Expression<Func<DOCUMENT_PKG_RCPT_LINK, decimal>> EntityLinkIdSelector() =>
            prl => prl is DocumentPackageRecipientLinkCompanyContact ? (prl as DocumentPackageRecipientLinkCompanyContact).COMPANYCONTACTID :
                   prl is DocumentPackageRecipientLinkDistributionGroup ? (prl as DocumentPackageRecipientLinkDistributionGroup).DISTRIBUTIONGROUPLOOKUPID :
                   prl is DocumentPackageRecipientLinkEquityHolder ? (prl as DocumentPackageRecipientLinkEquityHolder).EQUITYHOLDERID :
                   prl is DocumentPackageRecipientLinkExercise ? (prl as DocumentPackageRecipientLinkExercise).EXERCISEID :
                   prl is DocumentPackageRecipientLinkGrantPackageCode ? (prl as DocumentPackageRecipientLinkGrantPackageCode).GRANTPACKAGECODEID :
                   prl is DocumentPackageRecipientLinkPlan ? (prl as DocumentPackageRecipientLinkPlan).STOCKOPTIONPLANID :
                   prl is DocumentPackageRecipientLinkRsAward ? (prl as DocumentPackageRecipientLinkRsAward).RSAWARDID :
                   prl is DocumentPackageRecipientLinkSecurity ? (prl as DocumentPackageRecipientLinkSecurity).SECURITYID :
                   prl is DocumentPackageRecipientLinkSecurityIssue ? (prl as DocumentPackageRecipientLinkSecurityIssue).SECURITYISSUEID :
                   prl is DocumentPackageRecipientLinkSeedCapitalIssue ? (prl as DocumentPackageRecipientLinkSeedCapitalIssue).SEEDCAPITALISSUANCEID :
                   prl is DocumentPackageRecipientLinkStockOption ? (prl as DocumentPackageRecipientLinkStockOption).GRANTID :
                   prl is DocumentPackageRecipientLinkRsEvent ? (prl as DocumentPackageRecipientLinkRsEvent).RSTAXABLEEVENTID :
                   prl is DocumentPackageRecipientLinkPIURepurchase ? (prl as DocumentPackageRecipientLinkPIURepurchase).STOCKREPURCHASEID :
                   default;

        [Transaction]
        public Expression<Func<RecipientLinkType, COMPANY_CONTACT, EMS_EQUITYHOLDER, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_AWARD,
            BS__EMS_SECURITY_ISSUE, EMS_SEEDCAPITAL_SECURITY_ISSUE, BS__EMS_OPTION_GRANT, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, string>> AttachedAttributeSelector()
        {
            return x().Expand();

            Expression<Func<RecipientLinkType, COMPANY_CONTACT, EMS_EQUITYHOLDER, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_AWARD,
            BS__EMS_SECURITY_ISSUE, EMS_SEEDCAPITAL_SECURITY_ISSUE, BS__EMS_OPTION_GRANT, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, string>> x()
            {
                var companyContactAttachmentIdSelector = this.CompanyContactAttachmentIdSelector();
                var equityHolderAttachmentIdSelector = this.EquityHolderAttachmentIdSelector();
                var stockOptionExerciseAttachmentIdSelector = this.StockOptionExerciseAttachmentIdSelector();
                var rsAwardAttachmentIdSelector = this.RsAwardAttachmentIdSelector();
                var securityIssueAttachmentIdSelector = this.SecurityIssueAttachmentIdSelector();
                var seedCapitalIssueAttachmentIdSelector = this.SeedCapitalIssueAttachmentIdSelector();
                var stockOptionGrantAttachmentIdSelector = this.StockOptionGrantAttachmentIdSelector();
                var rsTaxableEventAttachmentIdSelector = this.RsTaxableEventAttachmentIdSelector();
                var piuRepurchaseAttachmentIdSelector = this.PiuRepurchaseAttachmentIdSelector();

                return (rlt, cc, eqh, exer, rs, secIssue, seedIssue, so, rste, piu) =>
                    rlt == RecipientLinkType.CompanyContact ? companyContactAttachmentIdSelector.Invoke(cc) :
                    rlt == RecipientLinkType.EquityHolder ? equityHolderAttachmentIdSelector.Invoke(eqh) :
                    rlt == RecipientLinkType.Exercise ? stockOptionExerciseAttachmentIdSelector.Invoke(exer) :
                    rlt == RecipientLinkType.RsAward ? rsAwardAttachmentIdSelector.Invoke(rs) :
                    rlt == RecipientLinkType.SecurityIssue ? securityIssueAttachmentIdSelector.Invoke(secIssue) :
                    rlt == RecipientLinkType.SeedCapitalIssue ? seedCapitalIssueAttachmentIdSelector.Invoke(seedIssue) :
                    rlt == RecipientLinkType.StockOption ? stockOptionGrantAttachmentIdSelector.Invoke(so) :
                    rlt == RecipientLinkType.RsEvent ? rsTaxableEventAttachmentIdSelector.Invoke(rste) :
                    rlt == RecipientLinkType.PIURepurchase ? piuRepurchaseAttachmentIdSelector.Invoke(piu) :
                    null;
            }
        }

        [Transaction]
        public Expression<Func<string, AwardType?>> GetAwardTypeEnumTranslator()
        {
            return _awardTypeEnumTranslator.Value;
        }

        [Transaction]
        public Expression<Func<DOCUMENT_PACKAGE, PackageType>> GetPackageTypeSelector()
        {
            return x => x is DocumentPackageCertificateRepresentation ? PackageType.CertificateRepresentation :
                x is DocumentPackageDistribution ? PackageType.Distribution :
                x is DocumentPackageExerciseAgreement ? PackageType.ExerciseAgreement :
                x is DocumentPackageGrantAcceptance ? PackageType.GrantAcceptance :
                x is DocumentPackageSeedCapitalAcceptance ? PackageType.SeedCapitalAcceptance :
                x is DocumentPackageSignature ? PackageType.Signature :
                x is DocumentPackageStandAlone ? PackageType.StandAlone :
                ((PackageType?)null).Value;
        }

        [Transaction]
        public IQueryable<TOut> QueryEnvelopeDatas<TPRL, TEntity, TKey, TOut>(int packageId,
           int companyId,
           RecipientLinkType recipientLinkType,
           IQueryable<TPRL> prls,
           IQueryable<TEntity> entities,
           Expression<Func<TPRL, TKey>> prlKey,
           Expression<Func<TEntity, TKey>> entityKey,
           Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, TKey>> erlKey,
           Expression<Func<TPRL,
               DOCUMENT_ENVELOPE_RCPT_LINK,
               TEntity,
               TOut>> selector)
            where TPRL : DOCUMENT_PKG_RCPT_LINK
            where TEntity : class
        {
            var q1 = _context.DOCUMENT_PKG_RCPT_LINKS.OfType<TPRL>()
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");

            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> q2 = _context.DOCUMENT_ENVELOPE_RCPT_LINKS
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y");

            return q1.AsExpandable().FullOuterJoin(q2.AsExpandable(),
                x => new { key = prlKey.Invoke(x), voided = false },
                x => new { key = erlKey.Invoke(x), voided = x.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus == EnvelopeStatus.Voided },
                (x1, x2) => new { prl = x1, erl = x2 })
                .Join(entities,
                    x => x.erl != null ? erlKey.Invoke(x.erl) : prlKey.Invoke(x.prl),
                    entityKey,
                    (x1, x2) => selector.Invoke(x1.prl, x1.erl, x2));
            ;
        }

        [Transaction]
        public IQueryable<TOut> QueryEnvelopeDatas<TPRL, TEntity, TPRLKey, TErlKey, TOut>(int companyId,
           RecipientLinkType[] recipientLinkTypes,
           IQueryable<DOCUMENT_PACKAGE> packages,
           IQueryable<TEntity> entities,
           Expression<Func<TPRL, TPRLKey>> prlKey,
           Expression<Func<TEntity, TPRLKey>> entityPrlKey,
           Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, TErlKey>> erlKey,
           Expression<Func<TEntity, TErlKey>> entityErlKey,
           Expression<Func<TPRL,
               DOCUMENT_ENVELOPE_RCPT_LINK,
               TEntity,
               TOut>> selector)
            where TPRL : DOCUMENT_PKG_RCPT_LINK
        {
            Expression<Func<RecipientLinkType, bool>> rcptLinkMatch = x => false;
            foreach (var rlt in recipientLinkTypes)
            {
                Expression<Func<RecipientLinkType, bool>> inner = x => x == rlt || rcptLinkMatch.Invoke(x);
                rcptLinkMatch = inner.Expand();
            }

            var q1 = packages.SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS)
                .OfType<DocumentPackageRecipientDynamic>()
                .SelectMany(x => x.DOCUMENT_PKG_RCPT_LINKS)
                .OfType<TPRL>();

            var q2 = packages.SelectMany(x => x.DOCUMENT_ENVELOPES)
                .SelectMany(x => x.DOCUMENT_ENVELOPE_RECIPIENTS)
                .SelectMany(x => x.DOCUMENT_ENVELOPE_RCPT_LINKS)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .Where(erl => rcptLinkMatch.Invoke(erl.RecipientLinkType));

            var prlEntities = entities.Join(q1, entityPrlKey, prlKey, (x1, x2) => new { x1, x2 })
                 .LeftJoin(q2.Where(x => x.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                     x => entityErlKey.Invoke(x.x1),
                     erlKey,
                     (x1, x2) => new { entity = x1.x1, prl = x1.x2, erl = x2 });
            var erlEntities = entities.Join(q2, entityErlKey, erlKey, (x1, x2) => new { x1, x2 })
                     .LeftJoin(q1, x => entityPrlKey.Invoke(x.x1), prlKey, (x1, x2) => new { entity = x1.x1, prl = x2, erl = x1.x2 });

            return prlEntities.Union(erlEntities).Select(x => selector.Invoke(x.prl, x.erl, x.entity));
        }

        [Transaction]
        public IQueryable<TOut> QueryEnvelopeDatas<TPRL, TEntity, TPRLKey, TErlKey, TOut>(int packageId,
           int companyId,
           RecipientLinkType[] recipientLinkTypes,
           IQueryable<TPRL> prls,
           IQueryable<TEntity> entities,
           Expression<Func<TPRL, TPRLKey>> prlKey,
           Expression<Func<TEntity, TPRLKey>> entityPrlKey,
           Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, TErlKey>> erlKey,
           Expression<Func<TEntity, TErlKey>> entityErlKey,
           Expression<Func<TPRL,
               DOCUMENT_ENVELOPE_RCPT_LINK,
               TEntity,
               TOut>> selector)
            where TPRL : DOCUMENT_PKG_RCPT_LINK
        {
            if (!recipientLinkTypes.Any())
            {
                throw new ArgumentException($"{nameof(recipientLinkTypes)} must contain at least one link type");
            }

            Expression<Func<RecipientLinkType, bool>> rcptLinkMatch = x => false;
            foreach (var rlt in recipientLinkTypes)
            {
                Expression<Func<RecipientLinkType, bool>> inner = x => x == rlt || rcptLinkMatch.Invoke(x);
                rcptLinkMatch = inner.Expand();
            }

            var q1 = _context.DOCUMENT_PKG_RCPT_LINKS.OfType<TPRL>()
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                ;

            var q2 = _context.DOCUMENT_ENVELOPE_RCPT_LINKS
                 .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                 .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic)
                 .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                 .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                 .Where(erl => rcptLinkMatch.Invoke(erl.RecipientLinkType))
                 ;

            var prlEntities = entities.Join(q1, entityPrlKey, prlKey, (x1, x2) => new { x1, x2 })
                 .LeftJoin(q2.Where(x => x.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                     x => entityErlKey.Invoke(x.x1),
                     erlKey,
                     (x1, x2) => new { entity = x1.x1, prl = x1.x2, erl = x2 });
            var erlEntities = entities.Join(q2, entityErlKey, erlKey, (x1, x2) => new { x1, x2 })
                     .LeftJoin(q1, x => entityPrlKey.Invoke(x.x1), prlKey, (x1, x2) => new { entity = x1.x1, prl = x2, erl = x1.x2 });

            return prlEntities.Union(erlEntities).Select(x => selector.Invoke(x.prl, x.erl, x.entity));
        }

        [Transaction]
        public IQueryable<DOCUMENT_ENVELOPE_RECIPIENT> GetEnvelopeRecipient(decimal envelopeRecipientId)
        {
            return _context.DOCUMENT_ENVELOPE_RECIPIENTS.Where(x => x.DOCUMENTENVELOPERECIPIENTID == envelopeRecipientId);
        }

        public Expression<Func<EMS_EQUITYHOLDER, QueueStatus?>> GetQueueStatusEquityHolder(int packageId)
        {
            return (e) => _context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.FirstOrDefault(
                q => q.LINKTYPE == RecipientLinkType.EquityHolder
                  && q.PACKAGEID == packageId
                  && q.ENTITYID == e.EQUITYHOLDERID).STATUS;
        }

        public Expression<Func<BS__EMS_OPTION_GRANT, EMS_RS_AWARD, QueueStatus?>> GetQueueStatusGrant(int packageId)
        {
            return (so, rs) => _context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.FirstOrDefault(
                    q => q.PACKAGEID == packageId && (so != null
                            ? q.LINKTYPE == RecipientLinkType.StockOption && q.ENTITYID == so.GRANTID
                            : q.LINKTYPE == RecipientLinkType.RsAward && q.ENTITYID == rs.RSAWARDID)).STATUS;
        }

        public Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, QueueStatus?>> GetQueueStatusTransaction(int packageId)
        {
            return (exercise, rstax, piu) => _context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.FirstOrDefault(
                     q => q.PACKAGEID == packageId
                         && (exercise != null ? q.LINKTYPE == RecipientLinkType.Exercise && q.ENTITYID == exercise.EXERCISEID
                              : rstax != null ? q.LINKTYPE == RecipientLinkType.RsEvent && q.ENTITYID == rstax.RSTAXABLEEVENTID
                                              : q.LINKTYPE == RecipientLinkType.PIURepurchase && q.ENTITYID == piu.ID)).STATUS;
        }

        public Expression<Func<COMPANY_CONTACT, QueueStatus?>> GetQueueStatusContact(int packageId)
        {
            return (cc) => _context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.FirstOrDefault(
                        q => q.PACKAGEID == packageId
                            && q.LINKTYPE == RecipientLinkType.CompanyContact
                            && q.ENTITYID == cc.ID).STATUS;
        }

        public Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, QueueStatus?>> GetQueueStatusSeedCapital(int packageId)
        {
            return (entity) => _context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.FirstOrDefault(
                       q => q.PACKAGEID == packageId
                           && q.LINKTYPE == RecipientLinkType.SeedCapitalIssue
                           && q.ENTITYID == entity.ID).STATUS;
        }

        public Expression<Func<QueueStatus?>> GetQueueStatusNone(int packageId)
        {
            return () => _context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.FirstOrDefault(
                        q => q.PACKAGEID == packageId && q.LINKTYPE == null && q.ENTITYID == packageId).STATUS;
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, string>> EquityHolderAttachmentIdSelector()
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> exp = x => _f_concat.Invoke(x.LASTNAME, _f_concat.Invoke(", ", x.FIRSTNAME));
            return exp.Expand();
        }
        [Trace]
        private Expression<Func<COMPANY_CONTACT, string>> CompanyContactAttachmentIdSelector()
        {
            return y().Expand();
            Expression<Func<COMPANY_CONTACT, string>> y()
            {
                Expression<Func<EMS_EQUITYHOLDER, string>> equityHolderAttachmentIdSelector = this.EquityHolderAttachmentIdSelector();
                return x => x.EquityHolder != null ? equityHolderAttachmentIdSelector.Invoke(x.EquityHolder) :
                    x.ContactInfo != null ? _f_concat.Invoke(x.ContactInfo.LASTNAME, _f_concat.Invoke(", ", x.ContactInfo.FIRSTNAME)) :
                    null;
            }
        }
        [Trace]
        private Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> StockOptionExerciseAttachmentIdSelector() => x => _f_to_char.Invoke((int)x.TRANSACTIONREFERENCEID, null);
        [Trace]
        private Expression<Func<EMS_RS_AWARD, string>> RsAwardAttachmentIdSelector() => x => x.AWARDNUMBER;
        [Trace]
        private Expression<Func<BS__EMS_SECURITY_ISSUE, string>> SecurityIssueAttachmentIdSelector()
        {
            Expression<Func<BS__EMS_SECURITY_ISSUE, string>> exp = x => _f_to_char.Invoke((int)x.CERTIFICATENUMBER, null);
            return exp.Expand();
        }
        [Trace]
        private Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, string>> SeedCapitalIssueAttachmentIdSelector() => x => x.DEBTIDNUMBER;
        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, string>> StockOptionGrantAttachmentIdSelector() => x => x.GRANTNUMBER;
        [Trace]
        private Expression<Func<EMS_RS_TAXABLE_EVENT, string>> RsTaxableEventAttachmentIdSelector() => x => _f_to_char.Invoke((int)x.TRANSACTIONREFERENCEID, null);
        [Trace]
        private Expression<Func<EMS_STOCK_REPURCHASE, string>> PiuRepurchaseAttachmentIdSelector() => x => _f_to_char.Invoke((int)x.ID, null);
        [Trace]
        private Expression<Func<string, string>> GetAwardTypeEnumStringTranslator(IAwardEnumTranslator awardEnumTranslator)
        {
            return GetAwardTypeEnumTranslator<string>(awardEnumTranslator,
                () => _f_concat.Invoke("Grant", ""),
                x =>
                {
                    string awardTypeString = x.ToString();
                    return () => _f_concat.Invoke(awardTypeString, "");
                });
        }

        [Trace]
        private Expression<Func<string, AwardType?>> GetAwardTypeEnumTranslator(IAwardEnumTranslator awardEnumTranslator)
        {
            return GetAwardTypeEnumTranslator<AwardType?>(awardEnumTranslator,
                () => null,
                x => () => x);
        }

        [Trace]
        private Expression<Func<string, T>> GetAwardTypeEnumTranslator<T>(IAwardEnumTranslator awardEnumTranslator,
            Expression<Func<T>> defaultVal,
            Func<AwardType, Expression<Func<T>>> selector)
        {
            Expression<Func<string, T>> translator = x => defaultVal.Invoke();

            IEnumerable<AwardType> awardTypeTranslation = Enum.GetValues(typeof(AwardType))
                .OfType<AwardType>();

            foreach (AwardType awardType in awardTypeTranslation)
            {
                if (awardEnumTranslator.AwardTypeDbValues.TryGetValue(awardType, out List<string> dbValues))
                {
                    foreach (string dbValue in dbValues)
                    {
                        Expression<Func<T>> awardTypeString = selector(awardType);
                        Expression<Func<string, T>> inner = x => x == dbValue ? awardTypeString.Invoke() : translator.Invoke(x);
                        translator = inner.Expand();
                    }
                }
            }

            return translator;
        }
    }
}
