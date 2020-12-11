using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Translators;
using EM.DTO.Documents.Enums;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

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

        public IQueryable<DocumentEnvelopeRecipientLinkDocumentDatas> GetEnvelopeRecipientLinkDocumentDatas(decimal companyId)
        {
            return (from erl in this.GetCompanyDocuments(companyId).SelectMany(p => p.DOCUMENT_ENVELOPES.SelectMany(e => e.DOCUMENT_ENVELOPE_RECIPIENTS.SelectMany(er => er.DOCUMENT_ENVELOPE_RCPT_LINKS)))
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

                    where erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic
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

        public IQueryable<DocumentPackageRecipientDocumentDatas> GetPackageRecipientLinkDocumentDatas(decimal companyId)
        {
            return this.GetCompanyDocuments(companyId)
                .SelectMany(p => p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>())
                .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS)
                .SelectMany(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENT_PACKAGE_DOCUMENTS
                    .Select(doc => new DocumentPackageRecipientDocumentDatas()
                    {
                        DOCUMENT_PACKAGE_DOCUMENT = doc,
                        DOCUMENT_PKG_RCPT_LINK = prl
                    }));
        }

        public Expression<Func<DOCUMENT_PACKAGE, PackageType>> PackageTypeSelector() =>
            p => p is DocumentPackageDistribution ? PackageType.Distribution :
                p is DocumentPackageExerciseAgreement ? PackageType.ExerciseAgreement :
                p is DocumentPackageGrantAcceptance ? PackageType.GrantAcceptance :
                p is DocumentPackageCertificateRepresentation ? PackageType.CertificateRepresentation :
                p is DocumentPackageSeedCapitalAcceptance ? PackageType.SeedCapitalAcceptance :
                p is DocumentPackageSignature ? PackageType.Signature :
                p is DocumentPackageStandAlone ? PackageType.StandAlone :
                ((PackageType?)null).Value;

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

        public Expression<Func<RecipientLinkType, COMPANY_CONTACT, EMS_EQUITYHOLDER, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_AWARD, BS__EMS_SECURITY_ISSUE, EMS_SEEDCAPITAL_SECURITY_ISSUE, BS__EMS_OPTION_GRANT, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, string>> SubCodeSelector()
        {
            Expression<Func<string, string>> awardTypeEnumTranslator = _awardTypeEnumStringTranslator.Value;
            return (rlt, cc, eqh, exer, rs, secIssue, seedIssue, so, rste, piu) =>
                rlt == RecipientLinkType.RsAward ? awardTypeEnumTranslator.Invoke(rs.RESTRICTEDSTOCKTYPECODE) :
                rlt == RecipientLinkType.StockOption ? awardTypeEnumTranslator.Invoke(so.OPTIONTYPECODE) :
                null;
        }

        public Expression<Func<string, AwardType?>> GetAwardTypeEnumTranslator()
        {
            return _awardTypeEnumTranslator.Value;
        }

        private Expression<Func<EMS_EQUITYHOLDER, string>> EquityHolderAttachmentIdSelector()
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> exp = x => _f_concat.Invoke(x.LASTNAME, _f_concat.Invoke(", ", x.FIRSTNAME));
            return exp.Expand();
        }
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
        private Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> StockOptionExerciseAttachmentIdSelector() => x => "TBD"; // OracleFunctions.F_TO_CHAR((int)x.EXERCISESEQUENCENO, null);
        private Expression<Func<EMS_RS_AWARD, string>> RsAwardAttachmentIdSelector() => x => x.AWARDNUMBER;
        private Expression<Func<BS__EMS_SECURITY_ISSUE, string>> SecurityIssueAttachmentIdSelector()
        {
            Expression<Func<BS__EMS_SECURITY_ISSUE, string>> exp = x => _f_to_char.Invoke((int)x.CERTIFICATENUMBER, null);
            return exp.Expand();
        }
        private Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, string>> SeedCapitalIssueAttachmentIdSelector() => x => x.DEBTIDNUMBER;
        private Expression<Func<BS__EMS_OPTION_GRANT, string>> StockOptionGrantAttachmentIdSelector() => x => x.GRANTNUMBER;
        private Expression<Func<EMS_RS_TAXABLE_EVENT, string>> RsTaxableEventAttachmentIdSelector() => x => "TBD"; //OracleFunctions.F_TO_CHAR((int)x.RSTAXABLEEVENTID, null);
        private Expression<Func<EMS_STOCK_REPURCHASE, string>> PiuRepurchaseAttachmentIdSelector() => x => "TBD"; //OracleFunctions.F_TO_CHAR((int)x.ID, null);
        private IQueryable<DOCUMENT_PACKAGE> GetCompanyDocuments(decimal companyId)
        {
            return this._context.DOCUMENT_PACKAGES
                    .Where(p => p.COMPANYID == companyId)
                    .Where(p => p.ISDELETED != "Y");
        }
        private Expression<Func<string, string>> GetAwardTypeEnumStringTranslator(IAwardEnumTranslator awardEnumTranslator)
        {
            return GetAwardTypeEnumTranslator<string>(awardEnumTranslator,
                () => _f_concat.Invoke("Grant", ""),
                x =>
                {
                    string awardTypeString = x.ToString();
                    return () => awardTypeString;
                });
        }

        private Expression<Func<string, AwardType?>> GetAwardTypeEnumTranslator(IAwardEnumTranslator awardEnumTranslator)
        {
            return GetAwardTypeEnumTranslator<AwardType?>(awardEnumTranslator,
                () => null,
                x => () => x);
        }

        private Expression<Func<string, T>> GetAwardTypeEnumTranslator<T>(IAwardEnumTranslator awardEnumTranslator,
            Expression<Func<T>> defaultVal,
            Func<AwardType, Expression<Func<T>>> selector)
        {
            Expression<Func<string, T>> translator = x => defaultVal.Invoke();

            IEnumerable<AwardType> awardTypeTranslation = Enum.GetValues(typeof(AwardType))
                .OfType<AwardType>();

            Dictionary<AwardType, List<string>> awardTypeDbValues = new Dictionary<AwardType, List<string>>()
            {
                {AwardType.ISO, new List<string>(){ "I", "ISO" } },
                {AwardType.NQSO, new List<string>(){ "N", "NQSO" } },
                {AwardType.SSAR, new List<string>(){ "SSAR"} },
                {AwardType.CSAR, new List<string>(){ "CSAR" } },
                {AwardType.PNQ, new List<string>(){ "PNQ" } },
                {AwardType.RSA, new List<string>(){ "A", "RSA" } },
                {AwardType.RSP, new List<string>(){ "P", "RSP" } },
                {AwardType.RSU, new List<string>(){ "U", "RSU" } },
                {AwardType.PSS, new List<string>(){ "PSS" } },
                {AwardType.CRSU, new List<string>(){ "CRSU" } },
                {AwardType.PSU, new List<string>(){ "PSU" } },
                {AwardType.CPSU, new List<string>(){ "CPSU" } },
                {AwardType.DSU, new List<string>(){ "DSU" } },
                {AwardType.PSA, new List<string>(){ "PSA" } },
                {AwardType.UKU, new List<string>(){ "UKU" } },
                {AwardType.UKA, new List<string>(){ "UKA" } },
                {AwardType.PSSB, new List<string>(){ "PSS-B" } },
                {AwardType.PSSM, new List<string>(){ "PSS-M" } },
                {AwardType.PSUB, new List<string>(){ "PSU-B" } },
                {AwardType.PSUM, new List<string>(){ "PSU-M" } },
                {AwardType.CPSUB, new List<string>(){ "CPSU-B" } },
                {AwardType.CPSUM, new List<string>(){ "CPSU-M" } },
                {AwardType.PIU, new List<string>(){ "PIU" } },
            };

            foreach (AwardType awardType in awardTypeTranslation)
            {
                if (awardTypeDbValues.TryGetValue(awardType, out List<string> dbValues))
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
