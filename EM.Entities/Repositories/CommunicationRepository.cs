using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Communications.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Notifications.TypeCodeData;
using EM.Entities.Awards;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Notifications;
using EM.Entities.Results;
using EM.Entities.Workflow;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocToPDFConverter;
using Syncfusion.Pdf;


namespace EM.Entities.Repositories
{
    public class CommunicationRepository : SessionInfoRepository, ICommunicationRepository
    {
        private static readonly log4net.ILog Log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly IDocumentRepository _documentRepository;
        private readonly IBrokerRepository _brokerRepository;
        private readonly IFeatureRepository _featureRepository;
        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="databaseContext"></param>
        /// <param name="documentRepository"></param>
        public CommunicationRepository(IOracleContext databaseContext, IDocumentRepository documentRepository, IBrokerRepository brokerRepository, IFeatureRepository featureRepository) : base(databaseContext)
        {
            _documentRepository = documentRepository;
            _brokerRepository = brokerRepository;
            _featureRepository = featureRepository;
        }

        #region online grant communication center
        /// <summary>
        /// get options for OGC
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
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
                    Log.Error("Unable to release grant package to participants.", ex);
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
                    Log.Error("Unable to unrelease grant package to participants.", ex);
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
                Log.Error("Unable to send grant package notfication.", ex);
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
        public Document GetOgcDocument(int companyId, int documentId, bool viewGrantPackage = false, int? grantId = null, bool ? optionType = null)
        {
            return _documentRepository.GetDocumentById(companyId, documentId, null, viewGrantPackage, grantId, optionType);
        }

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

        private void GenerateGrantMergeTable(string returnType, string grantType,
            int grantId, int companyId)
        {
            var p1 = new OracleParameter("InCompanyID", companyId);
            var p2 = new OracleParameter("InAwardType", grantType);
            var p3 = new OracleParameter("InGrantID", grantId);
            var p4 = returnType == "HTML" ? new OracleParameter("InDocumentType", "H") : new OracleParameter("InDocumentType", "T");
            var parameters = new object[] {p1, p2, p3, p4};

            // call proc to generate the Name-Value Pair (NVP) list of sql columns with corresponding data 
            // NVP's are stored in a temp table for reading
            context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_ogc.GenerateGrantMergeTable(InCompanyID => :InCompanyID, InAwardType => :InAwardType, InGrantID => :InGrantID, InDocumentType => :InDocumentType);END;",
                parameters);
        }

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
                    Log.Error("Unable to reset grant action status for the selected grant.", ex);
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
                    Log.Error("Unable to reset grant action status for the selected award.", ex);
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
                    Log.Error("Unable to clear the document acceptance for the selected grant package code.", ex);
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
        public NotificationCenterOption GetNotificationCenterOptions(int companyId)
        {
            var options = new NotificationCenterOption
            {
                WorkflowItems = GetWorkflowItemOptions(companyId),
                Roles = GetRoleOptions(companyId)
            };
            return options;
        }

        /// <summary>
        /// Get espp notification center options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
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
                    Log.Error("Database error saving Notification", ex);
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
                    Log.Error("Error deleting the notification and/or notification message", ex);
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
        public NotificationPreference GetNotificationPreference(int companyId)
        {
            var result = new NotificationPreference();
            var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
            if (company != null)
            {
                result.ActivateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow = new Preference
                {
                    Label = "Activate (checked) or Suspend (unchecked) the notifications you have selected (checked) below.",
                    Value = company.EMAILACTIVE.Equals("Y"),
                    Show = true
                };
            }

            var preferences = context.EMS_COMPANY_NOTIFICATIONS.Where(a => a.COMPANYID == companyId);

            //initialize id to 0 stating this is a new record
            result.Id = 0;

            result.NotifyWhenAnOptionIsCreated = new Preference
            {
                Label = NotificationType.EEOPTIONNOTIFYFLAG.GetDescription(),
                Value = false,
                Show = true
            };

            result.NotifyWhenARestrictedStockIsCreated = new Preference
            {
                Label = NotificationType.EERSNOTIFYFLAG.GetDescription(),
                Value = false,
                Show = true
            };

            result.NotifyOfEmployeeOnlineAcknowledgement = new Preference
            {
                Label = NotificationType.SOANOTIFYOFEEACTIONFLAG.GetDescription(),
                Value = false,
                Show = false
            };

            result.ElectronicSignatureRequiredReauthenticationForEmployeeAcknowledgement = new Preference
            {
                Label = NotificationType.ELECTRONICSIGNREQFLAG.GetDescription(),
                Value = false,
                Show = false
            };

            result.AllowEmployeeToAcknowledgeReceiptOfAwardOnline = new Preference
            {
                Label = NotificationType.EEALLOWONLINEACK.GetDescription(),
                Value = false,
                Show = false
            };

            result.AutomaticallyActivateOptionAwardsUponAcknowledgement = new Preference
            {
                Label = NotificationType.OPTIONAUTOACTIVATIONFLAG.GetDescription(),
                Value = false,
                Show = false
            };

            result.AutomaticallyActivateRestrictedStockAwardsUponAcknowledgement = new Preference
            {
                Label = NotificationType.RSAUTOACTIVATIONFLAG.GetDescription(),
                Value = false,
                Show = false
            };

            result.SendNotification14DaysBeforeOptionsExpire = new Preference
            {
                Label = NotificationType.OPTIONEXPIRE14.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification30DaysBeforeOptionsExpire = new Preference
            {
                Label = NotificationType.OPTIONEXPIRE30.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification60DaysBeforeOptionsExpire = new Preference
            {
                Label = NotificationType.OPTIONEXPIRE60.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification90DaysBeforeOptionsExpire = new Preference
            {
                Label = NotificationType.OPTIONEXPIRE90.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification180DaysBeforeOptionExpire = new Preference
            {
                Label = NotificationType.OPTIONEXPIRE180.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification15DaysBeforeRetirementEligibility = new Preference
            {
                Label = NotificationType.RETELIGIBILITY15.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification30DaysBeforeRetirementEligibility = new Preference
            {
                Label = NotificationType.RETELIGIBILITY30.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotification60DaysBeforeRetirementEligibility = new Preference
            {
                Label = NotificationType.RETELIGIBILITY60.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenAnExerciseApprovalIsRequired = new Preference
            {
                Label = NotificationType.EXERCISEAPPROVALNEEDED.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenAnExerciseIsApproved = new Preference
            {
                Label = NotificationType.EXERCISEAPPROVED.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenAnExerciseIsDenied = new Preference
            {
                Label = NotificationType.EXERCISEDENIED.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenAnExerciseStatuschange = new Preference
            {
                Label = NotificationType.EXERCISESETTLED.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenASection16EventHasOccurred = new Preference
            {
                Label = NotificationType.SECTION16EVENT.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenAnRsTaxEventHasOccurred = new Preference
            {
                Label = NotificationType.RSTAXEVENT.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenASecurityHasBeenIssued = new Preference
            {
                Label = NotificationType.SECURITYISSUE.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenAnEmployeeIsTerminated = new Preference
            {
                Label = NotificationType.EMPTERMEVENT.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationRegardingTheNextRsTaxableEvent = new Preference
            {
                Label = NotificationType.FUTURERSTAXABLEEVENT.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenABdbiFileIsSuccessfullyExportedImported = new Preference
            {
                Label = NotificationType.BDBIFILESUCCESS.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenABdbiFileIsFailedToExportImport = new Preference
            {
                Label = NotificationType.BDBIFILEFAILURE.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenCertificateIsExpiring = new Preference
            {
                Label = NotificationType.EXPIRINGCERTIFICATE.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenHrpcFilesImportSuccessfullyWithNoErrors = new Preference
            {
                Label = NotificationType.HRPCSUCCESSNOERRORS.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenHrpcFilesProcessSuccessfullyWithErrors = new Preference
            {
                Label = NotificationType.HRPCSUCCESSWITHERRORS.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenHrpcFilesAreReceivedAndProcessingFails = new Preference
            {
                Label = NotificationType.HRPCFAILURE.GetDescription(),
                Value = false,
                Show = true
            };

            result.SendNotificationWhenNewParticipantIsCreated = new Preference
            {
                Label = NotificationType.PARTICIPANTSUCCESS.GetDescription(),
                Value = false,
                Show = true
            };

            if (preferences.Any())
            {
                var preference = preferences.FirstOrDefault();
                if (preference != null)
                {

                    result.Id = companyId;

                    result.NotifyWhenAnOptionIsCreated.Value = preference.EEOPTIONNOTIFYFLAG.Equals("Y");
                    result.NotifyWhenARestrictedStockIsCreated.Value = preference.EERSNOTIFYFLAG.Equals("Y");

                    result.NotifyOfEmployeeOnlineAcknowledgement.Value = preference.SOANOTIFYOFEEACTIONFLAG.Equals("Y");
                    result.ElectronicSignatureRequiredReauthenticationForEmployeeAcknowledgement.Value = preference.ELECTRONICSIGNREQFLAG.Equals("Y");
                    result.AllowEmployeeToAcknowledgeReceiptOfAwardOnline.Value = preference.EEALLOWONLINEACK.Equals("Y");
                    result.AutomaticallyActivateOptionAwardsUponAcknowledgement.Value = preference.OPTIONAUTOACTIVATIONFLAG.Equals("Y");
                    result.AutomaticallyActivateRestrictedStockAwardsUponAcknowledgement.Value = preference.RSAUTOACTIVATIONFLAG.Equals("Y");

                    result.SendNotification14DaysBeforeOptionsExpire.Value = preference.OPTIONEXPIRE14.Equals("Y");
                    result.SendNotification30DaysBeforeOptionsExpire.Value = preference.OPTIONEXPIRE30.Equals("Y");
                    result.SendNotification60DaysBeforeOptionsExpire.Value = preference.OPTIONEXPIRE60.Equals("Y");
                    result.SendNotification90DaysBeforeOptionsExpire.Value = preference.OPTIONEXPIRE90.Equals("Y");
                    result.SendNotification180DaysBeforeOptionExpire.Value = preference.OPTIONEXPIRE180.Equals("Y");

                    result.SendNotification15DaysBeforeRetirementEligibility.Value = preference.RETELIGIBILITY15.Equals("Y");
                    result.SendNotification30DaysBeforeRetirementEligibility.Value = preference.RETELIGIBILITY30.Equals("Y");
                    result.SendNotification60DaysBeforeRetirementEligibility.Value = preference.RETELIGIBILITY60.Equals("Y");

                    result.SendNotificationWhenAnExerciseApprovalIsRequired.Value = preference.EXERCISEAPPROVALNEEDED.Equals("Y");
                    result.SendNotificationWhenAnExerciseIsApproved.Value = preference.EXERCISEAPPROVED.Equals("Y");
                    result.SendNotificationWhenAnExerciseIsDenied.Value = preference.EXERCISEDENIED.Equals("Y");
                    result.SendNotificationWhenAnExerciseStatuschange.Value = preference.EXERCISESETTLED.Equals("Y");

                    result.SendNotificationWhenASection16EventHasOccurred.Value = preference.SECTION16EVENT.Equals("Y");

                    result.SendNotificationWhenAnRsTaxEventHasOccurred.Value = preference.RSTAXEVENT.Equals("Y");
                    result.SendNotificationWhenASecurityHasBeenIssued.Value = preference.SECURITYISSUE.Equals("Y");

                    result.SendNotificationWhenAnEmployeeIsTerminated.Value = preference.EMPTERMEVENT.Equals("Y");
                    result.SendNotificationRegardingTheNextRsTaxableEvent.Value = preference.FUTURERSTAXABLEEVENT.Equals("Y");

                    result.SendNotificationWhenABdbiFileIsSuccessfullyExportedImported.Value = preference.BDBIFILESUCCESS.Equals("Y");
                    result.SendNotificationWhenABdbiFileIsFailedToExportImport.Value = preference.BDBIFILEFAILURE.Equals("Y");

                    result.SendNotificationWhenCertificateIsExpiring.Value = preference.EXPIRINGCERTIFICATE.Equals("Y");
                    result.SendNotificationWhenHrpcFilesImportSuccessfullyWithNoErrors.Value = preference.HRPCSUCCESSNOERRORS.Equals("Y");
                    result.SendNotificationWhenHrpcFilesProcessSuccessfullyWithErrors.Value = preference.HRPCSUCCESSWITHERRORS.Equals("Y");
                    result.SendNotificationWhenHrpcFilesAreReceivedAndProcessingFails.Value = preference.HRPCFAILURE.Equals("Y");

                    result.SendNotificationWhenNewParticipantIsCreated.Value = preference.PARTICIPANTSUCCESS.Equals("Y");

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
        public ISaveResult SaveNotificationPreference(NotificationPreference notificationPreference, int companyId, int userId)
        {
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {

                EMS_COMPANY_NOTIFICATION preference;

                if (notificationPreference.Id == 0)
                {
                    preference = new EMS_COMPANY_NOTIFICATION { COMPANYID = companyId };
                    context.EMS_COMPANY_NOTIFICATIONS.Add(preference);

                }
                else
                {
                    preference = context.EMS_COMPANY_NOTIFICATIONS.FirstOrDefault(a => a.COMPANYID == companyId);
                }
                if (preference != null)
                {
                    preference.EEOPTIONNOTIFYFLAG = notificationPreference.NotifyWhenAnOptionIsCreated.Result;
                    preference.EERSNOTIFYFLAG = notificationPreference.NotifyWhenARestrictedStockIsCreated.Result;

                    preference.ELECTRONICSIGNREQFLAG = notificationPreference.ElectronicSignatureRequiredReauthenticationForEmployeeAcknowledgement.Result;
                    preference.SOANOTIFYOFEEACTIONFLAG = notificationPreference.NotifyOfEmployeeOnlineAcknowledgement.Result;
                    preference.EEALLOWONLINEACK = notificationPreference.AllowEmployeeToAcknowledgeReceiptOfAwardOnline.Result;
                    preference.OPTIONAUTOACTIVATIONFLAG = notificationPreference.AutomaticallyActivateOptionAwardsUponAcknowledgement.Result;
                    preference.RSAUTOACTIVATIONFLAG = notificationPreference.AutomaticallyActivateRestrictedStockAwardsUponAcknowledgement.Result;

                    preference.OPTIONEXPIRE14 = notificationPreference.SendNotification14DaysBeforeOptionsExpire.Result;
                    preference.OPTIONEXPIRE30 = notificationPreference.SendNotification30DaysBeforeOptionsExpire.Result;
                    preference.OPTIONEXPIRE60 = notificationPreference.SendNotification60DaysBeforeOptionsExpire.Result;
                    preference.OPTIONEXPIRE90 = notificationPreference.SendNotification90DaysBeforeOptionsExpire.Result;
                    preference.OPTIONEXPIRE180 = notificationPreference.SendNotification180DaysBeforeOptionExpire.Result;

                    preference.RETELIGIBILITY15 = notificationPreference.SendNotification15DaysBeforeRetirementEligibility.Result;
                    preference.RETELIGIBILITY30 = notificationPreference.SendNotification30DaysBeforeRetirementEligibility.Result;
                    preference.RETELIGIBILITY60 = notificationPreference.SendNotification60DaysBeforeRetirementEligibility.Result;

                    preference.EXERCISEAPPROVALNEEDED = notificationPreference.SendNotificationWhenAnExerciseApprovalIsRequired.Result;
                    preference.EXERCISEAPPROVED = notificationPreference.SendNotificationWhenAnExerciseIsApproved.Result;
                    preference.EXERCISEDENIED = notificationPreference.SendNotificationWhenAnExerciseIsDenied.Result;
                    preference.EXERCISESETTLED = notificationPreference.SendNotificationWhenAnExerciseStatuschange.Result;

                    preference.SECTION16EVENT = notificationPreference.SendNotificationWhenASection16EventHasOccurred.Result;

                    preference.RSTAXEVENT = notificationPreference.SendNotificationWhenAnRsTaxEventHasOccurred.Result;
                    preference.SECURITYISSUE = notificationPreference.SendNotificationWhenASecurityHasBeenIssued.Result;

                    preference.EMPTERMEVENT = notificationPreference.SendNotificationWhenAnEmployeeIsTerminated.Result;
                    preference.FUTURERSTAXABLEEVENT = notificationPreference.SendNotificationRegardingTheNextRsTaxableEvent.Result;

                    preference.BDBIFILESUCCESS = notificationPreference.SendNotificationWhenABdbiFileIsSuccessfullyExportedImported.Result;
                    preference.BDBIFILEFAILURE = notificationPreference.SendNotificationWhenABdbiFileIsFailedToExportImport.Result;

                    preference.EXPIRINGCERTIFICATE = notificationPreference.SendNotificationWhenCertificateIsExpiring.Result;
                    preference.HRPCSUCCESSNOERRORS = notificationPreference.SendNotificationWhenHrpcFilesImportSuccessfullyWithNoErrors.Result;
                    preference.HRPCSUCCESSWITHERRORS = notificationPreference.SendNotificationWhenHrpcFilesProcessSuccessfullyWithErrors.Result;
                    preference.HRPCFAILURE = notificationPreference.SendNotificationWhenHrpcFilesAreReceivedAndProcessingFails.Result;

                    preference.PARTICIPANTSUCCESS = notificationPreference.SendNotificationWhenNewParticipantIsCreated.Result;
                }



                var company = context.BS__EMS_COMPANIES.FirstOrDefault(a => a.COMPANYID == companyId);
                if (company != null)
                {
                    company.EMAILACTIVE =
                        notificationPreference
                            .ActivateCheckedOrSuspendUncheckedTheNotificationsYouHaveSelectedCheckedBelow.Result;
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error("Database error saving Notification Preference", ex);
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
                Log.Error("Failed to update grant status");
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
                Log.Error("Failed to update grant status");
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
        /// get espp work flow item options
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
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

        public ActivationNoticeOptions GetActivationNoticeOptions(int companyId)
        {
            var options = new ActivationNoticeOptions
            {
                ActivationNoticeTypes = GetActivationNoticeTypes(companyId),
                ActivationNoticeTypeTemplates = GetActivationNoticeTypeTemplates()
            };
            return options;
        }

        private List<ActivationNoticeType> GetActivationNoticeTypes(int companyId)
        {
            //which group does this type belong to - is this feature enabled for company or not

            var result =
                context.NOTIFICATION_TYPES
                .Where(n => n.SYSTEMTYPE != "Y" && _featureRepository.IsFeatureEnabled((int)n.NOTIFICATION_GROUP.FEATUREID, companyId).Enabled == true).Select(
                        a =>
                            new ActivationNoticeType
                            {
                                typeid = (int)a.TYPEID,
                                typecode = a.TYPECODE,
                                typename = a.NAME
                            }).OrderBy(a => a.typename).ToList();



            //var result =
            //    context.NOTIFICATION_TYPES.Where(n => n.SYSTEMTYPE != "Y").Select(
            //            a =>
            //                new ActivationNoticeType
            //                {
            //                    typeid = (int)a.TYPEID,
            //                    typecode = a.TYPECODE,
            //                    typename = a.NAME
            //                }).OrderBy(a => a.typename).ToList();


            return !result.Any() ? new List<ActivationNoticeType>() : result;

        }

        private List<ActivationNoticeTypeTemplate> GetActivationNoticeTypeTemplates()
        {
            var result =
                context.NOTIFICATION_TYPE_TEMPLATES.Where(x => x.TEMPLATEID.HasValue && x.NOTIFICATION_TYPE.SYSTEMTYPE != "Y").Select(
                        a =>
                            new ActivationNoticeTypeTemplate
                            {
                                typetemplateid = (int)a.TYPETEMPLATEID,
                                typeid = (int)a.TYPEID,
                                templateid = (int)a.TEMPLATEID.Value,
                                templatecode = a.NOTIFICATION_TEMPLATE.TEMPLATECODE
                            }).OrderBy(a => a.templatecode).ToList();


            return !result.Any() ? new List<ActivationNoticeTypeTemplate>() : result;

        }

        public List<ActivationNoticeRecipients> GetActivationNoticeRecipients(int companyId, int roleId, int typeTemplateId)
        {
            //get notification type code from typeTemplateId
            string notificationTypeCode = GetNotificationType(typeTemplateId);

            var translator = new NotificationEnumTranslator();
            string notificationQueueStateSentString = translator.TranslateNotificationQueueState(NotificationQueueState.Sent).ToUpper();

            decimal notificationQueueStateSentId = context.NOTIFICATION_QUEUE_STATES.Where(n => n.QUEUESTATECODE.ToUpper() == notificationQueueStateSentString).FirstOrDefault().QUEUESTATEID;

            var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
            var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;

            var recipientsList = new List<ActivationNoticeRecipients>();

            //if there is a broker associated with company, only then eligible for activation emails 
            if (brokerId.HasValue)
            {
                try
                {
                    var entities = context.Database.SqlQuery<Onboarding>(
                        @"begin pkg_notification.sp_get_valid_participants(in_companyid => :COMPANYID, in_roleid => :ROLEID,  in_typecode => :TYPECODE, out_recordset => :RECORDSET); end;",
                        new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("ROLEID",    roleId),
                    new OracleParameter("TYPECODE",  notificationTypeCode),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();

                    ActivationNoticeRecipients recipientData;
                    foreach (var entity in entities)
                    {
                        //if participant advisor exists for that broker, then account number shouldn't be present
                        EMS_PARTICIPANT_ADVISOR participantAdvisor = context.EMS_PARTICIPANT_ADVISORS.Where(x => x.BROKERID == brokerId && x.EQUITYHOLDERID == entity.equityholderid).FirstOrDefault();

                        if (participantAdvisor == null || participantAdvisor.ACCOUNTNUMBER == null)
                        {
                            recipientData = new ActivationNoticeRecipients();

                            var notificationQueueItems = context.NOTIFICATION_QUEUE.Where(q =>
                                    q.EQUITYHOLDERID == entity.equityholderid && q.TYPETEMPLATEID == typeTemplateId && q.QUEUESTATEID == notificationQueueStateSentId)
                                .OrderByDescending(q => q.QUEUETIMESTAMP);

                            if (notificationQueueItems.Count() > 0)
                            {
                                //Last modified for successful emails will be the delivery time. This code can be updated 
                                //once we track information with sendgrid about actual delivery 
                                recipientData.lastEmailSentDate = notificationQueueItems.FirstOrDefault().LASTMODDATETIME;
                            }

                            recipientData.emailCount = notificationQueueItems.Count();
                            recipientData.equityholderid = entity.equityholderid;
                            recipientData.equityholdercode = entity.equityholdercode;
                            recipientData.sharesoutstanding = entity.sharesoutstanding;
                            recipientData.name = entity.name;
                            recipientData.dateofbirth = entity.dateofbirth;
                            recipientData.jobtitle = entity.jobtitle;
                            recipientData.emailaddress = entity.emailaddress;
                            recipientData.addressline1 = entity.addressline1;
                            recipientData.zipcode = entity.zipcode;
                            recipientData.country = entity.countrycode;
                            recipientData.insider = entity.insider;
                            recipientData.department = entity.department;
                            recipientData.usercode1 = entity.usercode1;
                            recipientData.usercode2 = entity.usercode2;
                            recipientData.usercode3 = entity.usercode3;
                            recipientData.usercode4 = entity.usercode4;
                            recipientData.usercode5 = entity.usercode5;
                            recipientData.usercode6 = entity.usercode6;
                            recipientData.usercode7 = entity.usercode7;
                            recipientData.usercode8 = entity.usercode8;
                            recipientData.usercode9 = entity.usercode9;
                            recipientData.usercode10 = entity.usercode10;
                            recipientData.usercode11 = entity.usercode11;
                            recipientData.usercode12 = entity.usercode12;
                            recipientsList.Add(recipientData);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("Unable to get activation notice recipients", ex);
                }
            }
            return recipientsList;
        }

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