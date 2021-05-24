using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.Entities.Awards;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.Results;
using EM.Entities.Workflow;
using EM.Utilities.Extensions;
using LinqKit;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
using Syncfusion.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories
{
    public class CommunicationRepository : SessionInfoRepository, ICommunicationRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CommunicationRepository>();

        private readonly IDocumentRepository _documentRepository;
        private readonly IFeatureRepository _featureRepository;
        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="databaseContext"></param>
        /// <param name="documentRepository"></param>
        public CommunicationRepository(
            IOracleContext databaseContext,
            IDocumentRepository documentRepository,
            IFeatureRepository featureRepository
            ) : base(databaseContext)
        {
            _documentRepository = documentRepository;
            _featureRepository = featureRepository;
        }

        #region online grant communication center
        /// <summary>
        /// get options for OGC
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public GrantPackageCodeOption GetOgcOptions(int companyId)
        {
            var options = new GrantPackageCodeOption
            {
                GrantPackageCodes = GetGrantPackageCodeOptions(companyId)
            };

            return options;
        }

        /// <summary>
        /// Release grant package to participant
        /// </summary>
        /// <param name="grantPackageCodeId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult ReleaseGrantPackageToParticipants(int grantPackageCodeId, int companyId, int userId)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {

                    var grants =
                        context.BS__EMS_OPTION_GRANTS.Where(
                            a =>
                                a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId &&
                                a.SHOWPENDINGONPARTICIPANTPORTAL.Equals("N")).ToList();


                    if (grants.Any())
                        grants.ForEach(grant =>
                        {
                            grant.SHOWPENDINGONPARTICIPANTPORTAL = "Y";
                            grant.LASTMODDATETIME = DateTime.Now;
                            grant.LASTMODUSERID = userId;
                            grant.GRANTACTIONSTATUSCODE = grant.GRANTACTIONSTATUSCODE == 4
                                ? 0
                                : grant.GRANTACTIONSTATUSCODE;
                        });


                    var awards =
                        context.EMS_RS_AWARDS.Where(
                            a =>
                                a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId &&
                                a.SHOWPENDINGONPARTICIPANTPORTAL.Equals("N")).ToList();

                    if (awards.Any())
                        awards.ForEach(award =>
                        {
                            award.SHOWPENDINGONPARTICIPANTPORTAL = "Y";
                            award.LASTMODDATETIME = DateTime.Now;
                            award.LASTMODUSERID = userId;
                            award.GRANTACTIONSTATUSCODE = award.GRANTACTIONSTATUSCODE == 4
                                ? 0
                                : award.GRANTACTIONSTATUSCODE;
                        });

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to release grant package to participants.");
                    result.Errors.Add("Unable to release grant package to participants.");
                    trans.Rollback();
                }

            }

            return result;
        }

        /// <summary>
        /// Unrelease grant package to participant
        /// </summary>
        /// <param name="grantPackageCodeId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult UnreleaseGrantPackageToParticipants(int grantPackageCodeId, int companyId, int userId)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {

                    var grants =
                        context.BS__EMS_OPTION_GRANTS.Where(
                            a => a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId).ToList();


                    if (grants.Any())
                        grants.ForEach(grant =>
                        {
                            grant.SHOWPENDINGONPARTICIPANTPORTAL = "N";
                            grant.LASTMODDATETIME = DateTime.Now;
                            grant.LASTMODUSERID = userId;
                        });


                    var awards =
                        context.EMS_RS_AWARDS.Where(
                            a => a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId).ToList();

                    if (awards.Any())
                        awards.ForEach(award =>
                        {
                            award.SHOWPENDINGONPARTICIPANTPORTAL = "N";
                            award.LASTMODDATETIME = DateTime.Now;
                            award.LASTMODUSERID = userId;
                        });

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to unrelease grant package to participants.");
                    result.Errors.Add("Unable to unrelease grant package to participants.");
                    trans.Rollback();
                }

            }

            return result;
        }

        /// <summary>
        /// Send grant package notification
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="grantPackageCodeId"></param>
        /// <param name="ogcNotification"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SendGrantPackageNotification(int companyId, int grantPackageCodeId, OgcNotification ogcNotification)
        {
            var result = new SaveResult();

            try
            {

                var p1 = new OracleParameter("incompanyid", companyId);
                var p2 = new OracleParameter("ingrantpackagecodeid", grantPackageCodeId);
                var p3 = new OracleParameter("infromemailaddress", ogcNotification.FromEmailAddress);
                var p4 = new OracleParameter("insubject", ogcNotification.Subject);
                var p5 = new OracleParameter("inemailtext", ogcNotification.EmailBody);

                var parameters = new object[] { p1, p2, p3, p4, p5 };

                var sql = @"begin
                                pkg_ems_ogc.sendgrantpackagenotification(incompanyid => :incompanyid,
                                           ingrantpackagecodeid => :ingrantpackagecodeid,
                                           infromemailaddress => :infromemailaddress,
                                           insubject => :insubject,
                                           inemailtext => :inemailtext);
                            end;";

                context.Database.ExecuteSqlCommand(sql, parameters);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to send grant package notfication.");
                result.Errors.Add("Unable to send grant package notfication.");
            }

            return result;
        }

        /// <summary>
        /// Reset stock option grant action status
        /// </summary>
        /// <param name="comapanyId"></param>
        /// <param name="userId"></param>
        /// <param name="grantId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult ResetStockOptionStatus(int comapanyId, int userId, int grantId)
        {
            var result = ResetStatusForGrants(comapanyId, userId, grantId);
            return result;
        }

        /// <summary>
        /// Reset performance stock option grant action status
        /// </summary>
        /// <param name="comapanyId"></param>
        /// <param name="userId"></param>
        /// <param name="grantId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult ResetPerformanceStockOptionStatus(int comapanyId, int userId, int grantId)
        {
            var result = ResetStatusForGrants(comapanyId, userId, grantId);
            return result;
        }

        /// <summary>
        /// Reset restricted award grant action status
        /// </summary>
        /// <param name="comapanyId"></param>
        /// <param name="userId"></param>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult ResetRestrictedAwardStatus(int comapanyId, int userId, int awardId)
        {
            var result = ResetStatusForAwards(comapanyId, userId, awardId);
            return result;
        }

        /// <summary>
        /// Reset performance restricted award grant action status
        /// </summary>
        /// <param name="comapanyId"></param>
        /// <param name="userId"></param>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult ResetPerformanceRestrictedAwardStatus(int comapanyId, int userId, int awardId)
        {
            var result = ResetStatusForAwards(comapanyId, userId, awardId);
            return result;
        }

        /// <summary>
        /// Get grant package details based on company and grant package code id
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="grantPackageCodeId"></param>
        /// <returns></returns>
        [Transaction]
        public GrantPackage GetGrantPackageDetails(int companyId, int grantPackageCodeId)
        {
            var grantPackage = new GrantPackage();
            var documents = _documentRepository.GetDocumentList(companyId, null, "grantpackage", null, null, true, grantPackageCodeId);
            grantPackage.Documents = documents;
            grantPackage.GrantPackageAwardCount.NumberOfOptions =
                context.BS__EMS_OPTION_GRANTS.Count(
                    a => a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId && new decimal?[] { 1, 2, 3 }.Contains(a.GRANTACTIONSTATUSCODE));
            grantPackage.GrantPackageAwardCount.NumberOfAwards =
                context.EMS_RS_AWARDS.Count(a => a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId && new decimal?[] { 1, 2, 3 }.Contains(a.GRANTACTIONSTATUSCODE));
            grantPackage.GrantPackageAwardCount.NumberOfSeedCapitalIssuances =
                context.EMS_SEEDCAPITAL_SEC_ISSUE.Count(sc => sc.COMPANYID == companyId && sc.GRANTPKGCODE == grantPackageCodeId && new decimal?[] { 1, 2, 3 }.Contains(sc.GRANTACTIONSTATUSCODE));
            return grantPackage;
        }

        /// <summary>
        /// save and upload a document for ogc
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="documentId"></param>
        /// <param name="document"></param>
        /// <param name="fileData"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveAndUploadOgcDocument(int companyId, int userId, int documentId, Document document, byte[] fileData = null)
        {
            var result = document.SaveOgcDocument(_documentRepository, companyId, userId, fileData);
            if (!result.Successful || !document.AcceptanceRequired) return result;

            var link = document.Links.FirstOrDefault(a => a.Type.Equals("grantpackage"));
            if (link == null) return result;

            var docId = documentId == 0 ? result.CreatedIds.First() : documentId;
            var acceptanceResult = ClearDocumentAcceptence(companyId, userId, link.Id, docId);
            acceptanceResult.RecordsChanged += result.RecordsChanged;
            acceptanceResult.CreatedIds = result.CreatedIds;
            return acceptanceResult;
        }

        /// <summary>
        /// delete ogc document for a company and document id
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteOgcDocument(int companyId, int documentId)
        {
            return _documentRepository.DeleteDocument(companyId, documentId);
        }

        /// <summary>
        /// Get document ogc document to view or download
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="documentId"></param>
        /// <param name="viewGrantPackage"></param>
        /// <param name="grantId"></param>
        /// <param name="optionType"></param>
        [Transaction]
        public Document GetOgcDocument(int companyId, int documentId, bool viewGrantPackage = false, int? grantId = null, bool? optionType = null)
        {
            return _documentRepository.GetDocumentById(companyId, documentId, null, viewGrantPackage, grantId, optionType);
        }

        [Transaction]
        public Document GetMergeTypeDocument(string returnType, string contentType, Document document, string grantType,
            int grantId, int companyId)
        {

            using (var conn = context.Database.Connection as OracleConnection)
            {
                conn.Open();

                GenerateGrantMergeTable(returnType, grantType, grantId, companyId);
                var documentMergeInfo = GetDocumentMergeInfo(1);
                var documentMergeFields = GetDocumentMergeFields(1);

                var dt = new DataTable();

                using (var cmd = new OracleCommand(documentMergeInfo.MergeSQL, conn))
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

                if (contentType.Contains("doc") || contentType.Contains("docx") || contentType.Contains("msword"))
                {
                    using (var memStream = new MemoryStream(document.DocumentData))
                    {
                        WordDocument wordDocument = new WordDocument(memStream, FormatType.Docx);

                        foreach (DataRow row in dt.Rows)
                        {
                            var searchTag = documentMergeInfo.BeginMarker +
                                            documentMergeFields[row.ItemArray[0].ToString().ToLower()] +
                                            documentMergeInfo.EndMarker;
                            wordDocument.Replace(searchTag, row.ItemArray[1].ToString(), false, false);
                        }

                        var stream = new MemoryStream();
                        wordDocument.Save(stream, FormatType.Docx);

                        if (returnType == "Word")
                        {
                            using (var reader = new StreamReader(stream))
                            {
                                reader.BaseStream.CopyTo(stream);
                                document.DocumentData = stream.ToArray();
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
                                document.DocumentData = PDFStream.ToArray();
                                return document;
                            }
                        }
                    }
                }
                else
                {
                    // create merged document with HTML 
                    var MergeDoc = "";
                    foreach (var x in document.DocumentData)
                    {
                        MergeDoc += (char)x;
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        var searchTag = documentMergeInfo.BeginMarker + documentMergeFields[row.ItemArray[0].ToString().ToLower()] + documentMergeInfo.EndMarker;
                        MergeDoc = MergeDoc.Replace(searchTag, row.ItemArray[1].ToString());
                    }

                    document.DocumentData = System.Text.Encoding.Default.GetBytes(MergeDoc);
                }

                return document;
            }


        }

        [Transaction]
        public void GenerateGrantMergeTable(string returnType, string grantType,
            int grantId, int companyId)
        {
            var p1 = new OracleParameter("InCompanyID", companyId);
            var p2 = new OracleParameter("InAwardType", grantType);
            var p3 = new OracleParameter("InGrantID", grantId);
            var p4 = (returnType == "HTML" || returnType == "HTM") ? new OracleParameter("InDocumentType", "H") : new OracleParameter("InDocumentType", "T");
            var parameters = new object[] { p1, p2, p3, p4 };

            // call proc to generate the Name-Value Pair (NVP) list of sql columns with corresponding data 
            // NVP's are stored in a temp table for reading
            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_ogc.GenerateGrantMergeTable(InCompanyID => :InCompanyID, InAwardType => :InAwardType, InGrantID => :InGrantID, InDocumentType => :InDocumentType);END;",
                parameters);
        }

        [Transaction]
        public DocumentMergeInfo GetDocumentMergeInfo(int documentMergeId)
        {
            // this function accepts a string and searches for embedded tags that is replaces with values
            // It looks up the tag markers and sql to use depending on the DocumentMergeID
            // It also assumes that the sql reads from a temp table containing a list of name value pairs correlating
            // to the tags.  This temp table must be populated by the module using this merge function

            var sqlEntity = context.EMS_DOCUMENT_MERGE_SQL.Where(x => x.DOCUMENTMERGEID == documentMergeId).Select(x => new
            {
                DocumentMergeId = x.DOCUMENTMERGEID,
                MergeSQL = x.MERGESQL,
                BeginMarker = x.BEGINMARKER,
                EndMarker = x.ENDMARKER,
            }).FirstOrDefault();

            var documentMergeInfo = new DocumentMergeInfo();
            if (sqlEntity != null)
            {

                documentMergeInfo.DocumentMergeId = sqlEntity.DocumentMergeId;
                documentMergeInfo.MergeSQL = sqlEntity.MergeSQL;
                documentMergeInfo.BeginMarker = sqlEntity.BeginMarker;
                documentMergeInfo.EndMarker = sqlEntity.EndMarker;
            }

            return documentMergeInfo;
        }

        [Transaction]
        public Dictionary<string, string> GetDocumentMergeFields(int documentMergeId)
        {
            var fieldEntities = context.EMS_DOCUMENT_MERGE_FIELDS.Where(x => x.DOCUMENTMERGEID == documentMergeId).Select(x => new
            {
                MergeFieldSQLName = x.MERGEFIELDSQLNAME,
                MergeFieldDisplayName = x.MERGEFIELDDISPLAYNAME
            });

            var documentMergeFields = new Dictionary<string, string>();

            foreach (var fieldEntity in fieldEntities)
            {
                documentMergeFields.Add(fieldEntity.MergeFieldSQLName.ToLower(), fieldEntity.MergeFieldDisplayName);
            }
            return documentMergeFields;

        }


        //public Document ConvertWordToPDF(Document document)
        //{
        //    var memStream = new MemoryStream(document.DocumentData);
        //    WordDocument wordDocument = new WordDocument(memStream, FormatType.Doc);
        //    DocToPDFConverter converter = new DocToPDFConverter();
        //    PdfDocument pdfDocument = converter.ConvertToPDF(wordDocument);
        //    var PDFStream = new MemoryStream();
        //    pdfDocument.Save(PDFStream);

        //    pdfDocument.Close(true);

        //    wordDocument.Close();
        //    using (StreamReader sr = new StreamReader(PDFStream))
        //    {
        //        sr.BaseStream.CopyTo(PDFStream);
        //        document.DocumentData = PDFStream.ToArray();
        //        return document;
        //    }

        //}

        /// <summary>
        /// Reset grant action status for grantss
        /// </summary>
        /// <param name="comapanyId"></param>
        /// <param name="userId"></param>
        /// <param name="grantId"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult ResetStatusForGrants(int comapanyId, int userId, int grantId)
        {
            var result = new SaveResult();

            var grant =
                context.BS__EMS_OPTION_GRANTS.FirstOrDefault(a => a.COMPANYID == comapanyId && a.GRANTID == grantId);

            if (grant != null)
            {
                grant.GRANTACTIONSTATUSCODE = 0;
                grant.GRANTACTIONCHANGEUSERID = null;
                grant.GRANTACTIONCHANGEDATETIME = null;
                grant.LASTMODDATETIME = DateTime.Now;
                grant.LASTMODUSERID = userId;
                grant.GRANTACTIONACCEPTBYDATE = null;
            }

            var grantDocuments =
                context.EMS_GRANT_DOCUMENTS.Where(a => a.COMPANYID == comapanyId && a.GRANTID == grantId).ToList();

            if (grantDocuments.Any())
                grantDocuments.ForEach(document => context.EMS_GRANT_DOCUMENTS.Remove(document));

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to reset grant action status for the selected grant.");
                    result.Errors.Add("Unable to reset grant action status for the selected grant.");
                    trans.Rollback();
                }
            }

            return result;
        }

        /// <summary>
        /// Reset grant action status for awards
        /// </summary>
        /// <param name="comapanyId"></param>
        /// <param name="userId"></param>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult ResetStatusForAwards(int comapanyId, int userId, int awardId)
        {
            var result = new SaveResult();

            var award =
                context.EMS_RS_AWARDS.FirstOrDefault(a => a.COMPANYID == comapanyId && a.RSAWARDID == awardId);

            if (award != null)
            {
                award.GRANTACTIONSTATUSCODE = 0;
                award.GRANTACTIONCHANGEUSERID = null;
                //award.STATUS = "P"; We don't want to do this because re activating grants will create duplicate security certificates.
                award.GRANTACTIONCHANGEDATETIME = null;
                award.LASTMODDATETIME = DateTime.Now;
                award.LASTMODUSERID = userId;
                award.GRANTACTIONACCEPTBYDATE = null;
            }

            var documents =
                context.EMS_GRANT_DOCUMENTS.Where(a => a.COMPANYID == comapanyId && a.RSAWARDID == awardId).ToList();

            if (documents.Any())
                documents.ForEach(document => context.EMS_GRANT_DOCUMENTS.Remove(document));

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to reset grant action status for the selected award.");
                    result.Errors.Add("Unable to reset grant action status for the selected award.");
                    trans.Rollback();
                }
            }

            return result;
        }

        /// <summary>
        /// get dictionary object for list of grant package code for company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetGrantPackageCodeOptions(int companyId)
        {
            var result =
                context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == (int)LookupCategory.GrantPackageCode)
                    .Select(a => new { LookupId = (int)a.LOOKUPID, GrantPackageCode = a.VALUE })
                    .ToDictionary(a => a.LookupId, a => a.GrantPackageCode);

            return !result.Any() ? new Dictionary<int, string>() : result;
        }

        /// <summary>
        /// clear acceptance flag all the documents for the company and grant package code id
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="grantPackageCodeId"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult ClearDocumentAcceptence(int companyId, int userId, int grantPackageCodeId, int documentId)
        {
            var result = new SaveResult();
            var links =
                context.EMS_PARTICIPANT_DOCUMENT_LINKS.Where(
                    a => a.COMPANYID == companyId && a.GRANTPACKAGECODEID == grantPackageCodeId && a.DOCID != documentId).ToList();

            if (links.Any())
            {
                links.ForEach(link =>
                {
                    var document =
                        context.EMS_PARTICIPANT_DOCUMENTS.FirstOrDefault(
                            a => a.COMPANYID == companyId && a.DOCID == link.DOCID);

                    if (document != null)
                    {
                        document.ACCEPTANCEREQUIRED = "N";
                        document.LASTMODDATETIME = DateTime.Now;
                        document.LASTMODUSERID = userId;
                    }
                });
            }

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to clear the document acceptance for the selected grant package code.");
                    result.Errors.Add("Unable to clear the document acceptance for the selected grant package code.");
                    trans.Rollback();
                }
            }

            return result;
        }
        #endregion online grant communication center

        #region notification center

        /// <summary>
        /// Get notification center options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public NotificationCenterOption GetNotificationCenterOptions(int companyId)
        {
            var options = new NotificationCenterOption
            {
                WorkflowItems = GetWorkflowItemOptions(companyId),
                Roles = GetRoleOptions(companyId),
                DefaultTemplates = GetDefaultTemplate()
            };
            return options;
        }

        /// <summary>
        /// Get espp notification center options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public NotificationCenterOption GetESPPNotificationCenterOptions(int companyId)
        {
            var options = new NotificationCenterOption
            {
                WorkflowItems = GetESPPWorkflowItemOptions(companyId),
                Roles = GetRoleOptions(companyId)
            };
            return options;
        }

        /// <summary>
        /// Get notifications for a given company
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <returns></returns>
        [Transaction]
        public List<Notification> GetNotifications(int companyId, int pageSize, int page)
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_NOTIFICATION_LIST>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => (decimal)RoleEnum.ESPP_Plan_Admin != a.EMS_WORKFLOW_ITEM_CODE.ROLEID);
            var result = QueryNotifications(predicate, pageSize, page, true);

            return result;
        }

        /// <summary>
        /// Get espp notifications for a given company
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <returns></returns>
        [Transaction]
        public List<Notification> GetESPPNotifications(int companyId, int pageSize, int page)
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_NOTIFICATION_LIST>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => (decimal)RoleEnum.ESPP_Plan_Admin == a.EMS_WORKFLOW_ITEM_CODE.ROLEID);

            var result = QueryNotifications(predicate, pageSize, page, true);

            return result;
        }

        /// <summary>
        /// get notification count for a given company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public int CountNotifications(int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_NOTIFICATION_LIST>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => (decimal)RoleEnum.ESPP_Plan_Admin != a.EMS_WORKFLOW_ITEM_CODE.ROLEID);

            var count = context.EMS_WORKFLOW_NOTIFICATION_LISTS.AsExpandable().Where(predicate).Count();
            return count;
        }

        /// <summary>
        /// get espp notification count for a given company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public int CountESPPNotifications(int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_NOTIFICATION_LIST>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => (decimal)RoleEnum.ESPP_Plan_Admin == a.EMS_WORKFLOW_ITEM_CODE.ROLEID);

            var count = context.EMS_WORKFLOW_NOTIFICATION_LISTS.AsExpandable().Where(predicate).Count();
            return count;
        }

        /// <summary>
        /// Get notification for a company and notificationList id
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="notificationListId"></param>
        /// <returns></returns>
        [Transaction]
        public Notification GetNotification(int companyId, int notificationListId)
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_NOTIFICATION_LIST>();
            predicate = predicate.And(a => a.COMPANYID == companyId);
            predicate = predicate.And(a => a.LISTID == notificationListId);

            var result = QueryNotifications(predicate, 1, 1);

            return result.Any() ? result.First() : null;
        }

        /// <summary>
        /// Save notification and notification message
        /// </summary>
        /// <param name="notification"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveNotification(Notification notification, int companyId, int userId)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                EMS_WORKFLOW_NOTIFICATION_LIST notificationListEntity;
                EMS_WORKFLOW_NOTIFICATION notificationMessageEntity;
                if (notification.Id == 0)
                {
                    var notificationListId =
                        context.Database.SqlQuery<long>(
                                "SELECT SEQ_EMS_WORKFLOW_NOTIF_LIST.NextVal AS NEWID FROM DUAL")
                            .FirstOrDefault();

                    var notificationMessageId =
                        context.Database.SqlQuery<long>(
                                "SELECT SEQ_EMS_WORKFLOW_NOTIFICATION.NextVal AS NEWID FROM DUAL")
                            .FirstOrDefault();
                    notificationMessageEntity = new EMS_WORKFLOW_NOTIFICATION
                    {
                        NOTIFICATIONID = notificationMessageId
                    };
                    context.EMS_WORKFLOW_NOTIFICATIONS.Add(notificationMessageEntity);


                    notificationListEntity = new EMS_WORKFLOW_NOTIFICATION_LIST
                    {
                        LISTID = notificationListId,
                        NOTIFICATIONID = notificationMessageId
                    };
                    context.EMS_WORKFLOW_NOTIFICATION_LISTS.Add(notificationListEntity);

                }
                else
                {

                    notificationMessageEntity =
                        context.EMS_WORKFLOW_NOTIFICATIONS.FirstOrDefault(
                            a => a.COMPANYID == companyId && a.NOTIFICATIONID == notification.NotificationMessageId);

                    notificationListEntity =
                        context.EMS_WORKFLOW_NOTIFICATION_LISTS.FirstOrDefault(
                            a => a.COMPANYID == companyId && a.LISTID == notification.Id);

                }

                if (notificationMessageEntity != null)
                {
                    notificationMessageEntity.FROMADDRESS = notification.FromAddress;
                    notificationMessageEntity.SUBJECT = notification.Subject;
                    notificationMessageEntity.MESSAGE = notification.Message;
                    notificationMessageEntity.DAYSBEFOREEVENT = notification.DaysBeforeEvent;
                    notificationMessageEntity.USESYSTEMMESSAGE = "N";
                    notificationMessageEntity.COMPANYID = companyId;
                    notificationMessageEntity.ITEMCODEID = notification.WorkflowItem.Id;
                    notificationMessageEntity.LASTMODDATETIME = DateTime.Now;
                    notificationMessageEntity.LASTMODUSERID = userId;
                    notificationMessageEntity.ENABLENOTIFICATION = notification.EnableNotification;
                }

                if (notificationListEntity != null)
                {
                    notificationListEntity.ROLEID = notification.RoleId;
                    notificationListEntity.COMPANYID = companyId;
                    notificationListEntity.ITEMCODEID = notification.WorkflowItem.Id;
                    notificationListEntity.USERID = 0;
                    notificationListEntity.EMAILADDRESS = notification.NotificationEmailAddress;
                }


                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    if (notificationMessageEntity != null) result.CreatedIds.Add(notificationMessageEntity.NOTIFICATIONID.ToInt());
                    if (notificationListEntity != null) result.CreatedIds.Add(notificationListEntity.LISTID.ToInt());
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving Notification");
                    result.Errors.Add("Error while saving Notification");
                    trans.Rollback();
                }
            }
            return result;
        }

        /// <summary>
        /// Delete notification for a company and notification List id
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="notificationListId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult DeleteNotification(int companyId, int notificationListId)
        {
            var result = new SaveResult();

            var notification =
                context.EMS_WORKFLOW_NOTIFICATION_LISTS.FirstOrDefault(
                    a => a.COMPANYID == companyId && a.LISTID == notificationListId);

            if (notification == null)
            {
                result.Errors.Add("Could not find the notification to delete.");
                return result;
            }

            var notificaionMessageId = notification.NOTIFICATIONID;

            context.EMS_WORKFLOW_NOTIFICATION_LISTS.Remove(notification);

            var notifications =
                context.EMS_WORKFLOW_NOTIFICATION_LISTS.Where(
                    a => a.COMPANYID == companyId && a.NOTIFICATIONID == notification.NOTIFICATIONID && a.LISTID != notification.LISTID).ToList();

            if (!notifications.Any())
            {
                var notificationMessage =
                    context.EMS_WORKFLOW_NOTIFICATIONS.FirstOrDefault(
                        a => a.COMPANYID == companyId && a.NOTIFICATIONID == notificaionMessageId);

                if (notificationMessage != null)
                {
                    context.EMS_WORKFLOW_NOTIFICATIONS.Remove(notificationMessage);
                }
            }

            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting the notification and/or notification message");
                    result.Errors.Add("Error deleting notification and/or notification message");
                    trans.Rollback();
                }
            }
            return result;
        }

        /// <summary>
        /// Get notification preference for a company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
        public NotificationPreference GetNotificationPreference(int companyId)
        {
            var result = new NotificationPreference();
            var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
            if (company != null)
            {
                result.NotificationsEnabled = company.EMAILACTIVE.Equals("Y");
            }

            var preferences = context.EMS_COMPANY_NOTIFICATIONS.Where(a => a.COMPANYID == companyId);

            //initialize id to 0 stating this is a new record
            result.Id = 0;

            if (preferences.Any())
            {
                var preference = preferences.FirstOrDefault();
                if (preference != null)
                {

                    result.Id = companyId;
                    result.DefaultFromAddress = preference.DEFAULTFROMADDRESS;
                    result.EnableSendToParticipant = preference.ENABLESENDTOPARTICIPANT.Equals("Y");
                    result.EnableSendToRole = preference.ENABLESENDTOROLE.Equals("Y");
                    result.EnableSendToEmail = preference.ENABLESENDTOEMAIL.Equals("Y");

                }
            }

            return result;

        }

        /// <summary>
        /// save notification preference
        /// </summary>
        /// <param name="notificationPreference"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveNotificationPreference(NotificationPreference notificationPreference, int companyId, int userId)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {

                EMS_COMPANY_NOTIFICATION preference;

                if (notificationPreference.Id == 0)
                {
                    preference = new EMS_COMPANY_NOTIFICATION
                    {
                        COMPANYID = companyId
                    };
                    context.EMS_COMPANY_NOTIFICATIONS.Add(preference);
                }
                else
                {
                    preference = context.EMS_COMPANY_NOTIFICATIONS.FirstOrDefault(a => a.COMPANYID == companyId);
                }
                if (preference != null)
                {
                    preference.DEFAULTFROMADDRESS = notificationPreference.DefaultFromAddress;
                    preference.ENABLESENDTOPARTICIPANT = notificationPreference.EnableSendToParticipant ? "Y" : "N";
                    preference.ENABLESENDTOROLE = notificationPreference.EnableSendToRole ? "Y" : "N";
                    preference.ENABLESENDTOEMAIL = notificationPreference.EnableSendToEmail ? "Y" : "N";
                    preference.LASTMODUSERID = userId;
                    preference.LASTMODDATETIME = DateTime.Now;
                }



                var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
                if (company != null)
                {
                    company.EMAILACTIVE = notificationPreference.NotificationsEnabled ? "Y" : "N";
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving Notification Preference");
                    result.Errors.Add("Database error saving Notification Preference");
                    trans.Rollback();
                }
            }


            return result;
        }

        /// <summary>
        /// update grant action status in view grant package page in grant detail
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="companyId"></param>
        /// <param name="specialInstructionsCode"></param>
        /// <param name="statusCode"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult UpdateGrantActionStatusForRs(int awardId, int companyId, int specialInstructionsCode, int statusCode, int userId)
        {
            var result = new SaveResult();
            try
            {

                EMS_RS_AWARD entity = context.EMS_RS_AWARDS.FirstOrDefault(x => x.RSAWARDID == awardId && x.COMPANYID == companyId);
                if (entity == null)
                {
                    result.Errors.Add("Cannot locate grant");
                    return result;
                }
                entity.GRANTACTIONSTATUSCODE = statusCode;
                entity.GRANTACTIONCHANGEUSERID = userId;
                entity.GRANTACTIONCHANGEDATETIME = DateTime.Now;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;

                if (specialInstructionsCode > -1) // speical instruction code must be greater than -1 for SOA
                {
                    entity.SPECIALINSTRUCTIONSCODE = specialInstructionsCode;
                }

                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update grant status");
                result.Errors.Add("Database error during save operation.");
                result.Errors.Add(ex.Message);
                return result;
            }
            return result;
        }

        /// <summary>
        /// update grant action status in view grant package page in grant detail
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="companyId"></param>
        /// <param name="specialInstructionsCode"></param>
        /// <param name="statusCode"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult UpdateGrantActionStatusForOption(int grantId, int companyId, int specialInstructionsCode, int statusCode, int userId)
        {
            var result = new SaveResult();

            BS__EMS_OPTION_GRANT entity = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x => x.GRANTID == grantId && x.COMPANYID == companyId);
            if (entity == null)
            {
                result.Errors.Add("Cannot locate grant");
                return result;
            }
            entity.GRANTACTIONSTATUSCODE = statusCode;
            entity.GRANTACTIONCHANGEUSERID = userId;
            entity.GRANTACTIONCHANGEDATETIME = DateTime.Now;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;

            if (specialInstructionsCode > -1) // speical instruction code must be greater than -1 for SOA
            {
                entity.SPECIALINSTRUCTIONSCODE = specialInstructionsCode;
            }

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update grant status");
                result.Errors.Add("Database error during save operation.");
                result.Errors.Add(ex.Message);
                return result;
            }
            return result;
        }

        /// <summary>
        /// get current grant pacakge info
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardId"></param>
        /// <returns></returns>
        [Transaction]
        public GrantPackageResponse GetGrantPackageResponseForRs(int companyId, int awardId)
        {
            var predicate = PredicateBuilder.True<EMS_RS_AWARD>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.RSAWARDID == awardId);
            var grantPackageResponse = new GrantPackageResponse();
            var awardTranslator = new AwardEnumTranslator();
            var entities =
                context.EMS_RS_AWARDS.AsExpandable()
                    .Where(predicate)
                    .Select(x => new
                    {
                        EquityHolderId = x.EQUITYHOLDERID,
                        GrantActionStatusCode = x.GRANTACTIONSTATUSCODE,
                        GrantActionStatusChangedByLoginId = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID).Max(z => z.LOGINID),
                        GrantActionStatusChangedByFirst =
                            context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                                .Max(y => y.BS__EMS_CONTACT_INFO.FIRSTNAME),
                        GrantActionStatusChangedByLast =
                            context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                                .Max(y => y.BS__EMS_CONTACT_INFO.LASTNAME),
                        GrantActionStatusChangedByName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID.Value, "A",
                        null, null),
                        GrantActionStatusChangedByDate = x.GRANTACTIONCHANGEDATETIME,
                    }).ToList();


            foreach (var entity in entities)
            {
                grantPackageResponse.GrantActionStatus = awardTranslator.TranslateGrantActionStatus(entity.GrantActionStatusCode.ToInt());
                var user = entity.GrantActionStatusChangedByLast + ", " + entity.GrantActionStatusChangedByFirst;
                grantPackageResponse.GrantActionStatusChangedByName = string.IsNullOrEmpty(user) ? entity.GrantActionStatusChangedByName : user;
                grantPackageResponse.GrantActionStatusChangedBy = entity.GrantActionStatusChangedByLoginId;
                grantPackageResponse.GrantActionStatusChangedByDate = entity.GrantActionStatusChangedByDate;
            }

            return grantPackageResponse;
        }

        /// <summary>
        /// get current grant pacakge info
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="grantId"></param>
        /// <returns></returns>
        [Transaction]
        public GrantPackageResponse GetGrantPackageResponseForOption(int companyId, int grantId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_OPTION_GRANT>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.GRANTID == grantId);
            var grantPackageResponse = new GrantPackageResponse();
            var awardTranslator = new AwardEnumTranslator();

            var entities =
                context.BS__EMS_OPTION_GRANTS.AsExpandable()
                    .Where(predicate)
                    .Select(x => new
                    {
                        EquityHolderId = x.EQUITYHOLDERID,
                        GrantActionStatusCode = x.GRANTACTIONSTATUSCODE,
                        GrantActionStatusChangedByLoginId = context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID).Max(z => z.LOGINID),
                        GrantActionStatusChangedByFirst =
                            context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                                .Max(y => y.BS__EMS_CONTACT_INFO.FIRSTNAME),
                        GrantActionStatusChangedByLast =
                            context.BS__EMS_USERS.Where(y => y.USERID == x.GRANTACTIONCHANGEUSERID)
                                .Max(y => y.BS__EMS_CONTACT_INFO.LASTNAME),
                        GrantActionStatusChangedByDate = x.GRANTACTIONCHANGEDATETIME,
                        GrantActionStatusChangedByName = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(x.EQUITYHOLDERID.Value, "A", null, null)
                    }).ToList();


            foreach (var entity in entities)
            {
                grantPackageResponse.GrantActionStatus = awardTranslator.TranslateGrantActionStatus(entity.GrantActionStatusCode.ToInt());
                var user = entity.GrantActionStatusChangedByLast + ", " + entity.GrantActionStatusChangedByFirst;
                grantPackageResponse.GrantActionStatusChangedByName = string.IsNullOrEmpty(user) ? entity.GrantActionStatusChangedByName : user;
                grantPackageResponse.GrantActionStatusChangedBy = entity.GrantActionStatusChangedByLoginId;
                grantPackageResponse.GrantActionStatusChangedByDate = entity.GrantActionStatusChangedByDate;
            }

            return grantPackageResponse;
        }


        /// <summary>
        /// get work flow item options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private List<WorkflowItem> GetWorkflowItemOptions(int companyId)
        {
            var result =
                context.EMS_WORKFLOW_ITEMS.Where(
                        a =>
                            (a.COMPANYID == 0 || a.COMPANYID == companyId) && a.EMS_WORKFLOW_ITEM_CODE != null &&
                            a.WORKFLOWTYPEID == 1 && !new[] { 1007M, 1008M }.Contains(a.WORKFLOWITEMID) &&
                            (decimal)RoleEnum.ESPP_Plan_Admin != a.EMS_WORKFLOW_ITEM_CODE.ROLEID)
                    .Select(
                        a =>
                            new WorkflowItem
                            {
                                Id = (int)a.ITEMCODEID,
                                CodeDescription = a.DESCR,
                                ItemCodeTypeId = (int)a.EMS_WORKFLOW_ITEM_CODE.ITEMCODETYPEID
                            }).OrderBy(a => a.CodeDescription).ToList();


            return !result.Any() ? new List<WorkflowItem>() : result;

        }

        /// <summary>
        /// get notificaiton defaults
        /// </summary>
        /// <returns></returns>
        [Trace]
        private List<Notification> GetDefaultTemplate()
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_NOTIFICATION_LIST>();
            var entities = (from notificationList in
                context.EMS_WORKFLOW_NOTIFICATION_LISTS.AsExpandable().Where(predicate)
                            join notification in context.EMS_WORKFLOW_NOTIFICATIONS on notificationList.NOTIFICATIONID equals
                            notification.NOTIFICATIONID
                            join workflowItem in context.EMS_WORKFLOW_ITEMS on notification.ITEMCODEID equals
                            workflowItem.ITEMCODEID
                            where
                            notification.COMPANYID != null && notification.COMPANYID == 0 &&
                            (workflowItem.COMPANYID == notification.COMPANYID || workflowItem.COMPANYID == 0) &&
                            workflowItem.WORKFLOWTYPEID == 1
                            select new
                            {
                                Id = (int)notificationList.LISTID,
                                RoleId = (int)notificationList.ROLEID,
                                NotificationEmailAddress = notificationList.EMAILADDRESS,
                                NotificationMessageId = (int)notification.NOTIFICATIONID,
                                FromAddress = notification.FROMADDRESS,
                                Subject = notification.SUBJECT,
                                Message = notification.MESSAGE,
                                EnableNotification = notification.ENABLENOTIFICATION,
                                DaysBeforeEvent = (int)notification.DAYSBEFOREEVENT,
                                ItemCodeId = (int)notification.ITEMCODEID,
                                ItemCodeTypeId = (int)notification.EMS_WORKFLOW_ITEM_CODE.ITEMCODETYPEID,
                                CodeDescription = workflowItem.DESCR
                            }).OrderBy(a => a.CodeDescription);

            var materializedEntities = entities.ToList();

            var result = new List<Notification>();

            materializedEntities.ForEach(a =>
            {
                var message = new Notification
                {
                    Id = a.Id,
                    RoleId = a.RoleId,
                    NotificationEmailAddress = a.NotificationEmailAddress,
                    NotificationMessageId = a.NotificationMessageId,
                    FromAddress = a.FromAddress,
                    Subject = a.Subject,
                    Message = a.Message,
                    EnableNotification = a.EnableNotification,
                    DaysBeforeEvent = a.DaysBeforeEvent,
                    WorkflowItem = new WorkflowItem
                    {
                        Id = a.ItemCodeId,
                        CodeDescription = a.CodeDescription,
                        ItemCodeTypeId = a.ItemCodeTypeId
                    }
                };
                result.Add(message);
            });

            return result;
        }

        /// <summary>
        /// get espp work flow item options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private List<WorkflowItem> GetESPPWorkflowItemOptions(int companyId)
        {
            var result =
                context.EMS_WORKFLOW_ITEMS.Where(
                        a =>
                            (a.COMPANYID == 0 || a.COMPANYID == companyId) && a.EMS_WORKFLOW_ITEM_CODE != null &&
                            a.WORKFLOWTYPEID == 1 && !new[] { 1007M, 1008M }.Contains(a.WORKFLOWITEMID) &&
                            ((decimal)RoleEnum.ESPP_Plan_Admin == a.EMS_WORKFLOW_ITEM_CODE.ROLEID))
                    .Select(
                        a =>
                            new WorkflowItem
                            {
                                Id = (int)a.ITEMCODEID,
                                CodeDescription = a.DESCR,
                                ItemCodeTypeId = (int)a.EMS_WORKFLOW_ITEM_CODE.ITEMCODETYPEID
                            }).OrderBy(a => a.CodeDescription).ToList();


            return !result.Any() ? new List<WorkflowItem>() : result;

        }

        /// <summary>
        /// Get role options for the company
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private Dictionary<int, string> GetRoleOptions(int companyId)
        {
            var result =
                context.BS__EMS_ROLES.Where(
                        a => a.BS__EMS_COMPANY_ROLE.Any(b => b.COMPANYID == companyId) && a.ROLEID != 2)
                    .Select(a => new { RoleId = (int)a.ROLEID, RoleName = a.ROLENAME })
                    .OrderBy(a => a.RoleName)
                    .ToDictionary(a => a.RoleId, a => a.RoleName);

            return result;
        }

        /// <summary>
        /// query db to get notification message for the predicate passed
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="loadAll"></param>
        /// <returns></returns>
        [Trace]
        private List<Notification> QueryNotifications(Expression<Func<EMS_WORKFLOW_NOTIFICATION_LIST, bool>> predicate, int pageSize, int page, bool loadAll = false)
        {
            //var entities = context.EMS_WORKFLOW_NOTIFICATIONS.AsExpandable()
            //    .Where(predicate)
            //    .Join(context.EMS_WORKFLOW_ITEMS, notification => notification.ITEMCODEID,
            //        workflowItem => workflowItem.ITEMCODEID,
            //        (notification, workflowItem) => new { notification, workflowItem })
            //    .Where(
            //        a =>
            //            a.notification.COMPANYID != null &&
            //            (a.workflowItem.COMPANYID == a.notification.COMPANYID || a.workflowItem.COMPANYID == 0) &&
            //            a.workflowItem.WORKFLOWTYPEID == 1 &&
            //            !new[] { 1007M, 1008M }.Contains(a.workflowItem.WORKFLOWITEMID))
            //    .Select(a => new
            //    {
            //        Id = (int)a.notification.NOTIFICATIONID,
            //        FromAddress = a.notification.FROMADDRESS,
            //        Subject = a.notification.SUBJECT,
            //        Message = a.notification.MESSAGE,
            //        DaysBeforeEvent = (int)a.notification.DAYSBEFOREEVENT,
            //        ItemCodeId = (int)a.notification.ITEMCODEID,
            //        ItemCodeTypeId = (int)a.notification.EMS_WORKFLOW_ITEM_CODE.ITEMCODETYPEID,
            //        CodeDescription = a.workflowItem.DESCR
            //    }).OrderBy(a => a.CodeDescription);


            var entities = (from notificationList in
                context.EMS_WORKFLOW_NOTIFICATION_LISTS.AsExpandable().Where(predicate)
                            join notification in context.EMS_WORKFLOW_NOTIFICATIONS on notificationList.NOTIFICATIONID equals
                            notification.NOTIFICATIONID
                            join workflowItem in context.EMS_WORKFLOW_ITEMS on notification.ITEMCODEID equals
                            workflowItem.ITEMCODEID
                            join emsRole in context.BS__EMS_ROLES on notificationList.ROLEID equals emsRole.ROLEID into roles
                            from role in roles.DefaultIfEmpty()
                            where
                            notification.COMPANYID != null &&
                            (workflowItem.COMPANYID == notification.COMPANYID || workflowItem.COMPANYID == 0) &&
                            workflowItem.WORKFLOWTYPEID == 1 && !new[] { 1007M, 1008M }.Contains(workflowItem.WORKFLOWITEMID)
                            select new
                            {
                                Id = (int)notificationList.LISTID,
                                RoleId = (int)notificationList.ROLEID,
                                Role = role,
                                NotificationEmailAddress = notificationList.EMAILADDRESS,
                                NotificationMessageId = (int)notification.NOTIFICATIONID,
                                FromAddress = notification.FROMADDRESS,
                                Subject = notification.SUBJECT,
                                Message = notification.MESSAGE,
                                EnableNotification = notification.ENABLENOTIFICATION,
                                DaysBeforeEvent = (int)notification.DAYSBEFOREEVENT,
                                ItemCodeId = (int)notification.ITEMCODEID,
                                ItemCodeTypeId = (int)notification.EMS_WORKFLOW_ITEM_CODE.ITEMCODETYPEID,
                                CodeDescription = workflowItem.DESCR
                            }).OrderBy(a => a.CodeDescription);


            //var entities = (from notification in context.EMS_WORKFLOW_NOTIFICATIONS.AsExpandable().Where(predicate)
            //                join workflowItem in context.EMS_WORKFLOW_ITEMS on notification.ITEMCODEID equals
            //                workflowItem.ITEMCODEID
            //                where
            //                notification.COMPANYID != null &&
            //                (workflowItem.COMPANYID == notification.COMPANYID || workflowItem.COMPANYID == 0) &&
            //                workflowItem.WORKFLOWTYPEID == 1 && !new[] { 1007M, 1008M }.Contains(workflowItem.WORKFLOWITEMID)
            //                select new
            //                {
            //                    Id = (int)notification.NOTIFICATIONID,
            //                    FromAddress = notification.FROMADDRESS,
            //                    Subject = notification.SUBJECT,
            //                    Message = notification.MESSAGE,
            //                    DaysBeforeEvent = (int)notification.DAYSBEFOREEVENT,
            //                    ItemCodeId = (int)notification.ITEMCODEID,
            //                    ItemCodeTypeId = (int)notification.EMS_WORKFLOW_ITEM_CODE.ITEMCODETYPEID,
            //                    CodeDescription = workflowItem.DESCR
            //                }).OrderBy(a => a.CodeDescription);

            var materializedEntities = loadAll
               ? entities.ToList()
               : entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            var result = new List<Notification>();

            materializedEntities.ForEach(a =>
            {
                var message = new Notification
                {
                    Id = a.Id,
                    RoleId = a.RoleId,
                    RoleName = a.Role?.ROLENAME,
                    NotificationEmailAddress = a.NotificationEmailAddress,
                    NotificationMessageId = a.NotificationMessageId,
                    FromAddress = a.FromAddress,
                    Subject = a.Subject,
                    Message = a.Message,
                    EnableNotification = a.EnableNotification,
                    DaysBeforeEvent = a.DaysBeforeEvent,
                    WorkflowItem = new WorkflowItem
                    {
                        Id = a.ItemCodeId,
                        CodeDescription = a.CodeDescription,
                        ItemCodeTypeId = a.ItemCodeTypeId
                    }
                };
                result.Add(message);
            });

            return result;
        }

        #endregion notification center

        #region Activation Notification

        [Transaction]
        public ActivationNoticeOptions GetActivationNoticeOptions(int companyId)
        {
            //Activation notifications are tied to the on-boarding feature
            var isFeatureEnabledResult = _featureRepository.IsFeatureEnabled(FeatureCode.Onboarding, companyId);
            if (!isFeatureEnabledResult.Enabled || isFeatureEnabledResult.Feature == null) return new ActivationNoticeOptions();

            var notificationTypeTemplates = GetFeatureNotificationTypeTemplates(
                isFeatureEnabledResult.Feature.Id,
                companyId,
                isFeatureEnabledResult.PartnerIds == null ? new decimal[] { } : isFeatureEnabledResult.PartnerIds.Select(x => (decimal)x).ToArray());
            var options = new ActivationNoticeOptions
            {
                ActivationNoticeTypes = notificationTypeTemplates
                    .Select(x => x.NOTIFICATION_TYPE).Distinct().Select(x => new ActivationNoticeType()
                    {
                        typecode = x.TYPECODE,
                        typeid = x.TYPEID.ToInt(),
                        typename = x.NAME
                    })
                    .OrderBy(x => x.typename)
                    .ToList(),
                ActivationNoticeTypeTemplates = notificationTypeTemplates
                    .Select(x => new ActivationNoticeTypeTemplate
                    {
                        typetemplateid = x.TYPETEMPLATEID.ToInt(),
                        typeid = x.TYPEID.ToInt(),
                        templateid = x.TEMPLATEID.ToInt(),
                        templatecode = x.NOTIFICATION_TEMPLATE.TEMPLATECODE
                    })
                    .OrderBy(x => x.templatecode)
                    .ToList()
            };
            return options;
        }

        [Trace]
        private List<NOTIFICATION_TYPE_TEMPLATE> GetFeatureNotificationTypeTemplates(decimal featureId, decimal companyId, decimal[] partnerIds)
        {
            return context.NOTIFICATION_GROUPS
                .AsNoTracking()
                .Where(x => x.NotificationGroupType == NotificationGroupType.Feature
                    && x.ENTITYID == featureId
                    && x.NOTIFICATION_TYPE_GROUPS.Any())
                .SelectMany(x => x.NOTIFICATION_TYPE_GROUPS
                    .Where(y => y.NOTIFICATION_TYPE.SYSTEMTYPE == null || y.NOTIFICATION_TYPE.SYSTEMTYPE.Trim().ToUpper() != "Y")
                    .SelectMany(y => y.NOTIFICATION_TYPE.NOTIFICATION_TYPE_TEMPLATE))
                .LeftJoin(context.PARTINT_NOTIFICATIONS.Where(x => partnerIds.Contains(x.PARTNERID)),
                    tt => tt.TYPETEMPLATEID,
                    pn => pn.TYPETEMPLATEID,
                    (tt, pn) => new { tt, isPartner = (pn != null) })
                .LeftJoin(context.NOTIFICATION_AUTOMATIONS.Where(x => x.COMPANYID == companyId),
                    x => x.tt.TYPETEMPLATEID,
                    na => na.TYPETEMPLATEID,
                    (x, na) => new { x.tt, x.isPartner, isCompany = (na != null) })
                .Where(x => x.isPartner || x.isCompany)
                .Select(x => x.tt)
                .Distinct()
                .ToList();
        }

        [Transaction]
        public List<ActivationNoticeRecipients> GetActivationNoticeRecipients(int companyId, int roleId, int typeTemplateId)
        {
            //get notification type code from typeTemplateId
            string notificationTypeCode = GetNotificationType(typeTemplateId);

            var translator = new NotificationEnumTranslator();
            string notificationQueueStateSentString = translator.TranslateNotificationQueueState(NotificationQueueState.Sent).ToUpper();

            decimal notificationQueueStateSentId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateSentString).FirstOrDefault().QUEUESTATEID;

            var brokerId = GetCompanyDedicatedFixBroker(companyId);

            var recipientsList = new List<ActivationNoticeRecipients>();

            //if there is a broker associated with company, only then eligible for activation emails 
            if (brokerId.HasValue)
            {
                try
                {
                    var validParticipants = context.Database.SqlQuery<Onboarding>(
                        @"begin pkg_notification.sp_get_valid_data(in_brokerId => :BROKERID, in_companyid => :COMPANYID, in_roleid => :ROLEID,  in_typecode => :TYPECODE, out_recordset => :RECORDSET); end;",
                        new object[] {
                            new OracleParameter("BROKERID",  brokerId),
                            new OracleParameter("COMPANYID", companyId),
                            new OracleParameter("ROLEID",    roleId),
                            new OracleParameter("TYPECODE",  notificationTypeCode),
                            new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) })
                        .Distinct(o => o.equityholderid)
                        .ToList();

                    var sentNotificationList = context.NOTIFICATION_QUEUE
                        .Where(q => q.TYPETEMPLATEID == typeTemplateId && q.QUEUESTATEID == notificationQueueStateSentId && q.NotificationQueueType == NotificationQueueType.EquityHolderId)
                        .Select(q => new
                        {
                            EQUITYHOLDERID = q.ENTITYID,
                            q.LASTMODDATETIME,
                            q.QUEUETIMESTAMP
                        })
                        .ToList();

                    recipientsList = validParticipants
                        .Select(r => new ActivationNoticeRecipients
                        {
                            emailCount = sentNotificationList
                                           .Where(n => n.EQUITYHOLDERID == r.equityholderid)
                                           .Count(),
                            lastEmailSentDate = sentNotificationList
                                           .Where(n => n.EQUITYHOLDERID == r.equityholderid)
                                           .OrderByDescending(n => n.QUEUETIMESTAMP)
                                           .FirstOrDefault()?.LASTMODDATETIME,
                            equityholderid = r.equityholderid.ToInt(),
                            equityholdercode = r.equityholdercode,
                            sharesoutstanding = r.sharesoutstanding,
                            name = r.name,
                            dateofbirth = r.dateofbirth,
                            jobtitle = r.jobtitle,
                            emailaddress = r.emailaddress,
                            addressline1 = r.addressline1,
                            zipcode = r.zipcode,
                            country = r.countrycode,
                            insider = r.insider,
                            department = r.department,
                            usercode1 = r.usercode1,
                            usercode2 = r.usercode2,
                            usercode3 = r.usercode3,
                            usercode4 = r.usercode4,
                            usercode5 = r.usercode5,
                            usercode6 = r.usercode6,
                            usercode7 = r.usercode7,
                            usercode8 = r.usercode8,
                            usercode9 = r.usercode9,
                            usercode10 = r.usercode10,
                            usercode11 = r.usercode11,
                            usercode12 = r.usercode12
                        })
                        .ToList();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to get activation notice recipients");
                }
            }

            return recipientsList;
        }

        [Transaction]
        public virtual decimal? GetCompanyDedicatedFixBroker(decimal companyId)
        {
            return context.BS__EMS_COMPANIES
                .Where(c => c.COMPANYID == companyId)
                .Select(c => c.COMPANYDEDICATEDFIXBROKER)
                .FirstOrDefault();
        }

        [Transaction]
        public IList<NotificationTemplate> GetNotificationTemplates(int companyId)
        {
            var features = _featureRepository.GetEnabledFeatures(companyId);
            var featureIds = features.Select(x => (decimal?)x.Feature.Id).ToList();
            var partnerIds = features.Where(x => x.PartnerIds != null).SelectMany(x => x.PartnerIds).ToList();

            var notificationGroupSelector = GetNotificationGroupSelector();

            var query = context.NOTIFICATION_TYPE_TEMPLATES.AsExpandable()
                .Where(x => x.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS.Any(g => featureIds.Contains(g.NOTIFICATION_GROUP.ENTITYID))
                      || x.PARTINT_NOTIFICATIONS.Any(p => partnerIds.Contains((int)p.PARTNERID)))
                .LeftJoin(
                    context.NOTIFICATION_AUTOMATIONS.Where(x => x.COMPANYID == companyId),
                    x => x.TYPETEMPLATEID,
                    x => x.TYPETEMPLATEID,
                    (ntt, na) => new { ntt, na })
                .OrderBy(x => x.na == null)
                .Select(x => new NotificationTemplate()
                {
                    IsEnabled = "Y".Equals(x.na.ENABLED, StringComparison.InvariantCultureIgnoreCase),
                    IsSystem = "Y".Equals(x.ntt.NOTIFICATION_TYPE.SYSTEMTYPE, StringComparison.InvariantCultureIgnoreCase),
                    Id = (int)x.ntt.TYPETEMPLATEID,
                    Subject = x.ntt.NOTIFICATION_TEMPLATE.SUBJECT,
                    Body = x.ntt.NOTIFICATION_TEMPLATE.BODY,
                    TemplateCode = x.ntt.NOTIFICATION_TEMPLATE.TEMPLATECODE,
                    TypeCode = x.ntt.NOTIFICATION_TYPE.TYPECODE,
                    Name = x.ntt.NOTIFICATION_TYPE.NAME,
                    Description = x.ntt.NOTIFICATION_TYPE.DESCRIPTION,
                    Groups = x.ntt.NOTIFICATION_TYPE.NOTIFICATION_TYPE_GROUPS
                        .Select(g => notificationGroupSelector.Invoke(g.NOTIFICATION_GROUP.NOTIFICATIONGROUPCODE))
                        .ToList()
                })
                .Distinct(x => x.TypeCode);

            var templates = query.ToList();

            // Consider storing the below flags in Database
            foreach (var template in templates)
            {
                if (template.IsSystem)
                {
                    template.IsEditable = false;
                    template.IsDisableable = false;
                    template.IsEnabled = true;
                }
                else if (template.Groups.Contains(NotificationGroupCode.DocumentManagementFeature))
                {
                    template.IsEditable = true;
                    template.IsDisableable = false;
                    template.IsEnabled = true;
                }
                else
                {
                    template.IsEditable = false;
                    template.IsDisableable = true;
                }
            }

            return templates;
        }

        //[Transaction]
        //public ISaveResult UpdateNotificationTemplate(NotificationTemplate bo, int companyId, int userId)
        //{
        //    int id = 0;
        //    string enabled = bo.IsEnabled ? "Y" : "N";
        //    NOTIFICATION_AUTOMATION entity = context.NOTIFICATION_AUTOMATIONS
        //        .FirstOrDefault(x => x.COMPANYID == companyId && x.TYPETEMPLATEID == bo.Id);

        //    if (entity != null)
        //    {
        //        entity.ENABLED = enabled;
        //    }
        //    else
        //    {
        //        id = context.GetSequence("SEQ_NOTIFICATION_AUTOMATION").GetNextVal().ToInt();
        //        context.NOTIFICATION_AUTOMATIONS.Add(new NOTIFICATION_AUTOMATION()
        //        {
        //            NOTIFICATIONAUTOMATIONID = id,
        //            COMPANYID = companyId,
        //            ENABLED = enabled,
        //            TYPETEMPLATEID = bo.Id,
        //        });
        //    }

        //    var result = new SaveResult();
        //    try
        //    {
        //        result.RecordsChanged += context.SaveChanges();
        //        if (id != default) result.CreatedIds.Add(id);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error(ex, "Unable to update notification template for company {companyId}.", companyId);
        //        result.Errors.Add("Unable to update notification template.");
        //    }

        //    return result;
        //}


        [Transaction]
        public ISaveResult UpdateNotificationTemplate(NotificationTemplate bo, int companyId, int userId)
        {
            int id = 0;
            string iseditable = bo.IsEditable ? "Y" : "N";
            string enabled = bo.IsEnabled ? "Y" : "N";

            if (!bo.IsEditable && bo.IsDisableable)
            {
                NOTIFICATION_AUTOMATION entity = context.NOTIFICATION_AUTOMATIONS
                    .FirstOrDefault(x => x.COMPANYID == companyId && x.TYPETEMPLATEID == bo.Id);

                if (entity != null )
                {
                    entity.ENABLED = enabled;
                }
                else
                {
                    id = context.GetSequence("SEQ_NOTIFICATION_AUTOMATION").GetNextVal().ToInt();
                    context.NOTIFICATION_AUTOMATIONS.Add(new NOTIFICATION_AUTOMATION()
                    {
                        NOTIFICATIONAUTOMATIONID = id,
                        COMPANYID = companyId,
                        ENABLED = enabled,
                        TYPETEMPLATEID = bo.Id,
                    });
                }
            }
            else if(bo.IsEditable)
            {
                NOTIFICATION_AUTOMATION entity = context.NOTIFICATION_AUTOMATIONS
                   .FirstOrDefault(x => x.COMPANYID == companyId && x.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TYPE.TYPECODE == bo.TypeCode && x.TYPETEMPLATEEDITABLE == "Y");

                if (entity != null)
                {
                    entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.BODY = bo.Body;
                    entity.NOTIFICATION_TYPE_TEMPLATE.NOTIFICATION_TEMPLATE.LASTMODDATETIME = DateTime.Now;
                    if (bo.IsDisableable)
                    {
                        entity.ENABLED = enabled;
                    }
                }
                else
                {
                    var type = context.NOTIFICATION_TYPES.Where(n => n.TYPECODE == bo.TypeCode).FirstOrDefault();

                    if(type!= null)
                    {
                        decimal templateId = CreateNotificationTemplate(bo.TemplateCode, bo.Subject, bo.Body, userId);
                        decimal typeTemplateId = CreateNewTypeTemplate(type.TYPEID, templateId);
                        decimal notificationAutomationId = CreateNewNotificationAutomation(companyId, bo.IsEnabled, typeTemplateId, true);
                    }
                    else
                    {
                        //log failure
                    }
                }

            }


            var result = new SaveResult();
            try
            {
                result.RecordsChanged += context.SaveChanges();
                if (id != default) result.CreatedIds.Add(id);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to update notification template for company {companyId}.", companyId);
                result.Errors.Add("Unable to update notification template.");
            }

            return result;
        }

        private decimal CreateNotificationTemplate(string templateCode, string subject, string body,int userid)
        {
            int id = context.GetSequence("SEQ_NOTIFICATION_TEMPLATEID").GetNextVal().ToInt();
            context.NOTIFICATION_TEMPLATES.Add(new NOTIFICATION_TEMPLATE()
            {
                TEMPLATEID = id,
                TEMPLATECODE = templateCode,
                SUBJECT = subject,
                BODY = body,
                LASTMODDATETIME = DateTime.Now,
                LASTMODUSERID = userid
            });
            context.SaveChanges();
            return id;
        }

        private decimal CreateNewTypeTemplate(decimal typeId, decimal templateId)
        {
            int id = context.GetSequence("seq_notification_typetmpltid").GetNextVal().ToInt();
            context.NOTIFICATION_TYPE_TEMPLATES.Add(new NOTIFICATION_TYPE_TEMPLATE()
            {
                TYPETEMPLATEID = id,
                TYPEID = typeId,
                TEMPLATEID = templateId
            });
            context.SaveChanges();
            return id;
        }

        private decimal CreateNewNotificationAutomation(decimal companyId, bool isEnabled, decimal typeTemplateId, bool typeTemplateEditable)
        {
            int id = context.GetSequence("SEQ_NOTIFICATION_AUTOMATION").GetNextVal().ToInt();
            string enabled = isEnabled ? "Y" : "N";
            string canEditTypeTemplate = typeTemplateEditable ? "Y" : "N";
            context.NOTIFICATION_AUTOMATIONS.Add(new NOTIFICATION_AUTOMATION()
            {
                NOTIFICATIONAUTOMATIONID = id,
                COMPANYID = companyId,
                ENABLED = enabled,
                TYPETEMPLATEID = typeTemplateId,
                TYPETEMPLATEEDITABLE = canEditTypeTemplate
            });
            context.SaveChanges();
            return id;
        }

        /// <summary>
        /// Creates an <see cref="Expression"/> to translate the <see cref="NotificationGroupCode"/> from <see cref="string"/>.
        /// </summary>
        /// <returns></returns>
        [Trace]
        private Expression<Func<string, NotificationGroupCode>> GetNotificationGroupSelector()
        {
            return (code) =>
                code == "Transactions" ? NotificationGroupCode.Transactions :
                code == "Expirations" ? NotificationGroupCode.Expirations :
                code == "OnBoarding" ? NotificationGroupCode.OnBoarding :
                code == "OnBoardingFeature" ? NotificationGroupCode.OnBoardingFeature :
                code == "PreClearanceFeature" ? NotificationGroupCode.PreClearanceFeature :
                code == "DocumentManagementFeature" ? NotificationGroupCode.DocumentManagementFeature :
                default;
        }

        [Trace]
        private string GetNotificationType(int typeTemplateId)
        {
            string notificationTypecode = context.NOTIFICATION_TYPE_TEMPLATES
                .Where(n => n.TYPETEMPLATEID == typeTemplateId).FirstOrDefault()
                .NOTIFICATION_TYPE.TYPECODE;

            return notificationTypecode;
        }

        #endregion Activation Notification
    }
}