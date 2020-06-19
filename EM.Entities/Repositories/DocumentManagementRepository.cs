using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Documents;
using EM.Entities.Documents.Enums;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities;
using EM.Utilities.Extensions;
using Oracle.ManagedDataAccess.Client;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.IO;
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
        private readonly ICommunicationRepository _communicationRepository;

        public DocumentManagementRepository(IOracleContext databaseContext, LookUpCategoryTranslator lookUpCategoryTranslator, ICommunicationRepository communicationRepository) : base(databaseContext)
        {
            _lookUpCategoryTranslator = lookUpCategoryTranslator;
            _communicationRepository = communicationRepository;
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

        public T GetPackage<T>(decimal companyId, decimal id, IDocumentPackageQueryContainer<T> queryContainer) where T : QueryResult
        {
            T package = this.GetPackagesQuery(companyId, queryContainer)
                .FirstOrDefault(t => t.Id == id);

            return package;
        }

        public (int totalData, List<T> packages) GetPackages<T>(int companyId, int pageSize, int page,
            IDocumentPackageQueryContainer<T> queryContainer,
            List<Expression<Func<T, bool>>> filters,
            Func<IQueryable<T>, IQueryable<T>> sorter) where T : QueryResult
        {
            var query = this.GetPackagesQuery(companyId, queryContainer);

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

        #region Merge Tags

        //DEVNOTE: The caller of this method is reponsible to have the oracle connection in open state and disposing it once done.
        //This method is inspired from existing CommunicationRepository -> GetMergeTypeDocument, kept in close to original. 
        public Document GetMergedDocument(string returnType, Document document, string grantType,
         int grantId, int companyId, Dictionary<string, string> signatureReplacementTags)
        {
            var conn = context.Database.Connection as OracleConnection;
            if(conn.State == 0)
            {
                conn.Open();
            }

                _communicationRepository.GenerateGrantMergeTable(returnType, grantType, grantId, companyId);
                var documentMergeInfo = _communicationRepository.GetDocumentMergeInfo(1);
                var documentMergeFields = _communicationRepository.GetDocumentMergeFields(1);

                var dt = new DataTable();

                using (var cmd = new OracleCommand(documentMergeInfo.MergeSQL, context.Database.Connection as OracleConnection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                        reader.Close();
                    }
                }

                foreach (DataRow row in dt.Rows)
                {
                    row[1] = row[1].ToString().Trim();
                }

                if (document.ContentType.Contains("doc") || document.ContentType.Contains("docx") || document.ContentType.Contains("msword"))
                {
                    using (var memStream = new MemoryStream(document.Data))
                    {
                        WordDocument wordDocument = new WordDocument(memStream, FormatType.Docx);

                        foreach (DataRow row in dt.Rows)
                        {
                            var searchTag = documentMergeInfo.BeginMarker +
                                            documentMergeFields[row.ItemArray[0].ToString().ToLower()] +
                                            documentMergeInfo.EndMarker;
                            wordDocument.Replace(searchTag, row.ItemArray[1].ToString(), false, false);
                        }

                        //replacement tags from library 
                        foreach(KeyValuePair<string, string> tag in signatureReplacementTags)
                        {
                            var searchTag = documentMergeInfo.BeginMarker + tag.Key + documentMergeInfo.EndMarker;
                            wordDocument.Replace(searchTag, tag.Value, false, false);

                            TextSelection[] textSelections = wordDocument.FindAll(tag.Value, false, true);
                            foreach (TextSelection textSelection in textSelections)
                            {
                                //Gets the found text as single text range and sets highlight color
                                WTextRange textRange = textSelection.GetAsOneRange();
                                textRange.CharacterFormat.TextColor = Color.Transparent;
                            }
                        }

                        var stream = new MemoryStream();
                        wordDocument.Save(stream, FormatType.Docx);

                        if (returnType == "Word")
                        {
                            using (var reader = new StreamReader(stream))
                            {
                                reader.BaseStream.CopyTo(stream);
                                document.Data = stream.ToArray();
                                return document;
                            }
                        }
                        else if (returnType == "PDF")
                        {
                            DocToPDFConverter converter = new DocToPDFConverter();
                            PdfDocument pdfDocument = converter.ConvertToPDF(wordDocument);
                            var PDFStream = new MemoryStream();
                            pdfDocument.Save(PDFStream);

                            pdfDocument.Close(true);

                            wordDocument.Close();
                            using (StreamReader sr = new StreamReader(PDFStream))
                            {
                                sr.BaseStream.CopyTo(PDFStream);
                                document.Data = PDFStream.ToArray();
                                return document;
                            }
                        }
                    }
                }
                else
                {
                    // create merged document with HTML 
                    var MergeDoc = "";
                    foreach (var x in document.Data)
                    {
                        MergeDoc += (char)x;
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var searchTag = documentMergeInfo.BeginMarker + documentMergeFields[row.ItemArray[0].ToString().ToLower()] + documentMergeInfo.EndMarker;
                        MergeDoc = MergeDoc.Replace(searchTag, row.ItemArray[1].ToString());
                    }
                    //replacement tags from library 
                    foreach (KeyValuePair<string, string> tag in signatureReplacementTags)
                    {
                        var searchTag = documentMergeInfo.BeginMarker + tag.Key + documentMergeInfo.EndMarker;
                        MergeDoc = MergeDoc.Replace(searchTag, tag.Value);
                    }

                document.Data = System.Text.Encoding.Default.GetBytes(MergeDoc);
                }
                return document;
        }
        #endregion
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
            IDocumentPackageQueryContainer<T> queryContainer)
            where T : QueryResult
        {
            IOrderedQueryable<DOCUMENT_PACKAGE> companyPackages = this.context.DOCUMENT_PACKAGES
                  .Where(p => p.COMPANYID == companyId && p.ISDELETED != "Y")
                  .OrderBy(p => p.DOCUMENTPACKAGEID);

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

        public bool HasEnvelopes(decimal id, decimal companyId)
        {
            return context.DOCUMENT_PACKAGES.Where(p => p.COMPANYID == companyId && p.DOCUMENTPACKAGEID == id)
                .SelectMany(p => p.DOCUMENT_ENVELOPES)
                .Any();
        }
        #endregion
    }



}
