using EM.BusinessLogic.AppMonitoring;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Equityholders.Queries;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Services.Interfaces;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Transactions.Queries;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.DTO.Equityholders;
using EM.DTO.Lookup;
using EM.Entities.Awards;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.Extensions;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Plans;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.Users;
using EM.Utilities;
using EM.Utilities.Extensions;
using HtmlAgilityPack;
using LinqKit;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
using Syncfusion.HtmlConverter;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Z.EntityFramework.Plus;

namespace EM.Entities.Repositories
{
    public class DocumentManagementRepository : SessionInfoRepository, IDocumentManagementRepository
    {
        private readonly IAppMonitoringEventService _appMonitoringEventService;
        private readonly ICommunicationRepository _communicationRepository;
        private readonly IDocumentManagementDal _documentManagementDal;
        private readonly IEquityHolderQueryFactory _equityHolderQueryFactory;
        private readonly IGrantDal _grantDal;
        private readonly IPlanDal _planDal;
        private readonly ILogger<DocumentManagementRepository> _logger;
        private readonly IOracleFunctions _oracleFunctions;
        private readonly ITransactionDal _transactionDal;
        private readonly LookUpCategoryTranslator _lookUpCategoryTranslator;
        private readonly NotificationEnumTranslator _notificationEnumTranslator;
        private readonly SecurityEnumTranslator _securityEnumTranslator;

        public DocumentManagementRepository(
            IOracleContext databaseContext,
            IAppMonitoringEventService appMonitoringEventService,
            ICommunicationRepository communicationRepository,
            IDocumentManagementDal documentManagementDal,
            IEquityHolderQueryFactory equityHolderQueryFactory,
            IGrantDal grantDal,
            IPlanDal planDal,
            ILogger<DocumentManagementRepository> logger,
            IOracleFunctions oracleFunctions,
            ITransactionDal transactionDal,
            LookUpCategoryTranslator lookUpCategoryTranslator,
            NotificationEnumTranslator notificationEnumTranslator,
            SecurityEnumTranslator securityEnumTranslator
            ) : base(databaseContext)
        {
            _appMonitoringEventService = appMonitoringEventService;
            _communicationRepository = communicationRepository;
            _documentManagementDal = documentManagementDal;
            _equityHolderQueryFactory = equityHolderQueryFactory;
            _grantDal = grantDal;
            _planDal = planDal;
            _logger = logger;
            _lookUpCategoryTranslator = lookUpCategoryTranslator;
            _notificationEnumTranslator = notificationEnumTranslator;
            _oracleFunctions = oracleFunctions;
            _securityEnumTranslator = securityEnumTranslator;
            _transactionDal = transactionDal;
        }

        /// <summary>
        /// Get Securities list for Certificate Representation package.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<IList<SecuritySlice>> GetSecurities(int companyId, CancellationToken cancellationToken = default)
        {
            var linksQuery = context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkSecurity>()
                .Where(p => p.BS__EMS_SECURITIES != null
                    && p.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                    && p.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageCertificateRepresentation
                    && p.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var query = context.BS__EMS_SECURITIES.AsNoTracking()
                .Where(x => x.COMPANYID == companyId)
                .LeftJoin(linksQuery, x => x.SECURITYID, x => x.SECURITYID, (x, l) => new SecuritySlice()
                {
                    Id = (int)x.SECURITYID,
                    CompanyId = (int)x.COMPANYID,
                    SequenceNumber = (int)x.SEQUENCENUM,
                    SecurityName = x.SECURITYNAME,
                    TickerSymbol = x.TICKERSYMBOL,
                    DateCreated = x.DATECREATED,
                    Series = x.SERIES,
                    GeneratedStockCert = x.ISDISPGENCERT == "Y",
                    PackageName = l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.NAME,
                    PackageId = (int?)l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID
                }).OrderBy(x => x.SequenceNumber);

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }

        /// <summary>
        /// Get Security Transactions list for Certificate Representation package.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="filters"></param>
        /// <param name="sortDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<(IList<SecurityTransactionSlice> data, int count)> GetSecurityTransactions(
            int companyId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDto,
            CancellationToken cancellationToken = default)
        {
            var translator = new SecurityEnumTranslator();
            var issueTypeSelector = translator.GetIssueTypeSelector();
            var issueStatusSelector = translator.GetIssueStatusSelector();
            var F_CONCAT = _oracleFunctions.F_CONCAT;
            var F_TO_CHAR = _oracleFunctions.F_TO_CHAR;
            var certificateNumberSelector = _transactionDal.CertificateNumberSelector();

            var linksQuery = context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkSecurityIssue>()
                .Where(p => p.BS__EMS_SECURITY_ISSUE != null
                    && p.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                    && p.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageCertificateRepresentation
                    && p.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var baseQuery = context.BS__EMS_SECURITY_ISSUES.AsNoTracking().AsExpandable()
                .Where(x => x.COMPANYID == companyId)
                .LeftJoin(linksQuery,
                    x => x.SECURITYISSUEID,
                    x => x.SECURITYISSUEID,
                    (x, l) => new SecurityTransactionSlice()
                    {
                        Id = (int)x.SECURITYISSUEID,
                        CertificateNumber = certificateNumberSelector.Invoke(x),
                        IssueDate = x.ISSUEDATE,
                        IssueType = (IssueType)issueTypeSelector.Invoke(x.ISSUETYPECODE),
                        IssueStatus = issueStatusSelector.Invoke(x.STATUS),
                        SharePrice = x.SHAREPRICE.HasValue ? x.SHAREPRICE.Value : 0,
                        SharesIssued = x.NUMBEROFSHARES.HasValue ? x.NUMBEROFSHARES.Value : 0,
                        PackageId = (int?)l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                        PackageName = l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.NAME,
                        Security = new Security()
                        {
                            Id = (int)x.BS__EMS_SECURITIES.SECURITYID,
                            SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                            TickerSymbol = x.BS__EMS_SECURITIES.TICKERSYMBOL,
                            Series = x.BS__EMS_SECURITIES.SERIES,
                            CertificatePrefix = x.BS__EMS_SECURITIES.CERTIFICATEPREFIX,
                            GeneratedStockCertLink = x.BS__EMS_SECURITIES.ISDISPGENCERT == "Y",
                        },
                        RegisteredOwner = new EquityHolder()
                        {
                            Id = (int)x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                            CompanyId = (int)x.EMS_EQUITYHOLDER.COMPANYID,
                            OwnerName = x.EMS_EQUITYHOLDER.OWNERNAME,
                            FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                            LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                            MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                            EquityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        }
                    });

            var filterQuery = baseQuery
                .Where(x => x.CertificateNumber, x => x.CertificateNumber, filters)
                .Where(x => x.IssueDate, x => x.IssueDate, filters)
                .Where(x => x.SharePrice, x => x.SharePrice, filters)
                .Where(x => x.SharesIssued, x => x.SharesIssued, filters)
                .Where(x => x.Security.SecurityName, x => x.Security.SecurityName, filters)
                .Where(x => x.PackageName, x => x.PackageName, filters)
                ;

            if (filters != null)
            {
                if (filters.ContainsKey("registeredOwner.displayName") && filters["registeredOwner.displayName"].Count > 0)
                {
                    var searchItem = filters["registeredOwner.displayName"].FirstOrDefault()?.ToUpper();
                    filterQuery = filterQuery.Where(
                        x => x.RegisteredOwner.FirstName.ToUpper().Contains(searchItem)
                          || x.RegisteredOwner.LastName.ToUpper().Contains(searchItem)
                          || x.RegisteredOwner.MiddleName.ToUpper().Contains(searchItem)
                          || x.RegisteredOwner.OwnerName.ToUpper().Contains(searchItem)
                        );
                }

                if (filters.ContainsKey("registeredOwner.equityHolderCode") && filters["registeredOwner.equityHolderCode"].Count > 0)
                {
                    var searchItem = filters["registeredOwner.equityHolderCode"].FirstOrDefault()?.ToUpper();
                    filterQuery = filterQuery.Where(x => x.RegisteredOwner.EquityHolderCode.ToUpper().Contains(searchItem));
                }

                if (filters.ContainsKey("security.displaySecurityName") && filters["security.displaySecurityName"].Count > 0)
                {
                    var searchItem = filters["security.displaySecurityName"].FirstOrDefault()?.ToUpper();
                    filterQuery = filterQuery.Where(
                        x => x.Security.SecurityName.ToUpper().Contains(searchItem)
                          || x.Security.TickerSymbol.ToUpper().Contains(searchItem)
                          || x.Security.Series.ToUpper().Contains(searchItem)
                        );
                }

                if (filters.ContainsKey("issueType") && filters["issueType"].Count > 0)
                {
                    var searchItems = filters["issueType"].ToList();
                    var codes = searchItems.Select(x => x.GetValueFromDescription<IssueType>());
                    filterQuery = filterQuery.Where(x => codes.Contains(x.IssueType));
                }

                if (filters.ContainsKey("issueStatus") && filters["issueStatus"].Count > 0)
                {
                    var searchItems = filters["issueStatus"].ToList();
                    var codes = searchItems.Select(x => x.GetValueFromDescription<IssueStatus>());
                    filterQuery = filterQuery.Where(x => codes.Contains(x.IssueStatus));
                }
            }

            var sortQuery = string.IsNullOrWhiteSpace(sortDto?.SortColumn)
                ? filterQuery.OrderByDescending(x => x.Id)
                : filterQuery
                    .OrderBy(x => 0)
                    .Sort(x => x.CertificateNumber, x => x.CertificateNumber, sortDto)
                    .Sort(x => x.IssueType, x => x.IssueType, sortDto)
                    .Sort(x => x.IssueDate, x => x.IssueDate, sortDto)
                    .Sort(x => x.SharePrice, x => x.SharePrice, sortDto)
                    .Sort(x => x.SharesIssued, x => x.SharesIssued, sortDto)
                    .Sort(x => x.IssueStatus, x => x.IssueStatus, sortDto)
                    .Sort(x => x.PackageName, x => x.PackageName, sortDto)
                    .Sort("registeredOwner.displayName", x => x.RegisteredOwner.OwnerName, sortDto)
                    .Sort("registeredOwner.displayName", x => x.RegisteredOwner.LastName, sortDto)
                    .Sort("registeredOwner.displayName", x => x.RegisteredOwner.FirstName, sortDto)
                    .Sort("registeredOwner.displayName", x => x.RegisteredOwner.MiddleName, sortDto)
                    .Sort("registeredOwner.equityHolderCode", x => x.RegisteredOwner.EquityHolderCode, sortDto)
                    .Sort("security.securityName", x => x.Security.TickerSymbol, sortDto)
                    .Sort("security.securityName", x => x.Security.SecurityName, sortDto)
                    .Sort("security.securityName", x => x.Security.Series, sortDto)
                    ;

            var query = sortQuery
                .Skip(pageSize * (page - 1))
                .Take(pageSize);

            var data = await query.ToListAsync(cancellationToken);
            var count = await filterQuery.CountAsync(cancellationToken);

            return (data, count);
        }

        [Transaction]
        public async Task<IList<PlanSlice>> GetPlans(
            int companyId, CancellationToken cancellationToken = default)
        {
            var curReserveSharesSelector = _planDal.GetCurrentReserveSharesSelector();

            var linksQuery = context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkPlan>()
                .Where(x => x.BS__EMS_STOCK_OPTION_PLAN != null
                   && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                   && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement
                   && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var query = context.BS__EMS_STOCK_OPTION_PLANS.AsNoTracking().AsExpandable()
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId)
                .LeftJoin(linksQuery, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x, l) => new PlanSlice()
                {
                    Id = (int)x.STOCKOPTIONPLANID,
                    PlanName = x.STOCKOPTIONPLANNAME,
                    SequenceNumber = x.SEQUENCENUM == null ? 0 : (int)x.SEQUENCENUM,
                    EffectiveDate = x.EFFECTIVEDATE.Value,
                    CurrentReserveShares = curReserveSharesSelector.Invoke(x),
                    PackageId = (int?)l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.NAME,
                    Security = new Security()
                    {
                        Id = (int)x.BS__EMS_SECURITIES.SECURITYID,
                        CompanyId = (int)x.BS__EMS_SECURITIES.COMPANYID,
                        SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                        Series = x.BS__EMS_SECURITIES.SERIES,
                        TickerSymbol = x.BS__EMS_SECURITIES.TICKERSYMBOL,
                    }
                })
                .OrderBy(x => x.SequenceNumber);

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }

        [Transaction]
        public async Task<IList<GrantPackageCode>> GetGrantPackageCodes(
            int companyId, PackageType packageType, CancellationToken cancellationToken = default)
        {
            switch (packageType)
            {
                case PackageType.ExerciseAgreement:
                    return await GetGrantPackageCodes<DocumentPackageExerciseAgreement>(companyId, cancellationToken);
                case PackageType.GrantAcceptance:
                    return await GetGrantPackageCodes<DocumentPackageGrantAcceptance>(companyId, cancellationToken);
                case PackageType.SeedCapitalAcceptance:
                    return await GetGrantPackageCodes<DocumentPackageSeedCapitalAcceptance>(companyId, cancellationToken);
                case PackageType.Signature:
                case PackageType.Distribution:
                case PackageType.CertificateRepresentation:
                case PackageType.StandAlone:
                default:
                    return await GetGrantPackageCodes(companyId, cancellationToken);
            }
        }

        [Trace]
        private async Task<IList<GrantPackageCode>> GetGrantPackageCodes(
            int companyId, CancellationToken cancellationToken)
        {
            var query = context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (decimal)LookupCategory.GrantPackageCode)
                .Select(x => new GrantPackageCode()
                {
                    Id = (int)x.LOOKUPID,
                    Value = x.VALUE,
                    Description = x.DESCRIPTION,
                })
                .OrderBy(x => x.Value);

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }

        [Trace]
        private async Task<IList<GrantPackageCode>> GetGrantPackageCodes<T>(
            int companyId, CancellationToken cancellationToken) where T : DOCUMENT_PACKAGE
        {
            var linksQuery = context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkGrantPackageCode>()
                .Where(x => x.BS__LOOKUP_VALUE_GrantPackageCode != null
                   && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                   && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is T
                   && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var query = context.BS__LOOKUP_VALUES.AsNoTracking()
                .Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (decimal)LookupCategory.GrantPackageCode)
                .LeftJoin(linksQuery, x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x, l) => new GrantPackageCode()
                {
                    Id = (int)x.LOOKUPID,
                    Value = x.VALUE,
                    Description = x.DESCRIPTION,
                    PackageId = (int?)l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = l.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.NAME,
                })
                .OrderBy(x => x.PackageId != default)
                .ThenBy(x => x.Value);

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }

        #region link
        [Transaction]
        public decimal AddNewLink(BeneficiaryLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkBeneficiary()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LOOKUPID = link.LookupValueId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId
            });
            return link.Id.Value;
        }

        [Transaction]
        public decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(PIURepurchaseLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkPIURepurchase()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                STOCKREPURCHASEID = link.StockRepurchaseId
            });
            return link.Id.Value;
        }

        [Transaction]
        public decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(RsEventLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
            context.DOCUMENT_PKG_RCPT_LINKS.Add(new DocumentPackageRecipientLinkRsEvent()
            {
                DOCUMENTPACKAGERECIPIENTID = recipientId,
                DOCUMENTPKGRCPTLINKID = link.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                RSTAXABLEEVENTID = link.RsTaxableEventId
            });
            return link.Id.Value;
        }

        [Transaction]
        public decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId)
        {
            if (link == null) throw new ArgumentNullException(nameof(link));
            link.Id = context.GetSequence("seq_document_pkg_rcpt_link").GetNextVal();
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

        [Transaction]
        public ISaveResult DeleteLinks(List<int> ids, int companyId)
        {
            IQueryable<DOCUMENT_PKG_RCPT_LINK> entities = context.DOCUMENT_PKG_RCPT_LINKS
                .Where(x => ids.Contains((int)x.DOCUMENTPKGRCPTLINKID)
                        && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId);

            context.DOCUMENT_PKG_RCPT_LINKS.RemoveRange(entities);

            var recordsChanged = context.SaveChanges();
            return new SaveResult(recordsChanged);
        }

        [Transaction]
        public int DeleteDocumentPackageRecipientLinks(RecipientLinkType recipientLinkType, int entityId, int companyId)
        {
            var packageRecipientLinkTypeSelector = _documentManagementDal.PackageRecipientLinkTypeSelector();
            var entityLinkIdSelector = _documentManagementDal.EntityLinkIdSelector();

            var entities = context.DOCUMENT_PKG_RCPT_LINKS.AsExpandable()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(x => packageRecipientLinkTypeSelector.Invoke(x) == recipientLinkType)
                .Where(x => entityLinkIdSelector.Invoke(x) == entityId);

            context.DOCUMENT_PKG_RCPT_LINKS.RemoveRange(entities);
            var result = context.SaveChanges();

            _appMonitoringEventService.SubmitEvent(new DocumentManagementAutoDeletePackageRecipientLinkEvent()
            {
                CompanyId = companyId,
                EntityId = entityId,
                RecipientLinkType = recipientLinkType,
            });

            return result;
        }

        [Transaction]
        public List<PackageLinkRecipientQuery<PlanQuery>> GetLinkedPlanDetails(int companyId, int packageId)
        {
            var planQuerySelector = this.GetPlanQuerySelector();
            var query = this.context.DOCUMENT_PKG_RCPT_LINKS
                 .OfType<DocumentPackageRecipientLinkPlan>()
                 .Select(p => new { prl = p, plan = p.BS__EMS_STOCK_OPTION_PLAN })
                 .Where(p => p.plan != null)
                 .Where(p => p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                 .Where(p => p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                 .AsExpandable()
                 .Select(p => new PackageLinkRecipientQuery<PlanQuery>()
                 {
                     Id = (int)p.prl.DOCUMENTPKGRCPTLINKID,
                     LinkedItemQuery = planQuerySelector.Invoke(p.plan)
                 });

            var links = query.ToList();
            return links;
        }

        [Transaction]
        public List<PackageLinkRecipientQuery<Security>> GetLinkedSecurityDetails(int companyId, int packageId)
        {
            var query = this.context.DOCUMENT_PKG_RCPT_LINKS
                 .OfType<DocumentPackageRecipientLinkSecurity>()
                 .Select(p => new { prl = p, security = p.BS__EMS_SECURITIES })
                 .Where(p => p.security != null)
                 .Where(p => p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                 .Where(p => p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                 .AsExpandable()
                 .Select(p => new PackageLinkRecipientQuery<Security>()
                 {
                     Id = (int)p.prl.DOCUMENTPKGRCPTLINKID,
                     LinkedItemQuery = new Security
                     {
                         SecurityName = p.security.SECURITYNAME,
                         Id = (int)p.security.SECURITYID,
                         TickerSymbol = p.security.TICKERSYMBOL,
                         DateCreated = p.security.DATECREATED,
                         SequenceNumber = (int)p.security.SEQUENCENUM
                     }
                 });

            var links = query.ToList();
            return links;
        }

        [Transaction]
        public List<PackageLinkRecipientQuery<SecurityTransaction>> GetLinkedSecurityIssueDetails(int companyId, int packageId)
        {
            var materializedSecurityIssueLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                    .OfType<DocumentPackageRecipientLinkSecurityIssue>()
                    .Select(p => new { prl = p, securityIssue = p.BS__EMS_SECURITY_ISSUE })
                    .Where(p => p.securityIssue != null)
                    .Where(p => p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                    .Where(p => p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                    .AsExpandable()
                    .Select(p => p).ToList();

            var securityIssueLinks = materializedSecurityIssueLinks
             .Select(p => new PackageLinkRecipientQuery<SecurityTransaction>()
             {
                 Id = (int)p.prl.DOCUMENTPKGRCPTLINKID,
                 LinkedItemQuery = new SecurityTransaction
                 {
                     Id = (int)p.securityIssue.SECURITYISSUEID,
                     CertificateNumber = p.securityIssue.CERTIFICATENUMBER,
                     IssueType = _securityEnumTranslator.TranslateIssueType(p.securityIssue.ISSUETYPECODE),
                     IssueDate = p.securityIssue.ISSUEDATE,
                     SharePrice = p.securityIssue.SHAREPRICE ?? 0,
                     SharesIssued = p.securityIssue.NUMBEROFSHARES ?? 0,
                     IssueStatus = _securityEnumTranslator.TranslateIssueStatus(p.securityIssue.STATUS ?? "A"),
                     Security = new Security
                     {
                         Id = (int)p.securityIssue.SECURITYID,
                         SecurityName = p.securityIssue.BS__EMS_SECURITIES.SECURITYNAME,
                         CertificatePrefix = p.securityIssue.BS__EMS_SECURITIES.CERTIFICATEPREFIX
                     },
                     RegisteredOwner = new BusinessLogic.Equityholders.EquityHolder
                     {
                         FirstName = p.securityIssue.EMS_EQUITYHOLDER.FIRSTNAME,
                         LastName = p.securityIssue.EMS_EQUITYHOLDER.LASTNAME,
                         MiddleName = p.securityIssue.EMS_EQUITYHOLDER.MIDDLENAME,
                         EquityHolderCode = p.securityIssue.EMS_EQUITYHOLDER.EQUITYHOLDERCODE
                     }
                 }
             }).ToList();

            return securityIssueLinks;
        }

        [Transaction]
        public List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetails(int companyId, int packageId)
        {
            var grantPackageCodeLinks = (from rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkGrantPackageCode>()
                                         where rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId
                                         select new LookupRecipientLinkQuery
                                         {
                                             Id = (int)rl.BS__LOOKUP_VALUE_GrantPackageCode.LOOKUPID,
                                             LinkId = (int)rl.DOCUMENTPKGRCPTLINKID,
                                             Value = rl.BS__LOOKUP_VALUE_GrantPackageCode.VALUE,
                                             Description = rl.BS__LOOKUP_VALUE_GrantPackageCode.DESCRIPTION
                                         }).ToList();

            return grantPackageCodeLinks;

        }

        [Transaction]
        public List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsNotInPackageGrantAcceptance(int companyId, decimal? packageId)
        {
            return this.GetLinkedGrantPackageCodeDetailNotInPackage<DocumentPackageGrantAcceptance>(companyId, packageId);
        }

        [Transaction]
        public List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsNotInPackageExerciseAgreement(int companyId, decimal? packageId)
        {
            return this.GetLinkedGrantPackageCodeDetailNotInPackage<DocumentPackageExerciseAgreement>(companyId, packageId);
        }

        [Transaction]
        public List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsNotInPackageSeedCapital(int companyId, decimal? packageId)
        {
            return this.GetLinkedGrantPackageCodeDetailNotInPackage<DocumentPackageSeedCapitalAcceptance>(companyId, packageId);
        }

        [Transaction]
        public List<PackageLinkRecipientQuery<PlanQuery>> GetLinkedPlanDetailsNotInPackageExerciseAgreement(int companyId, decimal? packageId)
        {
            var planQuerySelector = this.GetPlanQuerySelector();
            var planLinksQuery = this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkPlan>()
                .Select(p => new { prl = p, plan = p.BS__EMS_STOCK_OPTION_PLAN })
                .Where(p => p.plan != null
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y"
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID != packageId)
                .AsExpandable()
                .Select(p => new PackageLinkRecipientQuery<PlanQuery>()
                {
                    Id = (int)p.prl.DOCUMENTPKGRCPTLINKID,
                    LinkedItemQuery = planQuerySelector.Invoke(p.plan)
                });

            var planLinks = planLinksQuery.ToList();
            return planLinks;
        }

        [Transaction]
        public List<PackageLinkRecipientQuery<Security>> GetLinkedSecurityDetailsNotInPackageCertificateRepresentation(int companyId, decimal? packageId)
        {
            var securityLinksQuery = this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkSecurity>()
                .Select(p => new { prl = p, security = p.BS__EMS_SECURITIES })
                .Where(p => p.security != null
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageCertificateRepresentation
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y"
                    && p.prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID != packageId)
                .AsExpandable()
                .Select(p => new PackageLinkRecipientQuery<Security>()
                {
                    Id = (int)p.prl.DOCUMENTPKGRCPTLINKID,
                    LinkedItemQuery = new Security
                    {
                        SecurityName = p.security.SECURITYNAME,
                        Id = (int)p.security.SECURITYID,
                    }
                });

            var securityLinks = securityLinksQuery.ToList();
            return securityLinks;
        }

        [Transaction]
        public IReadOnlyCollection<SecurityTransactionSlice> GetSecurityTransactionAttachedToAnotherCertificateRepresentationPackage(List<int> securityIssueIds, decimal? packageId, int companyId)
        {
            var certificateNumberSelector = _transactionDal.CertificateNumberSelector();

            var query = this.context.DOCUMENT_PKG_RCPT_LINKS.AsExpandable()
                .OfType<DocumentPackageRecipientLinkSecurityIssue>()
                .Where(x => x.BS__EMS_SECURITY_ISSUE != null
                    && securityIssueIds.Contains((int)x.BS__EMS_SECURITY_ISSUE.SECURITYISSUEID)
                    && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                    && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageCertificateRepresentation
                    && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y"
                    && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID != packageId)
                .Select(x => new SecurityTransactionSlice()
                {
                    Id = (int)x.BS__EMS_SECURITY_ISSUE.SECURITYISSUEID,
                    PackageId = (int)x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.NAME,
                    CertificateNumber = certificateNumberSelector.Invoke(x.BS__EMS_SECURITY_ISSUE),
                });

            var result = query.ToList().AsReadOnly();
            return result;
        }

        [Transaction]
        public LookupRecipientLinkQuery GetPackageLinkedDistributionGroup(int companyId, int packageId)
        {
            var distributionGroup = (from rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkDistributionGroup>()
                                     where rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId
                                     select new LookupRecipientLinkQuery
                                     {
                                         Id = (int)rl.DISTRIBUTIONGROUPLOOKUPID,
                                         LinkId = (int)rl.DOCUMENTPKGRCPTLINKID,
                                     }).FirstOrDefault();

            var lookup = (from lu in this.context.BS__LOOKUP_VALUES
                          where lu.LOOKUPID == distributionGroup.Id
                          select lu).FirstOrDefault();

            distributionGroup.Value = lookup.VALUE;
            distributionGroup.Description = lookup.DESCRIPTION;

            return distributionGroup;
        }

        [Transaction]
        public async Task<IList<LookupRecipientLinkQuery>> GetPackageLinkedBeneficiaries
            (int companyId, int packageId, CancellationToken cancellationToken = default)
        {
            var query = this.context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkBeneficiary>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Select(x => new LookupRecipientLinkQuery()
                {
                    Id = (int)x.LOOKUPID,
                    LinkId = (int)x.DOCUMENTPKGRCPTLINKID,
                    Value = x.LOOKUP_VALUE.VALUE,
                    Description = x.LOOKUP_VALUE.DESCRIPTION,
                    RecipientId = (int)x.DOCUMENTPACKAGERECIPIENTID,
                });

            var result = await query.ToListAsync(cancellationToken);
            return result;
        }

        [Transaction]
        public bool PlanLinkExists(int companyId)
        {
            var links = context.DOCUMENT_PACKAGES
                .Where(x => x.COMPANYID == companyId && x.ISDELETED != "Y")
                .OfType<DocumentPackageExerciseAgreement>()
                .SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS
                                    .OfType<DocumentPackageRecipientDynamic>()
                                    .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS)
                                    .OfType<DocumentPackageRecipientLinkPlan>())
                .FirstOrDefault();

            return links != null;
        }

        [Transaction]
        public bool GrantPackageLinkExists(int companyId)
        {
            var links = context.DOCUMENT_PACKAGES
                .Where(x => x.COMPANYID == companyId && x.ISDELETED != "Y")
                .OfType<DocumentPackageExerciseAgreement>()
                .SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS
                                    .OfType<DocumentPackageRecipientDynamic>()
                                    .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS)
                                    .OfType<DocumentPackageRecipientLinkGrantPackageCode>())
                .FirstOrDefault();

            return links != null;
        }

        [Transaction]
        public bool EquityholderLinkExists(int companyId, int packageId)
        {
            return context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkEquityHolder>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Any();
        }

        [Transaction]
        public bool GrantLinksExists(int companyId, int packageId)
        {
            return
                context.DOCUMENT_PKG_RCPT_LINKS
                    .OfType<DocumentPackageRecipientLinkStockOption>()
                    .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                             && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                    .Any() ||
                context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkRsAward>()
                    .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                             && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                    .Any();
        }

        [Transaction]
        public bool PlanLinksExists(int companyId, int packageId)
        {
            return context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkPlan>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Any();
        }

        [Transaction]
        public bool SeedCapitialLinksExists(int companyId, int packageId)
        {
            return context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkSeedCapitalIssue>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Any();
        }

        [Transaction]
        public bool GrantPackageCodeLinksExists(int companyId, int packageId)
        {
            return context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkGrantPackageCode>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Any();
        }

        [Transaction]
        public bool SecurityLinksExists(int companyId, int packageId)
        {
            return context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkSecurity>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Any();
        }

        [Transaction]
        public bool SecurityIssueLinksExists(int companyId, int packageId)
        {
            return context.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkSecurityIssue>()
                .Where(x => x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                         && x.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Any();
        }

        #endregion

        #region package
        [Transaction]
        public decimal AddNewPackage(DistributionPackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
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

        [Transaction]
        public decimal UpdatePackage(DistributionPackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES
                .OfType<DocumentPackageDistribution>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);

            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;
                entity.EFFECTIVEDATE = package.EffectiveDate;
                entity.PUBLICTOPARTICIPANTPORTAL = package.PublicToParticipantPortal ? "Y" : "N";
            }

            return package.Id.Value;
        }

        [Transaction]
        public decimal AddNewPackage(ExerciseAgreementPackage package, decimal? exercisePackageCodeId, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageExerciseAgreement()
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

        [Transaction]
        public decimal UpdatePackage(ExerciseAgreementPackage package, decimal? exercisePackageCodeId, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES
                .OfType<DocumentPackageExerciseAgreement>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);

            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.EXERCISEPACKAGECODEID = exercisePackageCodeId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;

                var removedRecipients = entity.DOCUMENT_PACKAGE_RECIPIENTS
                    .Where(x => !package.Recipients.Any(r => r.Id == x.DOCUMENTPACKAGERECIPIENTID));
                context.DOCUMENT_PACKAGE_RECIPIENTS.RemoveRange(removedRecipients);
            }

            return package.Id.Value;
        }

        [Transaction]
        public decimal AddNewPackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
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

        [Transaction]
        public decimal UpdatePackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES
                .OfType<DocumentPackageGrantAcceptance>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);

            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.GRANTPACKAGECODEID = grantPackageCodeId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;

                var removedRecipients = entity.DOCUMENT_PACKAGE_RECIPIENTS
                    .Where(x => !package.Recipients.Any(r => r.Id == x.DOCUMENTPACKAGERECIPIENTID));
                context.DOCUMENT_PACKAGE_RECIPIENTS.RemoveRange(removedRecipients);
            }

            return package.Id.Value;
        }

        [Transaction]
        public decimal AddNewPackage(CertificateRepresentationPackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageCertificateRepresentation()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                EFFECTIVEDATE = package.EffectiveDate,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
            });

            return package.Id.Value;
        }

        [Transaction]
        public decimal UpdatePackage(CertificateRepresentationPackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES
                .OfType<DocumentPackageCertificateRepresentation>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);

            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.EFFECTIVEDATE = package.EffectiveDate;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;
            }

            return package.Id.Value;
        }

        [Transaction]
        public decimal AddNewPackage(SeedCapitalAcceptancePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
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

        [Transaction]
        public decimal AddNewPackage(SignaturePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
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

        [Transaction]
        public decimal UpdatePackage(SignaturePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES
                .OfType<DocumentPackageSignature>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);

            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;

                var removedRecipients = entity.DOCUMENT_PACKAGE_RECIPIENTS
                    .Where(x => !package.Recipients.Any(r => r.Id == x.DOCUMENTPACKAGERECIPIENTID));
                context.DOCUMENT_PACKAGE_RECIPIENTS.RemoveRange(removedRecipients);
            }

            return package.Id.Value;
        }

        [Transaction]
        public decimal AddNewPackage(StandAlonePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            package.Id = context.GetSequence("seq_document_package").GetNextVal();
            context.DOCUMENT_PACKAGES.Add(new DocumentPackageStandAlone()
            {
                COMPANYID = package.CompanyId,
                DESCRIPTION = package.Description,
                DOCUMENTPACKAGEID = package.Id.Value,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                NAME = package.Name,
                EFFECTIVEDATE = package.EffectiveDate,
            });

            return package.Id.Value;
        }

        [Transaction]
        public decimal UpdatePackage(StandAlonePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES.OfType<DocumentPackageStandAlone>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);
            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;
                entity.EFFECTIVEDATE = package.EffectiveDate;
            }

            return package.Id.Value;
        }

        [Transaction]
        public decimal UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId)
        {
            if (package == null) throw new ArgumentNullException(nameof(package));

            var entity = context.DOCUMENT_PACKAGES.OfType<DocumentPackageSeedCapitalAcceptance>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == package.Id.Value);
            if (entity != null)
            {
                entity.COMPANYID = package.CompanyId;
                entity.DESCRIPTION = package.Description;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = (int)userId;
                entity.NAME = package.Name;

                var removedRecipients = entity.DOCUMENT_PACKAGE_RECIPIENTS
                    .Where(x => !package.Recipients.Any(r => r.Id == x.DOCUMENTPACKAGERECIPIENTID));
                context.DOCUMENT_PACKAGE_RECIPIENTS.RemoveRange(removedRecipients);
            }

            return package.Id.Value;
        }

        [Transaction]
        public T GetPackage<T>(decimal companyId, decimal id, IDocumentPackageQueryContainer<T> queryContainer)
        {
            T package = this.GetPackagesQuery(companyId, queryContainer, id: id).FirstOrDefault();
            return package;
        }

        [Transaction]
        public PackageType GetPackageTypeByEnvelopeId(decimal envelopeId)
        {
            var package = context.DOCUMENT_ENVELOPES
                .AsNoTracking()
                .Where(x => x.DOCUMENTENVELOPEID == envelopeId)
                .Select(x => x.DOCUMENT_PACKAGE)
                .Single();
            return package.PackageType;
        }

        [Transaction]
        public PackageDTO GetPackage(int companyId, int packageId)
        {
            return this.GetPackagesQuery(companyId, false).AsExpandable().FirstOrDefault(x => x.Id == packageId);
        }

        [Transaction]
        public PackageOptions GetPackageOptions(int companyId)
        {
            var beneficiariesQuery = context.BS__LOOKUP_VALUES
                .Where(a => a.LOOKUPCATEGORYID == (decimal)LookupCategory.Beneficiary)
                .Select(x => new { Id = (int)x.LOOKUPID, Value = x.VALUE })
                .Future();

            var jobTitlesQuery = context.BS__LOOKUP_VALUES
                .Where(a => a.LOOKUPCATEGORYID == (decimal)LookupCategory.JobTitle && a.COMPANYID == companyId)
                .Select(x => new { Id = (int)x.LOOKUPID, Value = x.VALUE })
                .Future();

            var distributionGroupsQuery = context.BS__LOOKUP_VALUES
                .Where(a => a.LOOKUPCATEGORYID == (decimal)LookupCategory.DistributionGroup && a.COMPANYID == companyId)
                .Select(x => new { Id = (int)x.LOOKUPID, Value = x.VALUE })
                .Future();

            var categoriesQuery = context.EMS_PARTICIPANT_DOCUMENT_CAT
                .Where(x => x.CATEGORY != null)
                .Select(x => new { Id = (int)x.CATEGORYID, Value = x.CATEGORY })
                .Future();

            return new PackageOptions()
            {
                Beneficiaries = beneficiariesQuery.ToDictionary(x => x.Id, x => x.Value),
                Categories = categoriesQuery.ToDictionary(x => x.Id, x => x.Value),
                DistributionGroups = distributionGroupsQuery.ToDictionary(x => x.Id, x => x.Value),
                JobTitles = jobTitlesQuery.ToDictionary(x => x.Id, x => x.Value),
            };
        }

        [Transaction]
        public (List<PackageDTO> pageData, int filterCount) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDto)
        {
            IQueryable<PackageDTO> query1 = this.GetPackagesQuery(companyId, false).Where(x => x.PackageType != PackageType.StandAlone);
            IQueryable<PackageDTO> query2 = this.FilterAndSort(query1, filters, sortDto);

            (int totalCount, List<PackageDTO> data) = this.Materialize(query2, page, pageSize);
            return (data, totalCount);
        }

        private IQueryable<PackageDTO> GetPackagesQuery(int companyId, bool includeDeleted)
        {
            IQueryable<DOCUMENT_PACKAGE> packages = _documentManagementDal.GetPackages(companyId, includeDeleted);
            Expression<Func<DOCUMENT_PACKAGE, PackageType>> packageTypeSelector = _documentManagementDal.GetPackageTypeSelector();
            IQueryable<PackageDTO> query1 = packages
                .Select(x => new PackageDTO()
                {
                    CompanyId = x.COMPANYID,
                    Description = x.DESCRIPTION,
                    EffectiveDate = x is DocumentPackageExtended ? (x as DocumentPackageExtended).EFFECTIVEDATE : null,
                    Id = x.DOCUMENTPACKAGEID,
                    LastModDateTime = x.LASTMODDATETIME,
                    LastModUserId = (int?)x.LASTMODUSERID,
                    LinkedType = x.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().Any() ?
                        x.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().FirstOrDefault().RecipientDynamicType : (RecipientDynamicType?)null,
                    Name = x.NAME,
                    PackageType = packageTypeSelector.Invoke(x),
                    PublicToParticipantPortal = x is DocumentPackageDistribution ? (x as DocumentPackageDistribution).PUBLICTOPARTICIPANTPORTAL == "Y" : (bool?)null,
                    Status = x is DocumentPackageExtended ? (x as DocumentPackageExtended).EFFECTIVEDATE <= DateTimeOffset.Now ? PackageStatus.Released : PackageStatus.PendingRelease :
                        x.DOCUMENT_ENVELOPES.Any(e => e.EnvelopeStatus != EnvelopeStatus.Voided) ? PackageStatus.Released : PackageStatus.PendingRelease,
                    TotalCompleted = x.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                    TotalErrors = x.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                    TotalReleased = x.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided),
                    TotalEnvelopeCount = x.DOCUMENT_ENVELOPES.Count(),
                    DocumentCount = x.DOCUMENT_PACKAGE_DOCUMENTS.Count(),
                });
            return query1;
        }

        /// <summary>
        /// This method is exposed to facilitate unit testing and should not be used outside this class.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="filters"></param>
        /// <param name="sortDto"></param>
        /// <returns></returns>
        [Transaction]
        internal IQueryable<PackageDTO> FilterAndSort(IQueryable<PackageDTO> query, Dictionary<string, List<string>> filters, SortDTO sortDto)
        {
            Expression<Func<PackageDTO, bool>> pred = PredicateBuilder.True<PackageDTO>()
                .AndStringFilter(x => x.Name, filters)
                .AndStringFilter(x => x.Description, filters)
                .AndEnumFilter(x => x.LinkedType, (x, s) => x.LinkedType == s, filters)
                .AndEnumFilter(x => x.PackageType, (x, s) => x.PackageType == s, filters)
                .AndEnumFilter(x => x.Status, (x, s) => x.Status == s, filters)
                .AndNumberExactFilter(x => x.TotalCompleted, filters)
                .AndNumberExactFilter(x => x.TotalReleased, filters)
                .AndNumberExactFilter(x => x.TotalErrors, filters)
                .AndNumberExactFilter(x => x.DocumentCount, filters)
                .AndDateFilter(x => x.EffectiveDate, filters)
                .Expand()
                ;

            return query.Where(pred)
                .OrderBy(x => 0)
                .Sort(x => x.Name, sortDto)
                .Sort(x => x.Description, sortDto)
                .Sort(x => x.LinkedType, sortDto)
                .Sort(x => x.PackageType, sortDto)
                .Sort(x => x.Status, sortDto)
                .Sort(x => x.TotalCompleted, sortDto)
                .Sort(x => x.TotalReleased, sortDto)
                .Sort(x => x.TotalErrors, sortDto)
                .Sort(x => x.DocumentCount, sortDto)
                .Sort(x => x.EffectiveDate, sortDto)
                .Sort(x => x.Id, true)
                ;
        }

        [Transaction]
        public ISaveResult DeletePackage(decimal id, decimal companyId)
        {
            DOCUMENT_PACKAGE package = context.DOCUMENT_PACKAGES
                .FirstOrDefault(p => p.DOCUMENTPACKAGEID == id && p.COMPANYID == companyId);
            if (package != null)
            {
                package.ISDELETED = "Y";
            }
            int recordsChanged = context.SaveChanges();
            return new SaveResult(recordsChanged);
        }
        #endregion

        [Transaction]
        public decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId)
        {
            var newDoc = this.AddNewParticipantDocument(document, companyId, userId: userId, categoryId: document.CategoryId);
            return context.DOCUMENT_PACKAGE_DOCUMENTS.Add(new DOCUMENT_PACKAGE_DOCUMENT()
            {
                DOCUMENTPACKAGEID = packageId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                DOCID = newDoc.DocId.Value,
                DOCUMENTINDEX = newDoc.DocumentIndex
            }).DOCID;
        }

        [Transaction]
        public decimal UpdateDocument(Document document, decimal companyId, decimal packageId, decimal userId)
        {
            var newDoc = this.UpdateParticipantDocument(document, companyId, userId: userId, categoryId: document.CategoryId);
            var entity = context.DOCUMENT_PACKAGE_DOCUMENTS
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == packageId && x.DOCID == document.Id);

            if (entity != null)
            {
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.DOCUMENTINDEX = document.DocumentIndex;
            }

            return entity.DOCID;
        }

        [Transaction]
        public ISaveResult DeleteDocument(int id, int companyId)
        {
            var result = new SaveResult();

            var entity = context.DOCUMENT_PACKAGE_DOCUMENTS
                .FirstOrDefault(x => x.DOCID == id && x.DOCUMENT_PACKAGE.COMPANYID == companyId);

            if (entity != null)
            {
                var canDelete = entity.DOCUMENT_PACKAGE.DOCUMENT_PACKAGE_DOCUMENTS.Count() > 1
                    || (entity.DOCUMENT_PACKAGE.PackageType != PackageType.CertificateRepresentation
                        && entity.DOCUMENT_PACKAGE.PackageType != PackageType.ExerciseAgreement)
                    || (entity.DOCUMENT_PACKAGE.PackageType == PackageType.CertificateRepresentation
                        && !(entity.DOCUMENT_PACKAGE as DocumentPackageCertificateRepresentation).EFFECTIVEDATE.HasValue);

                if (!canDelete)
                {
                    result.AddError("Package must contain at least one document");
                    return result;
                }

                var package = entity.DOCUMENT_PACKAGE;

                context.DOCUMENT_PACKAGE_DOCUMENTS.Remove(entity);

                // update document index
                var documents = package.DOCUMENT_PACKAGE_DOCUMENTS
                    .OrderBy(x => x.DOCUMENTINDEX)
                    .ToList();
                for (int i = 0; i < documents.Count; i++)
                {
                    documents[i].DOCUMENTINDEX = i + 1;
                }

                result.RecordsChanged += context.SaveChanges();
            }

            return result;
        }

        [Transaction]
        public Document GetDocumentPackageDocument(int documentPackageDocumentId, int companyId)
        {
            var entity = context.DOCUMENT_PACKAGE_DOCUMENTS
                .FirstOrDefault(x => x.DOCID == documentPackageDocumentId && x.DOCUMENT_PACKAGE.COMPANYID == companyId);

            Expression<Func<DOCUMENT_PACKAGE, PackageType>> packageTypeSelector = _documentManagementDal.PackageTypeSelector();

            PackageType packageType = packageTypeSelector.Invoke(entity.DOCUMENT_PACKAGE);

            Document document = null;
            if (packageType == PackageType.Distribution || packageType == PackageType.StandAlone)
            {
                document = new Document()
                {
                    CategoryId = entity.EMS_PARTICIPANT_DOCUMENT.CATEGORYID,
                    ContentLength = (int?)entity.EMS_PARTICIPANT_DOCUMENT.FILESIZE,
                    ContentType = entity.EMS_PARTICIPANT_DOCUMENT.CONTENTTYPE,
                    Data = entity.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_FILE?.DOCUMENT,
                    Description = entity.EMS_PARTICIPANT_DOCUMENT.DESCR,
                    FileName = entity.EMS_PARTICIPANT_DOCUMENT.FILENAME,
                    Id = entity.EMS_PARTICIPANT_DOCUMENT.DOCID,
                    Name = entity.EMS_PARTICIPANT_DOCUMENT.DOCTITLE,
                    UseMergeTags = entity.EMS_PARTICIPANT_DOCUMENT.MERGETYPEDOCUMENT == "Y",
                    DocId = entity.DOCID,
                    DocumentIndex = (ushort)entity.DOCUMENTINDEX
                };
            }

            return document;
        }

        [Transaction]
        public Document AddNewParticipantDocument(Document sourceDoc, decimal companyId, decimal? userId = null, decimal? categoryId = null, bool isPublic = false)
        {
            if (sourceDoc == null) throw new ArgumentNullException(nameof(sourceDoc));
            if (!categoryId.HasValue || categoryId.Value <= 0)
            {
                categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
            }

            var newDoc = new Document()
            {
                CategoryId = categoryId.Value,
                ContentLength = sourceDoc.ContentLength,
                ContentType = sourceDoc.ContentType,
                Data = sourceDoc.Data,
                Description = sourceDoc.Description,
                DocId = context.GetSequence("seq_ems_participant_docs").GetNextVal(),
                DocumentIndex = sourceDoc.DocumentIndex,
                FileName = sourceDoc.FileName,
                Id = sourceDoc.Id,
                Name = sourceDoc.Name,
                UseMergeTags = sourceDoc.UseMergeTags
            };

            var entity = new EMS_PARTICIPANT_DOCUMENT();
            var counter = GetParticipantDocumentCounter(companyId);
            entity.DOCID = newDoc.DocId.Value;
            entity.DOCNUMBER = counter.NEXTNUMBER;
            entity.COMPANYID = companyId;
            entity.DELETEDFLAG = "N";
            counter.NEXTNUMBER += 1;
            entity.DOCTITLE = newDoc.Name;
            entity.CATEGORYID = categoryId.Value;
            entity.DESCR = newDoc.Description;
            entity.FILENAME = newDoc.FileName;
            if (!string.IsNullOrEmpty(newDoc.ContentType))
            {
                entity.CONTENTTYPE = newDoc.ContentType;
            }
            if (newDoc.ContentLength > 0)
            {
                entity.FILESIZE = newDoc.ContentLength;
            }
            entity.MERGETYPEDOCUMENT = newDoc.UseMergeTags ? "Y" : "N";
            entity.ISRESTRICTED = "N";
            entity.ACCEPTANCEREQUIRED = "N";
            entity.ASOFDATE = DateTime.Now;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.PUBLICFLAG = isPublic ? "Y" : "N";

            if (newDoc.Data != null)
            {
                var documentFile = new EMS_PARTICIPANT_DOCUMENT_FILE();
                documentFile.DOCID = entity.DOCID;
                documentFile.COMPANYID = companyId;
                documentFile.DOCUMENT = newDoc.Data;
                context.EMS_PARTICIPANT_DOCUMENT_FILES.Add(documentFile);
            }
            context.EMS_PARTICIPANT_DOCUMENTS.Add(entity);

            return newDoc;
        }

        [Transaction]
        public Document UpdateParticipantDocument(Document sourceDoc, decimal companyId, decimal? userId = null, decimal? categoryId = null, bool isPublic = false)
        {
            if (sourceDoc == null) throw new ArgumentNullException(nameof(sourceDoc));
            if (!categoryId.HasValue || categoryId.Value <= 0)
            {
                categoryId = context.EMS_PARTICIPANT_DOCUMENT_CAT.First(x => x.PREFIX.ToUpper() == "MISC").CATEGORYID;
            }

            var updateDoc = new Document()
            {
                CategoryId = categoryId.Value,
                ContentLength = sourceDoc.ContentLength,
                ContentType = sourceDoc.ContentType,
                Data = sourceDoc.Data,
                Description = sourceDoc.Description,
                DocId = sourceDoc.Id,
                DocumentIndex = sourceDoc.DocumentIndex,
                FileName = sourceDoc.FileName,
                Name = sourceDoc.Name,
                UseMergeTags = sourceDoc.UseMergeTags,
            };

            var entity = context.EMS_PARTICIPANT_DOCUMENTS.FirstOrDefault(x => x.DOCID == updateDoc.DocId);

            if (entity != null)
            {
                entity.COMPANYID = companyId;
                entity.DOCTITLE = updateDoc.Name;
                entity.CATEGORYID = categoryId.Value;
                entity.DESCR = updateDoc.Description;
                entity.FILENAME = updateDoc.FileName;
                entity.MERGETYPEDOCUMENT = updateDoc.UseMergeTags ? "Y" : "N";
                entity.ISRESTRICTED = "N";
                entity.ACCEPTANCEREQUIRED = "N";
                entity.ASOFDATE = DateTime.Now;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.PUBLICFLAG = isPublic ? "Y" : "N";
            }

            return updateDoc;
        }

        [Transaction]
        public List<Document> GetDocuments(int companyId, int packageId)
        {
            var dbDocs = this.context.DOCUMENT_PACKAGE_DOCUMENTS
                .Where(pd => pd.DOCUMENTPACKAGEID == packageId && pd.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .OrderBy(x => x.DOCUMENTINDEX)
                .ToList();

            return dbDocs.Select(d => new Document()
            {
                CategoryId = d.EMS_PARTICIPANT_DOCUMENT.CATEGORYID,
                ContentLength = (int?)d.EMS_PARTICIPANT_DOCUMENT.FILESIZE,
                ContentType = d.EMS_PARTICIPANT_DOCUMENT.CONTENTTYPE,
                Data = d.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_FILE?.DOCUMENT,
                Description = d.EMS_PARTICIPANT_DOCUMENT.DESCR,
                FileName = d.EMS_PARTICIPANT_DOCUMENT.FILENAME,
                Id = d.EMS_PARTICIPANT_DOCUMENT.DOCID,
                Name = d.EMS_PARTICIPANT_DOCUMENT.DOCTITLE,
                UseMergeTags = d.EMS_PARTICIPANT_DOCUMENT.MERGETYPEDOCUMENT == "Y",

                DocId = d.DOCID,
                DocumentIndex = (ushort)d.DOCUMENTINDEX
            }).ToList();
        }

        [Transaction]
        public (int count, List<EnvelopeDocumentLibraryDTO> data) GetEnvelopeDocumentLibraryList(int companyId,
          Dictionary<string, List<string>> filters,
          SortDTO sortDTO,
          int page,
          int pageSize)
        {
            var attachedAttributeSelector = _documentManagementDal.AttachedAttributeSelector();
            var subCodeSelector = SubCodeSelector();
            var packageTypeSelector = _documentManagementDal.PackageTypeSelector();
            var packageRecipientLinkTypeSelector = _documentManagementDal.PackageRecipientLinkTypeSelector();
            var entityLinkIdSelector = _documentManagementDal.EntityLinkIdSelector();
            var F_CONCAT = _oracleFunctions.F_CONCAT;
            var F_TO_CHAR = _oracleFunctions.F_TO_CHAR;

            var query1 = _documentManagementDal.GetEnvelopeRecipientLinkDocumentDatas(companyId)
                .AsExpandable()
                .Select(x => new EnvelopeDocumentLibraryDTO()
                {
                    AttachedIdentifier = attachedAttributeSelector.Invoke(x.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType, x.COMPANY_CONTACT, x.EMS_EQUITYHOLDER, x.BS__EMS_STOCK_OPTION_EXERCISE,
                        x.EMS_RS_AWARD, x.BS__EMS_SECURITY_ISSUE, x.EMS_SEEDCAPITAL_SECURITY_ISSUE, x.BS__EMS_OPTION_GRANT, x.EMS_RS_TAXABLE_EVENT, x.EMS_STOCK_REPURCHASE),
                    AttachedIdentifierSubCode = subCodeSelector.Invoke(x.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType, x.COMPANY_CONTACT, x.EMS_EQUITYHOLDER, x.BS__EMS_STOCK_OPTION_EXERCISE,
                        x.EMS_RS_AWARD, x.BS__EMS_SECURITY_ISSUE, x.EMS_SEEDCAPITAL_SECURITY_ISSUE, x.BS__EMS_OPTION_GRANT, x.EMS_RS_TAXABLE_EVENT, x.EMS_STOCK_REPURCHASE),
                    Category = x.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                    DocumentCode = F_CONCAT.Invoke(x.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX, F_TO_CHAR.Invoke(x.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.DOCNUMBER, "FM00000000")),
                    DocumentFriendlyName = x.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.DOCTITLE,
                    EnvelopeCode = F_CONCAT.Invoke("ENV-", F_TO_CHAR.Invoke(x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE_RELEASE.COUNTER, null)),
                    EnvelopeId = (int?)x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                    EnvelopeStatus = x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus,
                    EnvelopeStatusDate = x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_EVENTS.Max(ee => ee.TIMESTAMP),
                    Id = (int)x.DOCUMENT_ENVELOPE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_Signed.DOCID,
                    PackageId = (int)x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.NAME,
                    PackageType = packageTypeSelector.Invoke(x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE),
                    RecipientLinkType = x.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType,
                    EntityLinkId = x.DOCUMENT_ENVELOPE_RCPT_LINK.ENTITYLINKID,
                    CreateDateTime = x.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_EVENTS.FirstOrDefault(ee => ee.EnvelopeEventType == EnvelopeEventType.Created).TIMESTAMP,
                });

            var query2 = _documentManagementDal.GetPackageRecipientLinkDocumentDatas(companyId)
                .Where(x => x.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE is DocumentPackageStandAlone)
                .Select(x => new EnvelopeDocumentLibraryDTO()
                {
                    AttachedIdentifier = attachedAttributeSelector.Invoke(packageRecipientLinkTypeSelector.Invoke(x.DOCUMENT_PKG_RCPT_LINK),
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkCompanyContact ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkCompanyContact).COMPANY_CONTACT : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkEquityHolder ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkEquityHolder).EMS_EQUITYHOLDER : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkExercise ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkExercise).BS__EMS_STOCK_OPTION_EXERCISE : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkRsAward ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkRsAward).EMS_RS_AWARD : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkSecurityIssue ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkSecurityIssue).BS__EMS_SECURITY_ISSUE : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkSeedCapitalIssue ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkSeedCapitalIssue).EMS_SEEDCAPITAL_SECURITY_ISSUE : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkStockOption ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkStockOption).BS__EMS_OPTION_GRANT : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkRsEvent ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkRsEvent).EMS_RS_TAXABLE_EVENT : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkPIURepurchase ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkPIURepurchase).EMS_STOCK_REPURCHASE : null
                        ),
                    AttachedIdentifierSubCode = subCodeSelector.Invoke(packageRecipientLinkTypeSelector.Invoke(x.DOCUMENT_PKG_RCPT_LINK),
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkCompanyContact ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkCompanyContact).COMPANY_CONTACT : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkEquityHolder ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkEquityHolder).EMS_EQUITYHOLDER : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkExercise ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkExercise).BS__EMS_STOCK_OPTION_EXERCISE : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkRsAward ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkRsAward).EMS_RS_AWARD : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkSecurityIssue ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkSecurityIssue).BS__EMS_SECURITY_ISSUE : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkSeedCapitalIssue ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkSeedCapitalIssue).EMS_SEEDCAPITAL_SECURITY_ISSUE : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkStockOption ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkStockOption).BS__EMS_OPTION_GRANT : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkRsEvent ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkRsEvent).EMS_RS_TAXABLE_EVENT : null,
                        x.DOCUMENT_PKG_RCPT_LINK is DocumentPackageRecipientLinkPIURepurchase ? (x.DOCUMENT_PKG_RCPT_LINK as DocumentPackageRecipientLinkPIURepurchase).EMS_STOCK_REPURCHASE : null
                        ),
                    Category = x.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                    DocumentCode = F_CONCAT.Invoke(x.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX, F_TO_CHAR.Invoke((int)x.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.DOCNUMBER, "FM00000000")),
                    DocumentFriendlyName = x.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.DOCTITLE,
                    EnvelopeCode = (string)null,
                    EnvelopeId = (int?)null,
                    EnvelopeStatus = EnvelopeStatus.Uploaded,
                    EnvelopeStatusDate = (x.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE as DocumentPackageStandAlone).EFFECTIVEDATE.Value,
                    Id = (int)x.DOCUMENT_PACKAGE_DOCUMENT.EMS_PARTICIPANT_DOCUMENT.DOCID,
                    PackageId = (int)x.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID,
                    PackageName = x.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE.NAME,
                    PackageType = packageTypeSelector.Invoke(x.DOCUMENT_PACKAGE_DOCUMENT.DOCUMENT_PACKAGE),
                    RecipientLinkType = packageRecipientLinkTypeSelector.Invoke(x.DOCUMENT_PKG_RCPT_LINK),
                    EntityLinkId = entityLinkIdSelector.Invoke(x.DOCUMENT_PKG_RCPT_LINK),
                    CreateDateTime = x.DOCUMENT_PACKAGE_DOCUMENT.LASTMODDATETIME,
                });

            IQueryable<EnvelopeDocumentLibraryDTO> query = this.FilterAndSort(query1.Concat(query2), filters, sortDTO);
            return this.Materialize(query, page, pageSize);
        }

        /// <summary>
        /// This method is <see langword="internal"/> to facilitate testing and should not be used outside this class.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="filters"></param>
        /// <param name="sortDTO"></param>
        /// <returns></returns>
        internal IQueryable<EnvelopeDocumentLibraryDTO> FilterAndSort(IQueryable<EnvelopeDocumentLibraryDTO> data, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            string sortColumn = sortDTO?.SortColumn;
            bool sortDesc = sortDTO?.SortDescending ?? false;

            var pred = GetAttachmentIdFilter()
                .AndStringFilter(x => x.Category, filters)
                .AndStringFilter(x => x.DocumentCode, filters)
                .AndStringFilter(x => x.DocumentFriendlyName, filters)
                .AndStringFilter(x => x.EnvelopeCode, filters)
                .AndEnumFilter(x => x.EnvelopeStatus, (x, e) => x.EnvelopeStatus == e, filters)
                .AndDateFilter(x => x.EnvelopeStatusDate, filters)
                .AndStringFilter(x => x.PackageName, filters)
                .AndEnumFilter(x => x.PackageType, (x, e) => x.PackageType == e, filters)
                .AndDecimalFilter(x => x.EntityLinkId, filters)
                .Expand();

            var filterQuery = data.Where(pred);

            var query = string.IsNullOrWhiteSpace(sortColumn)
                ? filterQuery.OrderByDescending(x => x.CreateDateTime)
                : filterQuery.OrderBy(x => 0)
                .Sort(x => x.RecipientLinkType, sortColumn == nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), sortDesc)
                .Sort(x => x.AttachedIdentifier, sortColumn == nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), sortDesc)
                .Sort(x => x.Category, sortDTO)
                .Sort(x => x.DocumentCode, sortDTO)
                .Sort(x => x.DocumentFriendlyName, sortDTO)
                .Sort(x => x.EnvelopeCode, sortDTO)
                .Sort(x => x.EnvelopeStatus, sortDTO)
                .Sort(x => x.EnvelopeStatusDate, sortDTO)
                .Sort(x => x.PackageName, sortDTO)
                .Sort(x => x.PackageType, sortDTO)
                .Sort(x => x.Id, sortDesc)
                .Sort(x => x.AttachedIdentifier, sortDesc)
                ;
            return query;

            Expression<Func<EnvelopeDocumentLibraryDTO, bool>> GetAttachmentIdFilter()
            {
                List<string> values = null;
                bool attachmentIdFilterNull = filters != null && filters.TryGetValue(nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase(), out values) && values.Any();
                bool recipientLinkTypeNull = filters != null && filters.TryGetValue(nameof(EnvelopeDocumentLibraryDTO.RecipientLinkType).FormatCamelCase(), out values) && values.Any();
                bool subCodeNull = filters != null && filters.TryGetValue(nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifierSubCode).FormatCamelCase(), out values) && values.Any();

                var attachPred = PredicateBuilder.True<EnvelopeDocumentLibraryDTO>().AndStringFilter(x => x.AttachedIdentifier, filters);
                var rltPred = PredicateBuilder.True<EnvelopeDocumentLibraryDTO>().AndEnumFilter(x => x.RecipientLinkType, (x, s) => x.RecipientLinkType == s, filters);
                var subCodePred = PredicateBuilder.True<EnvelopeDocumentLibraryDTO>().AndStringFilter(x => x.AttachedIdentifierSubCode, filters);
                var nonePred = GetLinkedToNonePred();

                Expression<Func<EnvelopeDocumentLibraryDTO, bool>> orPred = x => (attachmentIdFilterNull && attachPred.Invoke(x)) ||
                    (recipientLinkTypeNull && rltPred.Invoke(x)) ||
                    (subCodeNull && subCodePred.Invoke(x)) ||
                    (attachmentIdFilterNull && nonePred.Invoke(x)) ||
                    (!attachmentIdFilterNull && !subCodeNull && !recipientLinkTypeNull);

                return orPred.Expand();
            }

            Expression<Func<EnvelopeDocumentLibraryDTO, bool>> GetLinkedToNonePred()
            {
                string propName = nameof(EnvelopeDocumentLibraryDTO.AttachedIdentifier).FormatCamelCase();
                string filterValue = filters != null && filters.TryGetValue(propName, out List<string> values) && values.Any()
                    ? values.FirstOrDefault()?.ToUpper().Trim()
                    : null;
                return x => filterValue == null ||
                    x.PackageType == PackageType.StandAlone
                    && x.RecipientLinkType == default
                    && x.EntityLinkId == default
                    && "NONE".Contains(filterValue);
            }
        }

        #region recipient
        [Transaction]
        public decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.GetSequence("seq_document_package_recipient").GetNextVal();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientCompanyContact()
            {
                COMPANYCONTACTID = recipient.CompanyContactId,
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                RecipientAuth = recipient.Authentication,
                RecipientRole = recipient.Role,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                SIGNORDER = recipient.SignOrder,
                RECIPIENTINDEX = recipient.RecipientIndex
            });
            return recipient.Id.Value;
        }

        [Transaction]
        public decimal UpdateRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            var entity = context.DOCUMENT_PACKAGE_RECIPIENTS
                .OfType<DocumentPackageRecipientCompanyContact>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == packageId && x.DOCUMENTPACKAGERECIPIENTID == recipient.Id);

            if (entity != null)
            {
                entity.RecipientAuth = recipient.Authentication;
                entity.RecipientRole = recipient.Role;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.SIGNORDER = recipient.SignOrder;
                entity.RECIPIENTINDEX = recipient.RecipientIndex;
            }

            return recipient.Id.Value;
        }

        [Transaction]
        public decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.GetSequence("seq_document_package_recipient").GetNextVal();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientDynamic()
            {
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                RecipientAuth = recipient.Authentication,
                RecipientDynamicType = recipient.DynamicType,
                RecipientRole = recipient.Role,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                SIGNORDER = recipient.SignOrder,
                RECIPIENTINDEX = recipient.RecipientIndex,
                OPTIONAL = recipient.IsOptional ? "Y" : "N",
            });
            return recipient.Id.Value;
        }

        [Transaction]
        public decimal UpdateRecipient(DynamicRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            var entity = context.DOCUMENT_PACKAGE_RECIPIENTS
                .OfType<DocumentPackageRecipientDynamic>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == packageId && x.DOCUMENTPACKAGERECIPIENTID == recipient.Id);

            if (entity != null)
            {
                entity.RecipientAuth = recipient.Authentication;
                entity.RecipientDynamicType = recipient.DynamicType;
                entity.RecipientRole = recipient.Role;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.SIGNORDER = recipient.SignOrder;
                entity.RECIPIENTINDEX = recipient.RecipientIndex;
                entity.OPTIONAL = recipient.IsOptional ? "Y" : "N";
            }

            return recipient.Id.Value;
        }

        [Transaction]
        public decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            recipient.Id = context.GetSequence("seq_document_package_recipient").GetNextVal();
            context.DOCUMENT_PACKAGE_RECIPIENTS.Add(new DocumentPackageRecipientEquityHolder()
            {
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERECIPIENTID = recipient.Id.Value,
                RecipientAuth = recipient.Authentication,
                RecipientRole = recipient.Role,
                EQUITYHOLDERID = recipient.EquityHolderId,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                SIGNORDER = recipient.SignOrder,
                RECIPIENTINDEX = recipient.RecipientIndex
            });
            return recipient.Id.Value;
        }

        [Transaction]
        public decimal UpdateRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId)
        {
            if (recipient == null) throw new ArgumentNullException(nameof(recipient));
            var entity = context.DOCUMENT_PACKAGE_RECIPIENTS
                .OfType<DocumentPackageRecipientEquityHolder>()
                .FirstOrDefault(x => x.DOCUMENTPACKAGEID == packageId && x.DOCUMENTPACKAGERECIPIENTID == recipient.Id);

            if (entity != null)
            {
                entity.RecipientAuth = recipient.Authentication;
                entity.RecipientRole = recipient.Role;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.SIGNORDER = recipient.SignOrder;
                entity.RECIPIENTINDEX = recipient.RecipientIndex;
            }

            return recipient.Id.Value;
        }

        /// <summary>
        /// Delete the document package recipient.
        /// </summary>
        /// <param name="documentPackageRecipientId"></param>
        /// <param name="companyId"></param>
        /// <returns>The number of affected rows.</returns>
        [Transaction]
        public ISaveResult DeleteRecipient(int documentPackageRecipientId, int companyId)
        {
            var entity = context.DOCUMENT_PACKAGE_RECIPIENTS
                .Single(x => x.DOCUMENTPACKAGERECIPIENTID == documentPackageRecipientId
                          && x.DOCUMENT_PACKAGE.COMPANYID == companyId);

            context.DOCUMENT_PACKAGE_RECIPIENTS.Remove(entity);

            // update recipient index
            var query = context.DOCUMENT_PACKAGE_RECIPIENTS
                .Where(x => x.DOCUMENTPACKAGEID == entity.DOCUMENTPACKAGEID
                         && x.DOCUMENTPACKAGERECIPIENTID != documentPackageRecipientId)
                .OrderBy(x => x.RECIPIENTINDEX);
            var recipients = query.ToList();
            for (int i = 0; i < recipients.Count; i++)
            {
                recipients[i].RECIPIENTINDEX = i + 1;
            }

            var recordsChanged = context.SaveChanges();
            return new SaveResult(recordsChanged);
        }

        [Transaction]
        public List<T> GetPackageRecipients<T>(int companyId, int packageId, int pageSize, int pageNumber,
            Expression<Func<DynamicPackageRecipientQuery, T>> dynSelector,
            Expression<Func<EquityHolderRecipientQuery, T>> eqhSelector,
            Expression<Func<CompanyContactRecipientQuery, T>> companyContactEquityHolderSelector,
            Expression<Func<CompanyContactRecipientQuery, T>> ciSelector,
            Func<IQueryable<T>, IQueryable<T>> filterAndSort)
        {
            var ccSelector = this.GetCompanyContactQuerySelector();
            var eqhDataSelector = this.GetEquityHolderQuerySelector();

            IQueryable<DOCUMENT_PACKAGE_RECIPIENT> recipients = this.context.DOCUMENT_PACKAGE_RECIPIENTS
                .Where(eqh => eqh.DOCUMENT_PACKAGE.COMPANYID == companyId
                           && eqh.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId);

            IQueryable<T> equityHolderRecipientQuery = recipients
                .OfType<DocumentPackageRecipientEquityHolder>()
                    .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                        r => r.EQUITYHOLDERID,
                        eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                        (r, eqh) => new EquityHolderRecipientQuery()
                        {
                            AuthType = (RecipientAuth)r.RecipientAuth,
                            EquityHolder = eqhDataSelector.Invoke(eqh),
                            RecipientIndex = (int)r.RECIPIENTINDEX,
                            RecipientRole = (RecipientRole)r.RecipientRole,
                            RecipientType = RecipientType.EquityHolder,
                            SignOrder = (int)r.SIGNORDER,
                            PackageRecipientId = (int)r.DOCUMENTPACKAGERECIPIENTID
                        })
                .AsExpandable()
                .Select(eqhSelector);

            IQueryable<T> equityHolderContactRecipientQuery = recipients
                .OfType<DocumentPackageRecipientCompanyContact>()
                .LeftJoin(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                        r => r.COMPANY_CONTACT.EQUITYHOLDERID,
                        eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                        (r, eqh) => new CompanyContactRecipientQuery()
                        {
                            AuthType = (RecipientAuth)r.RecipientAuth,
                            CompanyContactQuery = ccSelector.Invoke(r.COMPANY_CONTACT, eqh),
                            RecipientIndex = (int)r.RECIPIENTINDEX,
                            RecipientRole = (RecipientRole)r.RecipientRole,
                            RecipientType = RecipientType.CompanyContact,
                            SignOrder = (int)r.SIGNORDER,
                            PackageRecipientId = (int)r.DOCUMENTPACKAGERECIPIENTID,
                        })
                .AsExpandable()
                .Select(cc => cc.CompanyContactQuery.EquityHolderQuery == null
                                  ? ciSelector.Invoke(cc)
                                  : companyContactEquityHolderSelector.Invoke(cc));

            IQueryable<T> dynamicRecipientQuery = recipients
                .OfType<DocumentPackageRecipientDynamic>()
                .Select(r => new DynamicPackageRecipientQuery()
                {
                    AuthType = (RecipientAuth)r.RecipientAuth,
                    RecipientIndex = (int)r.RECIPIENTINDEX,
                    RecipientRole = (RecipientRole)r.RecipientRole,
                    RecipientType = RecipientType.Dynamic,
                    SignOrder = (int)r.SIGNORDER,
                    PackageRecipientId = (int)r.DOCUMENTPACKAGERECIPIENTID,
                    LinkedType = (RecipientDynamicType?)r.RecipientDynamicType,
                    BeneficiaryLookupId = (int?)r.DOCUMENT_PKG_RCPT_LINKS
                        .OfType<DocumentPackageRecipientLinkBeneficiary>()
                        .Select(x => x.LOOKUPID).FirstOrDefault(),
                    IsOptional = r.OPTIONAL == "Y",
                })
                .AsExpandable()
                .Select(dynSelector);

            var query = equityHolderRecipientQuery
                .Union(equityHolderContactRecipientQuery)
                .Union(dynamicRecipientQuery);

            var list = filterAndSort(query).ToList();
            return list;
        }

        #endregion

        #region envelopes
        [Transaction]
        public ISaveResult AddNewEnvelopeEvent(EnvelopeEvent envelopeEvent, decimal? userId, decimal? roleId)
        {
            var result = new SaveResult();
            if (envelopeEvent == null)
            {
                _logger.LogError("Value cannot be null (Parameter Name: {ParameterName}).", nameof(envelopeEvent));
                result.Errors.Add("Error during save operation");
            }
            else
            {
                try
                {
                    var id = context.GetSequence("seq_document_envelope_event").GetNextVal();
                    context.DOCUMENT_ENVELOPE_EVENTS.Add(new DOCUMENT_ENVELOPE_EVENT()
                    {
                        DOCUMENTENVELOPEEVENTID = id,
                        EnvelopeEventType = envelopeEvent.EventType,
                        DOCUMENTENVELOPEID = envelopeEvent.EnvelopeId,
                        EnvelopeMessageType = envelopeEvent.MessageType,
                        DOCUMENTENVELOPERECIPIENTID = envelopeEvent.EnvelopeRecipientId,
                        NOTIFICATIONQUEUEID = envelopeEvent.NotificationQueueId,
                        PERFORMEDBY = envelopeEvent.PerformedBy,
                        TIMESTAMP = envelopeEvent.TimeStamp ?? DateTimeOffset.Now,
                        ROLEID = roleId,
                        USERID = userId,
                        USER_MESSAGE = envelopeEvent.UserMessage,
                        EnvelopeEventStatus = envelopeEvent.EnvelopeEventStatus.HasValue ? envelopeEvent.EnvelopeEventStatus.Value : EnvelopeEventStatus.Received
                    });
                    context.SaveChanges();
                    result.CreatedIds.Add(id.ToInt());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected exception.");
                    result.Errors.Add("Error during save operation");
                }
            }
            return result;
        }

        [Transaction]
        public bool EnvelopeExists(decimal id, decimal companyId)
        {
            return context.DOCUMENT_ENVELOPES.Any(x => x.DOCUMENTENVELOPEID == id
                && x.DOCUMENT_PACKAGE.COMPANYID == companyId);
        }

        [Transaction]
        public bool EnvelopeRecipientExists(decimal recipientId, decimal envelopeId, decimal companyId)
        {
            return context.DOCUMENT_ENVELOPE_RECIPIENTS.Any(x => x.DOCUMENTENVELOPERECIPIENTID == recipientId
                && x.DOCUMENTENVELOPEID == envelopeId
                && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId);
        }

        [Transaction]
        public Envelope GetEnvelope(decimal companyId, decimal envelopeId)
        {
            var entity = context.DOCUMENT_ENVELOPES
                .FirstOrDefault(x => x.DOCUMENT_PACKAGE.COMPANYID == companyId && x.DOCUMENTENVELOPEID == envelopeId);
            if (entity == null) return null;
            return new Envelope()
            {
                ExternalId = entity.EXTERNALID,
                Id = entity.DOCUMENTENVELOPEID.ToInt(),
                PackageId = entity.DOCUMENTPACKAGEID.ToInt(),
                ReleaseId = entity.DOCUMENTPACKAGERELEASEID.ToInt(),
                Status = entity.EnvelopeStatus,
                VendorUrl = entity.VENDORURL
            };
        }

        [Transaction]
        public (Envelope Envelope, decimal? CompanyId) GetEnvelope(decimal envelopeId)
        {
            var entity = context.DOCUMENT_ENVELOPES
                .Include(e => e.DOCUMENT_PACKAGE)
                .FirstOrDefault(x => x.DOCUMENTENVELOPEID == envelopeId);
            if (entity == null) return (null, null);
            return (new Envelope()
            {
                ExternalId = entity.EXTERNALID,
                Id = entity.DOCUMENTENVELOPEID.ToInt(),
                PackageId = entity.DOCUMENTPACKAGEID.ToInt(),
                ReleaseId = entity.DOCUMENTPACKAGERELEASEID.ToInt(),
                Status = entity.EnvelopeStatus,
                VendorUrl = entity.VENDORURL
            }, entity.DOCUMENT_PACKAGE.COMPANYID);
        }

        [Transaction]
        public (Envelope Envelope, decimal? CompanyId) GetEnvelope(string externalId)
        {
            if (string.IsNullOrWhiteSpace(externalId)) return (null, null);
            var entity = context.DOCUMENT_ENVELOPES
                .Include(e => e.DOCUMENT_PACKAGE)
                .FirstOrDefault(x => x.EXTERNALID != null && x.EXTERNALID.Trim() == externalId.Trim());
            if (entity == null) return (null, null);
            return (new Envelope()
            {
                ExternalId = entity.EXTERNALID,
                Id = entity.DOCUMENTENVELOPEID.ToInt(),
                PackageId = entity.DOCUMENTPACKAGEID.ToInt(),
                ReleaseId = entity.DOCUMENTPACKAGERELEASEID.ToInt(),
                Status = entity.EnvelopeStatus,
                VendorUrl = entity.VENDORURL
            }, entity.DOCUMENT_PACKAGE.COMPANYID);
        }

        [Transaction]
        public IEnumerable<EnvelopeRecipient> GetEnvelopeRecipients(decimal envelopeId)
        {
            var entities = context.DOCUMENT_ENVELOPE_RECIPIENTS
                .Where(x => x.DOCUMENTENVELOPEID == envelopeId)
                .LeftJoin(context.DOCUMENT_ENVELOPE_RCPT_LINKS
                        .Where(x => x.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPEID == envelopeId),
                    r => r.DOCUMENTENVELOPERECIPIENTID,
                    l => l.DOCUMENTENVELOPERECIPIENTID,
                    (r, l) => new { recipient = r, link = l })
                .AsEnumerable();
            foreach (var entity in entities)
            {
                yield return new EnvelopeRecipient()
                {
                    Email = entity.recipient.EMAIL,
                    EntityId = entity.link?.ENTITYLINKID.ToInt(),
                    EnvelopeId = entity.recipient.DOCUMENTENVELOPEID.ToInt(),
                    ExternalId = entity.recipient.EXTERNALID,
                    FirstName = entity.recipient.FIRSTNAME,
                    Id = entity.recipient.DOCUMENTENVELOPERECIPIENTID.ToInt(),
                    LastName = entity.recipient.LASTNAME,
                    RecipientAuth = entity.recipient.RecipientAuth,
                    RecipientIndex = entity.recipient.RECIPIENTINDEX.ToInt(),
                    RecipientLinkType = entity.link?.RecipientLinkType,
                    RecipientRole = entity.recipient.RecipientRole,
                    RecipientStatus = entity.recipient.RecipientStatus,
                    RecipientType = entity.recipient.RecipientType,
                    SignOrder = entity.recipient.SIGNORDER.ToInt(),
                    SmsPhone = entity.recipient.SMSPHONE
                };
            }
        }

        [Transaction]
        public IList<EnvelopeRecipient> GetEnvelopeRecipientsToRemind(decimal envelopeId, int companyId)
        {
            var packageTypeSelector = _documentManagementDal.PackageTypeSelector();

            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, bool>> predicate =
                x => x.DOCUMENTENVELOPEID == envelopeId
                  && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId
                  && !(x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement)
                  && (x.DOCUMENT_ENVELOPE.EnvelopeStatus == EnvelopeStatus.Released
                   || x.DOCUMENT_ENVELOPE.EnvelopeStatus == EnvelopeStatus.WaitingForOthers);

            var linksQuery = context.DOCUMENT_ENVELOPE_RCPT_LINKS.AsExpandable()
                .Where(x => predicate.Invoke(x.DOCUMENT_ENVELOPE_RECIPIENT));

            var query = context.DOCUMENT_ENVELOPE_RECIPIENTS.AsExpandable()
                .Where(predicate)
                .Where(x => x.RecipientStatus == RecipientStatus.Released || x.RecipientStatus == RecipientStatus.Viewed)
                .Where(x => x.RecipientRole == RecipientRole.Signer)
                .LeftJoin(linksQuery,
                    r => r.DOCUMENTENVELOPERECIPIENTID,
                    l => l.DOCUMENTENVELOPERECIPIENTID,
                    (recipient, link) => new { recipient, link })
                .Select(entity => new EnvelopeRecipient()
                {
                    Email = entity.recipient.EMAIL,
                    EntityId = (int?)entity.link.ENTITYLINKID,
                    EnvelopeId = (int)entity.recipient.DOCUMENTENVELOPEID,
                    ExternalId = entity.recipient.EXTERNALID,
                    FirstName = entity.recipient.FIRSTNAME,
                    Id = (int)entity.recipient.DOCUMENTENVELOPERECIPIENTID,
                    LastName = entity.recipient.LASTNAME,
                    RecipientAuth = entity.recipient.RecipientAuth,
                    RecipientIndex = (int)entity.recipient.RECIPIENTINDEX,
                    RecipientLinkType = entity.link.RecipientLinkType,
                    RecipientRole = entity.recipient.RecipientRole,
                    RecipientStatus = entity.recipient.RecipientStatus,
                    RecipientType = entity.recipient.RecipientType,
                    SignOrder = (int)entity.recipient.SIGNORDER,
                    SmsPhone = entity.recipient.SMSPHONE,
                    PackageId = (int)entity.recipient.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID,
                    PackageType = packageTypeSelector.Invoke(entity.recipient.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE),
                });

            var result = query.ToList();
            return result;
        }

        [Transaction]
        public IEnumerable<EnvelopeRecipient> GetEnvelopeRecipientsByRecipientId(decimal companyId, decimal envelopeRecipientId)
        {
            var entities = context.DOCUMENT_ENVELOPE_RECIPIENTS
                .Where(x => x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId && x.DOCUMENTENVELOPERECIPIENTID == envelopeRecipientId)
                .SelectMany(x => x.DOCUMENT_ENVELOPE.DOCUMENT_ENVELOPE_RECIPIENTS)
                .LeftJoin(context.DOCUMENT_ENVELOPE_RCPT_LINKS,
                    r => r.DOCUMENTENVELOPERECIPIENTID,
                    l => l.DOCUMENTENVELOPERECIPIENTID,
                    (r, l) => new { recipient = r, link = l })
                .AsEnumerable();
            foreach (var entity in entities)
            {
                yield return new EnvelopeRecipient()
                {
                    Email = entity.recipient.EMAIL,
                    EntityId = entity.link?.ENTITYLINKID.ToInt(),
                    EnvelopeId = entity.recipient.DOCUMENTENVELOPEID.ToInt(),
                    ExternalId = entity.recipient.EXTERNALID,
                    FirstName = entity.recipient.FIRSTNAME,
                    Id = entity.recipient.DOCUMENTENVELOPERECIPIENTID.ToInt(),
                    LastName = entity.recipient.LASTNAME,
                    RecipientAuth = entity.recipient.RecipientAuth,
                    RecipientIndex = entity.recipient.RECIPIENTINDEX.ToInt(),
                    RecipientLinkType = entity.link?.RecipientLinkType,
                    RecipientRole = entity.recipient.RecipientRole,
                    RecipientStatus = entity.recipient.RecipientStatus,
                    RecipientType = entity.recipient.RecipientType,
                    SignOrder = entity.recipient.SIGNORDER.ToInt(),
                    SmsPhone = entity.recipient.SMSPHONE
                };
            }
        }

        [Transaction]
        public List<T> GetEnvelopeRecipients<T>(int companyId, int envelopeId, Expression<Func<PackageEnvelopeRecipientQuery, string, IQueryable<PackageEnvelopeEventQuery>, T>> selector)
        {
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> recipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_EVENT, DOCUMENT_ENVELOPE_MESSAGE, PackageEnvelopeEventQuery>> eventSelector = this.GetEnvelopeEventQuerySelector();
            Expression<Func<EnvelopeRecipientDataContainer, EMS_EQUITYHOLDER>> linkEquityHolderSelector = this.GetLinkEquityHolderSelector();

            return this.GetEnvelopeRecipientDataContainers()
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPEID == envelopeId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .AsExpandable()
                .Select(e => selector.Invoke(recipientSelector.Invoke(e.DOCUMENT_ENVELOPE_RECIPIENT, e.DOCUMENT_ENVELOPE_RCPT_LINK),
                    linkEquityHolderSelector.Invoke(e).EQUITYHOLDERCODE,
                    (from ee in this.context.DOCUMENT_ENVELOPE_EVENTS
                     join m in this.context.DOCUMENT_ENVELOPE_MESSAGES on ee.EnvelopeMessageType equals m.EnvelopeMessageType into mGroup
                     from m in mGroup.DefaultIfEmpty()
                     where ee.DOCUMENTENVELOPERECIPIENTID == e.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPERECIPIENTID
                     select eventSelector.Invoke(ee, m)).AsQueryable()))
                .ToList();
        }

        [Transaction]
        public IEnumerable<EnvelopeDocument> GetEnvelopeDocuments(decimal envelopeId, decimal companyId)
        {
            var entities = context.DOCUMENT_ENVELOPE_DOCUMENTS
                .Where(x => x.DOCUMENTENVELOPEID == envelopeId
                    && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .AsEnumerable();
            foreach (var entity in entities)
            {
                yield return new EnvelopeDocument()
                {
                    CertificateDocId = entity.CERTIFICATEDOCID.ToInt(),
                    DocId = entity.DOCID.ToInt(),
                    DocumentIndex = entity.DOCUMENTINDEX.ToInt(),
                    EnvelopeId = entity.DOCUMENTENVELOPEID.ToInt(),
                    ExternalId = entity.EXTERNALID,
                    Id = entity.DOCUMENTENVELOPEDOCUMENTID.ToInt(),
                    SignedDocId = entity.SIGNEDDOCID.ToInt()
                };
            }
        }

        [Transaction]
        public void UpdateEnvelopeStatus(decimal id, decimal companyId, EnvelopeStatus status)
        {
            var entity = context.DOCUMENT_ENVELOPES.Single(x => x.DOCUMENTENVELOPEID == id && x.DOCUMENT_PACKAGE.COMPANYID == companyId);
            entity.EnvelopeStatus = status;
            context.SaveChanges();
        }

        [Transaction]
        public void UpdateEnvelopeRecipientStatus(decimal id, decimal companyId, RecipientStatus status)
        {
            var entity = context.DOCUMENT_ENVELOPE_RECIPIENTS.Single(x => x.DOCUMENTENVELOPERECIPIENTID == id && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId);
            entity.RecipientStatus = status;
            context.SaveChanges();
        }

        [Transaction]
        public (int filterCount, List<EnvelopeEvent> envelopeEvents) GetEnvelopeEvents(decimal companyId,
            decimal envelopeId,
            Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> sortAndFilter,
            int page,
            int pageSize)
        {
            var query = context.DOCUMENT_ENVELOPE_EVENTS
                .Where(x => x.DOCUMENTENVELOPEID == envelopeId
                    && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Select(x => new EnvelopeEvent()
                {
                    EventType = x.EnvelopeEventType,
                    Message = x.DOCUMENT_ENVELOPE_MESSAGE.MESSAGE,
                    MessageType = x.EnvelopeMessageType,
                    NotificationQueueId = x.NOTIFICATIONQUEUEID,
                    PerformedBy = x.PERFORMEDBY,
                    EnvelopeRecipientId = x.DOCUMENTENVELOPERECIPIENTID,
                    TimeStamp = x.TIMESTAMP,
                    UserMessage = x.USER_MESSAGE
                });
            query = sortAndFilter(query);
            return this.Materialize(query, page, pageSize);
        }

        [Transaction]
        public List<EnvelopeEvent> GetEnvelopeEvents(int companyId, int envelopeId)
        {
            var query = this.context.DOCUMENT_ENVELOPE_EVENTS
                .Where(ee => ee.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID == envelopeId)
                .Where(ee => ee.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Include(ee => ee.DOCUMENT_ENVELOPE_RECIPIENT)
                .LeftJoin(this.context.DOCUMENT_ENVELOPE_MESSAGES,
                    ee => ee.EnvelopeMessageType,
                    m => m.EnvelopeMessageType,
                    (e, m) => new
                    {
                        e.EnvelopeEventType,
                        e.TIMESTAMP,
                        m.MESSAGE,
                        e.PERFORMEDBY,
                        e.USER_MESSAGE,
                        e.DOCUMENTENVELOPERECIPIENTID,
                        e.DOCUMENT_ENVELOPE_RECIPIENT.FIRSTNAME,
                        e.DOCUMENT_ENVELOPE_RECIPIENT.LASTNAME,
                        e.DOCUMENT_ENVELOPE_RECIPIENT.EMAIL,
                        EnvelopeMessageType = (EnvelopeMessageType?)m.EnvelopeMessageType,
                        e.NOTIFICATIONQUEUEID,
                        e.NOTIFICATION_QUEUE.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.TEMPLATECODE,
                    })
                .OrderBy(x => x.TIMESTAMP)
                .AsExpandable();

            var result = query.ToList().Select(e =>
            {
                return new EnvelopeEvent()
                {
                    EventType = e.EnvelopeEventType,
                    TimeStamp = e.TIMESTAMP,
                    Message = GetCustomMessage(e.EnvelopeEventType, e.EnvelopeMessageType, e.MESSAGE, e.FIRSTNAME, e.LASTNAME, e.EMAIL) ?? e.MESSAGE,
                    PerformedBy = e.PERFORMEDBY,
                    UserMessage = e.USER_MESSAGE,
                    EnvelopeRecipientId = e.DOCUMENTENVELOPERECIPIENTID,
                    NotificationQueueId = e.NOTIFICATIONQUEUEID,
                    NotificationTemplateCode = e.TEMPLATECODE,
                };
            });

            return result.ToList();
        }

        [Transaction]
        public IEnumerable<UnprocessedEnvelopeEvent> LockUnprocessedEnvelopeEvents()
        {
            var delay = DateTimeOffset.Now.AddSeconds(-30);
            var events = context.DOCUMENT_ENVELOPE_EVENTS
                .Where(x => x.EnvelopeEventStatus == EnvelopeEventStatus.Received)
                .Select(x => x.DOCUMENT_ENVELOPE)
                .Distinct()
                .Except(context.DOCUMENT_ENVELOPE_EVENTS
                    .Where(x => x.EnvelopeEventStatus == EnvelopeEventStatus.InProgress || (x.EnvelopeEventStatus == EnvelopeEventStatus.Received && x.TIMESTAMP >= delay))
                    .Select(x => x.DOCUMENT_ENVELOPE))
                .SelectMany(x => x.DOCUMENT_ENVELOPE_EVENTS
                    .Where(y => y.EnvelopeEventStatus == EnvelopeEventStatus.Received))
                .ToList();

            foreach (var envelopeEvent in events)
            {
                //This is a pseudo lock to prevent collisions
                envelopeEvent.EnvelopeEventStatus = EnvelopeEventStatus.InProgress;
            }
            context.SaveChanges();

            return events.Select(x => new UnprocessedEnvelopeEvent()
            {
                DocumentEnvelopeEventId = x.DOCUMENTENVELOPEEVENTID,
                DocumentEnvelopeId = x.DOCUMENTENVELOPEID,
                EnvelopeEventType = x.EnvelopeEventType,
                EnvelopeRecipientId = x.DOCUMENTENVELOPERECIPIENTID,
                TimeStamp = x.TIMESTAMP
            });
        }

        [Transaction]
        public void UpdateEnvelopeEventStatus(decimal envelopeEventId, EnvelopeEventStatus envelopeEventStatus)
        {
            var entity = context.DOCUMENT_ENVELOPE_EVENTS.Single(x => x.DOCUMENTENVELOPEEVENTID == envelopeEventId);
            entity.EnvelopeEventStatus = envelopeEventStatus;
            context.SaveChanges();
        }

        [Transaction]
        public (int filterCount, List<LinkedEquityHolderEnvelopeDTO> envelopes) GetEquityHolderEnvelopesByEquityHolder(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<EMS_EQUITYHOLDER, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetEquityHolderDynamicRecipientValidations(companyId, packageId),
                this.GetStaticRecipientValidations(),
                x => x.EMAILADDRESS);
            Expression<Func<DOCUMENT_PACKAGE, DOCUMENT_PACKAGE_RECIPIENT, DOCUMENT_ENVELOPE, DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, int, DateTimeOffset?>> statusDateSelector = this.GetEnvelopeStatusDateSelector();

            Expression<Func<EMS_EQUITYHOLDER, string>> statusSelector = _equityHolderQueryFactory.StatusTranslator();
            Expression<Func<EMS_EQUITYHOLDER, string>> relationshipToCompanySelector = _equityHolderQueryFactory.RelationshipTranslator();
            Expression<Func<EMS_EQUITYHOLDER, string, DateTime, DateTime?>> F_EMS_EQH_MOST_RECENT_STAT_CHG = _equityHolderQueryFactory.F_EMS_EQH_MOST_RECENT_STAT_CHG();
            Expression<Func<EMS_EQUITYHOLDER, DateTime, DateTime?>> F_WRAP_PKG_EQH_TERM_DATE = _equityHolderQueryFactory.F_WRAP_PKG_EQH_TERM_DATE();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusEquityHolder(packageId);
            var beneficiarySelector = GetBeneficiarySelector();

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(
                packageId,
                companyId,
                RecipientLinkType.EquityHolder,
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>(),
                _equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                x => x.EQUITYHOLDERID,
                x => x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                x => x.ENTITYLINKID,
                (prl, erl, entity) => new LinkedEquityHolderEnvelopeDTO()
                {
                    Department = entity.Department != null ? entity.Department.BS__LOOKUP_VALUE.VALUE : null,
                    DisplayName = eqhDisplayName.Invoke(entity.EMS_EQUITYHOLDER),
                    Email = entity.EMS_EQUITYHOLDER.EMAILADDRESS,
                    EntityId = (int)entity.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    EnvelopeCode = erl != null ? envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE) : null,
                    EnvelopeId = erl != null ? (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID : null,
                    EquityHolderCode = entity.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    EquityHolderStatus = statusSelector.Invoke(entity.EMS_EQUITYHOLDER),
                    ExperienceGroup = entity.ExperienceGroup != null ? entity.ExperienceGroup.BS__LOOKUP_VALUE.VALUE : null,
                    FirstName = entity.EMS_EQUITYHOLDER.FIRSTNAME,
                    HireDate = F_EMS_EQH_MOST_RECENT_STAT_CHG.Invoke(entity.EMS_EQUITYHOLDER, "A", DateTime.Now),
                    JobTitle = entity.JobTitle != null ? entity.JobTitle.BS__LOOKUP_VALUE.VALUE : null,
                    LastName = entity.EMS_EQUITYHOLDER.LASTNAME,
                    LinkType = RecipientLinkType.EquityHolder,
                    MiddleName = entity.EMS_EQUITYHOLDER.MIDDLENAME,
                    RelationshipToCompany = relationshipToCompanySelector.Invoke(entity.EMS_EQUITYHOLDER),
                    SmsPhone = locationSelector.Invoke(entity.EMS_EQUITYHOLDER, "R", DateTime.Now).CELLPHONE,
                    Status = envelopeStatusSelector.Invoke(entity.EMS_EQUITYHOLDER, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                    StatusDate = statusDateSelector.Invoke(
                        prl != null
                            ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE
                            : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                        prl == null ? null : prl.DocumentPackageRecipentDynamic,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                        erl,
                        0),
                    Subsidiary = entity.SubsidiaryCode != null ? entity.SubsidiaryCode.BS__LOOKUP_VALUE.VALUE : null,
                    TerminationDate = F_WRAP_PKG_EQH_TERM_DATE.Invoke(entity.EMS_EQUITYHOLDER, DateTime.Now),
                    QueueStatus = queueStatusSelector.Invoke(entity.EMS_EQUITYHOLDER),
                    Beneficiaries = beneficiarySelector.Invoke(entity.EMS_EQUITYHOLDER)
                });
            var query = this.FilterAndSort(q1, filters, sortDTO);
            return this.Materialize(query, page, pageSize);
        }

        [Transaction]
        internal IQueryable<LinkedEquityHolderEnvelopeDTO> FilterAndSort(IQueryable<LinkedEquityHolderEnvelopeDTO> envelopes, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = this.FilterCommon(envelopes, filters)
                .WhereSimpleEnum(x => x.Department, x => x.Department, filters)
                .WhereEnum(x => x.EquityHolderStatus, x => x.EquityHolderStatus, (EquityHolderStatus x) => x.ToString(), filters, (x1, x2) => x1 == x2)
                .WhereSimpleEnum(x => x.ExperienceGroup, x => x.ExperienceGroup, filters)
                .Where(x => x.HireDate, x => x.HireDate, filters)
                .WhereSimpleEnum(x => x.JobTitle, x => x.JobTitle, filters)
                .WhereEnum(x => x.RelationshipToCompany, x => x.RelationshipToCompany, (EquityHolderRelationship x) => x.ToString(), filters, (X1, x2) => X1 == x2)
                .WhereSimpleEnum(x => x.Subsidiary, x => x.Subsidiary, filters)
                .Where(x => x.TerminationDate, x => x.TerminationDate, filters)
                ;

            return this.SortCommon(filtered.OrderBy(x => 0), sortDTO)
                .Sort(x => x.Department, x => x.Department, sortDTO)
                .Sort(x => x.EquityHolderStatus, x => x.EquityHolderStatus, sortDTO)
                .Sort(x => x.ExperienceGroup, x => x.ExperienceGroup, sortDTO)
                .Sort(x => x.HireDate, x => x.HireDate, sortDTO)
                .Sort(x => x.JobTitle, x => x.JobTitle, sortDTO)
                .Sort(x => x.RelationshipToCompany, x => x.RelationshipToCompany, sortDTO)
                .Sort(x => x.Subsidiary, x => x.Subsidiary, sortDTO)
                .Sort(x => x.TerminationDate, x => x.TerminationDate, sortDTO)
                .ThenBy(x => x.EntityId);
        }

        public (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantsEnvelopesByGrant(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var grants = this.context.BS__EMS_OPTION_GRANTS.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                so = (BS__EMS_OPTION_GRANT)x,
                rs = (EMS_RS_AWARD)null,
                entityId = x.GRANTID,
                linkType = RecipientLinkType.StockOption
            });
            var rsAwards = this.context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                so = (BS__EMS_OPTION_GRANT)null,
                rs = (EMS_RS_AWARD)x,
                entityId = x.RSAWARDID,
                linkType = RecipientLinkType.RsAward
            });

            var selector = this.GetLinkedGrantsEnvelopesByGrantSelector(companyId, packageId);

            IQueryable<LinkedGrantEnvelopeDTO> q1 = this._documentManagementDal.QueryEnvelopeDatas(
                packageId,
                companyId,
                new[] { RecipientLinkType.RsAward, RecipientLinkType.StockOption },
                this.context.DOCUMENT_PKG_RCPT_LINKS.Where(x => x is DocumentPackageRecipientLinkStockOption || x is DocumentPackageRecipientLinkRsAward),
                grants.Concat(rsAwards),
                x => x is DocumentPackageRecipientLinkStockOption
                    ? new { entityId = (x as DocumentPackageRecipientLinkStockOption).GRANTID, linkType = RecipientLinkType.StockOption }
                    : new { entityId = (x as DocumentPackageRecipientLinkRsAward).RSAWARDID, linkType = RecipientLinkType.RsAward },
                x => new { entityId = x.entityId, linkType = x.linkType },
                x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                x => new { entityId = x.entityId, linkType = x.linkType },
                (prl, erl, x) => selector.Invoke(prl, erl, x.so, x.rs, x.linkType, default));

            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);

            (int totalCount, List<LinkedGrantEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        internal Expression<Func<DOCUMENT_PKG_RCPT_LINK, DOCUMENT_ENVELOPE_RCPT_LINK, BS__EMS_OPTION_GRANT, EMS_RS_AWARD, RecipientLinkType, decimal, LinkedGrantEnvelopeDTO>> GetLinkedGrantsEnvelopesByGrantSelector(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> stockOptionEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_OPTION_GRANT x) => x),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            Expression<Func<EMS_RS_AWARD, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> rsAwardEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_AWARD x) => x),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();

            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeTranslator = _grantDal.RsAwardAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeTranslator = _grantDal.StockOptionAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> grantStatusSelector = _grantDal.StockOptionGrantStatusString();
            Expression<Func<EMS_RS_AWARD, DateTime, string>> rsAwardStatusSelector = _grantDal.RsAwardGrantStatusString();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusGrant(packageId);
            var beneficiarySelector = GetBeneficiarySelector();

            return (prl, erl, so, rs, linkType, _) => new LinkedGrantEnvelopeDTO()
            {
                DisplayName = eqhDisplayName.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER),
                Email = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).EMAILADDRESS,
                EntityId = (int)(so != null ? so.GRANTID : rs.RSAWARDID),
                EnvelopeCode = erl == null ? null : envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                EnvelopeId = erl == null ? null : (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                EquityHolderCode = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).EQUITYHOLDERCODE,
                FirstName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).FIRSTNAME,
                GrantDate = (so != null ? so.GRANTDATE : rs.AWARDDATE),
                GrantNumber = (so != null ? so.GRANTNUMBER : rs.AWARDNUMBER),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES
                        .Where(x1 => x1.COMPANYID == companyId)
                        .Where(x1 => x1.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                        .Where(x1 => x1.LOOKUPID == (so != null ? so.GRANTPACKAGECODEID : rs.GRANTPACKAGECODEID))
                        .Max(x1 => x1.VALUE),
                GrantStatus = so != null ? grantStatusSelector.Invoke(so, DateTime.Now) : rsAwardStatusSelector.Invoke(rs, DateTime.Now),
                GrantType = so != null ? soAwardTypeTranslator.Invoke(so) : rsAwardTypeTranslator.Invoke(rs),
                LastName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).LASTNAME,
                LinkType = linkType,
                MiddleName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).MIDDLENAME,
                PlanId = (int)(so != null ? so.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID : rs.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID),
                PlanName = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANNAME,
                PlanSequenceNumber = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).SEQUENCENUM,
                SmsPhone = locationSelector.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER, "R", DateTime.Now).CELLPHONE,
                Status = so != null
                    ? stockOptionEnvelopeStatusSelector.Invoke(so, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value
                    : rsAwardEnvelopeStatusSelector.Invoke(rs, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                StatusDate = statusDateSelector.Invoke(
                        prl != null
                            ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE
                            : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                        prl == null ? null : prl.DocumentPackageRecipentDynamic,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                        erl,
                        0),
                QueueStatus = queueStatusSelector.Invoke(so, rs),
                Beneficiaries = beneficiarySelector.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER),
            };
        }

        [Transaction]
        internal IQueryable<LinkedGrantEnvelopeDTO> FilterAndSort(IQueryable<LinkedGrantEnvelopeDTO> envelopes, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = this.FilterGrantEnvelope(envelopes, filters);
            return this.SortGrantEnvelope(filtered.OrderBy(x => 0), sortDTO)
                .ThenBy(x => x.GrantDate)
                .ThenBy(x => x.LinkType)
                .ThenBy(x => x.EntityId);
        }

        [Transaction]
        internal IQueryable<T> FilterGrantEnvelope<T>(IQueryable<T> envelopes, Dictionary<string, List<string>> filters)
            where T : LinkedGrantEnvelopeDTO
        {
            return this.FilterCommon(envelopes, filters)
                .Where(x => x.GrantDate, x => x.GrantDate, filters)
                .Where(x => x.GrantNumber, x => x.GrantNumber, filters)
                .WhereSimpleEnum(x => x.GrantPackageCode, x => x.GrantPackageCode, filters)
                .WhereSimpleEnum(x => x.GrantStatus, x => x.GrantStatus, filters)
                .WhereSimpleEnum(x => x.GrantType, x => x.GrantType, filters)
                .Where(x => x.PlanId, x => x.PlanId, filters)
                .Where(x => x.PlanName, x => x.PlanName, filters)
                .Where(x => x.PlanSequenceNumber, x => x.PlanSequenceNumber, filters)
                ;
        }

        [Transaction]
        internal IOrderedQueryable<T> SortGrantEnvelope<T>(IOrderedQueryable<T> envelopes, SortDTO sortDTO)
            where T : LinkedGrantEnvelopeDTO
        {
            return envelopes
                   .Sort(x => x.GrantDate, x => x.GrantDate, sortDTO)
                   .Sort(x => x.GrantNumber, x => x.GrantNumber, sortDTO)
                   .Sort(x => x.GrantPackageCode, x => x.GrantPackageCode, sortDTO)
                   .Sort(x => x.GrantStatus, x => x.GrantStatus, sortDTO)
                   .Sort(x => x.GrantType, x => x.GrantType, sortDTO)
                   .Sort(x => x.PlanId, x => x.PlanId, sortDTO)
                   .Sort(x => x.PlanName, x => x.PlanName, sortDTO)
                   .Sort(x => x.PlanSequenceNumber, x => x.PlanSequenceNumber, sortDTO);
        }

        [Transaction]
        public (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) GetLinkedGrantsEnvelopesByPlan(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var selector = this.GetLinkedGrantsEnvelopesByPlanSelector(companyId, packageId);

            var plans = this.context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            var grants = plans.Join(this.context.BS__EMS_OPTION_GRANTS, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x1, x2) => new
            {
                plan = x1,
                so = (BS__EMS_OPTION_GRANT)x2,
                rs = (EMS_RS_AWARD)null,
                entityId = x2.GRANTID,
                linkType = RecipientLinkType.StockOption
            });
            var rsAwards = plans.Join(this.context.EMS_RS_AWARDS, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x1, x2) => new
            {
                plan = x1,
                so = (BS__EMS_OPTION_GRANT)null,
                rs = (EMS_RS_AWARD)x2,
                entityId = x2.RSAWARDID,
                linkType = RecipientLinkType.RsAward
            });

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.RsAward, RecipientLinkType.StockOption },
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkPlan>(),
                grants.Concat(rsAwards),
                x => x.STOCKOPTIONPLANID,
                x => x.plan.STOCKOPTIONPLANID,
                x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                x => new { entityId = x.entityId, linkType = x.linkType },
                (prl, erl, x) => selector.Invoke(prl, erl, x.so, x.rs, x.linkType, default));

            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);
            (int totalCount, List<LinkedPlanEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        internal IQueryable<LinkedPlanEnvelopeDTO> FilterAndSort(IQueryable<LinkedPlanEnvelopeDTO> query, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = this.FilterGrantEnvelope(this.FilterCommon(query, filters), filters)
                .Where(x => x.SequenceNumber, x => x.SequenceNumber, filters)
                ;
            return this.SortGrantEnvelope(this.SortCommon(filtered.OrderBy(x => 0), sortDTO), sortDTO)
                .Sort(x => x.SequenceNumber, x => x.SequenceNumber, sortDTO)
                .ThenBy(x => x.GrantDate)
                .ThenBy(x => x.LinkType)
                .ThenBy(x => x.EntityId)
                ;
        }

        [Transaction]
        internal Expression<Func<DOCUMENT_PKG_RCPT_LINK, DOCUMENT_ENVELOPE_RCPT_LINK, BS__EMS_OPTION_GRANT, EMS_RS_AWARD, RecipientLinkType, decimal, LinkedPlanEnvelopeDTO>> GetLinkedGrantsEnvelopesByPlanSelector(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> stockOptionEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_OPTION_GRANT x) => x),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);
            Expression<Func<EMS_RS_AWARD, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> rsAwardEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_AWARD x) => x),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();

            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeTranslator = _grantDal.RsAwardAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeTranslator = _grantDal.StockOptionAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> grantStatusSelector = _grantDal.StockOptionGrantStatusString();
            Expression<Func<EMS_RS_AWARD, DateTime, string>> rsAwardStatusSelector = _grantDal.RsAwardGrantStatusString();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusGrant(packageId);
            var beneficiarySelector = GetBeneficiarySelector();

            return (prl, erl, so, rs, linkType, _) => new LinkedPlanEnvelopeDTO()
            {
                DisplayName = eqhDisplayName.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER),
                Email = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).EMAILADDRESS,
                EntityId = (int)(so != null ? so.GRANTID : rs.RSAWARDID),
                EnvelopeCode = erl == null ? null : envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                EnvelopeId = erl == null ? null : (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                EquityHolderCode = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).EQUITYHOLDERCODE,
                FirstName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).FIRSTNAME,
                GrantDate = (so != null ? so.GRANTDATE : rs.AWARDDATE),
                GrantNumber = (so != null ? so.GRANTNUMBER : rs.AWARDNUMBER),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES
                       .Where(x1 => x1.COMPANYID == companyId)
                       .Where(x1 => x1.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                       .Where(x1 => x1.LOOKUPID == (so != null ? so.GRANTPACKAGECODEID : rs.GRANTPACKAGECODEID))
                       .Max(x1 => x1.VALUE),
                GrantStatus = so != null ? grantStatusSelector.Invoke(so, DateTime.Now) : rsAwardStatusSelector.Invoke(rs, DateTime.Now),
                GrantType = so != null ? soAwardTypeTranslator.Invoke(so) : rsAwardTypeTranslator.Invoke(rs),
                LastName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).LASTNAME,
                LinkType = linkType,
                MiddleName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).MIDDLENAME,
                PlanId = (int)(so != null ? so.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID : rs.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID),
                PlanName = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANNAME,
                PlanSequenceNumber = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).SEQUENCENUM,
                SmsPhone = locationSelector.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER, "R", DateTime.Now).CELLPHONE,
                Status = so != null
                    ? stockOptionEnvelopeStatusSelector.Invoke(so, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value
                    : rsAwardEnvelopeStatusSelector.Invoke(rs, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                StatusDate = statusDateSelector.Invoke(
                        prl != null
                            ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE
                            : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                        prl == null ? null : prl.DocumentPackageRecipentDynamic,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                        erl,
                        0),
                SequenceNumber = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).SEQUENCENUM,
                QueueStatus = queueStatusSelector.Invoke(so, rs),
                Beneficiaries = beneficiarySelector.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER),
            };
        }

        [Transaction]
        public (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) GetLinkedGrantsEnvelopesByGrantPackageCode(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var selector = this.GetLinkedGrantsEnvelopesByGrantPackageCodeSelector(companyId, packageId);
            var gpcs = this.context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode);
            var grants = gpcs.Join(this.context.BS__EMS_OPTION_GRANTS.Where(x => x.COMPANYID == companyId), x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x1, x2) => new
            {
                grantpackagecode = x1,
                rs = (EMS_RS_AWARD)null,
                so = (BS__EMS_OPTION_GRANT)x2,
                entityId = x2.GRANTID,
                linkType = RecipientLinkType.StockOption
            });
            var rsAward = gpcs.Join(this.context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyId), x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x1, x2) => new
            {
                grantpackagecode = x1,
                rs = (EMS_RS_AWARD)x2,
                so = (BS__EMS_OPTION_GRANT)null,
                entityId = x2.RSAWARDID,
                linkType = RecipientLinkType.RsAward
            });

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.RsAward, RecipientLinkType.StockOption },
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkGrantPackageCode>(),
                grants.Concat(rsAward),
                x => x.GRANTPACKAGECODEID,
                x => x.grantpackagecode.LOOKUPID,
                x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                x => new { x.entityId, x.linkType },
                (prl, erl, x) => selector.Invoke(prl, erl, x.so, x.rs, x.linkType, default));
            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);

            (int totalCount, List<LinkedGrantPackageCodeEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        internal IQueryable<LinkedGrantPackageCodeEnvelopeDTO> FilterAndSort(IQueryable<LinkedGrantPackageCodeEnvelopeDTO> query, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = this.FilterGrantEnvelope(this.FilterCommon(query, filters), filters)
                ;
            return this.SortGrantEnvelope(this.SortCommon(filtered.OrderBy(x => 0), sortDTO), sortDTO)
                   .ThenBy(x => x.GrantDate)
                   .ThenBy(x => x.LinkType)
                   .ThenBy(x => x.EntityId)
                ;
        }

        [Transaction]
        internal Expression<Func<DOCUMENT_PKG_RCPT_LINK, DOCUMENT_ENVELOPE_RCPT_LINK, BS__EMS_OPTION_GRANT, EMS_RS_AWARD, RecipientLinkType, decimal, LinkedGrantPackageCodeEnvelopeDTO>> GetLinkedGrantsEnvelopesByGrantPackageCodeSelector(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> stockOptionEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_OPTION_GRANT x) => x),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);
            Expression<Func<EMS_RS_AWARD, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> rsAwardEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_AWARD x) => x),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();

            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeTranslator = _grantDal.RsAwardAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeTranslator = _grantDal.StockOptionAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> grantStatusSelector = _grantDal.StockOptionGrantStatusString();
            Expression<Func<EMS_RS_AWARD, DateTime, string>> rsAwardStatusSelector = _grantDal.RsAwardGrantStatusString();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusGrant(packageId);
            var beneficiarySelector = GetBeneficiarySelector();

            return (prl, erl, so, rs, linkType, _) => new LinkedGrantPackageCodeEnvelopeDTO()
            {
                DisplayName = eqhDisplayName.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER),
                Email = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).EMAILADDRESS,
                EntityId = (int)(so != null ? so.GRANTID : rs.RSAWARDID),
                EnvelopeCode = erl == null ? null : envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                EnvelopeId = erl == null ? null : (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                EquityHolderCode = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).EQUITYHOLDERCODE,
                FirstName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).FIRSTNAME,
                GrantDate = (so != null ? so.GRANTDATE : rs.AWARDDATE),
                GrantNumber = (so != null ? so.GRANTNUMBER : rs.AWARDNUMBER),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES
                       .Where(x1 => x1.COMPANYID == companyId)
                       .Where(x1 => x1.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                       .Where(x1 => x1.LOOKUPID == (so != null ? so.GRANTPACKAGECODEID : rs.GRANTPACKAGECODEID))
                       .Max(x1 => x1.VALUE),
                GrantStatus = so != null ? grantStatusSelector.Invoke(so, DateTime.Now) : rsAwardStatusSelector.Invoke(rs, DateTime.Now),
                GrantType = so != null ? soAwardTypeTranslator.Invoke(so) : rsAwardTypeTranslator.Invoke(rs),
                LastName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).LASTNAME,
                LinkType = linkType,
                MiddleName = (so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER).MIDDLENAME,
                PlanId = (int)(so != null ? so.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID : rs.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID),
                PlanName = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANNAME,
                PlanSequenceNumber = (so != null ? so.BS__EMS_STOCK_OPTION_PLAN : rs.BS__EMS_STOCK_OPTION_PLAN).SEQUENCENUM,
                SmsPhone = locationSelector.Invoke((so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER), "R", DateTime.Now).CELLPHONE,
                Status = so != null ? stockOptionEnvelopeStatusSelector.Invoke(so, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value :
                    rsAwardEnvelopeStatusSelector.Invoke(rs, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                StatusDate = statusDateSelector.Invoke(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                        prl == null ? null : prl.DocumentPackageRecipentDynamic,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                        erl,
                        0),
                QueueStatus = queueStatusSelector.Invoke(so, rs),
                Beneficiaries = beneficiarySelector.Invoke(so != null ? so.EMS_EQUITYHOLDER : rs.EMS_EQUITYHOLDER),
            };
        }

        [Transaction]
        public (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedCompanyContactsEnvelopesByDistributionGroup(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var F_CONCAT = _oracleFunctions.F_CONCAT;
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<BS__EMS_CONTACT_INFO, string>> ciDisplayName = x => F_CONCAT.Invoke(x.LASTNAME, F_CONCAT.Invoke(", ", F_CONCAT.Invoke(x.FIRSTNAME, F_CONCAT.Invoke(" ", x.MIDDLEINITIAL)))).Trim();

            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<COMPANY_CONTACT, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetCompanyContactDynamicRecipientValidations(companyId, packageId, (COMPANY_CONTACT x) => x),
                this.GetStaticRecipientValidations(),
                (COMPANY_CONTACT x) => x.EquityHolder != null ? x.EquityHolder.EMAILADDRESS : x.ContactInfo.EMAILADDRESS);
            Expression<Func<DOCUMENT_PACKAGE, DOCUMENT_PACKAGE_RECIPIENT, DOCUMENT_ENVELOPE, DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, int, DateTimeOffset?>> statusDateSelector = this.GetEnvelopeStatusDateSelector();

            Expression<Func<EMS_EQUITYHOLDER, string>> statusSelector = _equityHolderQueryFactory.StatusTranslator();
            Expression<Func<EMS_EQUITYHOLDER, string>> relationshipToCompanySelector = _equityHolderQueryFactory.RelationshipTranslator();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusContact(packageId);
            var eqhData = _equityHolderQueryFactory.GetEquityHolderDataContainers(companyId);

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.CompanyContact },
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkDistributionGroup>(),
                this.context.COMPANY_CONTACT_DISTGROUP,
                x => x.DISTRIBUTIONGROUPLOOKUPID,
                x => x.DISTGROUPLOOKUPVALUEID,
                x => x.ENTITYLINKID,
                x => x.COMPANYCONTACTID,
                (prl, erl, entity) => new LinkedDistributionGroupEnvelopeDTO()
                {
                    DisplayName = entity.CompanyContact.EquityHolder != null ? eqhDisplayName.Invoke(entity.CompanyContact.EquityHolder) : ciDisplayName.Invoke(entity.CompanyContact.ContactInfo),
                    Email = entity.CompanyContact.EquityHolder != null ? entity.CompanyContact.EquityHolder.EMAILADDRESS : entity.CompanyContact.ContactInfo.EMAILADDRESS,
                    EntityId = (int)entity.CompanyContact.ID,
                    EnvelopeCode = erl != null ? envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE) : null,
                    EnvelopeId = erl != null ? (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID : null,
                    EquityHolderCode = entity.CompanyContact.EquityHolder != null ? entity.CompanyContact.EquityHolder.EQUITYHOLDERCODE : null,
                    FirstName = entity.CompanyContact.EquityHolder != null ? entity.CompanyContact.EquityHolder.FIRSTNAME : entity.CompanyContact.ContactInfo.FIRSTNAME,
                    LastName = entity.CompanyContact.EquityHolder != null ? entity.CompanyContact.EquityHolder.LASTNAME : entity.CompanyContact.ContactInfo.LASTNAME,
                    LinkType = RecipientLinkType.CompanyContact,
                    MiddleName = entity.CompanyContact.EquityHolder != null ? entity.CompanyContact.EquityHolder.MIDDLENAME : entity.CompanyContact.ContactInfo.MIDDLEINITIAL,
                    SmsPhone = entity.CompanyContact.EquityHolder != null ? locationSelector.Invoke(entity.CompanyContact.EquityHolder, "R", DateTime.Now).CELLPHONE : entity.CompanyContact.ContactInfo.CELLPHONE,
                    Status = envelopeStatusSelector.Invoke(entity.CompanyContact, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                    StatusDate = statusDateSelector.Invoke(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                        prl == null ? null : prl.DocumentPackageRecipentDynamic,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                        erl,
                        0),
                    CompanyName = entity.CompanyContact.EquityHolder != null ? entity.CompanyContact.EquityHolder.BS__EMS_COMPANY.COMPANYNAME : entity.CompanyContact.COMPANYNAME,
                    Title = entity.CompanyContact.EquityHolder != null ? eqhData.Where(e => e.EMS_EQUITYHOLDER.EQUITYHOLDERID == entity.CompanyContact.EquityHolder.EQUITYHOLDERID).Select(e => e.JobTitle.BS__LOOKUP_VALUE.VALUE).FirstOrDefault() :
                        entity.CompanyContact.JobTitleLookupValue != null ? entity.CompanyContact.JobTitleLookupValue.VALUE :
                        null,
                    QueueStatus = queueStatusSelector.Invoke(entity.CompanyContact),
                });

            var query = this.FilterAndSort(q1, filters, sortDTO);
            (int totalCount, List<LinkedDistributionGroupEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        internal IQueryable<LinkedDistributionGroupEnvelopeDTO> FilterAndSort(IQueryable<LinkedDistributionGroupEnvelopeDTO> query, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = this.FilterCommon(query, filters)
                .Where(x => x.CompanyName, x => x.CompanyName, filters)
                .Where(x => x.Title, x => x.Title, filters)
                ;
            return this.SortCommon(filtered.OrderBy(x => 0), sortDTO)
                .Sort(x => x.CompanyName, x => x.CompanyName, sortDTO)
                .Sort(x => x.Title, x => x.Title, sortDTO)
                .ThenBy(x => x.EntityId)
                ;
        }

        [Transaction]
        public (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopesByTransaction(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var selector = this.GetLinkedTransactionEnvelopesByTransactionSelector(companyId, packageId);
            var exercises = this.context.BS__EMS_STOCK_OPTION_EXERCISES
                .Where(x => x.BS__EMS_OPTION_GRANT.COMPANYID == companyId)
                .Select(x => new
                {
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)x,
                    rstax = (EMS_RS_TAXABLE_EVENT)null,
                    piu = (EMS_STOCK_REPURCHASE)null,
                    entityId = x.EXERCISEID,
                    linkType = RecipientLinkType.Exercise
                });
            var rstaxes = this.context.EMS_RS_TAXABLE_EVENTS
                .Where(x => x.EMS_RS_AWARD.COMPANYID == companyId)
                .Select(x => new
                {
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null,
                    rstax = (EMS_RS_TAXABLE_EVENT)x,
                    piu = (EMS_STOCK_REPURCHASE)null,
                    entityId = x.RSTAXABLEEVENTID,
                    linkType = RecipientLinkType.RsEvent
                });
            var pius = this.context.EMS_STOCK_REPURCHASES
                .Where(x => x.EMS_RS_AWARD.COMPANYID == companyId)
                .Select(x => new
                {
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null,
                    rstax = (EMS_RS_TAXABLE_EVENT)null,
                    piu = (EMS_STOCK_REPURCHASE)x,
                    entityId = x.ID,
                    linkType = RecipientLinkType.PIURepurchase
                });

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.Exercise, RecipientLinkType.RsEvent, RecipientLinkType.PIURepurchase },
                this.context.DOCUMENT_PKG_RCPT_LINKS.Where(x => x is DocumentPackageRecipientLinkExercise || x is DocumentPackageRecipientLinkRsEvent || x is DocumentPackageRecipientLinkPIURepurchase),
                exercises.Concat(rstaxes).Concat(pius),
                x => x is DocumentPackageRecipientLinkExercise ? new { entityId = (x as DocumentPackageRecipientLinkExercise).EXERCISEID, linkType = RecipientLinkType.Exercise } :
                    x is DocumentPackageRecipientLinkRsEvent ? new { entityId = (x as DocumentPackageRecipientLinkRsEvent).RSTAXABLEEVENTID, linkType = RecipientLinkType.RsEvent } :
                    new { entityId = (x as DocumentPackageRecipientLinkPIURepurchase).STOCKREPURCHASEID, linkType = RecipientLinkType.PIURepurchase },
                x => new { entityId = x.entityId, linkType = x.linkType },
                x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                x => new { entityId = x.entityId, linkType = x.linkType },
                (prl, erl, x) => selector.Invoke(prl, erl, x.exercise, x.rstax, x.piu, x.linkType));

            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);
            (int totalCount, List<LinkedTransactionEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        internal virtual Expression<Func<DOCUMENT_PKG_RCPT_LINK, DOCUMENT_ENVELOPE_RCPT_LINK, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, RecipientLinkType, LinkedTransactionEnvelopeDTO>> GetLinkedTransactionEnvelopesByTransactionSelector(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> exerciseStatusTranslator = _transactionDal.StockOptionExerciseStatusSelector();
            Expression<Func<EMS_STOCK_REPURCHASE, string>> piuTransactionTypeTranslator = _transactionDal.PiuRepurchaseTransactionTypeSelector();
            Expression<Func<EMS_RS_TAXABLE_EVENT, string>> rsTaxTransactionTypeTranslator = _transactionDal.RsEventTransactionTypeSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> exerTransactionTypeTranslator = _transactionDal.StockOptionTransactionTypeSelector();
            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeTranslator = _grantDal.RsAwardAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeTranslator = _grantDal.StockOptionAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> soStatusSelector = _grantDal.StockOptionGrantStatusString();
            Expression<Func<EMS_RS_AWARD, DateTime, string>> rsAwardStatusSelector = _grantDal.RsAwardGrantStatusString();

            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> exerEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetStockOptionExerciseDynamicRecipientValidations(companyId, packageId),
                this.GetStaticRecipientValidations(),
                x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EMAILADDRESS);
            Expression<Func<EMS_RS_TAXABLE_EVENT, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> rsTaxEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetRsTaxableEventDynamicRecipientValidations(companyId, packageId),
                this.GetStaticRecipientValidations(),
                x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EMAILADDRESS);
            Expression<Func<EMS_STOCK_REPURCHASE, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> piuEnvelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetStockRepurchaseDynamicRecipientValidations(companyId, packageId),
                this.GetStaticRecipientValidations(),
                x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EMAILADDRESS);
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSeelctor = _documentManagementDal.GetQueueStatusTransaction(packageId);
            var beneficiarySelector = GetBeneficiarySelector();

            return (prl, erl, exercise, rstax, piu, linkType) => new LinkedTransactionEnvelopeDTO()
            {
                DisplayName = eqhDisplayName.Invoke(exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER),
                Email = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER).EMAILADDRESS,
                EntityId = (int)(exercise != null ? exercise.EXERCISEID : rstax != null ? rstax.RSTAXABLEEVENTID : piu.ID),
                EnvelopeCode = erl == null ? null : envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                EnvelopeId = erl == null ? null : (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                EquityHolderCode = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER).EQUITYHOLDERCODE,
                FirstName = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER).FIRSTNAME,
                GrantDate = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.GRANTDATE : rstax != null ? rstax.EMS_RS_AWARD.AWARDDATE : piu.EMS_RS_AWARD.AWARDDATE),
                GrantNumber = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.GRANTNUMBER : rstax != null ? rstax.EMS_RS_AWARD.AWARDNUMBER : piu.EMS_RS_AWARD.AWARDNUMBER),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES
                           .Where(x1 => x1.COMPANYID == companyId)
                           .Where(x1 => x1.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                           .Where(x1 => x1.LOOKUPID == (exercise != null ? exercise.BS__EMS_OPTION_GRANT.GRANTPACKAGECODEID : rstax != null ? rstax.EMS_RS_AWARD.GRANTPACKAGECODEID : piu.EMS_RS_AWARD.GRANTPACKAGECODEID))
                           .Max(x1 => x1.VALUE),
                GrantStatus = exercise != null ? soStatusSelector.Invoke(exercise.BS__EMS_OPTION_GRANT,
                    DateTime.Now) : rsAwardStatusSelector.Invoke(rstax != null ? rstax.EMS_RS_AWARD : piu.EMS_RS_AWARD, DateTime.Now),
                GrantType = exercise != null ? soAwardTypeTranslator.Invoke(exercise.BS__EMS_OPTION_GRANT) : rsAwardTypeTranslator.Invoke(rstax != null ? rstax.EMS_RS_AWARD : piu.EMS_RS_AWARD),
                LastName = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER).LASTNAME,
                LinkType = linkType,
                MiddleName = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER).MIDDLENAME,
                PlanId = (int)(exercise != null ? exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN : rstax != null ? rstax.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN : piu.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANID,
                PlanName = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN : rstax != null ? rstax.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN : piu.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANNAME,
                PlanSequenceNumber = (exercise != null ? exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN : rstax != null ? rstax.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN : piu.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN).SEQUENCENUM,
                SmsPhone = locationSelector.Invoke((exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER), "R", DateTime.Now).CELLPHONE,
                Status = exercise != null ? exerEnvelopeStatusSelector.Invoke(exercise, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value :
                           rstax != null ? rsTaxEnvelopeStatusSelector.Invoke(rstax, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value :
                            piuEnvelopeStatusSelector.Invoke(piu, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                StatusDate = statusDateSelector.Invoke(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                            prl == null ? null : prl.DocumentPackageRecipentDynamic,
                            erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                            erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                            erl,
                            0),
                TransactionDate = (exercise != null ? exercise.EXERCISEDATE : rstax != null ? rstax.EVENTDATE : piu.REPURCHASEDATE),
                TransactionId = (int)(exercise != null ? exercise.EXERCISEID : rstax != null ? rstax.RSTAXABLEEVENTID : piu.ID),
                TransactionSequenceNumber = exercise != null ? (int?)exercise.EXERCISESEQUENCENO : null,
                TransactionShares = (exercise != null ? exercise.SHARESEXERCISED : rstax != null ? rstax.SHARESTAXED : piu.SHARESREPURCHASED),
                TransactionStatus = (exercise != null ? exerciseStatusTranslator.Invoke(exercise) : null),
                TransactionType = (exercise != null ? exerTransactionTypeTranslator.Invoke(exercise) : rstax != null ? rsTaxTransactionTypeTranslator.Invoke(rstax) : piuTransactionTypeTranslator.Invoke(piu)),
                GrantId = (int)(exercise != null ? exercise.BS__EMS_OPTION_GRANT.GRANTID : rstax != null ? rstax.EMS_RS_AWARD.RSAWARDID : piu.EMS_RS_AWARD.RSAWARDID),
                PackageId = (int)(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID),
                QueueStatus = queueStatusSeelctor.Invoke(exercise, rstax, piu),
                Beneficiaries = beneficiarySelector.Invoke(exercise != null ? exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER : rstax != null ? rstax.EMS_RS_AWARD.EMS_EQUITYHOLDER : piu.EMS_RS_AWARD.EMS_EQUITYHOLDER),
            };
        }

        [Transaction]
        internal virtual IQueryable<LinkedTransactionEnvelopeDTO> FilterAndSort(IQueryable<LinkedTransactionEnvelopeDTO> query, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = FilterGrantEnvelope(FilterCommon(query, filters), filters)
                .Where(x => x.PackageId, x => x.PackageId, filters)
                .Where(x => x.GrantId, x => x.GrantId, filters)
                .Where(x => x.TransactionSequenceNumber, x => x.TransactionSequenceNumber, filters)
                .Where(x => x.TransactionShares, x => x.TransactionShares, filters)
                .Where(x => x.TransactionId, x => x.TransactionId, filters)
                .Where(x => x.TransactionDate, x => x.TransactionDate, filters)
                .WhereSimpleEnum(x => x.TransactionStatus, x => x.TransactionStatus, filters)
                .WhereSimpleEnum(x => x.TransactionType, x => x.TransactionType, filters)
                ;
            return SortGrantEnvelope(SortCommon(filtered.OrderBy(x => 0), sortDTO), sortDTO)
                .Sort(x => x.PackageId, x => x.PackageId, sortDTO)
                .Sort(x => x.GrantId, x => x.GrantId, sortDTO)
                .Sort(x => x.TransactionSequenceNumber, x => x.TransactionSequenceNumber, sortDTO)
                .Sort(x => x.TransactionShares, x => x.TransactionShares, sortDTO)
                .Sort(x => x.TransactionId, x => x.TransactionId, sortDTO)
                .Sort(x => x.TransactionDate, x => x.TransactionDate, sortDTO)
                .Sort(x => x.TransactionStatus, x => x.TransactionStatus, sortDTO)
                .Sort(x => x.TransactionType, x => x.TransactionType, sortDTO)
                .ThenBy(x => x.GrantDate)
                .ThenBy(x => x.LinkType)
                .ThenBy(x => x.EntityId)
                ;
        }

        [Transaction]
        public (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionsEnvelopesByGrantPackageCode(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var selector = this.GetLinkedTransactionEnvelopesByTransactionSelector(companyId, packageId);

            var gpcs = this.context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode);
            var exercies = gpcs
                .Join(this.context.BS__EMS_OPTION_GRANTS, x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x1, x2) => new { x1, x2 })
                .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES, x => x.x2.GRANTID, x => x.GRANTID, (x1, x2) => new
                {
                    grantpackagecode = x1.x1,
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)x2,
                    rstax = (EMS_RS_TAXABLE_EVENT)null,
                    piu = (EMS_STOCK_REPURCHASE)null,
                    entityId = x2.EXERCISEID,
                    linkType = RecipientLinkType.Exercise,
                });
            var rstaxes = gpcs
                .Join(this.context.EMS_RS_AWARDS, x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x1, x2) => new { x1, x2 })
                .Join(this.context.EMS_RS_TAXABLE_EVENTS, x => x.x2.RSAWARDID, x => x.RSAWARDID, (x1, x2) => new
                {
                    grantpackagecode = x1.x1,
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null,
                    rstax = (EMS_RS_TAXABLE_EVENT)x2,
                    piu = (EMS_STOCK_REPURCHASE)null,
                    entityId = x2.RSTAXABLEEVENTID,
                    linkType = RecipientLinkType.RsEvent,
                });
            var pius = gpcs
                .Join(this.context.EMS_RS_AWARDS, x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x1, x2) => new { x1, x2 })
                .Join(this.context.EMS_STOCK_REPURCHASES, x => x.x2.RSAWARDID, x => x.RSAWARDID, (x1, x2) => new
                {
                    grantpackagecode = x1.x1,
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null,
                    rstax = (EMS_RS_TAXABLE_EVENT)null,
                    piu = (EMS_STOCK_REPURCHASE)x2,
                    entityId = x2.ID,
                    linkType = RecipientLinkType.PIURepurchase,
                });

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.Exercise, RecipientLinkType.RsEvent, RecipientLinkType.PIURepurchase },
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkGrantPackageCode>(),
                exercies.Concat(rstaxes).Concat(pius),
                x => x.GRANTPACKAGECODEID,
                x => x.grantpackagecode.LOOKUPID,
                x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                x => new { x.entityId, x.linkType },
                (prl, erl, entity) => selector.Invoke(prl, erl, entity.exercise, entity.rstax, entity.piu, entity.linkType));

            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);

            (int totalCount, List<LinkedTransactionEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        public (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionsEnvelopesByPlan(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var selector = this.GetLinkedTransactionEnvelopesByTransactionSelector(companyId, packageId);
            var plans = this.context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            var exercies = plans
                  .Join(this.context.BS__EMS_OPTION_GRANTS, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x1, x2) => new { x1, x2 })
                  .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES, x => x.x2.GRANTID, x => x.GRANTID, (x1, x2) => new
                  {
                      plan = x1.x1,
                      exercise = (BS__EMS_STOCK_OPTION_EXERCISE)x2,
                      rstax = (EMS_RS_TAXABLE_EVENT)null,
                      piu = (EMS_STOCK_REPURCHASE)null,
                      entityId = x2.EXERCISEID,
                      linkType = RecipientLinkType.Exercise,
                  });
            var rstaxes = plans
                .Join(this.context.EMS_RS_AWARDS, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x1, x2) => new { x1, x2 })
                .Join(this.context.EMS_RS_TAXABLE_EVENTS, x => x.x2.RSAWARDID, x => x.RSAWARDID, (x1, x2) => new
                {
                    plan = x1.x1,
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null,
                    rstax = (EMS_RS_TAXABLE_EVENT)x2,
                    piu = (EMS_STOCK_REPURCHASE)null,
                    entityId = x2.RSTAXABLEEVENTID,
                    linkType = RecipientLinkType.RsEvent,
                });
            var pius = plans
                .Join(this.context.EMS_RS_AWARDS, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x1, x2) => new { x1, x2 })
                .Join(this.context.EMS_STOCK_REPURCHASES, x => x.x2.RSAWARDID, x => x.RSAWARDID, (x1, x2) => new
                {
                    plan = x1.x1,
                    exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null,
                    rstax = (EMS_RS_TAXABLE_EVENT)null,
                    piu = (EMS_STOCK_REPURCHASE)x2,
                    entityId = x2.ID,
                    linkType = RecipientLinkType.PIURepurchase,
                });

            var entities = exercies.Concat(rstaxes).Concat(pius);
            var q1 = _documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.Exercise, RecipientLinkType.RsEvent, RecipientLinkType.PIURepurchase },
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkPlan>(),
                entities,
                x => x.STOCKOPTIONPLANID,
                x => x.plan.STOCKOPTIONPLANID,
                x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                x => new { x.entityId, x.linkType },
                (prl, erl, entity) => selector.Invoke(prl, erl, entity.exercise, entity.rstax, entity.piu, entity.linkType));

            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);

            (int totalCount, List<LinkedTransactionEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        // Dev Note: As this method is written, it must be integration tested. The reason being that NSUB does not handle anonymous parameters
        // very well for mocking/assertion.
        public List<LinkedTransactionEnvelopeDTO> GetEnvelopeForExerciseRelease(int companyId, int exerciseId)
        {
            string exerciseAgreementType = this.context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Max(c => c.EMS_COMPANY_EXTENDED.EXERCISEAGREEMENTTYPE);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, DOCUMENT_ENVELOPE_RCPT_LINK, BS__EMS_STOCK_OPTION_EXERCISE, LinkedTransactionEnvelopeDTO>> selector = this.GetEnvelopeForExerciseReleaseSelector(companyId);
            var packages = _documentManagementDal.GetPackages(companyId, false).OfType<DocumentPackageExerciseAgreement>();

            if (exerciseAgreementType == "Plan")
            {
                var plans = this.context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId).AsExpandable();
                var exercises = plans
                      .Join(this.context.BS__EMS_OPTION_GRANTS, x => x.STOCKOPTIONPLANID, x => x.STOCKOPTIONPLANID, (x1, x2) => new { x1, x2 })
                      .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES, x => x.x2.GRANTID, x => x.GRANTID, (x1, x2) => new
                      {
                          plan = x1.x2,
                          exercise = (BS__EMS_STOCK_OPTION_EXERCISE)x2,
                          entityId = x2.EXERCISEID,
                          linkType = RecipientLinkType.Exercise,
                      });

                return _documentManagementDal.QueryEnvelopeDatas(companyId, new[] { RecipientLinkType.Exercise },
                    packages,
                    exercises.Where(x => x.exercise.EXERCISEID == exerciseId),
                    (DocumentPackageRecipientLinkPlan x) => x.STOCKOPTIONPLANID,
                    x => x.plan.STOCKOPTIONPLANID,
                    x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                    x => new { x.entityId, x.linkType },
                    (prl, erl, entity) => selector.Invoke(prl, erl, entity.exercise))
                    .AsExpandable()
                    .ToList();
            }
            else if (exerciseAgreementType == "Grant Package Code")
            {
                var gpcs = this.context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode).AsExpandable();
                var exercises = gpcs
                    .Join(this.context.BS__EMS_OPTION_GRANTS, x => x.LOOKUPID, x => x.GRANTPACKAGECODEID, (x1, x2) => new { x1, x2 })
                    .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES, x => x.x2.GRANTID, x => x.GRANTID, (x1, x2) => new
                    {
                        grantpackagecode = x1.x1,
                        exercise = (BS__EMS_STOCK_OPTION_EXERCISE)x2,
                        entityId = x2.EXERCISEID,
                        linkType = RecipientLinkType.Exercise,
                    });

                return _documentManagementDal.QueryEnvelopeDatas(companyId,
                     new[] { RecipientLinkType.Exercise },
                     packages,
                     exercises.Where(x => x.exercise.EXERCISEID == exerciseId),
                     (DocumentPackageRecipientLinkGrantPackageCode x) => x.GRANTPACKAGECODEID,
                     x => x.grantpackagecode.LOOKUPID,
                     x => new { entityId = x.ENTITYLINKID, linkType = x.RecipientLinkType },
                     x => new { x.entityId, x.linkType },
                     (prl, erl, entity) => selector.Invoke(prl, erl, entity.exercise))
                    .AsExpandable()
                     .ToList();
            }
            else
            {
                throw new NotImplementedException($"Exercise agreement type ({exerciseAgreementType}) is not implemented.");
            }
        }

        [Transaction]
        internal virtual Expression<Func<DOCUMENT_PKG_RCPT_LINK, DOCUMENT_ENVELOPE_RCPT_LINK, BS__EMS_STOCK_OPTION_EXERCISE, LinkedTransactionEnvelopeDTO>> GetEnvelopeForExerciseReleaseSelector(int companyId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> exerciseStatusTranslator = _transactionDal.StockOptionExerciseStatusSelector();
            Expression<Func<EMS_STOCK_REPURCHASE, string>> piuTransactionTypeTranslator = _transactionDal.PiuRepurchaseTransactionTypeSelector();
            Expression<Func<EMS_RS_TAXABLE_EVENT, string>> rsTaxTransactionTypeTranslator = _transactionDal.RsEventTransactionTypeSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, string>> exerTransactionTypeTranslator = _transactionDal.StockOptionTransactionTypeSelector();
            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeTranslator = _grantDal.RsAwardAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeTranslator = _grantDal.StockOptionAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, DateTime, string>> soStatusSelector = _grantDal.StockOptionGrantStatusString();
            Expression<Func<EMS_RS_AWARD, DateTime, string>> rsAwardStatusSelector = _grantDal.RsAwardGrantStatusString();
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> exerEnvelopeStatusSelector = (x1, x2, x3) => x3 == null ? EnvelopeStatus.Pending : x3.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus;
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var beneficiarySelector = GetBeneficiarySelector();

            return (prl, erl, exercise) => new LinkedTransactionEnvelopeDTO()
            {
                DisplayName = eqhDisplayName.Invoke(exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER),
                Email = exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EMAILADDRESS,
                EntityId = (int)(exercise.EXERCISEID),
                EnvelopeCode = envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                EnvelopeId = (int)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                EquityHolderCode = (exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER).EQUITYHOLDERCODE,
                FirstName = (exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER).FIRSTNAME,
                GrantDate = (exercise.BS__EMS_OPTION_GRANT.GRANTDATE),
                GrantNumber = (exercise.BS__EMS_OPTION_GRANT.GRANTNUMBER),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES
                          .Where(x1 => x1.COMPANYID == companyId)
                          .Where(x1 => x1.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                          .Where(x1 => x1.LOOKUPID == (exercise.BS__EMS_OPTION_GRANT.GRANTPACKAGECODEID))
                          .Max(x1 => x1.VALUE),
                GrantStatus = soStatusSelector.Invoke(exercise.BS__EMS_OPTION_GRANT, DateTime.Now),
                GrantType = soAwardTypeTranslator.Invoke(exercise.BS__EMS_OPTION_GRANT),
                LastName = (exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER).LASTNAME,
                LinkType = RecipientLinkType.Exercise,
                MiddleName = (exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER).MIDDLENAME,
                PlanId = (int)(exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANID,
                PlanName = (exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN).STOCKOPTIONPLANNAME,
                PlanSequenceNumber = (exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN).SEQUENCENUM,
                SmsPhone = locationSelector.Invoke(exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER, "R", DateTime.Now).CELLPHONE,
                Status = exerEnvelopeStatusSelector.Invoke(exercise, prl.DocumentPackageRecipentDynamic, erl).Value,
                StatusDate = statusDateSelector.Invoke(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                           prl.DocumentPackageRecipentDynamic,
                           erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                           erl.DOCUMENT_ENVELOPE_RECIPIENT,
                           erl,
                           0),
                TransactionDate = (exercise.EXERCISEDATE),
                TransactionId = (int)(exercise.EXERCISEID),
                TransactionSequenceNumber = (int)exercise.EXERCISESEQUENCENO,
                TransactionShares = (exercise.SHARESEXERCISED),
                TransactionStatus = (exerciseStatusTranslator.Invoke(exercise)),
                TransactionType = exerTransactionTypeTranslator.Invoke(exercise),
                GrantId = (int)(exercise.BS__EMS_OPTION_GRANT.GRANTID),
                PackageId = (int)(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID),
                Beneficiaries = beneficiarySelector.Invoke(exercise.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER),
            };
        }

        [Transaction]
        public (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = _equityHolderQueryFactory.DisplayNameSelector();
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<GrantActionSetup, string>> grantActionSetupTranslator = this.GetEnumToNameTranslation<GrantActionSetup>((x1, x2) => x1 == x2);

            Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                this.GetSeedCapitalSecurityIssueDynamicRecipientValidations(companyId, packageId),
                this.GetStaticRecipientValidations(),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusSeedCapital(packageId);
            var beneficiarySelector = GetBeneficiarySelector();

            var q1 = this._documentManagementDal.QueryEnvelopeDatas(packageId, companyId, new[] { RecipientLinkType.SeedCapitalIssue },
                this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkGrantPackageCode>(),
                this.context.EMS_SEEDCAPITAL_SEC_ISSUE,
                x => x.GRANTPACKAGECODEID,
                x => (decimal?)x.GRANTPKGCODE,
                x => x.ENTITYLINKID,
                x => x.ID,
                (prl, erl, entity) => new LinkedSeedCapitalIssuanceEnvelopeDTO()
                {
                    DisplayName = eqhDisplayName.Invoke(entity.EMS_EQUITYHOLDER),
                    Email = entity.EMS_EQUITYHOLDER.EMAILADDRESS,
                    EntityId = (int)(entity.ID),
                    EnvelopeCode = erl == null ? null : envelopeCode.Invoke(erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                    EnvelopeId = erl == null ? null : (int?)erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTENVELOPEID,
                    EquityHolderCode = (entity.EMS_EQUITYHOLDER).EQUITYHOLDERCODE,
                    FirstName = (entity.EMS_EQUITYHOLDER).FIRSTNAME,
                    GrantPackageCode = this.context.BS__LOOKUP_VALUES
                       .Where(x1 => x1.COMPANYID == companyId)
                       .Where(x1 => x1.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                       .Where(x1 => x1.LOOKUPID == entity.GRANTPKGCODE)
                       .Max(x1 => x1.VALUE),
                    LastName = (entity.EMS_EQUITYHOLDER).LASTNAME,
                    LinkType = RecipientLinkType.SeedCapitalIssue,
                    MiddleName = (entity.EMS_EQUITYHOLDER).MIDDLENAME,
                    SmsPhone = locationSelector.Invoke(entity.EMS_EQUITYHOLDER, "R", DateTime.Now).CELLPHONE,
                    Status = envelopeStatusSelector.Invoke(entity, prl == null ? null : prl.DocumentPackageRecipentDynamic, erl).Value,
                    StatusDate = statusDateSelector.Invoke(prl != null ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE,
                        prl == null ? null : prl.DocumentPackageRecipentDynamic,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE,
                        erl == null ? null : erl.DOCUMENT_ENVELOPE_RECIPIENT,
                        erl,
                        0),
                    ConversionSecurityName = entity.BS__EMS_SECURITIES.SECURITYNAME,
                    DebtIdNumber = entity.DEBTIDNUMBER,
                    DebtIssued = entity.DEBTISSUED,
                    GrantActionSetup = entity.GRANTACTIONSETUPCODE == null ? null : grantActionSetupTranslator.Invoke((GrantActionSetup)entity.GRANTACTIONSETUPCODE),
                    IssueDate = entity.ISSUEDATE,
                    SecurityName = entity.EmsSeedCapital.SecurityName,
                    QueueStatus = queueStatusSelector.Invoke(entity),
                    Beneficiaries = beneficiarySelector.Invoke(entity.EMS_EQUITYHOLDER),
                });

            var query = this.FilterAndSort(q1.AsNoTracking(), filters, sortDTO);

            (int totalCount, List<LinkedSeedCapitalIssuanceEnvelopeDTO> data) = this.Materialize(query, page, pageSize);
            return (data, totalCount);
        }

        [Transaction]
        internal virtual IQueryable<LinkedSeedCapitalIssuanceEnvelopeDTO> FilterAndSort(IQueryable<LinkedSeedCapitalIssuanceEnvelopeDTO> query, Dictionary<string, List<string>> filters, SortDTO sortDTO)
        {
            var filtered = this.FilterCommon(query, filters)
                .Where(x => x.ConversionSecurityName, x => x.ConversionSecurityName, filters)
                .Where(x => x.DebtIdNumber, x => x.DebtIdNumber, filters)
                .Where(x => x.DebtIssued, x => x.DebtIssued, filters)
                .WhereEnum(x => x.GrantActionSetup, x => x.GrantActionSetup, (GrantActionSetup x) => x.ToString(), filters, (x1, x2) => x1 == x2)
                .WhereSimpleEnum(x => x.GrantPackageCode, x => x.GrantPackageCode, filters)
                .Where(x => x.IssueDate, x => x.IssueDate, filters)
                .Where(x => x.SecurityName, x => x.SecurityName, filters)
                ;
            return this.SortCommon(filtered.OrderBy(x => 0), sortDTO)
                .Sort(x => x.ConversionSecurityName, x => x.ConversionSecurityName, sortDTO)
                .Sort(x => x.DebtIdNumber, x => x.DebtIdNumber, sortDTO)
                .Sort(x => x.DebtIssued, x => x.DebtIssued, sortDTO)
                .Sort(x => x.GrantActionSetup, x => x.GrantActionSetup, sortDTO)
                .Sort(x => x.GrantPackageCode, x => x.GrantPackageCode, sortDTO)
                .Sort(x => x.IssueDate, x => x.IssueDate, sortDTO)
                .Sort(x => x.SecurityName, x => x.SecurityName, sortDTO)
                ;
        }

        [Transaction]
        public (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) GetLinkedNoneEnvelopes(int companyId, int packageId)
        {
            Expression<Func<DOCUMENT_ENVELOPE, string>> envelopeCode = this.EnvelopeCodeSelector();
            Expression<Func<string, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> envelopeStatusSelector = this.GetEnvelopeStatusSelector(
                companyId,
                packageId,
                new List<DynamicValidationContainer<string>>(),
                this.GetStaticRecipientValidations(),
                x => null);
            var statusDateSelector = this.GetEnvelopeStatusDateSelector();
            var queueStatusSelector = _documentManagementDal.GetQueueStatusNone(packageId);

            var f = false;
            var q1 = _documentManagementDal.GetPackages(companyId, false)
                .Where(x => x.DOCUMENTPACKAGEID == packageId);
            var q2 = q1.Select(x => new { package = x, envelope = (DOCUMENT_ENVELOPE)null });
            var q3 = q1.SelectMany(x => x.DOCUMENT_ENVELOPES.Select(x1 => new { package = x, envelope = x1 }));
            var query = q2.FullOuterJoin(q3,
                x => new { packageId = x.package.DOCUMENTPACKAGEID, voided = false },
                x => new { packageId = x.package.DOCUMENTPACKAGEID, voided = x.envelope.EnvelopeStatus == EnvelopeStatus.Voided },
                (x1, x2) => new LinkedRecipientEnvelopeDTO()
                {
                    DisplayName = null,
                    EntityId = packageId,
                    EnvelopeCode = x2 == null || x2.envelope == null ? null : envelopeCode.Invoke(x2.envelope),
                    EnvelopeId = x2 == null || x2.envelope == null ? null : (int?)x2.envelope.DOCUMENTENVELOPEID,
                    EquityHolderCode = null,
                    FirstName = null,
                    LastName = null,
                    LinkType = null,
                    MiddleName = null,
                    Status = x2 != null ? x2.envelope.EnvelopeStatus :
                        envelopeStatusSelector.Invoke("",
                            this.context.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().FirstOrDefault(x => f),
                            this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.FirstOrDefault(x => f)).Value,
                    StatusDate = statusDateSelector.Invoke(x1.package,
                        this.context.DOCUMENT_PACKAGE_RECIPIENTS.FirstOrDefault(x => f),
                        x2.envelope,
                        this.context.DOCUMENT_ENVELOPE_RECIPIENTS.FirstOrDefault(x => f),
                        this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.FirstOrDefault(x => f),
                        0),
                    QueueStatus = queueStatusSelector.Invoke(),
                });

            (int totalCount, List<LinkedRecipientEnvelopeDTO> data) = this.Materialize(query.OrderBy(x => x.EnvelopeId), 1, int.MaxValue);
            return (data, totalCount);
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidationsByEquityHolder(int companyId, int packageId, int equityHolderId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<EMS_EQUITYHOLDER, bool>> eqhPred = x => x.EQUITYHOLDERID == equityHolderId;
            IQueryable<string> dynamicEmail = this.context.EMS_EQUITYHOLDERS.Where(eqhPred).Select(x => x.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> eqhValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_EQUITYHOLDERS,
                this.GetEquityHolderDynamicRecipientValidations(companyId, packageId),
                (DocumentPackageRecipientLinkEquityHolder x) => x.EQUITYHOLDERID,
                x => eqhPred.Invoke(x),
                x => x.EQUITYHOLDERID,
                x => eqhDisplayName.Invoke(x),
                x => x.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return eqhValidations.Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedGrantEnvelopeValidationsByGrant(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, bool>> soPred = x => x.GRANTID == grantId && linkType == RecipientLinkType.StockOption;
            Expression<Func<EMS_RS_AWARD, bool>> rsPred = x => x.RSAWARDID == grantId && linkType == RecipientLinkType.RsAward;

            IQueryable<string> dynamicEmail = this.context.BS__EMS_OPTION_GRANTS.Where(soPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS).Union(
                this.context.EMS_RS_AWARDS.Where(rsPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS));

            IQueryable<LinkedEnvelopeValidationDTO> soValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.BS__EMS_OPTION_GRANTS,
                this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_OPTION_GRANT x) => x),
                (DocumentPackageRecipientLinkStockOption x) => x.GRANTID,
                soPred,
                x => x.GRANTID,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> rsValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_RS_AWARDS,
                this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_AWARD x) => x),
                (DocumentPackageRecipientLinkRsAward x) => x.RSAWARDID,
                rsPred,
                x => x.RSAWARDID,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return soValidations.Concat(rsValidations).Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedGrantEnvelopeValidationsByPlan(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, bool>> soPred = x => x.GRANTID == grantId && linkType == RecipientLinkType.StockOption;
            Expression<Func<EMS_RS_AWARD, bool>> rsPred = x => x.RSAWARDID == grantId && linkType == RecipientLinkType.RsAward;

            IQueryable<string> dynamicEmail = this.context.BS__EMS_OPTION_GRANTS.Where(soPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS).Union(
                this.context.EMS_RS_AWARDS.Where(rsPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS));

            IQueryable<LinkedEnvelopeValidationDTO> soValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.BS__EMS_OPTION_GRANTS,
                this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_OPTION_GRANT x) => x),
                (DocumentPackageRecipientLinkPlan x) => x.STOCKOPTIONPLANID,
                soPred,
                x => x.STOCKOPTIONPLANID,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> rsValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_RS_AWARDS,
                this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_AWARD x) => x),
                (DocumentPackageRecipientLinkPlan x) => x.STOCKOPTIONPLANID,
                rsPred,
                x => x.STOCKOPTIONPLANID,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return soValidations.Concat(rsValidations).Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedGrantEnvelopeValidationsByGrantPackageCode(int companyId, int packageId, int grantId, RecipientLinkType linkType)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, bool>> soPred = x => x.GRANTID == grantId && linkType == RecipientLinkType.StockOption;
            Expression<Func<EMS_RS_AWARD, bool>> rsPred = x => x.RSAWARDID == grantId && linkType == RecipientLinkType.RsAward;

            IQueryable<string> dynamicEmail = this.context.BS__EMS_OPTION_GRANTS.Where(soPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS).Union(
                this.context.EMS_RS_AWARDS.Where(rsPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS));

            IQueryable<LinkedEnvelopeValidationDTO> soValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.BS__EMS_OPTION_GRANTS,
                this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_OPTION_GRANT x) => x),
                (DocumentPackageRecipientLinkGrantPackageCode x) => x.GRANTPACKAGECODEID,
                soPred,
                x => x.GRANTPACKAGECODEID,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> rsValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_RS_AWARDS,
                this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_AWARD x) => x),
                (DocumentPackageRecipientLinkGrantPackageCode x) => x.GRANTPACKAGECODEID,
                rsPred,
                x => x.GRANTPACKAGECODEID,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return soValidations.Concat(rsValidations).Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidations(int companyId, int packageId, int companyContactId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_CONTACT_INFO, string>> ciDisplayNameSelector = this.GetContactInfoValidationDisplayNameSelector();
            Expression<Func<COMPANY_CONTACT_DISTGROUP, bool>> ccPred = x => x.CompanyContact.ID == companyContactId && x.CompanyContact.COMPANYID == companyId;

            IQueryable<string> dynamicEmail = this.context.COMPANY_CONTACT_DISTGROUP.Where(ccPred).Select(x => x.CompanyContact.EquityHolder != null ? x.CompanyContact.EquityHolder.EMAILADDRESS : x.CompanyContact.ContactInfo.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> dynalidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.COMPANY_CONTACT_DISTGROUP,
                this.GetCompanyContactDynamicRecipientValidations(companyId, packageId, (COMPANY_CONTACT_DISTGROUP x) => x.CompanyContact),
                (DocumentPackageRecipientLinkDistributionGroup x) => x.DISTRIBUTIONGROUPLOOKUPID,
                ccPred,
                x => x.DISTGROUPLOOKUPVALUEID,
                x => x.CompanyContact.EquityHolder != null ? eqhDisplayName.Invoke(x.CompanyContact.EquityHolder) : ciDisplayNameSelector.Invoke(x.CompanyContact.ContactInfo),
                x => x.CompanyContact.EquityHolder != null ? x.CompanyContact.EquityHolder.EMAILADDRESS : x.CompanyContact.ContactInfo.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return dynalidations.Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidations(int companyId, int packageId, int transactionId, RecipientLinkType linkType)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, bool>> soPred = x => x.EXERCISEID == transactionId && linkType == RecipientLinkType.Exercise;
            Expression<Func<EMS_RS_TAXABLE_EVENT, bool>> rsPred = x => x.RSTAXABLEEVENTID == transactionId && linkType == RecipientLinkType.RsEvent;
            Expression<Func<EMS_STOCK_REPURCHASE, bool>> piuPred = x => x.ID == transactionId && linkType == RecipientLinkType.PIURepurchase;

            IQueryable<string> dynamicEmail = this.context.BS__EMS_STOCK_OPTION_EXERCISES.Where(soPred)
                .Select(x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EMAILADDRESS)
                .Union(this.context.EMS_RS_TAXABLE_EVENTS.Where(rsPred)
                    .Select(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EMAILADDRESS)
                )
                .Union(this.context.EMS_STOCK_REPURCHASES.Where(piuPred)
                    .Select(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EMAILADDRESS)
                );

            IQueryable<LinkedEnvelopeValidationDTO> soValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.BS__EMS_STOCK_OPTION_EXERCISES,
                this.GetStockOptionExerciseDynamicRecipientValidations(companyId, packageId),
                (DocumentPackageRecipientLinkExercise x) => x.EXERCISEID,
                soPred,
                x => x.EXERCISEID,
                x => eqhDisplayName.Invoke(x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER),
                x => x.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> rsValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_RS_TAXABLE_EVENTS,
                this.GetRsTaxableEventDynamicRecipientValidations(companyId, packageId),
                (DocumentPackageRecipientLinkRsEvent x) => x.RSTAXABLEEVENTID,
                rsPred,
                x => x.RSTAXABLEEVENTID,
                x => eqhDisplayName.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER),
                x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> piuValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_STOCK_REPURCHASES,
                this.GetStockRepurchaseDynamicRecipientValidations(companyId, packageId),
                (DocumentPackageRecipientLinkPIURepurchase x) => x.STOCKREPURCHASEID,
                piuPred,
                x => x.ID,
                x => eqhDisplayName.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER),
                x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return soValidations.Concat(rsValidations).Concat(piuValidations).Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(int companyId, int packageId, int securityIssuanceId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, bool>> siPred = x => x.ID == securityIssuanceId && x.COMPANYID == companyId;

            IQueryable<string> dynamicEmail = this.context.EMS_SEEDCAPITAL_SEC_ISSUE.Where(siPred).Select(x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> dynValidations = this.GetDynamicRecipientValidations(companyId, packageId,
                this.context.EMS_SEEDCAPITAL_SEC_ISSUE,
                this.GetSeedCapitalSecurityIssueDynamicRecipientValidations(companyId, packageId),
                (DocumentPackageRecipientLinkGrantPackageCode x) => (int?)x.GRANTPACKAGECODEID,
                siPred,
                x => x.GRANTPKGCODE,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS);

            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, dynamicEmail);

            return dynValidations.Concat(staticValidations).ToList();
        }

        [Transaction]
        public List<LinkedEnvelopeValidationDTO> GetLinkedNoneEnvelopeValidations(int companyId, int packageId)
        {
            IQueryable<LinkedEnvelopeValidationDTO> staticValidations = this.GetStaticRecipientValidations(companyId, packageId, new List<string>().AsQueryable());
            return staticValidations.ToList();
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetPackageLinkedEquityHolderEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, T>> equityHolderSelector,
            Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> eqhSelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactSelector = this.GetCompanyContactQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> recipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.EquityHolder);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();


            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic);

            IQueryable<DocumentPackageRecipientLinkEquityHolder> packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .OfType<DocumentPackageRecipientLinkEquityHolder>();

            var linkAndEnvelopes = packageRecpientLinks.LeftJoin(packageEnvelopeRecipientLinks.Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                    prl => prl.EQUITYHOLDERID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { DOCUMENT_PKG_RCPT_LINK = prl, DOCUMENT_ENVELOPE_RCPT_LINK = perl, EntityId = prl.EQUITYHOLDERID })
                // Use union to filter out duplicates
                .Union(packageRecpientLinks.FullOuterJoin(packageEnvelopeRecipientLinks,
                    prl => prl.EQUITYHOLDERID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { DOCUMENT_PKG_RCPT_LINK = prl, DOCUMENT_ENVELOPE_RCPT_LINK = perl, EntityId = perl.ENTITYLINKID }))
                .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                    r => r.EntityId,
                    eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    (r, eqh) => new LinkedEquityHolderRecipientEnvelopeQuery()
                    {
                        PackageEnvelope = envelopeSelector.Invoke(r.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(r.DOCUMENT_ENVELOPE_RCPT_LINK.DOCUMENT_ENVELOPE_RECIPIENT, r.DOCUMENT_ENVELOPE_RCPT_LINK),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(r.DOCUMENT_ENVELOPE_RCPT_LINK),
                        PackageRecipient = recipientSelector.Invoke(r.DOCUMENT_PKG_RCPT_LINK.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = recipientLinkSelector.Invoke(r.DOCUMENT_PKG_RCPT_LINK),
                        EquityHolder = eqhSelector.Invoke(eqh),
                        CompanyContactQuery = eqh.COMPANY_CONTACT == null ? null : companyContactSelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                    });

            IQueryable<T> query = sortAndFilter(linkAndEnvelopes)
                        .Select(equityHolderSelector);

            return this.Materialize(query, page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetPackageLinkedAwardEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> soGrantQuerySelector = this.GetOptionGrantQuerySelector();
            Expression<Func<EMS_RS_AWARD, GrantQuery>> rsGrantQuerySelector = this.GetRSGrantQuerySelector();
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> soRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.StockOption);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> rsRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.RsAward);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> planQuerySelector = this.GetPlanQuerySelector();

            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y");


            // Get Restricted Stock links
            var rsLinks = packageRecpientLinks.OfType<DocumentPackageRecipientLinkRsAward>()
                .LeftJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided)
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.RsAward),
                    prl => prl.RSAWARDID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl, perl, EntityId = prl.RSAWARDID })
                .Union(packageRecpientLinks.OfType<DocumentPackageRecipientLinkRsAward>()
                    .FullOuterJoin(packageEnvelopeRecipientLinks
                        .Where(perl => perl.RecipientLinkType == RecipientLinkType.RsAward),
                        prl => prl.RSAWARDID,
                        perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl, perl, EntityId = perl.ENTITYLINKID }))
                .Join(this.context.EMS_RS_AWARDS,
                    p => p.EntityId,
                    rs => rs.RSAWARDID,
                    (p, rs) => new
                    {
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = rsRecipientLinkSelector.Invoke(p.prl),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        AwardQuery = rsGrantQuerySelector.Invoke(rs),
                        PlanQuery = planQuerySelector.Invoke(rs.BS__EMS_STOCK_OPTION_PLAN),
                        EMS_EQUITYHOLDER = rs.EMS_EQUITYHOLDER,
                    });

            // Get StockOption links
            var soLinks = packageRecpientLinks.OfType<DocumentPackageRecipientLinkStockOption>()
                .LeftJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided)
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.StockOption),
                    prl => prl.GRANTID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl, perl, EntityId = prl.GRANTID })
                .Union(packageRecpientLinks.OfType<DocumentPackageRecipientLinkStockOption>()
                    .FullOuterJoin(packageEnvelopeRecipientLinks
                            .Where(perl => perl.RecipientLinkType == RecipientLinkType.StockOption),
                        prl => prl.GRANTID,
                        perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl, perl, EntityId = perl.ENTITYLINKID }))
                .Join(this.context.BS__EMS_OPTION_GRANTS,
                    p => p.EntityId,
                    rs => rs.GRANTID,
                    (p, so) => new
                    {
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = soRecipientLinkSelector.Invoke(p.prl),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        AwardQuery = soGrantQuerySelector.Invoke(so),
                        PlanQuery = planQuerySelector.Invoke(so.BS__EMS_STOCK_OPTION_PLAN),
                        EMS_EQUITYHOLDER = so.EMS_EQUITYHOLDER,
                    });

            IQueryable<LinkedAwardRecipientEnvelopeQuery> query = rsLinks.Concat(soLinks)
                .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                     r => r.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                     eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                     (e, eqh) => new LinkedAwardRecipientEnvelopeQuery()
                     {
                         GrantQuery = e.AwardQuery,
                         PackageEnvelope = e.PackageEnvelope,
                         PackageEnvelopeRecipient = e.PackageEnvelopeRecipient,
                         PackageEnvelopeRecipientLink = e.PackageEnvelopeRecipientLink,
                         PackageRecipient = e.PackageRecipient,
                         PackageRecipientLink = e.PackageRecipientLink,
                         EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                         CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                         PlanQuery = e.PlanQuery
                     });

            query = sortAndFilter(query);
            return this.Materialize(query.Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetPackageLinkedPlanEnvelopesOld<T>(int companyId, int packageId,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> soGrantQuerySelector = this.GetOptionGrantQuerySelector();
            Expression<Func<EMS_RS_AWARD, GrantQuery>> rsGrantQuerySelector = this.GetRSGrantQuerySelector();
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> planQuerySelector = this.GetPlanQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> soRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.StockOption);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> rsRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.RsAward);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();

            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .OfType<DocumentPackageRecipientLinkPlan>();

            // Get Restricted Stock links
            var rsLinks = packageRecpientLinks.SelectMany(prl => prl.BS__EMS_STOCK_OPTION_PLAN.EMS_RS_AWARD.Select(rs => new { prl, rs }))
                .LeftJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided)
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.RsAward),
                    prl => prl.rs.RSAWARDID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = prl.rs.RSAWARDID })
                .Union(packageRecpientLinks.SelectMany(prl => prl.BS__EMS_STOCK_OPTION_PLAN.EMS_RS_AWARD.Select(rs => new { prl, rs }))
                    .FullOuterJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.RsAward),
                        prl => prl.rs.RSAWARDID,
                        perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = perl.ENTITYLINKID }))
                .Join(this.context.EMS_RS_AWARDS,
                    p => p.EntityId,
                    rs => rs.RSAWARDID,
                    (p, rs) => new
                    {
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = rsRecipientLinkSelector.Invoke(p.prl),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        AwardQuery = rsGrantQuerySelector.Invoke(rs),
                        EMS_EQUITYHOLDER = rs.EMS_EQUITYHOLDER,
                        PlanQuery = planQuerySelector.Invoke(rs.BS__EMS_STOCK_OPTION_PLAN)
                    });

            // Get StockOption links
            var soLinks = packageRecpientLinks.SelectMany(prl => prl.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_OPTION_GRANT.Select(so => new { prl, so }))
                .LeftJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided)
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.StockOption),
                    prl => prl.so.GRANTID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = prl.so.GRANTID })
                .Union(packageRecpientLinks.SelectMany(prl => prl.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_OPTION_GRANT.Select(so => new { prl, so }))
                    .FullOuterJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.StockOption),
                        prl => prl.so.GRANTID,
                        perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = perl.ENTITYLINKID }))
                .Join(this.context.BS__EMS_OPTION_GRANTS,
                    p => p.EntityId,
                    so => so.GRANTID,
                    (p, so) => new
                    {
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = soRecipientLinkSelector.Invoke(p.prl),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        AwardQuery = soGrantQuerySelector.Invoke(so),
                        EMS_EQUITYHOLDER = so.EMS_EQUITYHOLDER,
                        PlanQuery = planQuerySelector.Invoke(so.BS__EMS_STOCK_OPTION_PLAN)
                    });

            IQueryable<LinkedPlanRecipientEnvelopeQuery> query = rsLinks.Concat(soLinks)
                .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                     r => r.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                     eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                     (e, eqh) => new LinkedPlanRecipientEnvelopeQuery()
                     {
                         GrantQuery = e.AwardQuery,
                         PackageEnvelope = e.PackageEnvelope,
                         PackageEnvelopeRecipient = e.PackageEnvelopeRecipient,
                         PackageEnvelopeRecipientLink = e.PackageEnvelopeRecipientLink,
                         PackageRecipient = e.PackageRecipient,
                         PackageRecipientLink = e.PackageRecipientLink,
                         EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                         CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                         PlanQuery = e.PlanQuery,
                     });

            query = sortAndFilter(query);
            return this.Materialize(query.Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetPackageLinkedGrantPackageCodeEnvelopesOld<T>(int companyId, int packageId,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> soGrantQuerySelector = this.GetOptionGrantQuerySelector();
            Expression<Func<EMS_RS_AWARD, GrantQuery>> rsGrantQuerySelector = this.GetRSGrantQuerySelector();
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> soRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.StockOption);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> rsRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.RsAward);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> planQuerySelector = this.GetPlanQuerySelector();

            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y");

            var packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .OfType<DocumentPackageRecipientLinkGrantPackageCode>();

            var rsGrants = packageRecpientLinks.Join(this.context.EMS_RS_AWARDS,
                    prl => prl.BS__LOOKUP_VALUE_GrantPackageCode.LOOKUPID,
                    rs => (decimal)rs.GRANTPACKAGECODEID,
                    (prl, rs) => new { prl, rs });

            var soGrants = packageRecpientLinks.Join(this.context.BS__EMS_OPTION_GRANTS,
                    prl => prl.BS__LOOKUP_VALUE_GrantPackageCode.LOOKUPID,
                    so => (decimal)so.GRANTPACKAGECODEID,
                    (prl, so) => new { prl, so });

            // Get Restricted Stock links
            var rsLinks = rsGrants
                .LeftJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided)
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.RsAward),
                    prl => prl.rs.RSAWARDID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = prl.rs.RSAWARDID })
                .Union(rsGrants
                    .FullOuterJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.RsAward),
                        prl => prl.rs.RSAWARDID,
                        perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = perl.ENTITYLINKID }))
                .Join(this.context.EMS_RS_AWARDS,
                    p => p.EntityId,
                    rs => rs.RSAWARDID,
                    (p, rs) => new
                    {
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = rsRecipientLinkSelector.Invoke(p.prl),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        AwardQuery = rsGrantQuerySelector.Invoke(rs),
                        PlanQuery = planQuerySelector.Invoke(rs.BS__EMS_STOCK_OPTION_PLAN),
                        EMS_EQUITYHOLDER = rs.EMS_EQUITYHOLDER,
                    });

            // Get StockOption links
            var soLinks = soGrants
                .LeftJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided)
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.StockOption),
                    prl => prl.so.GRANTID,
                    perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = prl.so.GRANTID })
                .Union(soGrants
                    .FullOuterJoin(packageEnvelopeRecipientLinks
                    .Where(perl => perl.RecipientLinkType == RecipientLinkType.StockOption),
                        prl => prl.so.GRANTID,
                        perl => perl.ENTITYLINKID,
                    (prl, perl) => new { prl.prl, perl, EntityId = perl.ENTITYLINKID }))
                .Join(this.context.BS__EMS_OPTION_GRANTS,
                    p => p.EntityId,
                    so => so.GRANTID,
                    (p, so) => new
                    {
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = soRecipientLinkSelector.Invoke(p.prl),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        AwardQuery = soGrantQuerySelector.Invoke(so),
                        PlanQuery = planQuerySelector.Invoke(so.BS__EMS_STOCK_OPTION_PLAN),
                        EMS_EQUITYHOLDER = so.EMS_EQUITYHOLDER,
                    });

            IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery> query = rsLinks.Concat(soLinks)
                .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                     r => r.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                     eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                     (e, eqh) => new LinkedGrantPackageCodeRecipientEnvelopeQuery()
                     {
                         GrantQuery = e.AwardQuery,
                         PackageEnvelope = e.PackageEnvelope,
                         PackageEnvelopeRecipient = e.PackageEnvelopeRecipient,
                         PackageEnvelopeRecipientLink = e.PackageEnvelopeRecipientLink,
                         PackageRecipient = e.PackageRecipient,
                         PackageRecipientLink = e.PackageRecipientLink,
                         EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                         CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                         PlanQuery = e.PlanQuery,
                     });

            return this.Materialize(sortAndFilter(query).Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetPackageLinkedDistributionGroupEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, T>> selector,
            Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> ccSelector = this.GetCompanyContactQuerySelector();
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> eqhSelector = this.GetEquityHolderQuerySelector();

            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> recipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.CompanyContact);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();

            IQueryable<DOCUMENT_ENVELOPE_RCPT_LINK> packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENTPACKAGEID == packageId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                            .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                            .Where(erl => erl.RecipientLinkType == RecipientLinkType.CompanyContact);

            var packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .OfType<DocumentPackageRecipientLinkDistributionGroup>()
                .Join(this.context.COMPANY_CONTACT_DISTGROUP,
                    prl => prl.DISTRIBUTIONGROUPLOOKUPID,
                    dg => dg.DISTGROUPLOOKUPVALUEID,
                    (prl, dg) => new { prl, dg.CompanyContact });

            var query = packageRecpientLinks
                  .LeftJoin(packageEnvelopeRecipientLinks.Where(perl => perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                      prl => prl.CompanyContact.ID,
                      perl => perl.ENTITYLINKID,
                      (prl, perl) => new { prl.prl, perl, EntityId = prl.CompanyContact.ID })
                  .Union(packageRecpientLinks.FullOuterJoin(packageEnvelopeRecipientLinks,
                      prl => prl.CompanyContact.ID,
                      perl => perl.ENTITYLINKID,
                      (prl, perl) => new { prl.prl, perl, EntityId = perl.ENTITYLINKID }))
                  .Join(this.context.COMPANY_CONTACT,
                      p => p.EntityId,
                      cc => cc.ID,
                      (p, cc) => new { p.prl, p.perl, cc })
                  .LeftJoin(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                    p => p.cc.EquityHolder,
                    eqh => eqh.EMS_EQUITYHOLDER,
                    (p, eqh) => new LinkedDistributionGroupEnvelopeRecipientQuery()
                    {
                        CompanyContactQuery = ccSelector.Invoke(p.cc, eqh),
                        EquityHolder = eqh == null ? null : eqhSelector.Invoke(eqh),
                        PackageEnvelope = envelopeSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(p.perl.DOCUMENT_ENVELOPE_RECIPIENT, p.perl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(p.perl),
                        PackageRecipient = recipientSelector.Invoke(p.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = recipientLinkSelector.Invoke(p.prl)
                    });
            query = sortAndFilter(query);

            return this.Materialize(query.Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetExerciseAcceptancePackageLinkedPlanEnvelopesOld<T>(int companyId,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize,
            int packageId = 0)
        {
            Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> soGrantQuerySelector = this.GetOptionGrantQuerySelector();
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> planQuerySelector = this.GetPlanQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> soRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.StockOption);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> rsRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.RsAward);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, TransactionQuery>> exerciseSelector = this.GetStockOptionExerciseTransactionQuerySelector();

            // ENTITYLINKID == an exercise id
            var packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .Where(erl => packageId > 0 ? erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId : true)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement)
                .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES,
                    erl => erl.ENTITYLINKID,
                    e => e.EXERCISEID,
                    (erl, e) => new { erl, e });

            var packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .Where(prl => packageId > 0 ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId : true)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement)
                .OfType<DocumentPackageRecipientLinkPlan>()
                .SelectMany(p => p.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_OPTION_GRANT
                    .SelectMany(g => g.BS__EMS_STOCK_OPTION_EXERCISE
                        .Select(e => new { link = p, exercise = e })));

            IQueryable<LinkedTransactionRecipientEnvelopeQuery> query = packageRecpientLinks.LeftJoin(packageEnvelopeRecipientLinks.Where(e => e.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                             p => p.exercise,
                             e => e.e,
                             (p, e) => new { p.link, e.erl, exercise = p.exercise })
                        .Union(packageRecpientLinks.FullOuterJoin(packageEnvelopeRecipientLinks,
                            p => p.exercise,
                            e => e.e,
                            (p, e) => new { p.link, e.erl, exercise = e.e }))
                        .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                            e => e.exercise.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                            eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                            (e, eqh) => new LinkedTransactionRecipientEnvelopeQuery()
                            {
                                GrantQuery = soGrantQuerySelector.Invoke(e.exercise.BS__EMS_OPTION_GRANT),
                                PackageEnvelope = envelopeSelector.Invoke(e.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                                PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(e.erl.DOCUMENT_ENVELOPE_RECIPIENT, e.erl),
                                PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(e.erl),
                                PackageRecipient = recipientSelector.Invoke(e.link.DocumentPackageRecipentDynamic),
                                PackageRecipientLink = soRecipientLinkSelector.Invoke(e.link),
                                EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                                CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                                PlanQuery = planQuerySelector.Invoke(e.exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN),
                                TransactionQuery = exerciseSelector.Invoke(e.exercise),
                            });

            query = sortAndFilter(query);
            return this.Materialize(query.Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld<T>(int companyId,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize,
            int packageId = 0)
        {
            Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> soGrantQuerySelector = this.GetOptionGrantQuerySelector();
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> planQuerySelector = this.GetPlanQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> soRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.StockOption);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> rsRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.RsAward);
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, TransactionQuery>> exerciseSelector = this.GetStockOptionExerciseTransactionQuerySelector();

            // ENTITYLINKID == an exercise id
            var packageEnvelopeRecipientLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .Where(erl => packageId > 0 ? erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId : true)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement)
                .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES,
                    erl => erl.ENTITYLINKID,
                    e => e.EXERCISEID,
                    (erl, e) => new { erl, e });

            var packageRecpientLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .Where(prl => packageId > 0 ? prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId : true)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is DocumentPackageExerciseAgreement)
                .OfType<DocumentPackageRecipientLinkGrantPackageCode>()
                .Join(this.context.BS__EMS_STOCK_OPTION_EXERCISES,
                    prl => prl.GRANTPACKAGECODEID,
                    e => e.BS__EMS_OPTION_GRANT.GRANTPACKAGECODEID,
                    (prl, e) => new { link = prl, exercise = e });

            IQueryable<LinkedTransactionRecipientEnvelopeQuery> query = packageRecpientLinks.LeftJoin(packageEnvelopeRecipientLinks.Where(e => e.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                             p => p.exercise,
                             e => e.e,
                             (p, e) => new { p.link, e.erl, exercise = p.exercise })
                        .Union(packageRecpientLinks.FullOuterJoin(packageEnvelopeRecipientLinks,
                            p => p.exercise,
                            e => e.e,
                            (p, e) => new { p.link, e.erl, exercise = e.e }))
                        .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                            e => e.exercise.BS__EMS_OPTION_GRANT.EQUITYHOLDERID,
                            eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                            (e, eqh) => new LinkedTransactionRecipientEnvelopeQuery()
                            {
                                GrantQuery = soGrantQuerySelector.Invoke(e.exercise.BS__EMS_OPTION_GRANT),
                                PackageEnvelope = envelopeSelector.Invoke(e.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                                PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(e.erl.DOCUMENT_ENVELOPE_RECIPIENT, e.erl),
                                PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(e.erl),
                                PackageRecipient = recipientSelector.Invoke(e.link.DocumentPackageRecipentDynamic),
                                PackageRecipientLink = soRecipientLinkSelector.Invoke(e.link),
                                EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                                CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                                TransactionQuery = exerciseSelector.Invoke(e.exercise),
                                PlanQuery = planQuerySelector.Invoke(e.exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN),
                            });

            query = sortAndFilter(query);
            return this.Materialize(query.Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetPackageLinkedTransactionEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, TransactionQuery>> exerciseSelector = this.GetStockOptionExerciseTransactionQuerySelector();
            Expression<Func<EMS_RS_TAXABLE_EVENT, TransactionQuery>> rsEventSelector = this.GetRsTaxableEventTransactionQuerySelector();
            Expression<Func<EMS_STOCK_REPURCHASE, TransactionQuery>> stockRepurchaseSelector = this.GetStockRepurchaseTransactionQuerySelector();
            Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> soGrantQuerySelector = this.GetOptionGrantQuerySelector();
            Expression<Func<EMS_RS_AWARD, GrantQuery>> rsGrantQuerySelector = this.GetRSGrantQuerySelector();
            Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> planQuerySelector = this.GetPlanQuerySelector();
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> exerRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.Exercise);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> rsRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.RsEvent);
            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> piuRecipientLinkSelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.PIURepurchase);

            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();

            IQueryable<DOCUMENT_PACKAGE> packageQuery = this.context.DOCUMENT_PACKAGES
                       .AsNoTracking()
                       .AsExpandable()
                       .Where(p => p.COMPANYID == companyId)
                       .Where(p => p.DOCUMENTPACKAGEID == packageId)
                       .Where(p => p.ISDELETED != "Y");

            var exerciseEnvelopes = GetSubQuery(r => r.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkExercise>().AsQueryable(),
                RecipientLinkType.Exercise,
                this.context.BS__EMS_STOCK_OPTION_EXERCISES.AsQueryable(),
                l => l.EXERCISEID,
                e => e.EXERCISEID,
                (prl, erl, exer) => new { prl = prl as DOCUMENT_PKG_RCPT_LINK, erl, exercise = exer, rsEvent = (EMS_RS_TAXABLE_EVENT)null, piuRepurchase = (EMS_STOCK_REPURCHASE)null });

            var rsEventEnvelopes = GetSubQuery(r => r.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkRsEvent>().AsQueryable(),
                RecipientLinkType.RsEvent,
                this.context.EMS_RS_TAXABLE_EVENTS.AsQueryable(),
                l => l.RSTAXABLEEVENTID,
                e => e.RSTAXABLEEVENTID,
                (prl, erl, rsEvent) => new { prl = prl as DOCUMENT_PKG_RCPT_LINK, erl, exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null, rsEvent = rsEvent, piuRepurchase = (EMS_STOCK_REPURCHASE)null });

            var piuRepurchaseEnvelopes = GetSubQuery(r => r.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkPIURepurchase>().AsQueryable(),
                RecipientLinkType.PIURepurchase,
                this.context.EMS_STOCK_REPURCHASES.AsQueryable(),
                l => l.STOCKREPURCHASEID,
                e => e.ID,
                (prl, erl, piuRepurchase) => new { prl = prl as DOCUMENT_PKG_RCPT_LINK, erl, exercise = (BS__EMS_STOCK_OPTION_EXERCISE)null, rsEvent = (EMS_RS_TAXABLE_EVENT)null, piuRepurchase = piuRepurchase });

            IQueryable<LinkedTransactionRecipientEnvelopeQuery> query = exerciseEnvelopes.Concat(rsEventEnvelopes).Concat(piuRepurchaseEnvelopes)
                .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                    x => x.exercise.BS__EMS_OPTION_GRANT.EQUITYHOLDERID ?? x.rsEvent.EMS_RS_AWARD.EQUITYHOLDERID ?? x.piuRepurchase.EMS_RS_AWARD.EQUITYHOLDERID,
                    eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    (x, eqh) => new LinkedTransactionRecipientEnvelopeQuery()
                    {
                        CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                        EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                        PackageEnvelope = envelopeSelector.Invoke(x.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                        PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(x.erl.DOCUMENT_ENVELOPE_RECIPIENT, x.erl),
                        PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(x.erl),
                        PackageRecipient = recipientSelector.Invoke(x.prl.DocumentPackageRecipentDynamic),
                        PackageRecipientLink = x.rsEvent != null ? rsRecipientLinkSelector.Invoke(x.prl) :
                            x.exercise != null ? exerRecipientLinkSelector.Invoke(x.prl) :
                            x.piuRepurchase != null ? piuRecipientLinkSelector.Invoke(x.prl) :
                            null,
                        TransactionQuery = x.rsEvent != null ? rsEventSelector.Invoke(x.rsEvent) :
                            x.exercise != null ? exerciseSelector.Invoke(x.exercise) :
                            x.piuRepurchase != null ? stockRepurchaseSelector.Invoke(x.piuRepurchase) :
                            null,
                        GrantQuery = x.rsEvent != null ? rsGrantQuerySelector.Invoke(x.rsEvent.EMS_RS_AWARD) :
                            x.exercise != null ? soGrantQuerySelector.Invoke(x.exercise.BS__EMS_OPTION_GRANT) :
                            x.piuRepurchase != null ? rsGrantQuerySelector.Invoke(x.piuRepurchase.EMS_RS_AWARD) :
                            null,
                        PlanQuery = x.rsEvent != null ? planQuerySelector.Invoke(x.rsEvent.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN) :
                            x.exercise != null ? planQuerySelector.Invoke(x.exercise.BS__EMS_OPTION_GRANT.BS__EMS_STOCK_OPTION_PLAN) :
                            x.piuRepurchase != null ? planQuerySelector.Invoke(x.piuRepurchase.EMS_RS_AWARD.BS__EMS_STOCK_OPTION_PLAN) :
                            null,
                    })
                .AsExpandable();
            query = sortAndFilter(query);

            return this.Materialize(query.Select(selector), page, pageSize);

            IQueryable<TOut> GetSubQuery<TLink, TEntity, TOut>(Func<DocumentPackageRecipientDynamic, IQueryable<TLink>> _,
                RecipientLinkType recipientLinkType,
                IQueryable<TEntity> entities,
                Expression<Func<TLink, decimal>> linkKeySelector,
                Expression<Func<TEntity, decimal>> entityKeySelector,
                Expression<Func<TLink, DOCUMENT_ENVELOPE_RCPT_LINK, TEntity, TOut>> querySelector)
                where TLink : DOCUMENT_PKG_RCPT_LINK
            {
                return packageQuery
                         .SelectMany(p => p.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>()
                             .SelectMany(r => r.DOCUMENT_PKG_RCPT_LINKS.AsQueryable().OfType<TLink>()
                                 .GroupJoin(p.DOCUMENT_ENVELOPES.Where(e => e.EnvelopeStatus != EnvelopeStatus.Voided)
                                     .Join(this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.Where(erl => erl.RecipientLinkType == recipientLinkType)
                                             .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic),
                                         e => e.DOCUMENTENVELOPEID,
                                         erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPEID,
                                         (e, erl) => erl),
                                     linkKeySelector,
                                     erl => erl.ENTITYLINKID,
                                     (prl, erl) => new
                                     {
                                         prl,
                                         erl = erl.FirstOrDefault(),
                                         EntityId = linkKeySelector.Invoke(prl)
                                     })
                                 .Union(r.DOCUMENT_PKG_RCPT_LINKS.AsQueryable().OfType<TLink>()
                                      .GroupJoin(p.DOCUMENT_ENVELOPES.AsQueryable()
                                         .Join(this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.Where(erl => erl.RecipientLinkType == recipientLinkType)
                                                 .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic),
                                             e => e.DOCUMENTENVELOPEID,
                                             erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPEID,
                                             (e, erl) => erl),
                                          linkKeySelector,
                                          erl => erl.ENTITYLINKID,
                                          (prl, erl) => new
                                          {
                                              prl,
                                              erl = erl.FirstOrDefault()
                                          })
                                      .Select(x => new { x.prl, x.erl, EntityId = x.erl.ENTITYLINKID })
                                      .Union(p.DOCUMENT_ENVELOPES.AsQueryable()
                                         .Join(this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.Where(erl => erl.RecipientLinkType == recipientLinkType)
                                                 .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.Dynamic),
                                             e => e.DOCUMENTENVELOPEID,
                                             erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENTENVELOPEID,
                                             (e, erl) => erl)
                                         .GroupJoin(r.DOCUMENT_PKG_RCPT_LINKS.AsQueryable().OfType<TLink>(),
                                              erl => erl.ENTITYLINKID,
                                              linkKeySelector,
                                              (erl, prl) => new { prl = prl.FirstOrDefault(), erl, EntityId = erl.ENTITYLINKID }))
                                 )
                         ))
                         .Join(entities,
                              x => x.EntityId,
                              entityKeySelector,
                              (x, entity) => querySelector.Invoke(x.prl, x.erl, entity));
            }
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize)
        {
            Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, SeedCapitalIssuanceQuery>> seedCapitalIssuanceQuery = this.GetSeedCapitalIssuanceQuerySelector();

            Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> packageRecipientLinkQuerySelector = this.GetPackageRecipientLinkSelector(RecipientLinkType.SeedCapitalIssue);
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> equityHolderQuerySelector = this.GetEquityHolderQuerySelector();
            Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> companyContactQuerySelector = this.GetCompanyContactQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> recipientSelector = this.GetPackageRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> envelopeRecipientLinkSelector = this.GetEnvelopeRecipientLinkSelector();

            var envelopeLinks = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS
                .AsNoTracking()
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(erl => erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .Where(erl => erl.RecipientLinkType == RecipientLinkType.SeedCapitalIssue)
                .Join(this.context.EMS_SEEDCAPITAL_SEC_ISSUE,
                    erl => erl.ENTITYLINKID,
                    si => si.ID,
                    (erl, si) => new { erl, si });
            ;

            var packageLinks = this.context.DOCUMENT_PKG_RCPT_LINKS
                .AsNoTracking()
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID == packageId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(prl => prl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y")
                .OfType<DocumentPackageRecipientLinkGrantPackageCode>()
                .Join(this.context.EMS_SEEDCAPITAL_SEC_ISSUE,
                    prl => prl.GRANTPACKAGECODEID,
                    si => si.GRANTPKGCODE.Value,
                    (prl, si) => new { prl, si })
                ;

            var envelopes = packageLinks.LeftJoin(envelopeLinks.Where(x => x.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus != EnvelopeStatus.Voided),
                prl => prl.si.ID,
                erl => erl.si.ID,
                (prl, erl) => new { prl.prl, prl.si, erl.erl })
            .Union(
                envelopeLinks.LeftJoin(packageLinks,
                    erl => erl.si.ID,
                    prl => prl.si.ID,
                    (erl, prl) => new { prl.prl, erl.si, erl.erl })
                )
            .AsExpandable()
            .Join(_equityHolderQueryFactory.GetEquityHolderDataContainers(companyId),
                x => x.si.EQUITYHOLDERID,
                eqh => eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                (x, eqh) => new LinkedSeedCapitalIssueRecipientEnvelopeQuery()
                {
                    CompanyContactQuery = companyContactQuerySelector.Invoke(eqh.COMPANY_CONTACT, eqh),
                    EquityHolder = equityHolderQuerySelector.Invoke(eqh),
                    PackageEnvelope = envelopeSelector.Invoke(x.erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE),
                    PackageEnvelopeRecipient = envelopeRecipientSelector.Invoke(x.erl.DOCUMENT_ENVELOPE_RECIPIENT, x.erl),
                    PackageEnvelopeRecipientLink = envelopeRecipientLinkSelector.Invoke(x.erl),
                    PackageRecipient = recipientSelector.Invoke(x.prl.DocumentPackageRecipentDynamic),
                    PackageRecipientLink = packageRecipientLinkQuerySelector.Invoke(x.prl),
                    SeedCapitalIssuanceQuery = seedCapitalIssuanceQuery.Invoke(x.si)
                });

            IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery> query = sortAndFilter(envelopes);

            return this.Materialize(query.Select(selector), page, pageSize);
        }

        [Transaction]
        [Obsolete("This method has been replaced with more performant and maintainable method.")]
        public (int filterCount, List<T> envelopes) GetLinkedNoneEnvelopesOld<T>(int companyId, int packageId,
            Expression<Func<LinkedPackageRecipientQuery, T>> selector,
            Func<IQueryable<LinkedPackageRecipientQuery>, IQueryable<LinkedPackageRecipientQuery>> sortAndFilter)
        {
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeSelector = this.GetDocumentEnvelopeQuerySelector();

            IQueryable<DOCUMENT_PACKAGE> query1 = this.context.DOCUMENT_PACKAGES
                .Where(x => x.COMPANYID == companyId && x.DOCUMENTPACKAGEID == packageId)
                .Where(x => x.DOCUMENT_PACKAGE_RECIPIENTS.Any(dpr => !(dpr is DocumentPackageRecipientDynamic)));

            IQueryable<LinkedPackageRecipientQuery> query2 = query1
                .LeftJoin(this.context.DOCUMENT_ENVELOPES.Where(e => e.EnvelopeStatus != EnvelopeStatus.Voided),
                    x => x,
                    x => x.DOCUMENT_PACKAGE,
                    (x1, x2) => new { Package = x1, Envelope = x2 })
                .Union(this.context.DOCUMENT_ENVELOPES.Where(e => e.EnvelopeStatus == EnvelopeStatus.Voided)
                    .Join(query1,
                        x => x.DOCUMENT_PACKAGE,
                        x => x,
                        (x1, x2) => new { Package = x2, Envelope = x1 })
                )
                .Select(x => new LinkedPackageRecipientQuery()
                {
                    PackageEnvelope = envelopeSelector.Invoke(x.Envelope)
                });

            IQueryable<T> query = sortAndFilter(query2).Select(selector);

            return this.Materialize(query, 1, int.MaxValue);
        }

        [Transaction]
        public T GetEnvelopeDetails<T>(int companyId, int envelopeId,
            Expression<Func<DocumentPackageQuery, PackageEnvelopeQuery, IQueryable<PackageEnvelopeEventQuery>, IQueryable<PackageEnvelopeRecipientQuery>, string, int, string, T>> selector)
        {
            Expression<Func<DOCUMENT_PACKAGE, PackageType>> packageTypeSelector = _documentManagementDal.PackageTypeSelector();
            Expression<Func<DOCUMENT_PACKAGE, PackageType, DocumentPackageQuery>> packageQuerySelector = this.GetDocumentPackageQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> envelopeQuerySelector = this.GetDocumentEnvelopeQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_EVENT, DOCUMENT_ENVELOPE_MESSAGE, PackageEnvelopeEventQuery>> envelopeEventQuerySelector = this.GetEnvelopeEventQuerySelector();
            Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> envelopeRecipientSelector = this.GetEnvelopeRecipientSelector();
            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeSelector = _grantDal.RsAwardAwardTypeSelector();
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeSelector = _grantDal.StockOptionAwardTypeSelector();

            T data = this.context.DOCUMENT_ENVELOPES
                .Where(e => e.DOCUMENTENVELOPEID == envelopeId)
                .Where(e => e.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .AsExpandable()
                .Select(e => new
                {
                    Package = packageQuerySelector.Invoke(e.DOCUMENT_PACKAGE, packageTypeSelector.Invoke(e.DOCUMENT_PACKAGE)),
                    Envelope = envelopeQuerySelector.Invoke(e),
                    Events = (from ee in this.context.DOCUMENT_ENVELOPE_EVENTS
                              join m in this.context.DOCUMENT_ENVELOPE_MESSAGES on ee.EnvelopeMessageType equals m.EnvelopeMessageType into mGroup
                              from m in mGroup.DefaultIfEmpty()
                              where ee.DOCUMENTENVELOPEID == e.DOCUMENTENVELOPEID
                              select new { ee, m })
                             .AsQueryable()
                             .Select(ee => envelopeEventQuerySelector.Invoke(ee.ee, ee.m)),
                    Recipients = e.DOCUMENT_ENVELOPE_RECIPIENTS.AsQueryable()
                        .Join(this.context.DOCUMENT_ENVELOPE_RCPT_LINKS,
                            er => er.DOCUMENTENVELOPERECIPIENTID,
                            erl => erl.DOCUMENTENVELOPERECIPIENTID,
                            envelopeRecipientSelector),
                    // Need to find a better pattern here. Don't want to expose all the linked objects as that breaks the separation of concerns,
                    // but this is business logic in repo layer.
                    Code = (from er in e.DOCUMENT_ENVELOPE_RECIPIENTS
                            join erl in this.context.DOCUMENT_ENVELOPE_RCPT_LINKS on er.DOCUMENTENVELOPERECIPIENTID equals erl.DOCUMENTENVELOPERECIPIENTID

                            join cc in this.context.COMPANY_CONTACT on erl.ENTITYLINKID equals cc.ID into ccGroup
                            from cc in ccGroup.DefaultIfEmpty()

                            join eqh in this.context.EMS_EQUITYHOLDERS on erl.ENTITYLINKID equals eqh.EQUITYHOLDERID into eqhGroup
                            from eqh in eqhGroup.DefaultIfEmpty()

                            join so in this.context.BS__EMS_OPTION_GRANTS on erl.ENTITYLINKID equals so.GRANTID into soGroup
                            from so in soGroup.DefaultIfEmpty()

                            join rsa in this.context.EMS_RS_AWARDS on erl.ENTITYLINKID equals rsa.RSAWARDID into rsaGroup
                            from rsa in rsaGroup.DefaultIfEmpty()

                            join ex in this.context.BS__EMS_STOCK_OPTION_EXERCISES on erl.ENTITYLINKID equals ex.EXERCISEID into exGroup
                            from ex in exGroup.DefaultIfEmpty()

                            join si in this.context.BS__EMS_SECURITY_ISSUES on erl.ENTITYLINKID equals si.SECURITYISSUEID into siGroup
                            from si in siGroup.DefaultIfEmpty()

                            join sci in this.context.EMS_SEEDCAPITAL_SEC_ISSUE on erl.ENTITYLINKID equals sci.ID into sciGroup
                            from sci in sciGroup.DefaultIfEmpty()

                            join te in this.context.EMS_RS_TAXABLE_EVENTS on erl.ENTITYLINKID equals te.RSTAXABLEEVENTID into rseGroup
                            from te in rseGroup.DefaultIfEmpty()

                            join sr in this.context.EMS_STOCK_REPURCHASES on erl.ENTITYLINKID equals sr.ID into srGroup
                            from sr in srGroup.DefaultIfEmpty()

                            where er.RecipientType == RecipientType.Dynamic && erl.RecipientLinkType != RecipientLinkType.Beneficiary
                            select erl.RecipientLinkType == RecipientLinkType.CompanyContact ? OracleFunctions.F_CONCAT(OracleFunctions.F_CONCAT(er.LASTNAME, ", "), er.FIRSTNAME) :
                             erl.RecipientLinkType == RecipientLinkType.EquityHolder ? OracleFunctions.F_CONCAT(OracleFunctions.F_CONCAT(eqh.FIRSTNAME, " "), eqh.LASTNAME) :
                             erl.RecipientLinkType == RecipientLinkType.StockOption ? so.GRANTNUMBER :
                             erl.RecipientLinkType == RecipientLinkType.RsAward ? rsa.AWARDNUMBER :
                             erl.RecipientLinkType == RecipientLinkType.Exercise ? OracleFunctions.F_TO_CHAR((int)ex.TRANSACTIONREFERENCEID, null) :
                             erl.RecipientLinkType == RecipientLinkType.SecurityIssue ? OracleFunctions.F_TO_CHAR((int)si.CERTIFICATENUMBER, null) :
                             erl.RecipientLinkType == RecipientLinkType.SeedCapitalIssue ? sci.DEBTIDNUMBER :
                             erl.RecipientLinkType == RecipientLinkType.RsEvent ? OracleFunctions.F_TO_CHAR((int)te.TRANSACTIONREFERENCEID, null) :
                             erl.RecipientLinkType == RecipientLinkType.PIURepurchase ? OracleFunctions.F_TO_CHAR((int)sr.ID, null) :
                             null
                            ).FirstOrDefault(),
                    AwardTypeCode = (from er in e.DOCUMENT_ENVELOPE_RECIPIENTS
                                     join erl in this.context.DOCUMENT_ENVELOPE_RCPT_LINKS on er.DOCUMENTENVELOPERECIPIENTID equals erl.DOCUMENTENVELOPERECIPIENTID

                                     join so in this.context.BS__EMS_OPTION_GRANTS on erl.ENTITYLINKID equals so.GRANTID into soGroup
                                     from so in soGroup.DefaultIfEmpty()

                                     join rsa in this.context.EMS_RS_AWARDS on erl.ENTITYLINKID equals rsa.RSAWARDID into rsaGroup
                                     from rsa in rsaGroup.DefaultIfEmpty()

                                     where er.RecipientType == RecipientType.Dynamic && erl.RecipientLinkType != RecipientLinkType.Beneficiary
                                     select
                                      erl.RecipientLinkType == RecipientLinkType.StockOption ? soAwardTypeSelector.Invoke(so) :
                                      erl.RecipientLinkType == RecipientLinkType.RsAward ? rsAwardTypeSelector.Invoke(rsa) : null
                            ).FirstOrDefault(),
                    Id = (int)e.DOCUMENTENVELOPEID
                })
                .Select(e => selector.Invoke(e.Package, e.Envelope, e.Events, e.Recipients, e.Code, e.Id, e.AwardTypeCode))
                .Single();

            return data;
        }

        [Transaction]
        public List<T> GetCompanyDocuments<T>(int companyId, List<int> documentIds, Expression<Func<PackageEnvelopeDocumentQuery, T>> selector)
        {
            var envelopeDocs = this.context.DOCUMENT_ENVELOPES
                .AsExpandable()
                .Where(e => e.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .SelectMany(e => e.DOCUMENT_ENVELOPE_DOCUMENTS)
                .Where(d => documentIds.Contains((int)d.SIGNEDDOCID))
                .Select(this.GetEnvelopeDocumentEnvelopeDocumentQuerySelector());

            bool f = false;
            Expression<Func<DOCUMENT_PACKAGE_DOCUMENT, DOCUMENT_ENVELOPE, PackageEnvelopeDocumentQuery>> packageDocSelector = this.GetPackageDocumentEnvelopeDocumentQuerySelector();
            var packageDocs = this.context.DOCUMENT_PACKAGE_DOCUMENTS
                .AsExpandable()
                .Where(d => d.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .Where(d => documentIds.Contains((int)d.DOCID))
                .GroupJoin(this.context.DOCUMENT_ENVELOPES.Where(e => f), d => true, d => f, (d, e) => packageDocSelector.Invoke(d, e.FirstOrDefault()));

            var query = packageDocs.Concat(envelopeDocs);

            return query.Select(selector).ToList();
        }

        [Transaction]
        public List<T> GetEnvelopeDocuments<T>(int companyId, int envelopeId, Expression<Func<PackageEnvelopeDocumentQuery, T>> selector)
        {
            return this.context.DOCUMENT_ENVELOPES
                .Where(e => e.DOCUMENTENVELOPEID == envelopeId)
                .Where(e => e.DOCUMENT_PACKAGE.COMPANYID == companyId)
                .SelectMany(e => e.DOCUMENT_ENVELOPE_DOCUMENTS)
                .OrderBy(e => e.DOCUMENTINDEX)
                .Select(this.GetEnvelopeDocumentEnvelopeDocumentQuerySelector())
                .AsExpandable()
                .Select(selector)
                .ToList();
        }

        [Transaction]
        [Obsolete]
        public Expression<Func<GrantQuery, RecipientLinkType, decimal>> GetSharesBalanceSelector(DateTime asofDate)
        {
            return (aq, link) => link == RecipientLinkType.StockOption ? OracleFunctions.F_BS__EMS_GRANT_SHARE_BALANCE(aq.Id, asofDate)
                : OracleFunctions.F_EMS_RS_SHARE_BALANCE(aq.Id, asofDate, "N", "N");
        }

        [Transaction]
        public PackageRelease CreateRelease(int companyId)
        {
            int count = this.context.DOCUMENT_PACKAGE_RELEASES
                .Where(dpr => dpr.COMPANYID == companyId)
                .Select(dpr => (int)dpr.COUNTER)
                .DefaultIfEmpty(0)
                .Max(c => c) + 1;

            var release = new DOCUMENT_PACKAGE_RELEASE()
            {
                COMPANYID = companyId,
                COUNTER = count,
                DOCUMENTPACKAGERELEASEID = this.context.GetSequence("seq_document_package_release").GetNextVal()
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

        [Transaction]
        public Envelope CreateEnvelope(int packageId, Envelope envelope, int userId)
        {
            DOCUMENT_ENVELOPE documentEnvelope = this.context.DOCUMENT_ENVELOPES.Add(new DOCUMENT_ENVELOPE()
            {
                DOCUMENTENVELOPEID = this.context.GetSequence("seq_document_envelope").GetNextVal(),
                EnvelopeStatus = envelope.Status,
                DOCUMENTPACKAGEID = packageId,
                DOCUMENTPACKAGERELEASEID = envelope.ReleaseId,
                EXTERNALID = null,
                VENDORURL = null
            });
            this.context.SaveChanges();

            return new Envelope()
            {
                Id = (int)documentEnvelope.DOCUMENTENVELOPEID,
                Status = documentEnvelope.EnvelopeStatus,
                PackageId = (int)documentEnvelope.DOCUMENTPACKAGEID,
                ReleaseId = (int)documentEnvelope.DOCUMENTPACKAGERELEASEID,
                ExternalId = documentEnvelope.EXTERNALID,
                VendorUrl = documentEnvelope.VENDORURL,
            };
        }

        [Transaction]
        public EnvelopeDocument CreateEnvelopeDocument(int companyId, int userId, int envelopeId, EnvelopeDocument envelopeDocument, Document documentData)
        {
            var newDoc = this.AddNewParticipantDocument(documentData, companyId, userId: userId, categoryId: documentData.CategoryId);

            DOCUMENT_ENVELOPE_DOCUMENT document = this.context.DOCUMENT_ENVELOPE_DOCUMENTS.Add(new DOCUMENT_ENVELOPE_DOCUMENT()
            {
                DOCID = documentData.DocId.Value,
                DOCUMENTENVELOPEDOCUMENTID = this.context.GetSequence("seq_document_envelope_document").GetNextVal(),
                DOCUMENTENVELOPEID = envelopeDocument.EnvelopeId,
                EXTERNALID = envelopeDocument.ExternalId,
                DOCUMENTINDEX = envelopeDocument.DocumentIndex,
                SIGNEDDOCID = newDoc.DocId.Value,
                CERTIFICATEDOCID = envelopeDocument.CertificateDocId
            });

            this.context.SaveChanges();
            return new EnvelopeDocument()
            {
                Id = (int)document.DOCUMENTENVELOPEDOCUMENTID,
                ExternalId = document.EXTERNALID,
                EnvelopeId = (int)document.DOCUMENTENVELOPEID,
                DocId = (int)document.DOCID,
                DocumentIndex = (int)document.DOCUMENTINDEX,
                SignedDocId = (int?)document.SIGNEDDOCID,
                CertificateDocId = (int?)document.CERTIFICATEDOCID
            };
        }

        [Transaction]
        public EnvelopeRecipient CreateEnvelopeRecipient(int envelopeId, EnvelopeRecipient recipient)
        {
            DOCUMENT_ENVELOPE_RECIPIENT envelopeRecipient = this.context.DOCUMENT_ENVELOPE_RECIPIENTS.Add(new DOCUMENT_ENVELOPE_RECIPIENT()
            {
                DOCUMENTENVELOPEID = envelopeId,
                RecipientStatus = recipient.RecipientStatus,
                DOCUMENTENVELOPERECIPIENTID = this.context.GetSequence("seq_document_envelope_rcpt").GetNextVal(),
                RecipientAuth = recipient.RecipientAuth,
                RecipientRole = recipient.RecipientRole,
                RecipientType = recipient.RecipientType,
                EMAIL = recipient.Email,
                EXTERNALID = recipient.ExternalId,
                FIRSTNAME = recipient.FirstName,
                LASTNAME = recipient.LastName,
                RECIPIENTINDEX = recipient.RecipientIndex,
                SIGNORDER = recipient.SignOrder,
                SMSPHONE = recipient.SmsPhone,
                VENDORURL = recipient.VendorUrl
            });

            if (recipient.RecipientLinkType.HasValue && recipient.PackageRecipientId.HasValue && recipient.EntityId.HasValue)
            {
                DOCUMENT_ENVELOPE_RCPT_LINK recipientLink = this.context.DOCUMENT_ENVELOPE_RCPT_LINKS.Add(new DOCUMENT_ENVELOPE_RCPT_LINK()
                {
                    DOCUMENTENVELOPERCPTLINKID = this.context.GetSequence("seq_document_envl_rcpt_link").GetNextVal(),
                    DOCUMENTPACKAGERECIPIENTID = recipient.PackageRecipientId.Value,
                    RecipientLinkType = recipient.RecipientLinkType.Value,
                    ENTITYLINKID = recipient.EntityId.Value,
                    DOCUMENT_ENVELOPE_RECIPIENT = envelopeRecipient
                });

                this.context.SaveChanges();
                return new EnvelopeRecipient()
                {
                    Id = (int)envelopeRecipient.DOCUMENTENVELOPERECIPIENTID,
                    EnvelopeId = (int)envelopeRecipient.DOCUMENTENVELOPEID,
                    RecipientStatus = envelopeRecipient.RecipientStatus,
                    RecipientAuth = envelopeRecipient.RecipientAuth,
                    RecipientRole = envelopeRecipient.RecipientRole,
                    RecipientType = envelopeRecipient.RecipientType,
                    RecipientLinkType = recipientLink.RecipientLinkType,
                    Email = envelopeRecipient.EMAIL,
                    SmsPhone = envelopeRecipient.SMSPHONE,
                    FirstName = envelopeRecipient.FIRSTNAME,
                    LastName = envelopeRecipient.LASTNAME,
                    RecipientIndex = (int)envelopeRecipient.RECIPIENTINDEX,
                    ExternalId = envelopeRecipient.EXTERNALID,
                    SignOrder = (int)envelopeRecipient.SIGNORDER,
                    EntityId = (int)recipientLink.ENTITYLINKID
                };
            }

            this.context.SaveChanges();
            return new EnvelopeRecipient()
            {
                Id = (int)envelopeRecipient.DOCUMENTENVELOPERECIPIENTID,
                EnvelopeId = (int)envelopeRecipient.DOCUMENTENVELOPEID,
                RecipientStatus = (RecipientStatus)envelopeRecipient.RecipientStatus,
                RecipientAuth = (RecipientAuth)envelopeRecipient.RecipientAuth,
                RecipientRole = (RecipientRole)envelopeRecipient.RecipientRole,
                RecipientType = (RecipientType)envelopeRecipient.RecipientType,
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

        [Transaction]
        public void UpdateEnvelope(int id, Envelope envelope)
        {
            DOCUMENT_ENVELOPE documentEnvelope = this.context.DOCUMENT_ENVELOPES.FirstOrDefault(de => de.DOCUMENTENVELOPEID == id);
            if (documentEnvelope == null)
            {
                return;
            }

            documentEnvelope.EnvelopeStatus = envelope.Status;
            documentEnvelope.EXTERNALID = envelope.ExternalId;
            documentEnvelope.VENDORURL = envelope.VendorUrl;
            this.context.SaveChanges();
        }

        [Transaction]
        public void UpdateEnvelopeRecipient(int id, EnvelopeRecipient recipient)
        {
            DOCUMENT_ENVELOPE_RECIPIENT documentRecipient = this.context.DOCUMENT_ENVELOPE_RECIPIENTS.FirstOrDefault(r => r.DOCUMENTENVELOPERECIPIENTID == id);
            if (documentRecipient == null)
            {
                return;
            }

            documentRecipient.EXTERNALID = recipient.ExternalId;
            documentRecipient.RecipientStatus = recipient.RecipientStatus;
            documentRecipient.VENDORURL = recipient.VendorUrl;
            this.context.SaveChanges();
        }

        [Transaction]
        public void UpdateSeedCapitalIssuanceStatus(decimal companyId, int entityLinkId, decimal? userId, int statusCode)
        {
            EMS_SEEDCAPITAL_SECURITY_ISSUE seedCapitalIssuance = this.context.EMS_SEEDCAPITAL_SEC_ISSUE.FirstOrDefault(x => x.ID == entityLinkId && x.COMPANYID == companyId);
            if (seedCapitalIssuance?.GRANTACTIONSTATUSCODE != statusCode)
            {
                seedCapitalIssuance.GRANTACTIONSTATUSCODE = statusCode;
                seedCapitalIssuance.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                seedCapitalIssuance.GRANTACTIONCHANGEUSERID = (int?)userId;
                seedCapitalIssuance.LASTMODUSERID = (int?)userId;
                seedCapitalIssuance.LASTMODDATETIME = DateTime.Now;
                this.context.SaveChanges();
            }
        }

        [Transaction]
        public void UpdateGrantAward(decimal companyId, int entityLinkId, RecipientLinkType recipientLinkType, decimal? userId)
        {
            var awardTranslator = new AwardEnumTranslator();

            if (recipientLinkType == RecipientLinkType.RsAward)
            {
                EMS_RS_AWARD award = this.context.EMS_RS_AWARDS.FirstOrDefault(r => r.COMPANYID == companyId && r.RSAWARDID == entityLinkId);
                if (award == null)
                {
                    return;
                }
                award.GRANTACTIONSTATUSCODE = awardTranslator.TranslateGrantActionStatus(GrantActionStatus.Pending);
                award.GRANTACTIONCHANGEUSERID = userId;
                award.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                award.SHOWPENDINGONPARTICIPANTPORTAL = "Y";
                this.context.SaveChanges();
            }
            else if (recipientLinkType == RecipientLinkType.StockOption)
            {
                BS__EMS_OPTION_GRANT grant = this.context.BS__EMS_OPTION_GRANTS.FirstOrDefault(r => r.COMPANYID == companyId && r.GRANTID == entityLinkId);
                if (grant == null)
                {
                    return;
                }
                grant.GRANTACTIONSTATUSCODE = awardTranslator.TranslateGrantActionStatus(GrantActionStatus.Pending);
                grant.GRANTACTIONCHANGEUSERID = userId;
                grant.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                grant.SHOWPENDINGONPARTICIPANTPORTAL = "Y";
                this.context.SaveChanges();
            }
        }

        [Transaction]
        public void UpdateSeedCapitalIssuance(decimal companyId, int entityLinkId, decimal? userId)
        {
            EMS_SEEDCAPITAL_SECURITY_ISSUE seedCapitalIssuance = this.context.EMS_SEEDCAPITAL_SEC_ISSUE.FirstOrDefault(x => x.ID == entityLinkId && x.COMPANYID == companyId);
            if (seedCapitalIssuance?.GRANTACTIONSTATUSCODE == (int)GrantActionStatus.None || seedCapitalIssuance?.GRANTACTIONSTATUSCODE == null)
            {
                seedCapitalIssuance.GRANTACTIONSTATUSCODE = (int)GrantActionStatus.Pending;
                seedCapitalIssuance.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                seedCapitalIssuance.GRANTACTIONCHANGEUSERID = (int?)userId;
                this.context.SaveChanges();
            }
        }

        [Transaction]
        public decimal CloneParticipantDocument(decimal docId, decimal companyId, byte[] documentData, string fileName = null, string contentType = null, decimal? userId = null)
        {
            var existing = context.EMS_PARTICIPANT_DOCUMENTS.Single(x => x.DOCID == docId && x.COMPANYID == companyId);
            var id = context.GetSequence("seq_ems_participant_docs").GetNextVal();
            var counter = GetParticipantDocumentCounter(companyId);
            var length = documentData?.Length ?? 0;
            length = length < 0 ? 0 : length;
            context.EMS_PARTICIPANT_DOCUMENTS.Add(new EMS_PARTICIPANT_DOCUMENT()
            {
                ACCEPTANCEREQUIRED = existing.ACCEPTANCEREQUIRED,
                ASOFDATE = existing.ASOFDATE,
                CATEGORYID = existing.CATEGORYID,
                COMPANYID = existing.COMPANYID,
                CONTENTTYPE = contentType ?? existing.CONTENTTYPE,
                DELETEDFLAG = existing.DELETEDFLAG,
                DESCR = existing.DESCR,
                DOCID = id,
                DOCNUMBER = counter.NEXTNUMBER,
                DOCTITLE = existing.DOCTITLE,
                EXTSVC_EXTID = existing.EXTSVC_EXTID,
                EXTSVC_VENDOR_SERVICE_ID = existing.EXTSVC_VENDOR_SERVICE_ID,
                FILENAME = fileName ?? existing.FILENAME,
                FILESIZE = length,
                ISRESTRICTED = existing.ISRESTRICTED,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userId,
                MERGETYPEDOCUMENT = existing.MERGETYPEDOCUMENT,
                PUBLICFLAG = existing.PUBLICFLAG,
                TYPE = existing.TYPE
            });
            if (length > 0)
            {
                context.EMS_PARTICIPANT_DOCUMENT_FILES.Add(new EMS_PARTICIPANT_DOCUMENT_FILE()
                {
                    DOCID = id,
                    COMPANYID = companyId,
                    DOCUMENT = documentData
                });
            }
            counter.NEXTNUMBER += 1;
            return id;
        }

        [Transaction]
        public void UpdateParticipantDocument(decimal docId, decimal companyId, byte[] documentData, string fileName = null, string contentType = null, decimal? userId = null)
        {
            var existing = context.EMS_PARTICIPANT_DOCUMENTS.Single(x => x.DOCID == docId && x.COMPANYID == companyId);
            var length = documentData?.Length ?? 0;
            length = length < 0 ? 0 : length;
            existing.CONTENTTYPE = contentType ?? existing.CONTENTTYPE;
            existing.FILENAME = fileName ?? existing.FILENAME;
            existing.FILESIZE = length;
            existing.LASTMODDATETIME = DateTime.Now;
            existing.LASTMODUSERID = userId;
            var existingFile = context.EMS_PARTICIPANT_DOCUMENT_FILES.FirstOrDefault(x => x.DOCID == docId && x.COMPANYID == companyId);
            if (existingFile == null)
            {
                existingFile = new EMS_PARTICIPANT_DOCUMENT_FILE()
                {
                    COMPANYID = companyId,
                    DOCID = docId
                };
                context.EMS_PARTICIPANT_DOCUMENT_FILES.Add(existingFile);
            }
            existingFile.DOCUMENT = documentData;
        }

        [Transaction]
        public void UpdateEnvelopeDocument(int id, EnvelopeDocument envelopeDocument, decimal companyId)
        {
            if (envelopeDocument == null) throw new ArgumentNullException(nameof(envelopeDocument));
            var existing = context.DOCUMENT_ENVELOPE_DOCUMENTS.Single(x => x.DOCUMENTENVELOPEDOCUMENTID == id
                && x.DOCUMENT_ENVELOPE.DOCUMENT_PACKAGE.COMPANYID == companyId);
            existing.CERTIFICATEDOCID = envelopeDocument.CertificateDocId;
            existing.EXTERNALID = envelopeDocument.ExternalId;
            existing.SIGNEDDOCID = envelopeDocument.SignedDocId;
            this.context.SaveChanges();
        }

        [Transaction]
        public bool AnyEnvelopeCompletedNotifications(decimal companyid, decimal envelopeId)
        {
            return this.AnyEnvelopeNotificationsOfType(companyid, envelopeId, NotificationTypeCode.DocMgmtEnvelopeCompletedExternal, NotificationTypeCode.DocMgmtEnvelopeCompletedPortal);
        }

        [Transaction]
        public bool AnyEnvelopeNotificationsOfType(decimal companyid, decimal envelopeId, NotificationTypeCode externalNotificationType, NotificationTypeCode portalNotificationType)
        {
            string codeExternal = _notificationEnumTranslator.TranslateNotificationTypeCode(externalNotificationType);
            var codePortal = _notificationEnumTranslator.TranslateNotificationTypeCode(portalNotificationType);
            return context.DOCUMENT_ENVELOPES
                .Where(x => x.DOCUMENT_PACKAGE.COMPANYID == companyid && x.DOCUMENTENVELOPEID == envelopeId)
                .SelectMany(x => x.DOCUMENT_ENVELOPE_RECIPIENTS)
                .Join(
                    context.NOTIFICATION_QUEUE
                        .Where(x => x.NotificationQueueType == NotificationQueueType.DocumentEnvelopeRecipientId
                            && (x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == codeExternal
                            || x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == codePortal)),
                    r => r.DOCUMENTENVELOPERECIPIENTID,
                    q => q.ENTITYID,
                    (r, q) => q)
                .Any();
        }
        #endregion

        [Transaction]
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

        [Transaction]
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

        [Transaction]
        public IEnumerable<string> GetOtherPackageNames(decimal companyId, decimal id)
        {
            return context.DOCUMENT_PACKAGES
               .Where(x => x.COMPANYID == companyId && x.ISDELETED != "Y" && x.DOCUMENTPACKAGEID != id)
               .Select(x => x.NAME)
               .AsEnumerable();
        }

        [Transaction]
        public IEnumerable<string> GetPackageNames(decimal companyId)
        {
            return context.DOCUMENT_PACKAGES
                .Where(x => x.COMPANYID == companyId && x.ISDELETED != "Y")
                .Select(x => x.NAME)
                .AsEnumerable();
        }

        [Transaction]
        public bool PackageExists(decimal id, decimal companyId)
        {
            return context.DOCUMENT_PACKAGES.Any(x => x.DOCUMENTPACKAGEID == id);
        }

        [Transaction]
        public ISaveResult SaveTransaction(Func<List<decimal>> work)
        {
            var result = new SaveResult();

            using (DbContextTransaction trans = context.Database.BeginTransaction())
            {
                try
                {
                    List<decimal> ids = work();
                    // This signals that the work function was not successful and to not save changes
                    if (ids == null)
                    {
                        trans.Rollback();
                    }
                    else
                    {
                        result.RecordsChanged += context.SaveChanges();
                        trans.Commit();
                        result.CreatedIds.AddRange(ids.Select(id => (int)id));
                    }
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _logger.LogError(ex, "Unexpected exception.");
                    result.Errors.Add("Error during save operation");
                }
            }
            return result;
        }

        [Transaction]
        public async Task<ISaveResult> SaveTransaction(Func<Task<List<decimal>>> work)
        {
            var result = new SaveResult();

            using (DbContextTransaction trans = context.Database.BeginTransaction())
            {
                try
                {
                    List<decimal> ids = await work().ConfigureAwait(false);
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.AddRange(ids.Select(id => (int)id));
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    _logger.LogError(ex, "Unexpected exception.");
                    result.Errors.Add("Error during save operation");
                }
            }
            return result;
        }

        [Transaction]
        public (string firstName, string lastName, string loginId) GetUserName(decimal userId, decimal companyId)
        {
            var entities = context.BS__EMS_USERS
                .Where(x => x.USERID == userId)
                .LeftJoin(context.EMS_EQUITYHOLDERS.Where(x => x.COMPANYID == companyId && (x.FIRSTNAME != null || x.LASTNAME != null)),
                    u => u.USERID,
                    e => e.USERID,
                    (u, e) => new
                    {
                        u.LOGINID,
                        u.BS__EMS_CONTACT_INFO.FIRSTNAME,
                        u.BS__EMS_CONTACT_INFO.LASTNAME,
                        EquityHolderFirstName = e.FIRSTNAME,
                        EquityHolderLastName = e.LASTNAME
                    })
                .Distinct()
                .ToList();

            if (entities.Count <= 0) return (null, null, null); //Not found

            if ((entities.Count == 1) && string.IsNullOrWhiteSpace(entities[0].FIRSTNAME) && string.IsNullOrWhiteSpace(entities[0].LASTNAME))
                return (entities[0].EquityHolderFirstName, entities[0].EquityHolderLastName, entities[0].LOGINID); //Only one record and no contact info name so return equity holder name

            return (entities[0].FIRSTNAME, entities[0].LASTNAME, entities[0].LOGINID); //Default
        }

        #region Merge Tags

        [Transaction]
        public Document GetMergedDocument(
            DocumentFormat returnFormat,
            Document sourceDocument,
            RecipientLinkType? entityType,
            int? entityId,
            int companyId,
            IDictionary<string, string> signatureReplacementTags,
            IDictionary<string, string> dbReplacementTags,
            string BeginMarker,
            string EndMarker
            )
        {
            var document = new Document()
            {
                CategoryId = sourceDocument.CategoryId,
                ContentLength = sourceDocument.ContentLength,
                ContentType = sourceDocument.ContentType,
                Data = sourceDocument.Data,
                Description = sourceDocument.Description,
                DocId = sourceDocument.DocId,
                DocumentIndex = sourceDocument.DocumentIndex,
                FileName = sourceDocument.FileName,
                Id = sourceDocument.Id,
                Name = sourceDocument.Name,
                UseMergeTags = sourceDocument.UseMergeTags
            };

            string extension = Path.GetExtension(document.FileName).TrimStart('.').ToLower();
            // Check if extension and returnFormat is PDF then do not proceed as merges are not supported in pdfs
            if (extension.ToUpper() == "PDF" && returnFormat == DocumentFormat.PDF)
            {
                return document;
            }

            if (!this.ValidateReturnFormatType(returnFormat, extension))
            {
                throw new InvalidOperationException();
            }

            if (extension == "doc" || extension == "docx" || extension == "msword")
            {
                using (var memStream = new MemoryStream(document.Data))
                {
                    var wordDocument = new WordDocument(memStream, FormatType.Docx);

                    foreach (KeyValuePair<string, string> dbTag in dbReplacementTags)
                    {
                        wordDocument.Replace(dbTag.Key, dbTag.Value, caseSensitive: false, wholeWord: false);
                    }

                    //replacement tags from library 
                    foreach (KeyValuePair<string, string> tag in signatureReplacementTags)
                    {
                        string searchText = BeginMarker + tag.Key + EndMarker;

                        if (tag.Value != null)
                        {
                            wordDocument.Replace(searchText, tag.Value, caseSensitive: false, wholeWord: false);
                            searchText = tag.Value;
                        }

                        //Make all signature tag types blend with background
                        TextSelection[] textSelections = wordDocument.FindAll(searchText, caseSensitive: false, wholeWord: true);
                        if (textSelections != null)
                        {
                            foreach (TextSelection textSelection in textSelections)
                            {
                                //Gets the found text as single text range and sets highlight color
                                WTextRange textRange = textSelection.GetAsOneRange();
                                textRange.CharacterFormat.TextColor = Color.Transparent;
                            }
                        }
                    }

                    if (returnFormat == DocumentFormat.Word)
                    {
                        using (var stream = new MemoryStream())
                        {
                            wordDocument.Save(stream, FormatType.Docx);
                            document.Data = stream.ToArray();
                            document.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                            document.FileName = Path.ChangeExtension(document.FileName, "docx");
                            return document;
                        }
                    }
                    else if (returnFormat == DocumentFormat.PDF)
                    {
                        document.Data = this.ConvertWordToPdf(wordDocument);
                        wordDocument.Close();
                        document.ContentType = "application/pdf";
                        document.FileName = Path.ChangeExtension(document.FileName, "pdf");
                        return document;
                    }
                }
            }
            else if (extension == "html" || extension == "htm")
            {
                // create merged document with HTML 
                HtmlDocument doc = new HtmlDocument();
                using (var stream = new MemoryStream(document.Data))
                {
                    doc.Load(stream);
                }
                var textNodes = doc.DocumentNode
                    .SelectNodes("//text()[normalize-space()][string-length(.) > 0]")
                    .Cast<HtmlTextNode>();
                foreach (var node in textNodes)
                {
                    foreach (var dbTag in dbReplacementTags)
                    {
                        node.Text = node.Text.Replace(dbTag.Key, dbTag.Value);
                    }

                    //replacement tags from library 
                    foreach (KeyValuePair<string, string> tag in signatureReplacementTags)
                    {
                        string searchText = BeginMarker + tag.Key + EndMarker;

                        // Giving the tag a semi-transparent white span so it becomes invisible.
                        // Note that fully transparent text 'rgba(0,0,0,0)' or opaque element 'opacity: 0'
                        // did not work: eSignGenie unable to recognize the tags.
                        // If tag.Value is null, we hide the merge tag from the document. This is needed for
                        // Beneficiary/Spouse/Witness contacts, that can be optional.
                        string replaceValue = $@"<span style=""color: rgba(255, 255, 255, 0.01)"">{tag.Value ?? searchText}</span>";
                        node.Text = node.Text.Replace(searchText, replaceValue);
                    }
                }

                var mergedHtml = doc.DocumentNode.OuterHtml;

                if (returnFormat == DocumentFormat.HTML || returnFormat == DocumentFormat.HTM)
                {
                    document.Data = System.Text.Encoding.Default.GetBytes(mergedHtml);
                    document.ContentType = "text/html";
                    document.FileName = Path.ChangeExtension(document.FileName, "html");
                }
                else if (returnFormat == DocumentFormat.PDF)
                {
                    document.Data = ConvertHtmlToPdf(mergedHtml);
                    document.ContentType = "application/pdf";
                    document.FileName = Path.ChangeExtension(document.FileName, "pdf");
                }
            }

            return document;
        }

        [Trace]
        public IDictionary<string, string> GetDatabaseMergeTags(
            int? entityId,
            RecipientLinkType? recipientLinkType,
            DocumentFormat returnFormat,
            int companyId,
            BusinessLogic.Communications.DocumentMergeInfo documentMergeInfo,
            IDictionary<string, string> documentMergeFields)
        {
            string type = this.GetEntityTypeString(recipientLinkType);
            if (string.IsNullOrEmpty(type))
            {
                return new Dictionary<string, string>();
            }

            if (entityId == null)
            {
                return new Dictionary<string, string>();
            }

            using (context.Database.BeginTransaction())
            {
                var dt1 = new DataTable();

                string returnFormatString = this.GetReturnFormatString(returnFormat);
                _communicationRepository.GenerateGrantMergeTable(returnFormatString, type, entityId.ToInt(), companyId);

                //Reading dictionary from database
                using (var cmd = new OracleCommand(documentMergeInfo.MergeSQL, context.Database.Connection as OracleConnection))
                {
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt1.Load(reader);
                        }
                        reader.Close();
                    }
                }

                return dt1.Rows.OfType<DataRow>()
                    .Where(r => documentMergeFields.ContainsKey(r.ItemArray[0].ToString().ToLower()))
                    .ToDictionary(k => $"{documentMergeInfo.BeginMarker}{documentMergeFields[k.ItemArray[0].ToString().ToLower()]}{documentMergeInfo.EndMarker}",
                        v => v[1].ToString().Trim());
            }
        }

        [Trace]
        private bool ValidateReturnFormatType(DocumentFormat returnFormat, string docFormat)
        {
            if (docFormat.ToUpper() == "HTML" && returnFormat == DocumentFormat.HTML ||
                docFormat.ToUpper() == "HTM" && returnFormat == DocumentFormat.HTM ||
                docFormat.ToUpper() == "HTML" && returnFormat == DocumentFormat.PDF ||
                docFormat.ToUpper() == "HTM" && returnFormat == DocumentFormat.PDF ||
                docFormat.ToUpper() == "DOC" && returnFormat == DocumentFormat.Word ||
                docFormat.ToUpper() == "DOCX" && returnFormat == DocumentFormat.Word ||
                docFormat.ToUpper() == "MSWORD" && returnFormat == DocumentFormat.Word ||
                docFormat.ToUpper() == "DOC" && returnFormat == DocumentFormat.PDF ||
                docFormat.ToUpper() == "DOCX" && returnFormat == DocumentFormat.PDF ||
                docFormat.ToUpper() == "MSWORD" && returnFormat == DocumentFormat.PDF)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        [Trace]
        private string GetEntityTypeString(RecipientLinkType? entityType)
        {
            if (entityType == RecipientLinkType.EquityHolder)
            {
                return "eq";
            }
            else if (entityType == RecipientLinkType.Exercise)
            {
                return "e";
            }
            else if (entityType == RecipientLinkType.RsAward)
            {
                return "r";
            }
            else if (entityType == RecipientLinkType.SecurityIssue)
            {
                return "s";
            }
            else if (entityType == RecipientLinkType.SeedCapitalIssue)
            {
                return "c";
            }
            else if (entityType == RecipientLinkType.StockOption)
            {
                return "o";
            }
            return string.Empty;
        }

        [Trace]
        private string GetReturnFormatString(DocumentFormat documentFormat)
        {
            if (documentFormat == DocumentFormat.HTML)
            {
                return "HTML";
            }
            if (documentFormat == DocumentFormat.HTM)
            {
                return "HTM";
            }
            if (documentFormat == DocumentFormat.PDF)
            {
                return "PDF";
            }
            if (documentFormat == DocumentFormat.Word)
            {
                return "Word";
            }
            return "";
        }

        [Trace]
        private byte[] ConvertHtmlToPdf(string html)
        {
            //TODO this method hangs on large HTMLs!
            HtmlToPdfConverter htmlConverter = new HtmlToPdfConverter(HtmlRenderingEngine.Blink);

            BlinkConverterSettings settings = new BlinkConverterSettings();

            //Set Blink path   - BlinkBinaries is copied to bin folder from resolved nuget packages as a post build event. 
            settings.BlinkPath = Path.Combine(HttpRuntime.BinDirectory, "BlinkBinaries");


            //Assign Blink settings to HTML converter
            htmlConverter.ConverterSettings = settings;

            //Convert HTML string to PDF
            PdfDocument document = htmlConverter.Convert(html, "");

            var PDFStream = new MemoryStream();
            document.Save(PDFStream);

            document.Close(true);

            using (StreamReader sr = new StreamReader(PDFStream))
            {
                sr.BaseStream.CopyTo(PDFStream);
                return PDFStream.ToArray();
            }
        }

        [Trace]
        private byte[] ConvertWordToPdf(WordDocument wordDocument)
        {
            DocToPDFConverter converter = new DocToPDFConverter();
            PdfDocument pdfDocument = converter.ConvertToPDF(wordDocument);
            var PDFStream = new MemoryStream();
            pdfDocument.Save(PDFStream);

            pdfDocument.Close(true);

            using (StreamReader sr = new StreamReader(PDFStream))
            {
                sr.BaseStream.CopyTo(PDFStream);
                return PDFStream.ToArray();
            }
        }
        #endregion

        #region private
        [Trace]
        private string GetCustomMessage(EnvelopeEventType envelopeEventType, EnvelopeMessageType? envelopeMessageType, string defaultMessage, string firstName, string lastName, string email)
        {
            if (envelopeEventType == EnvelopeEventType.Released)
            {
                return string.Join(" ", firstName, lastName).Trim();
            }

            if (envelopeEventType == EnvelopeEventType.NotificationQueueIdCreated
                || envelopeEventType == EnvelopeEventType.RecipientValidationError
                || envelopeEventType == EnvelopeEventType.RecipientError)
            {
                var message = string.IsNullOrWhiteSpace(firstName)
                    ? lastName?.Trim()
                    : (string.IsNullOrWhiteSpace(lastName)
                        ? firstName.Trim()
                        : string.Join(" ", firstName.Trim(), lastName.Trim()));

                if (envelopeEventType == EnvelopeEventType.NotificationQueueIdCreated && !string.IsNullOrWhiteSpace(email))
                {
                    message = string.IsNullOrWhiteSpace(message) ? email : $"{message} <{email}>";
                }

                if (!string.IsNullOrWhiteSpace(message))
                {
                    return message;
                }
            }

            if (envelopeMessageType == EnvelopeMessageType.NotificationQueueWebhookEventBounced)
            {
                return string.Format(defaultMessage, email);
            }

            return null;
        }

        [Trace]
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
            Expression<Func<CertificateRepresentationPackageQuery, T>> secSelector = queryContainer.CertificateRepresentationSelector;
            Expression<Func<DocumentPackageQuery, T>> seedSelector = queryContainer.SeedCapitalSelector;
            Expression<Func<DocumentPackageQuery, T>> signSelector = queryContainer.SignatureSelector;
            Expression<Func<StandAlonePackageQuery, T>> standAloneSelector = queryContainer.StandAloneSelector;

            // General query to get shared properties
            Expression<Func<DOCUMENT_PACKAGE, PackageType, DocumentPackageQuery>> generalSelector = this.GetDocumentPackageQuerySelector();
            Expression<Func<DOCUMENT_PACKAGE, RecipientDynamicType?>> linkedTypeSelector = GetLinkedTypeSelector();

            // Query to get distribution packages
            IQueryable<T> query = companyPackages
                .AsExpandable()
                .Select(p =>
                    p is DocumentPackageDistribution ? distSelector.Invoke(new DistributionPackageQuery()
                    {
                        CompanyId = (int)p.COMPANYID,
                        Description = p.DESCRIPTION,
                        EffectiveDate = (p as DocumentPackageDistribution).EFFECTIVEDATE,
                        Id = (int)p.DOCUMENTPACKAGEID,
                        LastModDateTime = p.LASTMODDATETIME,
                        LastModUserId = (int)p.LASTMODUSERID,
                        Name = p.NAME,
                        LinkedType = linkedTypeSelector.Invoke(p),
                        TotalCompleted = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                        TotalErrors = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                        TotalReleased = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided),
                        TotalVoided = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Voided),
                        TotalEnvelopes = p.DOCUMENT_ENVELOPES.Count(),
                        PublicToParticipantPortal = (p as DocumentPackageDistribution).PUBLICTOPARTICIPANTPORTAL == "Y",
                        PackageType = PackageType.Distribution
                    }) :
                    p is DocumentPackageExerciseAgreement ? exerSelector.Invoke(generalSelector.Invoke(p, PackageType.ExerciseAgreement)) :
                    p is DocumentPackageGrantAcceptance ? grantSelector.Invoke(generalSelector.Invoke(p, PackageType.GrantAcceptance)) :
                    p is DocumentPackageCertificateRepresentation ? secSelector.Invoke(new CertificateRepresentationPackageQuery()
                    {
                        CompanyId = (int)p.COMPANYID,
                        Description = p.DESCRIPTION,
                        EffectiveDate = (p as DocumentPackageCertificateRepresentation).EFFECTIVEDATE,
                        Id = (int)p.DOCUMENTPACKAGEID,
                        LastModDateTime = p.LASTMODDATETIME,
                        LastModUserId = (int)p.LASTMODUSERID,
                        Name = p.NAME,
                        LinkedType = linkedTypeSelector.Invoke(p),
                        TotalCompleted = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                        TotalErrors = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                        TotalReleased = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided),
                        TotalVoided = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Voided),
                        TotalEnvelopes = p.DOCUMENT_ENVELOPES.Count(),
                        PackageType = PackageType.CertificateRepresentation
                    }) :
                    p is DocumentPackageSeedCapitalAcceptance ? seedSelector.Invoke(generalSelector.Invoke(p, PackageType.SeedCapitalAcceptance)) :
                    p is DocumentPackageSignature ? signSelector.Invoke(generalSelector.Invoke(p, PackageType.Signature)) :
                    p is DocumentPackageStandAlone ? standAloneSelector.Invoke(new StandAlonePackageQuery()
                    {
                        CompanyId = (int)p.COMPANYID,
                        Description = p.DESCRIPTION,
                        EffectiveDate = (p as DocumentPackageDistribution).EFFECTIVEDATE,
                        Id = (int)p.DOCUMENTPACKAGEID,
                        LastModDateTime = p.LASTMODDATETIME,
                        LastModUserId = (int)p.LASTMODUSERID,
                        Name = p.NAME,
                        LinkedType = linkedTypeSelector.Invoke(p),
                        TotalCompleted = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                        TotalErrors = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                        TotalReleased = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided),
                        TotalVoided = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Voided),
                        TotalEnvelopes = p.DOCUMENT_ENVELOPES.Count(),
                        PackageType = PackageType.StandAlone
                    }) :
                    default
                );

            return query;
        }

        [Trace]
        private List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailNotInPackage<T>(int companyId, decimal? packageId)
            where T : DOCUMENT_PACKAGE
        {
            var grantPackageCodeLinksQuery =
                from rl in this.context.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkGrantPackageCode>()
                where rl.BS__LOOKUP_VALUE_GrantPackageCode != null
                   && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.COMPANYID == companyId
                   && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE is T
                   && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.ISDELETED != "Y"
                   && rl.DocumentPackageRecipentDynamic.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID != packageId
                select new LookupRecipientLinkQuery
                {
                    Id = (int)rl.BS__LOOKUP_VALUE_GrantPackageCode.LOOKUPID,
                    LinkId = (int)rl.DOCUMENTPKGRCPTLINKID,
                    Value = rl.BS__LOOKUP_VALUE_GrantPackageCode.VALUE,
                    Description = rl.BS__LOOKUP_VALUE_GrantPackageCode.DESCRIPTION
                };

            var grantPackageCodeLinks = grantPackageCodeLinksQuery.ToList();
            return grantPackageCodeLinks;
        }

        [Trace]
        private Expression<Func<DOCUMENT_PACKAGE, PackageType, DocumentPackageQuery>> GetDocumentPackageQuerySelector()
        {
            Expression<Func<DOCUMENT_PACKAGE, RecipientDynamicType?>> linkedTypeSelector = GetLinkedTypeSelector();

            return (p, pt) => new DocumentPackageQuery()
            {
                CompanyId = (int)p.COMPANYID,
                Description = p.DESCRIPTION,
                Id = (int)p.DOCUMENTPACKAGEID,
                LastModDateTime = p.LASTMODDATETIME,
                LastModUserId = (int)p.LASTMODUSERID,
                Name = p.NAME,
                LinkedType = linkedTypeSelector.Invoke(p),
                TotalCompleted = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Completed),
                TotalErrors = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Error),
                TotalReleased = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus != EnvelopeStatus.Voided),
                TotalEnvelopes = p.DOCUMENT_ENVELOPES.Count(),
                TotalVoided = p.DOCUMENT_ENVELOPES.Count(e => e.EnvelopeStatus == EnvelopeStatus.Voided),
                PackageType = pt,
                EffectiveDate = p is DocumentPackageStandAlone ? (p as DocumentPackageStandAlone).EFFECTIVEDATE : null
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_PACKAGE, RecipientDynamicType?>> GetLinkedTypeSelector()
        {
            return p => p.DOCUMENT_PACKAGE_RECIPIENTS
                     .OfType<DocumentPackageRecipientDynamic>()
                     .Select(r => (RecipientDynamicType?)r.RecipientDynamicType)
                     .OrderBy(x => x) // HACK lower type wins
                     .FirstOrDefault();
        }

        [Trace]
        private (int totalCount, List<T> data) Materialize<T>(IQueryable<T> q, int page, int pageSize)
        {
            int skipCount = (page - 1) * pageSize;
            return (q.AsExpandable().Count(), q.AsExpandable().Skip(() => skipCount).Take(() => pageSize).ToList());
        }

        [Trace]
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

        [Trace]
        private IQueryable<EnvelopeRecipientDataContainer> GetEnvelopeRecipientDataContainers()
        {
            return this.context.DOCUMENT_ENVELOPE_RECIPIENTS
                .Join(this.context.DOCUMENT_ENVELOPE_RCPT_LINKS,
                    er => er.DOCUMENTENVELOPERECIPIENTID,
                    erl => erl.DOCUMENTENVELOPERECIPIENTID,
                    (er, erl) => new { er, erl })
                .LeftJoin(this.context.COMPANY_CONTACT,
                    e => e.erl.ENTITYLINKID,
                    cc => cc.ID,
                    (e, cc) => new { e.er, e.erl, cc })
                .LeftJoin(this.context.BS__EMS_OPTION_GRANTS,
                    e => e.erl.ENTITYLINKID,
                    g => g.GRANTID,
                    (e, g) => new { e.er, e.erl, e.cc, so = g })
                .LeftJoin(this.context.EMS_RS_AWARDS,
                    e => e.erl.ENTITYLINKID,
                    g => g.RSAWARDID,
                    (e, g) => new { e.er, e.erl, e.cc, e.so, rs = g })
                .LeftJoin(this.context.BS__EMS_SECURITY_ISSUES,
                    e => e.erl.ENTITYLINKID,
                    s => s.SECURITYISSUEID,
                    (e, s) => new { e.er, e.erl, e.cc, e.so, e.rs, sec = s })
                .LeftJoin(this.context.EMS_SEEDCAPITAL_SEC_ISSUE,
                    e => e.erl.ENTITYLINKID,
                    sc => sc.ID,
                    (e, sc) => new { e.er, e.erl, e.cc, e.so, e.rs, e.sec, sc })
                .LeftJoin(this.context.BS__EMS_STOCK_OPTION_EXERCISES,
                    e => e.erl.ENTITYLINKID,
                    x => x.EXERCISEID,
                    (e, x) => new { e.er, e.erl, e.cc, e.so, e.rs, e.sec, e.sc, ex = x })
                .LeftJoin(this.context.EMS_RS_TAXABLE_EVENTS,
                    e => e.erl.ENTITYLINKID,
                    x => x.RSTAXABLEEVENTID,
                    (e, x) => new { e.er, e.erl, e.cc, e.so, e.rs, e.sec, e.sc, e.ex, te = x })
                .LeftJoin(this.context.EMS_STOCK_REPURCHASES,
                    e => e.erl.ENTITYLINKID,
                    x => x.ID,
                    (e, x) => new { e.er, e.erl, e.cc, e.so, e.rs, e.sec, e.sc, e.ex, e.te, sr = x })
                .LeftJoin(this.context.EMS_EQUITYHOLDERS,
                    e => e.erl.ENTITYLINKID,
                    eqh => eqh.EQUITYHOLDERID,
                    (e, eqh) => new EnvelopeRecipientDataContainer()
                    {
                        DOCUMENT_ENVELOPE_RECIPIENT = e.er,
                        DOCUMENT_ENVELOPE_RCPT_LINK = e.erl,
                        COMPANY_CONTACT = e.cc,
                        BS__EMS_OPTION_GRANT = e.so,
                        EMS_RS_AWARD = e.rs,
                        BS__EMS_SECURITY_ISSUE = e.sec,
                        EMS_SEEDCAPITAL_SECURITY_ISSUE = e.sc,
                        BS__EMS_STOCK_OPTION_EXERCISE = e.ex,
                        EMS_RS_TAXABLE_EVENT = e.te,
                        EMS_STOCK_REPURCHASE = e.sr,
                        EMS_EQUITYHOLDER = eqh
                    });
        }

        [Trace]
        private Expression<Func<DOCUMENT_ENVELOPE_DOCUMENT, PackageEnvelopeDocumentQuery>> GetEnvelopeDocumentEnvelopeDocumentQuerySelector()
        {
            var envSelector = this.GetDocumentEnvelopeQuerySelector();
            var docQuerySelector = this.GetDocumentQuerySelector();
            return d => d == null ? null : new PackageEnvelopeDocumentQuery()
            {
                Id = (int)d.DOCUMENTENVELOPEDOCUMENTID,
                PackageEnvelopeQuery = envSelector.Invoke(d.DOCUMENT_ENVELOPE),
                SignedDoc = docQuerySelector.Invoke(d.EMS_PARTICIPANT_DOCUMENT_Signed)
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_PACKAGE_DOCUMENT, DOCUMENT_ENVELOPE, PackageEnvelopeDocumentQuery>> GetPackageDocumentEnvelopeDocumentQuerySelector()
        {
            var envSelector = this.GetDocumentEnvelopeQuerySelector();
            var docQuerySelector = this.GetDocumentQuerySelector();
            return (d, e) => d == null ? null : new PackageEnvelopeDocumentQuery()
            {
                Id = (int)d.DOCUMENTPACKAGEID,
                PackageEnvelopeQuery = envSelector.Invoke(e),
                SignedDoc = docQuerySelector.Invoke(d.EMS_PARTICIPANT_DOCUMENT)
            };
        }

        [Trace]
        private Expression<Func<EMS_PARTICIPANT_DOCUMENT, DocumentQuery>> GetDocumentQuerySelector()
        {
            return d => d == null ? null : new DocumentQuery()
            {
                Id = (int)d.DOCID,
                Title = d.DOCTITLE,
                FileName = d.FILENAME,
                Category = d.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                Prefix = d.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX,
                Code = (int)d.DOCNUMBER,
                ContentType = d.CONTENTTYPE,
                Data = d.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientLinkQuery>> GetEnvelopeRecipientLinkSelector()
        {
            return erl => erl == null ? null : new PackageEnvelopeRecipientLinkQuery()
            {
                LinkType = erl.RecipientLinkType
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_ENVELOPE_EVENT, DOCUMENT_ENVELOPE_MESSAGE, PackageEnvelopeEventQuery>> GetEnvelopeEventQuerySelector()
        {
            return (e, m) => new PackageEnvelopeEventQuery()
            {
                EnvelopeEventType = e.EnvelopeEventType,
                TimeStamp = e.TIMESTAMP,
                Message = m.MESSAGE,
                PerformedBy = e.PERFORMEDBY,
                UserMessage = e.USER_MESSAGE,
                EnvelopeRecipientId = (int?)e.DOCUMENTENVELOPERECIPIENTID
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, PackageEnvelopeRecipientQuery>> GetEnvelopeRecipientSelector()
        {
            return (er, erl) => er == null ? null : new PackageEnvelopeRecipientQuery()
            {
                AuthType = er.RecipientAuth,
                RecipientIndex = (int)er.RECIPIENTINDEX,
                RecipientRole = er.RecipientRole,
                RecipientType = er.RecipientType,
                SignOrder = (int)er.SIGNORDER,
                EntityId = (int)erl.ENTITYLINKID,
                RecipientLinkType = erl.RecipientLinkType,
                FirstName = er.FIRSTNAME,
                LastName = er.LASTNAME,
                Email = er.EMAIL,
                Status = er.RecipientStatus,
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_ENVELOPE, PackageEnvelopeQuery>> GetDocumentEnvelopeQuerySelector()
        {
            return e => e == null ? null : new PackageEnvelopeQuery()
            {
                EnvelopeStatus = e.EnvelopeStatus,
                EnvelopeStatusLastModDateTime = e.DOCUMENT_ENVELOPE_EVENTS.Max(ee => ee.TIMESTAMP),
                SequenceNumber = (int)e.DOCUMENT_PACKAGE_RELEASE.COUNTER,
                Id = (int)e.DOCUMENTENVELOPEID,
                ExternalId = e.EXTERNALID,
                PackageId = (int)e.DOCUMENTPACKAGEID,
                ReleaseId = (int)e.DOCUMENTPACKAGERELEASEID,
                VendorUrl = e.VENDORURL,
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_PKG_RCPT_LINK, PackageRecipientLinkQuery>> GetPackageRecipientLinkSelector(RecipientLinkType? recipientLinkType)
        {
            if (recipientLinkType == null)
            {
                return prl => prl == null ? null : new PackageRecipientLinkQuery()
                {
                    LinkType = prl is DocumentPackageRecipientLinkCompanyContact ? RecipientLinkType.CompanyContact :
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
                        default,
                    PackageRecipientLinkId = (int)prl.DOCUMENTPKGRCPTLINKID
                };
            }

            return prl => prl == null ? null : new PackageRecipientLinkQuery()
            {
                LinkType = recipientLinkType.Value,
                PackageRecipientLinkId = (int)prl.DOCUMENTPKGRCPTLINKID
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, PackageRecipientQuery>> GetPackageRecipientSelector()
        {
            return r => r == null ? null : new PackageRecipientQuery()
            {
                AuthType = r.RecipientAuth,
                PackageRecipientId = (int)r.DOCUMENTPACKAGERECIPIENTID,
                RecipientIndex = (int)r.RECIPIENTINDEX,
                RecipientRole = r.RecipientRole,
                RecipientType = RecipientType.Dynamic,
                SignOrder = (int)r.SIGNORDER,
                PackageId = (int)r.DOCUMENTPACKAGEID
            };
        }

        [Trace]
        private Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> GetEquityHolderQuerySelector(bool excludeCompanyName = false)
        {
            if (excludeCompanyName)
            {
                return eqh => eqh == null ? null : new EquityHolderQuery()
                {
                    FirstName = eqh.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = eqh.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = eqh.EMS_EQUITYHOLDER.MIDDLENAME,
                    EquityHolderCode = eqh.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    Department = eqh.Department.BS__LOOKUP_VALUE.VALUE,
                    ExperienceGroup = eqh.ExperienceGroup.BS__LOOKUP_VALUE.VALUE,
                    JobTitle = eqh.JobTitle.BS__LOOKUP_VALUE.VALUE,
                    Subsidiary = eqh.SubsidiaryCode.BS__LOOKUP_VALUE.VALUE,
                    Email = eqh.EMS_EQUITYHOLDER.EMAILADDRESS,
                    EquityHolderStatus = eqh.EMS_EQUITYHOLDER_DATA.STATUSCODE,
                    HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", DateTime.Now),
                    HomeCellPhone = eqh.EMS_EQUITYHOLDER_LOCATION_R.CELLPHONE,
                    Id = (int)eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    RelationshipToCompany = eqh.EMS_EQUITYHOLDER_DATA.RELATIONSHIPTOCOMPANYCODE,
                    TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now),
                    CompanyName = "NOT SUPPORTED UNTIL EMS 19",
                };
            }
            return eqh => eqh == null ? null : new EquityHolderQuery()
            {
                FirstName = eqh.EMS_EQUITYHOLDER.FIRSTNAME,
                LastName = eqh.EMS_EQUITYHOLDER.LASTNAME,
                MiddleName = eqh.EMS_EQUITYHOLDER.MIDDLENAME,
                EquityHolderCode = eqh.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                Department = eqh.Department.BS__LOOKUP_VALUE.VALUE,
                ExperienceGroup = eqh.ExperienceGroup.BS__LOOKUP_VALUE.VALUE,
                JobTitle = eqh.JobTitle.BS__LOOKUP_VALUE.VALUE,
                Subsidiary = eqh.SubsidiaryCode.BS__LOOKUP_VALUE.VALUE,
                Email = eqh.EMS_EQUITYHOLDER.EMAILADDRESS,
                EquityHolderStatus = eqh.EMS_EQUITYHOLDER_DATA.STATUSCODE,
                HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, "A", DateTime.Now),
                HomeCellPhone = eqh.EMS_EQUITYHOLDER_LOCATION_R.CELLPHONE,
                Id = (int)eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                RelationshipToCompany = eqh.EMS_EQUITYHOLDER_DATA.RELATIONSHIPTOCOMPANYCODE,
                TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(eqh.EMS_EQUITYHOLDER.EQUITYHOLDERID, DateTime.Now),
                CompanyName = eqh.EMS_EQUITYHOLDER.BS__EMS_COMPANY.COMPANYNAME,
            };
        }

        [Trace]
        private Expression<Func<COMPANY_CONTACT, EquityHolderDataContainer, CompanyContactQuery>> GetCompanyContactQuerySelector(bool excludeOracle19 = false)
        {
            Expression<Func<EquityHolderDataContainer, EquityHolderQuery>> eqhSelector = this.GetEquityHolderQuerySelector(excludeOracle19);
            return (cc, eqh) => cc == null ? null : new CompanyContactQuery()
            {
                RecipientAuth = cc.RecipientAuthType,
                Id = (int)cc.ID,
                CompanyContactInfoQuery = cc.ContactInfo == null ? null : new CompanyContactInfoQuery()
                {
                    EmailAddress = cc.ContactInfo.EMAILADDRESS,
                    CellPhone = cc.ContactInfo.CELLPHONE,
                    FirstName = cc.ContactInfo.FIRSTNAME,
                    LastName = cc.ContactInfo.LASTNAME,
                    CompanyName = cc.COMPANYNAME,
                    Title = cc.JobTitleLookupValue.VALUE
                },
                EquityHolderQuery = cc.EquityHolder == null ? null : eqhSelector.Invoke(eqh)
            };
        }

        [Trace]
        private Expression<Func<BS__EMS_OPTION_GRANT, GrantQuery>> GetOptionGrantQuerySelector(bool excludeOracle19 = false)
        {
            Expression<Func<BS__EMS_OPTION_GRANT, string>> soAwardTypeSelector = _grantDal.StockOptionAwardTypeSelector();

            if (excludeOracle19)
            {
                return g => g == null ? null : new GrantQuery()
                {
                    GrantDate = g.GRANTDATE,
                    GrantNumber = g.GRANTNUMBER,
                    GrantType = soAwardTypeSelector.Invoke(g),
                    GrantPackageCode = null,
                    GrantPackageCodeId = (int?)g.GRANTPACKAGECODEID,
                    Id = (int)g.GRANTID,
                    PlanName = null,
                    GrantStatus = g.STATUS,
                    PlanId = (int)g.STOCKOPTIONPLANID,
                    GrantActionSetup = (GrantActionSetup)g.GRANTACTIONSETUPCODE
                };
            }
            return g => g == null ? null : new GrantQuery()
            {
                GrantDate = g.GRANTDATE,
                GrantNumber = g.GRANTNUMBER,
                GrantType = soAwardTypeSelector.Invoke(g),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES.Where(lv => lv.LOOKUPID == g.GRANTPACKAGECODEID).Max(lv => lv.VALUE),
                GrantPackageCodeId = (int?)g.GRANTPACKAGECODEID,
                Id = (int)g.GRANTID,
                PlanName = g.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                GrantStatus = g.STATUS,
                PlanId = (int)g.STOCKOPTIONPLANID,
                GrantActionSetup = (GrantActionSetup)g.GRANTACTIONSETUPCODE
            };
        }

        [Trace]
        private Expression<Func<EMS_RS_AWARD, GrantQuery>> GetRSGrantQuerySelector(bool excludeOracle19 = false)
        {
            Expression<Func<EMS_RS_AWARD, string>> rsAwardTypeTranslator = _grantDal.RsAwardAwardTypeSelector();

            if (excludeOracle19)
            {
                return r => r == null ? null : new GrantQuery()
                {
                    GrantDate = r.AWARDDATE,
                    GrantNumber = r.AWARDNUMBER,
                    GrantType = rsAwardTypeTranslator.Invoke(r),
                    GrantPackageCode = null,
                    GrantPackageCodeId = (int?)r.GRANTPACKAGECODEID,
                    Id = (int)r.RSAWARDID,
                    PlanName = null,
                    GrantStatus = r.STATUS,
                    PlanId = (int)r.STOCKOPTIONPLANID,
                    GrantActionSetup = (GrantActionSetup)r.GRANTACTIONSETUPCODE,
                };
            }
            return r => r == null ? null : new GrantQuery()
            {
                GrantDate = r.AWARDDATE,
                GrantNumber = r.AWARDNUMBER,
                GrantType = rsAwardTypeTranslator.Invoke(r),
                GrantPackageCode = this.context.BS__LOOKUP_VALUES.Where(lv => lv.LOOKUPID == r.GRANTPACKAGECODEID).Max(lv => lv.VALUE),
                GrantPackageCodeId = (int?)r.GRANTPACKAGECODEID,
                Id = (int)r.RSAWARDID,
                PlanName = r.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                GrantStatus = r.STATUS,
                PlanId = (int)r.STOCKOPTIONPLANID,
                GrantActionSetup = (GrantActionSetup)r.GRANTACTIONSETUPCODE,
            };
        }

        [Trace]
        private Expression<Func<BS__EMS_STOCK_OPTION_PLAN, PlanQuery>> GetPlanQuerySelector()
        {
            return sop => sop == null ? null : new PlanQuery()
            {
                EffectiveDate = sop.EFFECTIVEDATE,
                Id = (int)sop.STOCKOPTIONPLANID,
                PlanName = sop.STOCKOPTIONPLANNAME,
                SecurityName = sop.BS__EMS_SECURITIES.SECURITYNAME,
                SequenceNumber = sop.SEQUENCENUM
            };
        }

        [Trace]
        private Expression<Func<EnvelopeRecipientDataContainer, EMS_EQUITYHOLDER>> GetLinkEquityHolderSelector()
        {
            return e => e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.CompanyContact ? e.COMPANY_CONTACT.EquityHolder :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.EquityHolder ? e.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.RsAward ? e.EMS_RS_AWARD.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.SeedCapitalIssue ? e.EMS_SEEDCAPITAL_SECURITY_ISSUE.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.SecurityIssue ? e.BS__EMS_SECURITY_ISSUE.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.StockOption ? e.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.Exercise ? e.BS__EMS_STOCK_OPTION_EXERCISE.BS__EMS_OPTION_GRANT.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.RsEvent ? e.EMS_RS_TAXABLE_EVENT.EMS_RS_AWARD.EMS_EQUITYHOLDER :
                        e.DOCUMENT_ENVELOPE_RCPT_LINK.RecipientLinkType == RecipientLinkType.PIURepurchase ? e.EMS_STOCK_REPURCHASE.EMS_RS_AWARD.EMS_EQUITYHOLDER :
                        null;
        }

        [Trace]
        private Expression<Func<EMS_RS_TAXABLE_EVENT, TransactionQuery>> GetRsTaxableEventTransactionQuerySelector()
        {
            return e => e == null ? null : new TransactionQuery()
            {
                AwardTypeString = e.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                EventDate = e.EVENTDATE,
                TransactionShares = e.SHARESTAXED,
                TransactionStatusString = null,
                GrantDate = e.EMS_RS_AWARD.AWARDDATE,
                GrantNumber = e.EMS_RS_AWARD.AWARDNUMBER,
                GrantPrice = e.EMS_RS_AWARD.GRANTPRICE,
                Id = (int)e.RSTAXABLEEVENTID,
                SequenceNumber = null,
                SharesGranted = e.EMS_RS_AWARD.SHARESORUNITSISSUED,
                TransactionTypeString = e.RSTAXEVENTTYPECODE,
            };
        }

        [Trace]
        private Expression<Func<BS__EMS_STOCK_OPTION_EXERCISE, TransactionQuery>> GetStockOptionExerciseTransactionQuerySelector()
        {
            return e => e == null ? null : new TransactionQuery()
            {
                AwardTypeString = e.BS__EMS_OPTION_GRANT.OPTIONTYPECODE,
                EventDate = e.EXERCISEDATE,
                TransactionShares = e.SHARESEXERCISED,
                TransactionStatusString = e.STATUS,
                GrantDate = e.BS__EMS_OPTION_GRANT.GRANTDATE,
                GrantNumber = e.BS__EMS_OPTION_GRANT.GRANTNUMBER,
                GrantPrice = e.BS__EMS_OPTION_GRANT.GRANTPRICE,
                Id = (int)e.EXERCISEID,
                SequenceNumber = e.EXERCISESEQUENCENO,
                SharesGranted = e.BS__EMS_OPTION_GRANT.SHARESGRANTED,
                TransactionTypeString = e.TRANSACTIONTYPECODE,
            };
        }

        [Trace]
        private Expression<Func<EMS_STOCK_REPURCHASE, TransactionQuery>> GetStockRepurchaseTransactionQuerySelector()
        {
            return x => x == null ? null : new TransactionQuery()
            {
                AwardTypeString = x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                EventDate = x.REPURCHASEDATE,
                TransactionShares = x.SHARESREPURCHASED,
                TransactionStatusString = null,
                GrantDate = x.EMS_RS_AWARD.AWARDDATE,
                GrantNumber = x.EMS_RS_AWARD.AWARDNUMBER,
                GrantPrice = x.EMS_RS_AWARD.GRANTPRICE,
                Id = (int)x.ID,
                SequenceNumber = null,
                SharesGranted = x.EMS_RS_AWARD.SHARESORUNITSISSUED,
                TransactionTypeString = "PIU Repurchase",
            };
        }

        [Trace]
        private Expression<Func<EMS_SEEDCAPITAL_SECURITY_ISSUE, SeedCapitalIssuanceQuery>> GetSeedCapitalIssuanceQuerySelector()
        {
            return x => x == null ? null : new SeedCapitalIssuanceQuery()
            {
                ConversionSecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                DebtIdNumber = x.DEBTIDNUMBER,
                DebtIssued = x.DEBTISSUED,
                GrantActionSetup = (GrantActionSetup)x.GRANTACTIONSETUPCODE,
                GrantPackageCode = this.context.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == x.GRANTPKGCODE).VALUE,
                Id = (int)x.ID,
                IssueDate = x.ISSUEDATE,
                SecurityName = x.EmsSeedCapital.SecurityName
            };
        }

        [Trace]
        private Expression<Func<DOCUMENT_ENVELOPE, string>> EnvelopeCodeSelector()
        {
            var F_CONCAT = _oracleFunctions.F_CONCAT;
            var F_TO_CHAR = _oracleFunctions.F_TO_CHAR;
            return e => e == null ? null : F_CONCAT.Invoke("ENV-", F_TO_CHAR.Invoke((int)e.DOCUMENT_PACKAGE_RELEASE.COUNTER, null));
        }

        [Trace]
        private Expression<Func<RecipientLinkType, COMPANY_CONTACT, EMS_EQUITYHOLDER, BS__EMS_STOCK_OPTION_EXERCISE, EMS_RS_AWARD, BS__EMS_SECURITY_ISSUE, EMS_SEEDCAPITAL_SECURITY_ISSUE, BS__EMS_OPTION_GRANT, EMS_RS_TAXABLE_EVENT, EMS_STOCK_REPURCHASE, string>> SubCodeSelector()
        {
            var rsAwardTypeSelector = _grantDal.RsAwardAwardTypeSelector();
            var stockOptionAwardTypeSelector = _grantDal.StockOptionAwardTypeSelector();

            return (rlt, cc, eqh, exer, rs, secIssue, seedIssue, so, rste, piu) =>
                rlt == RecipientLinkType.RsAward ? rsAwardTypeSelector.Invoke(rs) :
                rlt == RecipientLinkType.StockOption ? stockOptionAwardTypeSelector.Invoke(so) :
                null;
        }

        [Transaction]
        internal IQueryable<T> FilterCommon<T>(IQueryable<T> query, Dictionary<string, List<string>> filters)
            where T : LinkedRecipientEnvelopeDTO
        {
            return query
                .Where(x => x.EntityId, x => x.EntityId, filters)
                .Where(x => x.EnvelopeCode, x => x.EnvelopeCode, filters)
                .Where(x => x.EnvelopeId, x => x.EnvelopeId, filters)
                .Where(x => x.EquityHolderCode, x => x.EquityHolderCode, filters)
                .Where(x => x.DisplayName, x => x.DisplayName, filters)
                .Where(x => x.FirstName, x => x.FirstName, filters)
                .Where(x => x.MiddleName, x => x.MiddleName, filters)
                .Where(x => x.LastName, x => x.LastName, filters)
                .WhereEnum(x => x.LinkType, x => x.LinkType, (RecipientLinkType x) => x, filters, (x1, x2) => x1 == x2)
                .WhereEnum(x => x.Status, x => x.Status, (EnvelopeStatus x) => x, filters, (x1, x2) => x1 == x2)
                .Where(x => x.StatusDate, x => x.StatusDate, filters)
                ;
        }

        [Transaction]
        internal IOrderedQueryable<T> SortCommon<T>(IOrderedQueryable<T> query, SortDTO sortDTO)
            where T : LinkedRecipientEnvelopeDTO
        {
            return query
                .Sort(x => x.EntityId, x => x.EntityId, sortDTO)
                .Sort(x => x.EnvelopeCode, x => x.EnvelopeCode, sortDTO)
                .Sort(x => x.EnvelopeId, x => x.EnvelopeId, sortDTO)
                .Sort(x => x.EquityHolderCode, x => x.EquityHolderCode, sortDTO)
                .Sort(x => x.DisplayName, x => x.DisplayName, sortDTO)
                .Sort(x => x.FirstName, x => x.FirstName, sortDTO)
                .Sort(x => x.MiddleName, x => x.MiddleName, sortDTO)
                .Sort(x => x.LastName, x => x.LastName, sortDTO)
                .Sort(x => x.LinkType, x => x.LinkType, sortDTO)
                .Sort(x => x.Status, x => x.Status, sortDTO)
                .Sort(x => x.StatusDate, x => x.StatusDate, sortDTO)
                ;
        }

        [Trace]
        internal virtual Expression<Func<T, DocumentPackageRecipientDynamic, DOCUMENT_ENVELOPE_RCPT_LINK, EnvelopeStatus?>> GetEnvelopeStatusSelector<T>(
            int companyId,
            int packageId,
            List<DynamicValidationContainer<T>> dynamicValidations,
            List<StaticValidationContainer> staticValidations,
            Expression<Func<T, string>> emailSelector)
        {
            Expression<Func<T, DocumentPackageRecipientDynamic, EnvelopeStatus>> recipientStatusValidator = (x, dpr) => EnvelopeStatus.Pending;
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, bool>> packageRecipientsValidator = x => true;
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, string>> recipientEmailSelector = this.GetStaticRecipientEmailSelector();

            foreach (Expression<Func<T, DocumentPackageRecipientDynamic, bool>> validation in dynamicValidations.Select(x => x.IsValid))
            {
                Expression<Func<T, DocumentPackageRecipientDynamic, EnvelopeStatus>> temp = (x, dpr) =>
                    !validation.Invoke(x, dpr)
                        ? EnvelopeStatus.Invalid
                        : recipientStatusValidator.Invoke(x, dpr);
                recipientStatusValidator = temp.Expand();
            }

            foreach (Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, bool>> validation in staticValidations.Select(x => x.IsValid))
            {
                Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, bool>> temp = x => !validation.Invoke(x) ? false : packageRecipientsValidator.Invoke(x);
                packageRecipientsValidator = temp.Expand();
            }

            var validAndEmails = _documentManagementDal.GetPackages(companyId, true)
                .AsExpandable()
                .Where(x => x.DOCUMENTPACKAGEID == packageId)
                .SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS)
                .Where(x => !(x is DocumentPackageRecipientDynamic))
                .Select(x => new
                {
                    valid = packageRecipientsValidator.Invoke(x),
                    email = recipientEmailSelector.Invoke(x)
                })
                .ToList();
            bool staticValid = validAndEmails.All(x => x.valid);
            var dupes = validAndEmails.Select(x => x.email).GroupBy(x => x).Any(x => x.Count() > 1);
            Expression<Func<T, bool>> dupeCheck = x => dupes;
            foreach (string email in validAndEmails.Select(x => x.email))
            {
                Expression<Func<T, bool>> inner = x => emailSelector.Invoke(x) == email || dupeCheck.Invoke(x);
                dupeCheck = inner.Expand();
            }

            return (x, dpr, erl) =>
                erl != null ? erl.DOCUMENT_ENVELOPE_RECIPIENT.DOCUMENT_ENVELOPE.EnvelopeStatus :
                !staticValid ? EnvelopeStatus.Invalid :
                dupeCheck.Invoke(x) ? EnvelopeStatus.Invalid :
                recipientStatusValidator.Invoke(x, dpr);
        }

        [Transaction]
        internal virtual Expression<Func<DOCUMENT_PACKAGE, DOCUMENT_PACKAGE_RECIPIENT, DOCUMENT_ENVELOPE, DOCUMENT_ENVELOPE_RECIPIENT, DOCUMENT_ENVELOPE_RCPT_LINK, int, DateTimeOffset?>> GetEnvelopeStatusDateSelector()
        {
            return (p, pr, e, er, erl, _) =>
                p is DocumentPackageDistribution ? (p as DocumentPackageDistribution).EFFECTIVEDATE :
                e != null ? e.DOCUMENT_ENVELOPE_EVENTS.Max(x => (DateTimeOffset?)x.TIMESTAMP) :
                null;
        }

        [Transaction]
        internal virtual List<DynamicValidationContainer<EMS_EQUITYHOLDER>> GetEquityHolderDynamicRecipientValidations(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            var beneficiarySelector = this.GetBaneficiaryIdsSelector();
            return new List<DynamicValidationContainer<EMS_EQUITYHOLDER>>()
            {
                new DynamicValidationContainer<EMS_EQUITYHOLDER>()
                {
                    IsValid = (x, dpr) => dpr.RecipientAuth == RecipientAuth.Portal,
                    Select = (x,dpr) =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(x),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Invalid authentication type. Participant Portal must be used for this recipient."
                    }
                }
            }
            .Concat(this.GetGeneralDynamicRecipientValidations<EMS_EQUITYHOLDER>(
                companyId,
                packageId,
                x => x.FIRSTNAME,
                x => x.LASTNAME,
                x => x.EMAILADDRESS,
                x => eqhDisplayName.Invoke(x),
                x => beneficiarySelector.Invoke(x)
                ))
            .ToList();
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<T>> GetStockOptionDynamicRecipientValidations<T>(int companyId, int packageId, Expression<Func<T, BS__EMS_OPTION_GRANT>> grantSelector)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            var beneficiarySelector = this.GetBaneficiaryIdsSelector();

            return new List<DynamicValidationContainer<T>>()
            {
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x,dpr) => dpr.RecipientAuth == RecipientAuth.Portal,
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(grantSelector.Invoke(x).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Invalid authentication type. Participant Portal must be used for this recipient."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x,dpr) => dpr.DOCUMENT_PACKAGE is DocumentPackageGrantAcceptance
                        ? (GrantActionSetup)grantSelector.Invoke(x).GRANTACTIONSETUPCODE != GrantActionSetup.None
                        : true,
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(grantSelector.Invoke(x).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x,dpr) => dpr.DOCUMENT_PACKAGE is DocumentPackageGrantAcceptance
                        ? dpr.DOCUMENT_PACKAGE.BS__EMS_COMPANY.EMS_COMPANY_EXTENDED.PPT_GRANT_ACCEPTANCE.ToUpper() == "Y"
                        : true,
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(grantSelector.Invoke(x).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    }
                }
            }
            .Concat(this.GetGeneralDynamicRecipientValidations<T>(
                companyId,
                packageId,
                x => grantSelector.Invoke(x).EMS_EQUITYHOLDER.FIRSTNAME,
                x => grantSelector.Invoke(x).EMS_EQUITYHOLDER.LASTNAME,
                x => grantSelector.Invoke(x).EMS_EQUITYHOLDER.EMAILADDRESS,
                x => eqhDisplayName.Invoke(grantSelector.Invoke(x).EMS_EQUITYHOLDER),
                x => beneficiarySelector.Invoke(grantSelector.Invoke(x).EMS_EQUITYHOLDER)
                ))
            .ToList();
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<T>> GetRsAwardDynamicRecipientValidations<T>(int companyId, int packageId, Expression<Func<T, EMS_RS_AWARD>> awardSelector)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            var beneficiarySelector = this.GetBaneficiaryIdsSelector();

            return new List<DynamicValidationContainer<T>>()
            {
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x,dpr) => dpr.RecipientAuth == RecipientAuth.Portal,
                    Select   = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(awardSelector.Invoke(x).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Invalid authentication type. Participant Portal must be used for this recipient."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x,dpr) => dpr.DOCUMENT_PACKAGE is DocumentPackageGrantAcceptance ? (GrantActionSetup)awardSelector.Invoke(x).GRANTACTIONSETUPCODE != GrantActionSetup.None : true,
                    Select   = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(awardSelector.Invoke(x).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x,dpr) => dpr.DOCUMENT_PACKAGE is DocumentPackageGrantAcceptance  ?
                        dpr.DOCUMENT_PACKAGE.BS__EMS_COMPANY.EMS_COMPANY_EXTENDED.PPT_GRANT_ACCEPTANCE.ToUpper() == "Y":
                        true,
                    Select   = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(awardSelector.Invoke(x).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    }
                }
            }
            .Concat(this.GetGeneralDynamicRecipientValidations<T>(
                companyId,
                packageId,
                x => awardSelector.Invoke(x).EMS_EQUITYHOLDER.FIRSTNAME,
                x => awardSelector.Invoke(x).EMS_EQUITYHOLDER.LASTNAME,
                x => awardSelector.Invoke(x).EMS_EQUITYHOLDER.EMAILADDRESS,
                x => eqhDisplayName.Invoke(awardSelector.Invoke(x).EMS_EQUITYHOLDER),
                x => beneficiarySelector.Invoke(awardSelector.Invoke(x).EMS_EQUITYHOLDER)
                ))
            .ToList();
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<T>> GetCompanyContactDynamicRecipientValidations<T>(int companyId, int packageId, Expression<Func<T, COMPANY_CONTACT>> ccSelector)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_CONTACT_INFO, string>> ciDisplayNameSelector = this.GetContactInfoValidationDisplayNameSelector();
            var beneficiarySelector = this.GetBaneficiaryIdsSelector();

            return this.GetGeneralDynamicRecipientValidations<T>(
                companyId,
                packageId,
                x => ccSelector.Invoke(x).EquityHolder != null ? ccSelector.Invoke(x).EquityHolder.FIRSTNAME : ccSelector.Invoke(x).ContactInfo.FIRSTNAME,
                x => ccSelector.Invoke(x).EquityHolder != null ? ccSelector.Invoke(x).EquityHolder.LASTNAME : ccSelector.Invoke(x).ContactInfo.LASTNAME,
                x => ccSelector.Invoke(x).EquityHolder != null ? ccSelector.Invoke(x).EquityHolder.EMAILADDRESS : ccSelector.Invoke(x).ContactInfo.EMAILADDRESS,
                x => ccSelector.Invoke(x).EquityHolder != null ? eqhDisplayName.Invoke(ccSelector.Invoke(x).EquityHolder) : ciDisplayNameSelector.Invoke(ccSelector.Invoke(x).ContactInfo),
                x => context.BS__LOOKUP_VALUES.Take(0)
                );
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<BS__EMS_STOCK_OPTION_EXERCISE>> GetStockOptionExerciseDynamicRecipientValidations(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            return this.GetStockOptionDynamicRecipientValidations(companyId, packageId, (BS__EMS_STOCK_OPTION_EXERCISE x) => x.BS__EMS_OPTION_GRANT)
                .ToList();
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<EMS_RS_TAXABLE_EVENT>> GetRsTaxableEventDynamicRecipientValidations(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            return this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_RS_TAXABLE_EVENT x) => x.EMS_RS_AWARD)
                .ToList();
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<EMS_STOCK_REPURCHASE>> GetStockRepurchaseDynamicRecipientValidations(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            return this.GetRsAwardDynamicRecipientValidations(companyId, packageId, (EMS_STOCK_REPURCHASE x) => x.EMS_RS_AWARD)
                .ToList();
        }

        [Trace]
        internal virtual List<DynamicValidationContainer<EMS_SEEDCAPITAL_SECURITY_ISSUE>> GetSeedCapitalSecurityIssueDynamicRecipientValidations(int companyId, int packageId)
        {
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayName = this.GetEquityHolderValidationDisplayNameSelector();
            var beneficiarySelector = this.GetBaneficiaryIdsSelector();

            return new List<DynamicValidationContainer<EMS_SEEDCAPITAL_SECURITY_ISSUE>>()
            {
                new DynamicValidationContainer<EMS_SEEDCAPITAL_SECURITY_ISSUE>()
                {
                    IsValid = (x,dpr) => dpr.RecipientAuth == RecipientAuth.Portal,
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Invalid authentication type. Participant Portal must be used for this recipient."
                    }
                },
                new DynamicValidationContainer<EMS_SEEDCAPITAL_SECURITY_ISSUE>()
                {
                    IsValid = (x,dpr) => dpr.DOCUMENT_PACKAGE is DocumentPackageSeedCapitalAcceptance?
                        dpr.DOCUMENT_PACKAGE.BS__EMS_COMPANY.EMS_COMPANY_EXTENDED.PPT_GRANT_ACCEPTANCE.ToUpper() == "Y":
                        true,
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Grant Acceptance is disabled, go to Settings > Company > Configure Participant Portal to enable feature."
                    }
                },
                new DynamicValidationContainer<EMS_SEEDCAPITAL_SECURITY_ISSUE>()
                {
                    IsValid = (x,dpr) => dpr.DOCUMENT_PACKAGE is DocumentPackageSeedCapitalAcceptance ? (GrantActionSetup)x.GRANTACTIONSETUPCODE != GrantActionSetup.None : true,
                    Select   = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = @"Grant Action Setup is ""None""."
                    }
                }
            }
            .Concat(this.GetGeneralDynamicRecipientValidations<EMS_SEEDCAPITAL_SECURITY_ISSUE>(
                companyId,
                packageId,
                x => x.EMS_EQUITYHOLDER.FIRSTNAME,
                x => x.EMS_EQUITYHOLDER.LASTNAME,
                x => x.EMS_EQUITYHOLDER.EMAILADDRESS,
                x => eqhDisplayName.Invoke(x.EMS_EQUITYHOLDER),
                x => beneficiarySelector.Invoke(x.EMS_EQUITYHOLDER)
                ))
            .ToList();
        }

        [Trace]
        private List<DynamicValidationContainer<T>> GetGeneralDynamicRecipientValidations<T>(
            int companyId,
            int packageId,
            Expression<Func<T, string>> firstNameSelector,
            Expression<Func<T, string>> lastNameSelector,
            Expression<Func<T, string>> emailSelector,
            Expression<Func<T, string>> displayNameSelector,
            Expression<Func<T, IEnumerable<BS__LOOKUP_VALUE>>> beneficiariesSelector
            )
        {
            Expression<Func<string, string, decimal?>> F_REGEXP_INSTR = _oracleFunctions.F_REGEXP_INSTR;
            Expression<Func<string, bool>> emailValidator = x => x != null && F_REGEXP_INSTR.Invoke(x, ConstantProvider.SimpleEmailRegexPattern) > 0;
            Expression<Func<RecipientAuth, string>> authTypeTranslator = this.GetEnumToNameTranslation<RecipientAuth>((x1, x2) => x1 == x2);
            Expression<Func<string, string, string>> F_CONCAT = _oracleFunctions.F_CONCAT;
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, string>> staticEmailSelector = this.GetStaticRecipientEmailSelector();

            var packageRecipientsQuery = _documentManagementDal.GetPackages(companyId, true)
                 .AsNoTracking()
                 .AsExpandable()
                 .Where(x => x.DOCUMENTPACKAGEID == packageId)
                 .SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS);

            var packageRecipientEmails = packageRecipientsQuery
                 .Select(staticEmailSelector)
                 .ToList();

            var requiredBeneficiaries = packageRecipientsQuery
                 .OfType<DocumentPackageRecipientDynamic>()
                 .Where(e => e.OPTIONAL != "Y")
                 .SelectMany(e => e.DOCUMENT_PKG_RCPT_LINKS)
                 .OfType<DocumentPackageRecipientLinkBeneficiary>()
                 .Select(x => x.LOOKUPID)
                 .ToList();

            Expression<Func<T, bool>> dupeEmailValidator = x => true;
            foreach (string email in packageRecipientEmails.Where(x => !string.IsNullOrWhiteSpace(x)))
            {
                Expression<Func<T, bool>> inner = x => email.ToUpper() != emailSelector.Invoke(x).ToUpper() && dupeEmailValidator.Invoke(x);
                dupeEmailValidator = inner.Expand();
            }

            var dynamicValidationList = new List<DynamicValidationContainer<T>>()
            {
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x, dpr) => firstNameSelector.Invoke(x) != null,
                    Select = (x, dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = displayNameSelector.Invoke(x),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "First Name is required."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x, dpr) => lastNameSelector.Invoke(x) != null,
                    Select = (x, dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = displayNameSelector.Invoke(x),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Last Name is required."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x, dpr) => emailValidator.Invoke(emailSelector.Invoke(x)),
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = displayNameSelector.Invoke(x),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = F_CONCAT.Invoke("Invalid email. Valid email required for ", F_CONCAT.Invoke(authTypeTranslator.Invoke(dpr.RecipientAuth), "."))
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x, dpr) => emailSelector.Invoke(x).Length <= 120,
                    Select = (x,dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = displayNameSelector.Invoke(x),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Email address must not exceed 120 characters."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x, dpr) => emailSelector.Invoke(x) != null ? dupeEmailValidator.Invoke(x) : true,
                    Select = (x, dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = displayNameSelector.Invoke(x),
                        RecipientIndex = (int)dpr.RECIPIENTINDEX,
                        RecipientRole = dpr.RecipientRole,
                        SignOrder = (int)dpr.SIGNORDER,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }
                },
                new DynamicValidationContainer<T>()
                {
                    IsValid = (x, dpr) => dpr.DOCUMENT_PACKAGE.DOCUMENT_PACKAGE_DOCUMENTS.Any(),
                    Select = (x, dpr) => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = null,
                        RecipientIndex = 0,
                        RecipientRole = 0,
                        SignOrder = 0,
                        ValidationMessage = "Package requires at least one document."
                    }
                },
            };
            List<DynamicValidationContainer<T>> dynamicBeneficiariesValidationList = requiredBeneficiaries.Select(requiredBeneficiaryId => new DynamicValidationContainer<T>()
            {
                IsValid = (x, dpr) => beneficiariesSelector.Invoke(x).Any(t => t.LOOKUPID == requiredBeneficiaryId),
                Select = (x, dpr) => new LinkedEnvelopeValidationDTO()
                {
                    DisplayName = displayNameSelector.Invoke(x),
                    RecipientIndex = (int)dpr.RECIPIENTINDEX,
                    RecipientRole = dpr.RecipientRole,
                    SignOrder = (int)dpr.SIGNORDER,
                    ValidationMessage = F_CONCAT.Invoke(
                        "Missing required contact: ",
                        context.BS__LOOKUP_VALUES.FirstOrDefault(l => l.LOOKUPID == requiredBeneficiaryId).VALUE
                                ),
                }
            }).ToList();

            return dynamicValidationList.Concat(dynamicBeneficiariesValidationList).ToList();
        }

        [Trace]
        private Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, string>> GetStaticRecipientEmailSelector()
        {
            return x => x is DocumentPackageRecipientCompanyContact
                        ? (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder != null
                            ? (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder.EMAILADDRESS
                            : (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo.EMAILADDRESS
                        : x is DocumentPackageRecipientEquityHolder
                            ? (x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER.EMAILADDRESS
                            : null;
        }

        [Transaction]
        internal virtual List<StaticValidationContainer> GetStaticRecipientValidations()
        {
            return new List<StaticValidationContainer>()
            {
                new StaticValidationContainer()
                {
                    IsValid = x =>  x is DocumentPackageRecipientCompanyContact || x is DocumentPackageRecipientEquityHolder || x is DocumentPackageRecipientDynamic,
                    Select   = x => new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = null,
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = "Recipient Type Is Not Supported"
                    }
                }
            }
            .Concat(this.GetStaticCompanyContactRecipientValidations())
            .Concat(this.GetStaticEquityHolderRecipientValidations())
            .ToList();
        }

        [Trace]
        private List<StaticValidationContainer> GetStaticCompanyContactRecipientValidations()
        {
            Expression<Func<string, string, decimal?>> F_REGEXP_INSTR = _oracleFunctions.F_REGEXP_INSTR;
            Expression<Func<string, string, string>> F_CONCAT = _oracleFunctions.F_CONCAT;

            Expression<Func<string, bool>> emailValidator = x => x != null && F_REGEXP_INSTR.Invoke(x, ConstantProvider.SimpleEmailRegexPattern) > 0;
            Expression<Func<string, bool>> phoneValidator = x => x != null && F_REGEXP_INSTR.Invoke(x, ConstantProvider.SimpleE164PhoneRegexPattern) > 0;

            Expression<Func<BS__EMS_CONTACT_INFO, string>> ciDisplayNameSelector = x => F_CONCAT.Invoke(x.LASTNAME, F_CONCAT.Invoke(", ", x.FIRSTNAME)).Trim();

            Expression<Func<RecipientAuth, string>> authTypeTranslator = this.GetEnumToNameTranslation<RecipientAuth>((x1, x2) => x1 == x2);
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayNameSelector = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<EMS_EQUITYHOLDER, string, DateTime, EMS_EQUITYHOLDER_LOCATION>> eqhLocationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();

            return new List<StaticValidationContainer>()
            {
                new StaticValidationContainer()
                {
                    IsValid = x => x is DocumentPackageRecipientCompanyContact && (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo != null ?
                        emailValidator.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo.EMAILADDRESS) :
                        true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = ciDisplayNameSelector.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = F_CONCAT.Invoke( "Invalid email. Valid email required for ", F_CONCAT.Invoke(authTypeTranslator.Invoke(x.RecipientAuth), "."))
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x => x is DocumentPackageRecipientCompanyContact && (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder != null ?
                        emailValidator.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder.EMAILADDRESS) :
                        true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = F_CONCAT.Invoke( "Invalid email. Valid email required for ", F_CONCAT.Invoke(authTypeTranslator.Invoke(x.RecipientAuth), "."))
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x=> x.RecipientAuth == RecipientAuth.SmsTwoFactor && x is DocumentPackageRecipientCompanyContact && (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo != null ?
                        phoneValidator.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo.CELLPHONE) :
                        true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = ciDisplayNameSelector.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = F_CONCAT.Invoke( "Invalid mobile phone. Valid mobile phone required for ", F_CONCAT.Invoke(authTypeTranslator.Invoke(x.RecipientAuth), "."))
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x=> x.RecipientAuth == RecipientAuth.SmsTwoFactor && x is DocumentPackageRecipientCompanyContact && (x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder != null ?
                        phoneValidator.Invoke(eqhLocationSelector.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder, "R", DateTime.Now).CELLPHONE) :
                        true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = F_CONCAT.Invoke( "Invalid mobile phone. Valid mobile phone required for ", F_CONCAT.Invoke(authTypeTranslator.Invoke(x.RecipientAuth), "."))
                    }
                },
            };
        }

        [Trace]
        private List<StaticValidationContainer> GetStaticEquityHolderRecipientValidations()
        {
            Expression<Func<string, string, decimal?>> F_REGEXP_INSTR = _oracleFunctions.F_REGEXP_INSTR;
            Expression<Func<string, string, string>> F_CONCAT = _oracleFunctions.F_CONCAT;

            Expression<Func<string, bool>> emailValidator = x => x != null && F_REGEXP_INSTR.Invoke(x, ConstantProvider.SimpleEmailRegexPattern) > 0;
            Expression<Func<string, bool>> phoneValidator = x => x != null && F_REGEXP_INSTR.Invoke(x, ConstantProvider.SimpleE164PhoneRegexPattern) > 0;

            Expression<Func<BS__EMS_CONTACT_INFO, string>> ciDisplayNameSelector = x => F_CONCAT.Invoke(x.LASTNAME, F_CONCAT.Invoke(", ", x.FIRSTNAME)).Trim();

            Expression<Func<RecipientAuth, string>> authTypeTranslator = this.GetEnumToNameTranslation<RecipientAuth>((x1, x2) => x1 == x2);
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayNameSelector = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<EMS_EQUITYHOLDER, string, DateTime, EMS_EQUITYHOLDER_LOCATION>> eqhLocationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();


            return new List<StaticValidationContainer>()
            {
                new StaticValidationContainer()
                {
                    IsValid = x => x is DocumentPackageRecipientEquityHolder
                        ? (x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER.FIRSTNAME != null
                        : true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = "First Name is required."
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x => x is DocumentPackageRecipientEquityHolder
                        ? (x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER.LASTNAME != null
                        : true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = "Last Name is required."
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x =>  x is DocumentPackageRecipientEquityHolder  ? emailValidator.Invoke((x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER.EMAILADDRESS) : true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = F_CONCAT.Invoke( "Invalid email. Valid email required for ", F_CONCAT.Invoke(authTypeTranslator.Invoke(x.RecipientAuth), "."))
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x => x is DocumentPackageRecipientEquityHolder
                        ? (x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER.EMAILADDRESS.Length <= 120
                        : true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = "Email address must not exceed 120 characters."
                    }
                },
                new StaticValidationContainer()
                {
                    IsValid = x => x is DocumentPackageRecipientEquityHolder ? x.RecipientAuth == RecipientAuth.Portal : true,
                    Select = x =>  new LinkedEnvelopeValidationDTO()
                    {
                        DisplayName = eqhDisplayNameSelector.Invoke((x as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER),
                        RecipientIndex = (int)x.RECIPIENTINDEX,
                        RecipientRole = x.RecipientRole,
                        SignOrder = (int)x.SIGNORDER,
                        ValidationMessage = "Invalid authentication type. Participant Portal must be used for this recipient."
                    }
                },
            };
        }

        [Trace]
        private Expression<Func<T, string>> GetEnumToNameTranslation<T>(Expression<Func<T, T, bool>> comparator)
            where T : Enum
        {
            return Enum.GetValues(typeof(T))
                  .OfType<T>()
                  .Select(x =>
                  {
                      var stringValue = x.ToString();
                      Expression<Func<T, string>> selector = x1 => comparator.Invoke(x, x1) ? stringValue : null;
                      return selector;
                  })
                  .Aggregate((x1, x2) => (x3 => x2.Invoke(x3) ?? x1.Invoke(x3)))
                  .Expand();
        }

        [Trace]
        private IQueryable<LinkedEnvelopeValidationDTO> GetDynamicRecipientValidations<TPrl, TKey, TEntity>(int companyId, int packageId,
            IQueryable<TEntity> entities,
            List<DynamicValidationContainer<TEntity>> valdiations,
            Expression<Func<TPrl, TKey>> prlKeySelector,
            Expression<Func<TEntity, bool>> entitySelector,
            Expression<Func<TEntity, TKey>> entityKeySelector,
            Expression<Func<TEntity, string>> displayNameSelector,
            Expression<Func<TEntity, string>> entityEmailSelector)
            where TPrl : DOCUMENT_PKG_RCPT_LINK
        {
            Expression<Func<string, bool>> stringIsNullOrWhitespace = this.StringIsNullOrWhitespace();
            IQueryable<DOCUMENT_PACKAGE> package = _documentManagementDal.GetPackages(companyId, true).Where(x => x.DOCUMENTPACKAGEID == packageId).AsNoTracking().AsExpandable();
            IQueryable<DocumentPackageRecipientDynamic> dynamicRecipient = package.SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>());
            var prls = dynamicRecipient.SelectMany(x => x.DOCUMENT_PKG_RCPT_LINKS.OfType<TPrl>())
                .Join(entities.Where(entitySelector), prlKeySelector, entityKeySelector, (x1, x2) => new { prl = x1, entity = x2 });

            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, string>> staticEmailSelector = this.GetStaticRecipientEmailSelector();

            return validations().Aggregate((x1, x2) => x1.Concat(x2));

            IEnumerable<IQueryable<LinkedEnvelopeValidationDTO>> validations()
            {
                foreach (DynamicValidationContainer<TEntity> v in valdiations)
                {
                    Expression<Func<TEntity, DocumentPackageRecipientDynamic, bool>> isValid = v.IsValid;
                    Expression<Func<TEntity, DocumentPackageRecipientDynamic, LinkedEnvelopeValidationDTO>> selector = v.Select;

                    yield return prls.Where(x => !isValid.Invoke(x.entity, x.prl.DocumentPackageRecipentDynamic))
                        .Select(x => selector.Invoke(x.entity, x.prl.DocumentPackageRecipentDynamic));
                }
            }
        }

        [Trace]
        private IQueryable<LinkedEnvelopeValidationDTO> GetStaticRecipientValidations(int companyId, int packageId, IQueryable<string> dynamicRecipientEmails)
        {
            Expression<Func<string, bool>> stringIsNullOrWhitespace = this.StringIsNullOrWhitespace();
            Expression<Func<EMS_EQUITYHOLDER, string>> eqhDisplayNameSelector = this.GetEquityHolderValidationDisplayNameSelector();
            Expression<Func<BS__EMS_CONTACT_INFO, string>> ciDisplayNameSelector = this.GetContactInfoValidationDisplayNameSelector();
            IQueryable<DOCUMENT_PACKAGE> package = _documentManagementDal.GetPackages(companyId, true).Where(x => x.DOCUMENTPACKAGEID == packageId).AsNoTracking().AsExpandable();
            IQueryable<DOCUMENT_PACKAGE_RECIPIENT> recipients = package.SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS);
            Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, string>> staticEmailSelector = this.GetStaticRecipientEmailSelector();

            return validations().Aggregate((x1, x2) => x1.Concat(x2));

            IEnumerable<IQueryable<LinkedEnvelopeValidationDTO>> validations()
            {
                foreach (StaticValidationContainer v in this.GetStaticRecipientValidations())
                {
                    Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, bool>> isValid = v.IsValid;
                    Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, LinkedEnvelopeValidationDTO>> selector = v.Select;

                    yield return recipients.Where(x => !isValid.Invoke(x)).Select(x => selector.Invoke(x));
                }

                // Consider dynamic emails for duplicates, but do not return a validation for the dynamic recipient
                yield return recipients.OfType<DocumentPackageRecipientDynamic>()
                    .Join(dynamicRecipientEmails.Where(x1 => !stringIsNullOrWhitespace.Invoke(x1)), x => true, x => true, (x1, x2) => new { recipient = x1 as DOCUMENT_PACKAGE_RECIPIENT, email = x2 })
                    .Concat(recipients.Where(x => !(x is DocumentPackageRecipientDynamic)).Select(x => new { recipient = x, email = staticEmailSelector.Invoke(x) }))
                    .GroupBy(x => x.email)
                    .Where(x => x.Count() > 1)
                    .SelectMany(x => x.Where(x1 => !(x1.recipient is DocumentPackageRecipientDynamic)).Select(x1 => new LinkedEnvelopeValidationDTO
                    {
                        DisplayName = x1.recipient is DocumentPackageRecipientEquityHolder ? eqhDisplayNameSelector.Invoke((x1.recipient as DocumentPackageRecipientEquityHolder).EMS_EQUITYHOLDER) :
                            (x1.recipient as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder != null ? eqhDisplayNameSelector.Invoke((x1.recipient as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.EquityHolder) :
                            ciDisplayNameSelector.Invoke((x1.recipient as DocumentPackageRecipientCompanyContact).COMPANY_CONTACT.ContactInfo),
                        RecipientIndex = (int)x1.recipient.RECIPIENTINDEX,
                        RecipientRole = x1.recipient.RecipientRole,
                        SignOrder = (int)x1.recipient.SIGNORDER,
                        ValidationMessage = "Duplicate email. Email address may not be a duplicate of another recipient."
                    }));
            }
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, IEnumerable<BS__LOOKUP_VALUE>>> GetBaneficiaryIdsSelector()
        {
            return x => x.EQUITYHOLDER_COMPANY_CONTACTS.Where(c => c.COMPANY_CONTACT.ISACTIVE == "Y").Select(c => c.LOOKUP_VALUE);
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, string>> GetEquityHolderValidationDisplayNameSelector()
        {
            var F_CONCAT = _oracleFunctions.F_CONCAT;
            return x => F_CONCAT.Invoke(x.LASTNAME, F_CONCAT.Invoke(", ", x.FIRSTNAME));
        }

        [Trace]
        private Expression<Func<BS__EMS_CONTACT_INFO, string>> GetContactInfoValidationDisplayNameSelector()
        {
            var F_CONCAT = _oracleFunctions.F_CONCAT;
            return x => F_CONCAT.Invoke(x.LASTNAME, F_CONCAT.Invoke(", ", x.FIRSTNAME));
        }

        [Trace]
        private Expression<Func<string, bool>> StringIsNullOrWhitespace() => x => x == null || x.Trim() == string.Empty;
        #endregion

        public async Task<ISaveResult> AddReleaseSubmission(ReleaseSubmission releaseSubmission, CancellationToken cancellationToken = default)
        {
            var result = new SaveResult();

            // check if the package exists
            // TODO move into transaction?
            var packageExists = await _documentManagementDal
                .GetPackages(releaseSubmission.CompanyId, false)
                .AnyAsync(x => x.DOCUMENTPACKAGEID == releaseSubmission.PackageId, cancellationToken);

            if (!packageExists)
            {
                result.Errors.Add("Package not found.");
                return result;
            }

            // Filter out duplicates that may come from the user.
            // This may happen when they select voided and pending envelopes.
            var items = releaseSubmission.Items.Distinct();

            using (var transaction = context.BeginTransaction())
            {
                try
                {
                    // Get existing items from the queue
                    var existing = context.DOCUMENT_ENVELOPE_RELEASE_QUEUE
                        .Where(x => x.PACKAGEID == releaseSubmission.PackageId
                                 && x.RECIPIENTDYNAMICTYPE == releaseSubmission.RecipientDynamicType)
                        .AsEnumerable()
                        .Where(x => items.Any(l => x.ENTITYID == l.EntityId && x.LINKTYPE == l.LinkType))
                        .ToList();

                    var queueItemTimeout = DateTime.Now - TimeSpan.FromHours(3);

                    // remove items from queue that were reviously queued, errored out or timed out
                    var toDelete = existing.Where(x => x.STATUS != QueueStatus.InProgress
                                                    || x.STATUSDATETIME < queueItemTimeout);
                    context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.RemoveRange(toDelete);
                    result.RecordsChanged += await context.SaveChangesAsync(cancellationToken);

                    // add new items and re-add deleted items
                    var entities = items
                        .Where(x => !existing.Any(x1 => x1.ENTITYID == x.EntityId
                                                     && x1.LINKTYPE == x.LinkType
                                                     && x1.STATUS == QueueStatus.InProgress
                                                     && x1.STATUSDATETIME >= queueItemTimeout))
                        .Select(entity => new DOCUMENT_ENVELOPE_RELEASE_QUEUE()
                        {
                            PACKAGEID = releaseSubmission.PackageId,
                            USERID = releaseSubmission.UserId,
                            ROLEID = releaseSubmission.RoleId,
                            RECIPIENTDYNAMICTYPE = releaseSubmission.RecipientDynamicType,
                            LINKTYPE = entity.LinkType,
                            ENTITYID = entity.EntityId,
                            STATUSDATETIME = DateTime.Now,
                        }).ToList();

                    // add entities, save changes and commit
                    var created = context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.AddRange(entities);
                    result.RecordsChanged += await context.SaveChangesAsync(cancellationToken);
                    result.CreatedIds.AddRange(created.Select(x => x.ID));
                    transaction.Commit();
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Error queueing envelope release for package {PackageId}", releaseSubmission.PackageId);
                    result.AddError("Error during save operation");
                    transaction.Rollback();
                }
            }

            return result;
        }

        public ISaveResult SetEnvelopeReleaseQueueStatus(int id, QueueStatus queueStatus)
        {
            var entity = context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.Single(x => x.ID == id);
            entity.STATUS = queueStatus;
            entity.STATUSDATETIME = DateTime.Now;
            var recordsChanged = context.SaveChanges();
            return new SaveResult(recordsChanged);
        }

        /// <summary>
        /// Returnes the first release item from the queue based on its rank, or null if the queue is empty.
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="companyId"></param>
        /// <returns>Next ReleaseQueueItem or null</returns>
        public ReleaseQueueItem GetFirstEnvelopeReleaseItem()
        {
            var query = GetEnvelopeReleaseQueueQuery()
                .Where(x => x.Status == QueueStatus.Queued);

            var entities = query.FirstOrDefault();
            return entities;
        }

        public ISaveResult DeleteEnvelopeReleaseQueue(int id)
        {
            var entities = context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.Where(x => x.ID == id);
            context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.RemoveRange(entities);
            var recordsChanged = context.SaveChanges();
            return new SaveResult(recordsChanged);
        }

        [Transaction]
        public async Task<List<ReleaseQueueItem>> GetEnvelopeReleaseQueue(
            int? companyId, CancellationToken cancellationToken = default)
        {
            var query = GetEnvelopeReleaseQueueQuery()
                .Where(x => x.CompanyId == companyId || companyId == null);
            var result = await query.ToListAsync(cancellationToken);
            return result;
        }

        [Trace]
        private IQueryable<ReleaseQueueItem> GetEnvelopeReleaseQueueQuery()
        {
            var packageTypeSelector = _documentManagementDal.GetPackageTypeSelector();

            var query = context.DOCUMENT_ENVELOPE_RELEASE_QUEUE.AsExpandable()
                .GroupBy(x => x.DOCUMENT_PACKAGE.DOCUMENTPACKAGEID, (groupdId, v) => new { groupdId, v })
                .Select(x => new
                {
                    QueueItemsWithRank = x.v.Select(v2 => new
                    {
                        Rank = x.v.Count(v3 => v3.ID < v2.ID),
                        QueueItem = v2
                    }),
                    x.groupdId
                })
                .SelectMany(x => x.QueueItemsWithRank)
                .OrderBy(x => x.Rank)
                .ThenBy(x => x.QueueItem.ID)
                .Select(x => new ReleaseQueueItem()
                {
                    CompanyId = (int)x.QueueItem.DOCUMENT_PACKAGE.COMPANYID,
                    CompanyName = x.QueueItem.DOCUMENT_PACKAGE.BS__EMS_COMPANY.COMPANYNAME,
                    CreateDateTime = x.QueueItem.CREATEDATETIME,
                    EntityId = x.QueueItem.ENTITYID,
                    Id = x.QueueItem.ID,
                    LinkType = x.QueueItem.LINKTYPE,
                    PackageId = (int)x.QueueItem.PACKAGEID,
                    PackageName = x.QueueItem.DOCUMENT_PACKAGE.NAME,
                    PackageType = packageTypeSelector.Invoke(x.QueueItem.DOCUMENT_PACKAGE),
                    Rank = x.Rank,
                    RecipientDynamicType = x.QueueItem.RECIPIENTDYNAMICTYPE,
                    Status = x.QueueItem.STATUS,
                    StatusDateTime = x.QueueItem.STATUSDATETIME,
                    UserId = x.QueueItem.USERID.HasValue ? x.QueueItem.USERID.Value : 0,
                    RoleId = x.QueueItem.ROLEID.HasValue ? x.QueueItem.ROLEID.Value : 0,
                });

            return query;
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, IList<EquityHolderBeneficiaryDTO>>> GetBeneficiarySelector()
        {
            var authTypeTranslator = this.GetEnumToNameTranslation<RecipientAuth>((x1, x2) => x1 == x2);

            //TODO must select into business object, not DTO object!!!
            return x => x.EQUITYHOLDER_COMPANY_CONTACTS
                .Where(c => c.COMPANY_CONTACT.ISACTIVE == "Y")
                .Select(c => new EquityHolderBeneficiaryDTO()
                {
                    Lookup = new LookupValueDTO()
                    {
                        Id = (int)c.LOOKUPID,
                        Value = c.LOOKUP_VALUE.VALUE,
                        Description = c.LOOKUP_VALUE.DESCRIPTION,
                    },
                    Contact = new CompanyContactDTO()
                    {
                        FirstName = c.COMPANY_CONTACT.ContactInfo.FIRSTNAME,
                        LastName = c.COMPANY_CONTACT.ContactInfo.LASTNAME,
                        Email = c.COMPANY_CONTACT.ContactInfo.EMAILADDRESS,
                        Phone = c.COMPANY_CONTACT.ContactInfo.CELLPHONE,
                        AuthType = authTypeTranslator.Invoke(c.COMPANY_CONTACT.RecipientAuthType),
                    }
                }).ToList();
        }

        private class EnvelopeRecipientDataContainer
        {
            public EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
            public EMS_SEEDCAPITAL_SECURITY_ISSUE EMS_SEEDCAPITAL_SECURITY_ISSUE { get; set; }
            public BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }
            public EMS_RS_AWARD EMS_RS_AWARD { get; set; }
            public BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
            public COMPANY_CONTACT COMPANY_CONTACT { get; set; }
            public DOCUMENT_ENVELOPE_RCPT_LINK DOCUMENT_ENVELOPE_RCPT_LINK { get; set; }
            public DOCUMENT_ENVELOPE_RECIPIENT DOCUMENT_ENVELOPE_RECIPIENT { get; set; }
            public BS__EMS_STOCK_OPTION_EXERCISE BS__EMS_STOCK_OPTION_EXERCISE { get; set; }
            public EMS_RS_TAXABLE_EVENT EMS_RS_TAXABLE_EVENT { get; set; }
            public EMS_STOCK_REPURCHASE EMS_STOCK_REPURCHASE { get; set; }
        }

        internal class StaticValidationContainer
        {
            public Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, bool>> IsValid { get; set; }

            public Expression<Func<DOCUMENT_PACKAGE_RECIPIENT, LinkedEnvelopeValidationDTO>> Select { get; set; }
        }

        internal class DynamicValidationContainer<T>
        {
            public Expression<Func<T, DocumentPackageRecipientDynamic, bool>> IsValid;

            public Expression<Func<T, DocumentPackageRecipientDynamic, LinkedEnvelopeValidationDTO>> Select;

        }
    }
}
