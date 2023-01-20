using EM.BusinessLogic.Awards.Enums;
using EM.DTO.Documents.Enums;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using System;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IDocumentManagementDal
    {
        IQueryable<DocumentEnvelopeRecipientLinkDocumentDatas> GetEnvelopeRecipientLinkDocumentDatas(decimal companyId);
        IQueryable<DocumentPackageRecipientDocumentDatas> GetPackageRecipientLinkDocumentDatas(decimal companyId);
        IQueryable<DOCUMENT_PACKAGE> GetPackages(int companyId, bool includeDeleted);
        IQueryable<TOut> QueryEnvelopeDatas<TPRL, TEntity, TKey, TOut>(int packageId,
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
            where TEntity : class;
        IQueryable<TOut> QueryEnvelopeDatas<TPRL, TEntity, TPRLKey, TErlKey, TOut>(int packageId,
           int companyId,
           RecipientLinkType[] recipientLinkType,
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
            where TPRL : DOCUMENT_PKG_RCPT_LINK;
        IQueryable<TOut> QueryEnvelopeDatas<TPRL, TEntity, TPRLKey, TErlKey, TOut>(int companyId,
           RecipientLinkType[] recipientLinkType,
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
            where TPRL : DOCUMENT_PKG_RCPT_LINK;
        IQueryable<DOCUMENT_ENVELOPE_RECIPIENT> GetEnvelopeRecipient(decimal envelopeRecipientId);
        Expression<Func<DOCUMENT_PACKAGE, PackageType>> PackageTypeSelector();
        Expression<Func<DOCUMENT_PKG_RCPT_LINK, RecipientLinkType>> PackageRecipientLinkTypeSelector();
        Expression<Func<DOCUMENT_PKG_RCPT_LINK, decimal>> EntityLinkIdSelector();
        Expression<Func<RecipientLinkType, COMPANY_CONTACT, EMS_EQUITYHOLDER, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_AWARD,
        BS__EMS_SECURITY_ISSUE, EMS_SEEDCAPITAL_SECURITY_ISSUE, BS__EMS_OPTION_GRANT, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, string>> AttachedAttributeSelector();
        Expression<Func<string, AwardType?>> GetAwardTypeEnumTranslator();
        Expression<Func<DOCUMENT_PACKAGE, PackageType>> GetPackageTypeSelector();
        Expression<Func<EMS_EQUITYHOLDER, QueueStatus?>> GetQueueStatusEquityHolder(int packageId);
        Expression<Func<BS__EMS_OPTION_GRANT, EMS_RS_AWARD, QueueStatus?>> GetQueueStatusGrant(int packageId);
        Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, QueueStatus?>> GetQueueStatusTransaction(int packageId);
        Expression<Func<COMPANY_CONTACT, QueueStatus?>> GetQueueStatusContact(int packageId);
        Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, QueueStatus?>> GetQueueStatusSeedCapital(int packageId);
        Expression<Func<QueueStatus?>> GetQueueStatusNone(int packageId);
    }

    public class DocumentEnvelopeRecipientLinkDocumentDatas
    {
        public DOCUMENT_ENVELOPE_RCPT_LINK DOCUMENT_ENVELOPE_RCPT_LINK { get; set; }
        public EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public COMPANY_CONTACT COMPANY_CONTACT { get; set; }
        public BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
        public EMS_RS_AWARD EMS_RS_AWARD { get; set; }
        public BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }
        public EMS_SEEDCAPITAL_SECURITY_ISSUE EMS_SEEDCAPITAL_SECURITY_ISSUE { get; set; }
        public BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
        public EMS_RS_TAXABLE_EVENT EMS_RS_TAXABLE_EVENT { get; set; }
        public EMS_STOCK_REPURCHASE EMS_STOCK_REPURCHASE { get; set; }
        public DOCUMENT_ENVELOPE_DOCUMENT DOCUMENT_ENVELOPE_DOCUMENT { get; set; }
    }

    public class DocumentPackageRecipientDocumentDatas
    {
        public DOCUMENT_PKG_RCPT_LINK DOCUMENT_PKG_RCPT_LINK { get; set; }
        public DOCUMENT_PACKAGE_DOCUMENT DOCUMENT_PACKAGE_DOCUMENT { get; set; }
    }

    public class EnvelopeQueryData<TPRL, TEntity>
            where TPRL : DOCUMENT_PKG_RCPT_LINK
    {
        public DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public DocumentPackageRecipientDynamic DOCUMENT_PACKAGE_RECIPIENT { get; set; }
        public TPRL DOCUMENT_PKG_RCPT_LINK { get; set; }
        public DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public DOCUMENT_ENVELOPE_RECIPIENT DOCUMENT_ENVELOPE_RECIPIENT { get; set; }
        public DOCUMENT_ENVELOPE_RCPT_LINK DOCUMENT_ENVELOPE_RCPT_LINK { get; set; }
        public TEntity Entity { get; set; }
    }
}
