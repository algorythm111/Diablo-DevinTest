using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Interfaces.Results;
using LinqKit;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Utilities.Extensions;
using EM.Entities.Views;
using EM.Entities.Results;
using EM.BusinessLogic.Vendors;
using EM.Entities.Companies;
using EM.BusinessLogic.DomainServices;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using EM.Entities.Documents;
using Datadog.Trace.Annotations;

namespace EM.Entities.Repositories
{
    public class DocumentRepository : SessionInfoRepository, IDocumentRepository
    {
        public static string SVC_TYPE_BOXUPLOAD = "BOXUPLOAD";
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<DocumentRepository>();

        public DocumentRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Trace]
        public List<Document> GetAllDocuments(int companyId, string type)
        {
            return QueryDocuments(companyId, type);
        }

        [Trace]
        public List<Document> GetDocumentList(int companyId, string type, string linkedTo = null, string linkDescription = null, string documentName = null, bool notDeleted = true, int? sourceId = null)
        {
            return QueryDocuments(companyId, type, null, linkedTo, linkDescription, documentName, notDeleted, sourceId);
        }

        [Trace]
        public Document GetDocumentById(int companyId, int docId, string type, bool viewGrantPackage = false, int? grantId = null, bool? optionType = null)
        {
            return QueryDocuments(companyId, type, docId, viewGrantPackage: viewGrantPackage, grantId: grantId, optionType: optionType).FirstOrDefault();
        }

        [Trace]
        private List<Document> QueryDocuments(int companyId, string type = null, int? docId = null, string linkedTo = null, string linkDescription = null, string documentName = null, bool notDeleted = true, int? sourceId = null, bool viewGrantPackage = false, int? grantId = null, bool? optionType = null)
        {
            var docPredicate = PredicateBuilder.True<EMS_PARTICIPANT_DOCUMENT>().And(x => x.COMPANYID == companyId);

            if (!string.IsNullOrEmpty(type))
                docPredicate = docPredicate.And(x => x.TYPE == type);
            if (notDeleted)
                docPredicate = docPredicate.And(x => x.DELETEDFLAG != "Y");
            if (docId.HasValue)
                docPredicate = docPredicate.And(x => x.DOCID == docId);
            if (!string.IsNullOrEmpty(documentName))
                docPredicate = docPredicate.And(x => x.DOCTITLE.ToLower().Contains(documentName));

            var docLinkPredicate = PredicateBuilder.True<V_EMS_P_DOC_LINK>().And(x => x.COMPANYID == companyId);

            if (!string.IsNullOrEmpty(linkedTo) && !linkedTo.Equals("A"))
            {
                docLinkPredicate = docLinkPredicate.And(x => x.SOURCETYPE == linkedTo);
            }

            if (!string.IsNullOrEmpty(linkDescription))
            {
                docLinkPredicate = docLinkPredicate.And(x => x.SOURCETYPE_DISP.ToLower().Contains(linkDescription.ToLower()) || x.SOURCENAME.ToLower().Contains(linkDescription.ToLower()));
            }

            if (sourceId.HasValue)
            {
                docLinkPredicate = docLinkPredicate.And(x => x.SOURCEID == sourceId);
            }

            if (!string.IsNullOrEmpty(linkedTo) && !linkedTo.Equals("A") || !string.IsNullOrEmpty(linkDescription) || sourceId.HasValue)
            {
                var docIds = context.V_EMS_P_DOC_LINK.AsExpandable().Where(docLinkPredicate).Select(x => x.DOCID);
                docPredicate = docPredicate.And(x => docIds.Contains(x.DOCID));
            }

            var entities = context.EMS_PARTICIPANT_DOCUMENTS.AsExpandable().Where(docPredicate).Select(d => new
            {
                Id = d.DOCID,
                Type = d.TYPE,
                CompanyId = d.COMPANYID,
                DocumentNumber = d.DOCNUMBER,
                DocumentName = d.DOCTITLE,
                DocumentDescription = d.DESCR,
                //DocumentData = d.EMS_PARTICIPANT_DOCUMENT_FILE.DOCUMENT,
                FileName = d.FILENAME,
                AsOfDate = d.ASOFDATE,
                LastModifiedDate = d.LASTMODDATETIME,
                CategoryId = d.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORYID,
                Prefix = d.EMS_PARTICIPANT_DOCUMENT_CAT.PREFIX,
                Category = d.EMS_PARTICIPANT_DOCUMENT_CAT.CATEGORY,
                PublicFlag = d.PUBLICFLAG,
                AcceptanceRequired = d.ACCEPTANCEREQUIRED,
                IsSecurityCertificate = d.ISSECURITYCERTIFICATE,
                IsSecurityIssueCertificate = d.ISSECURITYISSUECERTIFICATE,
                MergeTypeDoc = d.MERGETYPEDOCUMENT,
                Links = context.V_EMS_P_DOC_LINK.Where(x => x.DOCID == d.DOCID && x.COMPANYID == companyId)
            });

            var materializedEntites = entities.ToList();

            var documents = new List<Document>();
            foreach (var entity in materializedEntites)
            {
                var doc = new Document
                {
                    Id = Convert.ToInt32(entity.Id),
                    DocumentCode = $"{entity.Prefix}{entity.DocumentNumber:00000000}",
                    Type = entity.Type,
                    CompanyId = Convert.ToInt32(entity.CompanyId),
                    DocumentName = entity.DocumentName,
                    DocumentDescription = entity.DocumentDescription,
                    FileName = entity.FileName
                };

                if (docId != null)
                {
                    var docData = viewGrantPackage ? !optionType.HasValue ? context.EMS_GRANT_DOCUMENTS.FirstOrDefault() :
                        context.EMS_GRANT_DOCUMENTS.FirstOrDefault(a => a.GRANTID == grantId && a.DOCID == doc.Id && optionType.Value
                        || a.RSAWARDID == grantId && a.DOCID == doc.Id && !optionType.Value) : null;

                    if (docData == null)
                    {
                        doc.DocumentData = context.EMS_PARTICIPANT_DOCUMENT_FILES.FirstOrDefault(x => x.DOCID == doc.Id)?.DOCUMENT;
                        doc.GrantPackageDocument = false;
                    }

                    if (docData != null && viewGrantPackage)
                    {
                        doc.DocumentData = docData.DOCUMENT;
                        doc.GrantPackageDocument = true;
                        doc.FileName = docData.FILENAME;
                    }
                }

                doc.PublicFlag = entity.PublicFlag == "Y";
                doc.AcceptanceRequired = entity.AcceptanceRequired == "Y";
                doc.MergeTypeDocument = entity.MergeTypeDoc == "Y";
                doc.EffectiveDate = entity.AsOfDate;
                doc.LastModified = entity.LastModifiedDate;
                doc.IsSecurityCertificate = entity.IsSecurityCertificate == "Y";
                doc.IsSecurityIssueCertificate = entity.IsSecurityIssueCertificate == "Y";

                doc.Category = new DocumentCategory
                {
                    Id = entity.CategoryId.ToInt(),
                    Category = entity.Category,
                    Prefix = entity.Prefix
                };
                foreach (var link in entity.Links)
                {
                    if (link.SOURCETYPE.ToLower() == "grantpackage")
                    {
                        var value = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPID == link.SOURCEID).Select(x => new
                        {
                            CODENAME = x.VALUE
                        }).FirstOrDefault();

                        doc.Links.Add(new DocumentLink
                        {
                            Id = link.SOURCEID.ToInt(),
                            Type = link.SOURCETYPE,
                            Name = value.CODENAME,
                            Description = link.SOURCETYPE_DISP
                        });
                    }
                    else
                    {
                        doc.Links.Add(new DocumentLink
                        {
                            Id = link.SOURCEID.ToInt(),
                            Type = link.SOURCETYPE,
                            Name = link.SOURCENAME,
                            Description = link.SOURCETYPE_DISP
                        });
                    }
                }
                documents.Add(doc);
            }
            return documents;
        }

        [Trace]
        public ISaveResult PersistDocument(int companyId, int userId, int docId, Document document, byte[] fileData = null)
        {
            ISaveResult result = new SaveResult();
            using (var trans = context.Database.BeginTransaction())
            {
                var entity = context.EMS_PARTICIPANT_DOCUMENTS.FirstOrDefault(x => x.COMPANYID == companyId && x.DOCID == docId);
                if (entity == null)
                {
                    entity = new EMS_PARTICIPANT_DOCUMENT();

                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PARTICIPANT_DOCS.NEXTVAL FROM DUAL");
                    var counter = GetDocumentCounter(companyId, docId);

                    entity.DOCID = key.FirstOrDefault();
                    entity.DOCNUMBER = counter.NEXTNUMBER;
                    entity.COMPANYID = companyId;
                    entity.DELETEDFLAG = "N";
                    counter.NEXTNUMBER = counter.NEXTNUMBER + 1;
                    docId = entity.DOCID.ToInt();

                    context.EMS_PARTICIPANT_DOCUMENTS.Add(entity);
                }

                entity.DOCTITLE = document.DocumentName;
                entity.CATEGORYID = document.Category.Id;
                entity.DESCR = document.DocumentDescription;
                entity.FILENAME = document.FileName;
                if (!string.IsNullOrEmpty(document.ContentType))
                {
                    entity.CONTENTTYPE = document.ContentType;
                }
                if (document.FileSize != 0)
                {
                    entity.FILESIZE = document.FileSize;
                }
                entity.TYPE = document.Type;
                entity.MERGETYPEDOCUMENT = document.MergeTypeDocument ? "Y" : "N";
                entity.ISRESTRICTED = document.RestrictDocument ? "Y" : "N";
                entity.ACCEPTANCEREQUIRED = document.AcceptanceRequired ? "Y" : "N";
                entity.ASOFDATE = document.EffectiveDate.Date;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.ISSECURITYCERTIFICATE = document.IsSecurityCertificate ? "Y" : "N";
                entity.ISSECURITYISSUECERTIFICATE = document.IsSecurityIssueCertificate ? "Y" : "N";

                if (document.PublicFlag && document.Links.Any())
                    entity.PUBLICFLAG = "N";
                else
                    entity.PUBLICFLAG = document.PublicFlag ? "Y" : "N";

                if (fileData != null)
                {
                    var documentFile = context.EMS_PARTICIPANT_DOCUMENT_FILES.FirstOrDefault(x => x.COMPANYID == companyId && x.DOCID == entity.DOCID);
                    if (documentFile == null)
                    {
                        documentFile = new EMS_PARTICIPANT_DOCUMENT_FILE
                        {
                            DOCID = entity.DOCID,
                            COMPANYID = companyId
                        };
                        context.EMS_PARTICIPANT_DOCUMENT_FILES.Add(documentFile);
                    }
                    documentFile.DOCUMENT = fileData;
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                    result.CreatedIds.Add(entity.DOCID.ToInt());
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save document");
                    result.Errors.Add("Database error during save operation");
                }
            }

            if (!result.Successful)
                return result;

            var linkUpdateResult = UpdateLinks(companyId, docId, document, false);
            if (!linkUpdateResult.Successful)
                return linkUpdateResult;

            var addFileToBoxResult = new SaveResult();
            if (document.RestrictDocument)
                addFileToBoxResult = AddFileToBoxAndUpdate(fileData, companyId, docId);

            return !addFileToBoxResult.Successful ? addFileToBoxResult : result;
        }

        [Trace]
        public ISaveResult DeleteDocument(int companyId, int docId)
        {
            var result = new SaveResult();

            var documentLinks = context.EMS_PARTICIPANT_DOCUMENT_LINKS.Where(x => x.COMPANYID == companyId && x.DOCID == docId);
            context.EMS_PARTICIPANT_DOCUMENT_LINKS.RemoveRange(documentLinks);

            var documents = context.EMS_PARTICIPANT_DOCUMENTS.Where(x => x.COMPANYID == companyId && x.DOCID == docId);
            context.EMS_PARTICIPANT_DOCUMENTS.RemoveRange(documents);

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to delete document");
                result.Errors.Add("Database error during delete operation");
            }
            return result;
        }

        [Trace]
        public ISaveResult AddLink(int companyId, int docId, string linkType, int linkId, bool commitChanges = true)
        {
            var result = new SaveResult();

            var link = new EMS_PARTICIPANT_DOCUMENT_LINK();
            link.COMPANYID = companyId;
            link.DOCID = docId;
            switch (linkType)
            {
                case "equityholder":
                    link.EQUITYHOLDERID = linkId;
                    break;
                case "grant":
                    link.GRANTID = linkId;
                    break;
                case "rsaward":
                    link.RSAWARDID = linkId;
                    break;
                case "grantpackagecode":
                case "grantpackage":
                    link.GRANTPACKAGECODEID = linkId;
                    break;
                case "exercisepackagecode":
                    link.EXERCISEPACKAGECODEID = linkId;
                    break;
                case "plan":
                    link.PLANID = linkId;
                    break;
                case "exercise":
                case "securitytype":
                case "security":
                case "securityissuecertificate":
                case "securitycertificate":
                    link.SOURCETYPE = linkType.ToUpper();
                    link.SOURCEID = linkId;
                    break;
            }
            #region EF save
            //context.EMS_PARTICIPANT_DOCUMENT_LINKS.Add(link);

            //if (!commitChanges)
            //    return result;

            //try
            //{
            //    result.RecordsChanged += context.SaveChanges();
            //}
            //catch(Exception ex)
            //{
            //    log.Error(ex, "Failed to add links");
            //    result.Errors.Add("Database error during save operation");
            //}
            #endregion
            try
            {

                var sql = @"INSERT INTO EMS_PARTICIPANT_DOCUMENT_LINK 
                                            (COMPANYID, DOCID, PLANID, RSAWARDID, GRANTID, EQUITYHOLDERID, GRANTPACKAGECODEID, EXERCISEPACKAGECODEID, SOURCETYPE, SOURCEID)
                                    VALUES (:COMPANYID, :DOCID, :PLANID, :RSAWARDID, :GRANTID, :EQUITYHOLDERID, :GRANTPACKAGECODEID, :EXERCISEPACKAGECODEID, :SOURCETYPE, :SOURCEID)";

                var transaction = context.Database.CurrentTransaction;
                var conn = context.Database.Connection as OracleConnection;
                conn.Open();
                var cmd = new OracleCommand(sql, conn);

                cmd.Parameters.Add(":COMPANYID", OracleDbType.Int32, ParameterDirection.Input).Value = link.COMPANYID;
                cmd.Parameters.Add(":DOCID", OracleDbType.Int32, ParameterDirection.Input).Value = link.DOCID;
                cmd.Parameters.Add(":PLANID", OracleDbType.Int32, ParameterDirection.Input).Value = link.PLANID;
                cmd.Parameters.Add(":RSAWARDID", OracleDbType.Int32, ParameterDirection.Input).Value = link.RSAWARDID;
                cmd.Parameters.Add(":GRANTID", OracleDbType.Int32, ParameterDirection.Input).Value = link.GRANTID;
                cmd.Parameters.Add(":EQUITYHOLDERID", OracleDbType.Int32, ParameterDirection.Input).Value = link.EQUITYHOLDERID;
                cmd.Parameters.Add(":GRANTPACKAGECODEID", OracleDbType.Int32, ParameterDirection.Input).Value = link.GRANTPACKAGECODEID;
                cmd.Parameters.Add(":EXERCISEPACKAGECODEID", OracleDbType.Int32, ParameterDirection.Input).Value = link.EXERCISEPACKAGECODEID;
                cmd.Parameters.Add(":SOURCETYPE", OracleDbType.NVarchar2, ParameterDirection.Input).Value = link.SOURCETYPE;
                cmd.Parameters.Add(":SOURCEID", OracleDbType.Int32, ParameterDirection.Input).Value = link.SOURCEID;

                cmd.ExecuteNonQuery();
                conn.Close();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save link");
                result.Errors.Add("Database error during save operation");
            }

            return result;
        }

        [Trace]
        public ISaveResult UpdateLinks(int companyId, int docId, Document document, bool commitChanges = true)
        {
            ISaveResult result = new SaveResult();

            result = DeleteAllLinks(companyId, docId, commitChanges: commitChanges);

            foreach (var link in document.Links)
            {
                if (link.Type == "security" && document.IsSecurityIssueCertificate)
                    link.Type = "securityissuecertificate";
                else if (link.Type == "securitytype" && document.IsSecurityCertificate)
                    link.Type = "securitycertificate";

                result = AddLink(companyId, docId, link.Type, link.Id, commitChanges);
                if (!result.Successful)
                    return result;
            }
            return result;

        }

        [Trace]
        public ISaveResult DeleteLink(int companyId, int docId, int typeId, int linkId)
        {
            return DeleteLinks(companyId, docId, linkId, typeId);
        }

        [Trace]
        public ISaveResult DeleteAllLinks(int companyId, int docId, bool commitChanges)
        {
            return DeleteLinks(companyId, docId, commitChanges: commitChanges);
        }

        [Trace]
        public ISaveResult DeleteLinkType(int companyId, int docId, int linkTypeId)
        {
            return DeleteLinks(companyId, docId, null, linkTypeId);
        }

        [Trace]
        private ISaveResult DeleteLinks(int companyId, int docId, int? linkId = null, int? linkTypeId = null, bool commitChanges = false)
        {
            var result = new SaveResult();
            #region EF remove
            //var predicate = PredicateBuilder.True<EMS_PARTICIPANT_DOCUMENT_LINK>()
            //                                .And(l => l.COMPANYID == companyId)
            //                                .And(l => l.DOCID == docId);
            //#region if linkTypeId has value
            //if (linkTypeId.HasValue) {
            //    switch (linkTypeId)
            //    {
            //        case 1:
            //            predicate = predicate.And(l => l.EQUITYHOLDERID != null);
            //            if (linkId.HasValue) predicate = predicate.And(l => l.EQUITYHOLDERID == linkId.Value);
            //            break;
            //        case 2:
            //            predicate = predicate.And(l => l.GRANTID != null);
            //            if (linkId.HasValue) predicate = predicate.And(l => l.GRANTID == linkId.Value);
            //            break;
            //        case 3:
            //            predicate = predicate.And(l => l.RSAWARDID != null);
            //            if (linkId.HasValue) predicate = predicate.And(l => l.RSAWARDID == linkId.Value);
            //            break;
            //        case 4:
            //            predicate = predicate.And(l => l.SOURCETYPE == "EXERCISE");
            //            if (linkId.HasValue) predicate = predicate.And(l => l.SOURCEID == linkId.Value);
            //            break;
            //        case 5:
            //            predicate = predicate.And(l => l.SOURCETYPE == "SECURITY");
            //            if (linkId.HasValue) predicate = predicate.And(l => l.SOURCEID == linkId.Value);
            //            break;
            //        case 6:
            //            predicate = predicate.And(l => l.SOURCETYPE == "SECURITYTYPE");
            //            if (linkId.HasValue) predicate = predicate.And(l => l.SOURCEID == linkId.Value);
            //            break;
            //    }
            //}
            //#endregion

            //var links = context.EMS_PARTICIPANT_DOCUMENT_LINKS.AsExpandable().Where(predicate);
            //if(links.Any())
            //    context.EMS_PARTICIPANT_DOCUMENT_LINKS.RemoveRange(links);

            //if (!commitChanges)
            //    return result;
            //try {
            //    result.RecordsChanged += context.SaveChanges();
            //}
            //catch (Exception ex)
            //{
            //    log.Error(ex, "Failed to delete links");
            //    result.Errors.Add("Database error during delete operation");
            //}
            #endregion

            try
            {
                var conn = context.Database.Connection as OracleConnection;
                conn.Open();
                var sql = "DELETE FROM EMS_PARTICIPANT_DOCUMENT_LINK WHERE COMPANYID = :COMPANYID AND DOCID = :DOCID";
                var cmd = new OracleCommand(sql, conn);
                cmd.Parameters.Add("COMPANYID", OracleDbType.Int32, ParameterDirection.Input).Value = companyId;
                cmd.Parameters.Add("DOCID", OracleDbType.Int32, ParameterDirection.Input).Value = docId;

                cmd.ExecuteNonQuery();
                conn.Close();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Link delete failed");
                result.Errors.Add("Database error during link delete.");
            }

            return result;
        }

        [Trace]
        private EMS_PARTICIPANT_DOCUMENT_CNTR GetDocumentCounter(int companyId, int docId)
        {
            var ctr = context.EMS_PARTICIPANT_DOCUMENT_CNTR.FirstOrDefault(x => x.COMPANYID == companyId);

            if (ctr != null) return ctr;

            ctr = new EMS_PARTICIPANT_DOCUMENT_CNTR();
            ctr.COMPANYID = companyId;
            ctr.NEXTNUMBER = 1;
            ctr.LASTMODUSERID = 0;
            context.EMS_PARTICIPANT_DOCUMENT_CNTR.Add(ctr);
            return ctr;
        }

        [Trace]
        private SaveResult AddFileToBoxAndUpdate(byte[] fileData, int companyId, int docId)
        {
            var result = new SaveResult();
            var vendor = GetVendor(fileData, companyId, SVC_TYPE_BOXUPLOAD);
            if (vendor.CompanyApiKey == null)
            {
                return result;
            }

            var boxRequestResponse = BoxIntegration.ExecuteRequest(vendor.ServiceEndPointUrl, vendor.CompanyApiKey, fileData);

            var document = context.EMS_PARTICIPANT_DOCUMENTS.FirstOrDefault(x => x.COMPANYID == companyId && x.DOCID == docId);
            if (document == null)
            {
                result.Errors.Add("error retrieving participant document for update from box api");
            }
            document.EXTSVC_EXTID = boxRequestResponse.Id;
            document.EXTSVC_VENDOR_SERVICE_ID = vendor.ServiceVendorID;

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save participant document when updating box");
                result.Errors.Add("Database error during save operation.");
            }
            return result;
        }

        [Trace]
        private Vendor GetVendor(byte[] fileData, int companyId, string svcType)
        {
            var predicate = PredicateBuilder.True<EMS_VENDOR_SERVICE>()
                                            .And(s => s.SERVICETYPE == svcType)
                                            .And(s => s.STATUS == "ACTIVE");

            var entity = (from s in context.EMS_VENDOR_SERVICES.AsExpandable().Where(predicate)
                          join c in context.EMS_VENDOR_COMPANY on s.ID equals c.VENDOR_SERVICE_ID
                          where c.COMPANYID == companyId
                          && c.STATUS == "ACTIVE"
                          select new Vendor
                          {
                              ServiceName = s.SERVICENAME,
                              ServiceEndPointUrl = s.SERVICEENDPOINTURL,
                              ServiceStatus = s.STATUS,
                              ServiceType = s.SERVICETYPE,
                              ServiceVendorID = Convert.ToInt32(c.VENDOR_SERVICE_ID),
                              CompanyApiKey = c.APIKEY,
                              CompanyVendorStatus = c.STATUS
                          }).FirstOrDefault();

            if (entity == null)
                return new Vendor();

            entity.CompanyID = companyId;
            return entity;
        }

        #region DOCUMENT OPTIONS
        [Trace]
        public Dictionary<int, string> GetDocumentParticipants(int companyId, int docId)
        {
            var entities = (from pd in context.EMS_PARTICIPANT_DOCUMENT_LINKS
                            join eqh in context.EMS_EQUITYHOLDERS
                                on new { eid = (decimal)pd.EQUITYHOLDERID, cid = pd.COMPANYID }
                                equals new { eid = eqh.EQUITYHOLDERID, cid = (decimal)eqh.COMPANYID }
                            where pd.DOCID == docId
                            & eqh.COMPANYID == companyId
                            select new
                            {
                                Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(eqh.EQUITYHOLDERID, "F", companyId, null),
                                Code = eqh.EQUITYHOLDERCODE,
                                Id = eqh.EQUITYHOLDERID
                            }).ToList()
                            .Select(x => new
                            {
                                Id = x.Id,
                                Name = $"{x.Name} ({x.Code})"
                            });

            return entities.ToSafeDictionary(x => x.Id.ToInt(), x => x.Name, x => !string.IsNullOrEmpty(x.Name));
        }

        [Trace]
        public Dictionary<int, string> GetDocumentGrants(int companyId, int docId)
        {
            return GetAwardsOrGrants(companyId, docId, "o", "grant");
        }

        [Trace]
        public Dictionary<int, string> GetDocumentAwards(int companyId, int docId)
        {
            return GetAwardsOrGrants(companyId, docId, "r", "rsaward");
        }

        [Trace]
        private Dictionary<int, string> GetAwardsOrGrants(int companyId, int docId, string awardType, string sourceType)
        {
            var entities = (from g in context.V_EMS_ALL_STATUS_AWARDS
                            join eqh in context.EMS_EQUITYHOLDERS on g.EQUITYHOLDERID equals eqh.EQUITYHOLDERID
                            join l in context.V_EMS_P_DOC_LINK on g.GRANTID equals l.SOURCEID
                            where g.COMPANYID == companyId
                                && eqh.COMPANYID == companyId
                                && g.AWARDTYPE == awardType
                                && l.DOCID == docId
                                && l.SOURCETYPE == sourceType
                            select new
                            {
                                ObjId = g.GRANTID,
                                GrantNumber = g.GRANTNUMBER,
                                GrantType = g.GRANTTYPE,
                                Owner = eqh.OWNERNAME
                            }).ToList();

            var kvPair = entities.Select(x => new
            {
                Id = x.ObjId,
                Display = $"{x.GrantNumber} ({x.GrantType}, {x.Owner})"
            });

            return kvPair.ToSafeDictionary(x => x.Id.ToInt(), x => x.Display, x => !string.IsNullOrEmpty(x.Display));
        }

        [Trace]
        public Dictionary<int, string> GetDocumentExercises(int companyId, int docId)
        {
            var entities = (from e in context.BS__EMS_STOCK_OPTION_EXERCISES
                            join g in context.V_EMS_ALL_AWARDS on e.GRANTID equals g.GRANTID
                            join h in context.EMS_EQUITYHOLDERS on g.EQUITYHOLDERID equals h.EQUITYHOLDERID
                            join l in context.V_EMS_P_DOC_LINK on e.EXERCISEID equals l.SOURCEID
                            where g.COMPANYID == companyId
                                && h.COMPANYID == companyId
                                && l.DOCID == docId
                                && l.SOURCETYPE.ToLower() == "exercise"
                            select new
                            {
                                ObjId = e.EXERCISEID,
                                Number = e.EXERCISESEQUENCENO,
                                Owner = h.OWNERNAME
                            }).ToList();

            var kvPair = entities.Select(x => new
            {
                Id = x.ObjId,
                Display = $"{x.Number} ({x.Owner})"
            });
            return kvPair.ToSafeDictionary(x => x.Id.ToInt(), x => x.Display, x => !string.IsNullOrEmpty(x.Display));
        }

        [Trace]
        public Dictionary<int, string> GetDocumentSecurityIssue(int companyId, int docId)
        {
            var entities = (from si in context.BS__EMS_SECURITY_ISSUES
                            join eqh in context.EMS_EQUITYHOLDERS on si.EQUITYHOLDERID equals eqh.EQUITYHOLDERID
                            join dl in context.V_EMS_P_DOC_LINK on si.SECURITYISSUEID equals dl.SOURCEID
                            join sec in context.BS__EMS_SECURITIES on si.SECURITYID equals sec.SECURITYID
                            where si.COMPANYID == companyId
                            && eqh.COMPANYID == companyId
                            && dl.DOCID == docId
                            && (dl.SOURCETYPE.ToLower() == "security" || dl.SOURCETYPE.ToLower() == "securityissuecertificate")
                            select new
                            {
                                ObjId = si.SECURITYISSUEID,
                                CertificatePrefix = sec.CERTIFICATEPREFIX,
                                CertificateNumber = si.CERTIFICATENUMBER,
                                Owner = eqh.OWNERNAME,
                                NumOfShares = si.NUMBEROFSHARES
                            }).ToList();

            var kvPairs = entities.Select(x => new
            {
                Id = x.ObjId,
                Display = $"{x.CertificatePrefix}{x.CertificateNumber} ({x.Owner}, {x.NumOfShares} Shares)"
            });

            return kvPairs.ToSafeDictionary(x => x.Id.ToInt(), x => x.Display, x => !string.IsNullOrEmpty(x.Display));
        }

        [Trace]
        public Dictionary<int, string> GetDocumentSecurity(int companyId, int docId)
        {
            var entities = context.BS__EMS_SECURITIES.Where(sec => sec.COMPANYID == companyId)
                                    .Join(context.V_EMS_P_DOC_LINK
                                                    .Where(doc => doc.DOCID == docId && doc.SOURCETYPE.ToLower() == "securitytype" || doc.SOURCETYPE.ToLower() == "securitycertificate"),
                                     sec => sec.SECURITYID,
                                     doc => doc.SOURCEID,
                                     (sec, doc) => new
                                     {
                                         Id = sec.SECURITYID,
                                         Display = sec.SECURITYNAME
                                     }).ToList();

            return entities.ToSafeDictionary(x => x.Id.ToInt(), x => x.Display, x => !string.IsNullOrEmpty(x.Display));
        }
        #endregion

        #region SEARCH OPTIONS
        [Trace]
        public Dictionary<int, string> GetAvailableCategories()
        {
            var entities = context.EMS_PARTICIPANT_DOCUMENT_CAT.Select(x => new
            {
                Id = x.CATEGORYID,
                Category = x.CATEGORY
            }).ToList();
            return entities.ToSafeDictionary(x => x.Id.ToInt(), x => x.Category, x => !string.IsNullOrEmpty(x.Category));
        }

        //package codes
        [Trace]
        public Dictionary<int, string> GetAvailableGrantPackageCodes(int companyId, string type)
        {
            var entities = context.BS__LOOKUP_VALUES.Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 29)
                                    .Join(context.EMS_LOOKUP_CATEGORY_TYPES.Where(ct => ct.TYPE == type),
                                    lv => lv.LOOKUPID,
                                    ct => ct.LOOKUPID,
                                    (lv, ct) => new
                                    {
                                        Id = lv.LOOKUPID,
                                        Value = lv.VALUE
                                    }).OrderBy(lv => lv.Value).ToList();
            return entities.ToSafeDictionary(x => x.Id.ToInt(), x => x.Value, x => !string.IsNullOrEmpty(x.Value));
        }

        //exercise package codes
        [Trace]
        public Dictionary<int, string> GetAvailableExercisePackageCodes(int companyId)
        {
            var entities = context.BS__LOOKUP_VALUES
                                    .Where(lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == 30)
                                    .Select(lv => new { Id = lv.LOOKUPID, Value = lv.VALUE })
                                    .OrderBy(lv => lv.Value).ToList();

            return entities.ToSafeDictionary(x => x.Id.ToInt(), x => x.Value, x => !string.IsNullOrEmpty(x.Value));
        }

        //plans
        [Trace]
        public Dictionary<int, string> GetAvailablePlans(int companyId)
        {
            var entities = context.BS__EMS_SECURITIES.Where(sec => sec.COMPANYID == companyId)
                                    .Join(context.BS__EMS_STOCK_OPTION_PLANS,
                                    sec => sec.SECURITYID,
                                    sop => sop.SECURITYID,
                                    (sec, sop) => new
                                    {
                                        Id = sop.STOCKOPTIONPLANID,
                                        Name = sop.STOCKOPTIONPLANNAME
                                    }).OrderBy(x => x.Name).ToList();

            return entities.ToSafeDictionary(x => x.Id.ToInt(), x => x.Name, x => !string.IsNullOrEmpty(x.Name));
        }

        [Trace]
        public Dictionary<string, Dictionary<int, string>> GetAvailableOptions(int companyId, string type = "LTIP")
        {
            var options = new Dictionary<string, Dictionary<int, string>>();

            options.Add("categories", GetAvailableCategories());
            options.Add("grantPkgCode", GetAvailableGrantPackageCodes(companyId, type));
            options.Add("exercisePkgCode", GetAvailableExercisePackageCodes(companyId));
            options.Add("plans", GetAvailablePlans(companyId));

            return options;
        }
        #endregion

        [Trace]
        public void TestPackageLink()
        {
            var a = context.DOCUMENT_PKG_RCPT_LINKS.OrderBy(x => x.DOCUMENTPKGRCPTLINKID).FirstOrDefault();

            var b = a.DocumentPackageRecipentDynamic;

            var c = context.DOCUMENT_PACKAGES.OfType<DocumentPackageSignature>().FirstOrDefault();

            var d = c.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>().ToList();

            var e = context.DOCUMENT_PACKAGES.OfType<DocumentPackageSignature>()
                    .SelectMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS.OfType<DocumentPackageRecipientDynamic>()
                    .SelectMany(y => y.DOCUMENT_PKG_RCPT_LINKS.OfType<DocumentPackageRecipientLinkEquityHolder>())).ToList();
            var f = e.First().EMS_EQUITYHOLDER;
        }
    }
}
