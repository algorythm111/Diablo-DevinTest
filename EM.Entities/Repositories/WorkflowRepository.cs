using Datadog.Trace.Annotations;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Workflow;
using EM.Entities.Helpers;
using EM.Entities.Importer;
using EM.Entities.Repositories.Models;
using EM.Entities.Results;
using EM.Entities.Workflow;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

namespace EM.Entities.Repositories
{
    public class WorkflowRepository : SessionInfoRepository, IWorkflowRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<WorkflowRepository>();
        private readonly IConnectorRepository _connectorRepository;

        public WorkflowRepository(IOracleContext databaseContext, IConnectorRepository connectorRepository)
            : base(databaseContext)
        {
            _connectorRepository = connectorRepository;
        }

        [Trace]
        public List<ImportRunLog> GetUploadLogs(int roleId, int companyId, int pageSize, int pageNum, out int? totalCount)
        {
            var runLogs = GetImportRunLogs(companyId, roleId);

            Expression<Func<ImportRunLogQueryResult, DateTime?>> sortExpression = x => x.StartTime;
            var pagingParams = new PagingParams<ImportRunLogQueryResult, DateTime?>(pageNum, pageSize, sortExpression, true, true);
            var pagedData = GetPagedData(runLogs, pagingParams, out totalCount);

            return ImportLogsConverter.ConvertToRunLogs(pagedData);
        }

        [Trace]
        public List<ImportStatusLog> GetImportStatusLogs(int roleId, int companyId, int pageSize, int pageNum, out int? totalCount)
        {
            var runLogsQuery = QueryImportStatusLogs(companyId, roleId);
            var brokerLogsQuery = _connectorRepository.QueryCImpStatusLogs(companyId, roleId);

            Expression<Func<ImportStatusLogQueryResult, DateTime?>> sortExpression = x =>  x.StartTime;
            var pagingParams = new PagingParams<ImportStatusLogQueryResult, DateTime?>(pageNum, pageSize, sortExpression, true, true);
            var pagedData =  GetPagedData(runLogsQuery.Union(brokerLogsQuery), pagingParams, out totalCount);

            return ImportLogsConverter.ConvertToStatusLogs(pagedData);
        }

        [Trace]
        public ImportData GetUploadLogData(int companyId, int runlogId)
        {
            this.CleanupCachedUploadLogData(maxAgeInDays: 1);
            ImportData importData = this.GetCachedUploadLogData(companyId, runlogId);
            return importData;
        }

        private IQueryable<ImportStatusLogQueryResult> QueryImportStatusLogs(int companyId, int roleId)
        {
            return QueryImportRunLogs(companyId, roleId)
                .Select(x =>
                new ImportStatusLogQueryResult
                {
                    Id = x.RUNLOGID,
                    StartTime = x.STARTTIME,
                    EndTime = x.ENDTIME,
                    FileName = x.FILENAME,
                    FileType = context.IMP_MASTERINPUTS.FirstOrDefault(y => x.FILENAME.ToLower().StartsWith((y.FILETYPE + "_").ToLower())).DESCRIPTION,
                    RecordsReadFromFile = x.RECORDSREAD,
                    LoadingErrors = (x.RECORDSREAD == null ? 0 : x.RECORDSREAD) - (x.RECSINSTAGING == null ? 0 : x.RECSINSTAGING),
                    RecordsProcessed = (x.CORRECTRECORDS == null ? 0 : x.CORRECTRECORDS) + (x.ERRORRECORDS == null ? 0 : x.ERRORRECORDS),
                    RecordsUploaded = x.CORRECTRECORDS,
                    RecordsRejected = x.ERRORRECORDS,
                    TotalErrors = ((x.NOOFERRORS == null ? 0 : x.NOOFERRORS) > 0) ?
                        x.NOOFERRORS : x.ERRORTYPES != null ?
                            1 : 0,
                    UploadedBy = "File Manager",
                    IsCustomImportFile = false,
                    CImpLayoutId = null,
                    Status = x.IMP_RUNLOGSTATE == null ? "" : x.IMP_RUNLOGSTATE.STATECODE,
                    ErrorTypes = x.ERRORTYPES ?? "",
                });
        }

        [Trace]
        private IQueryable<ImportRunLogQueryResult> GetImportRunLogs(int companyId, int roleId)
        {
            var queryableRunLogs = QueryImportRunLogs(companyId, roleId)
                .Select(x =>
                new ImportRunLogQueryResult
                {
                    Id = x.RUNLOGID,
                    StartTime = x.STARTTIME,
                    EndTime = x.ENDTIME,
                    FileName = x.FILENAME,
                    Source = x.SOURCE ?? "",
                    RecordsReadFromFile = x.RECORDSREAD,
                    LoadingErrors = (x.RECORDSREAD == null ? 0 : x.RECORDSREAD) - (x.RECSINSTAGING == null ? 0 : x.RECSINSTAGING),
                    RecordsProcessed = (x.CORRECTRECORDS == null ? 0 : x.CORRECTRECORDS) + (x.ERRORRECORDS == null ? 0 : x.ERRORRECORDS),
                    RecordsUploaded = x.CORRECTRECORDS,
                    RecordsRejected = x.ERRORRECORDS,
                    ErrorTypes = x.ERRORTYPES ?? "",
                    // Errors come from either the importer or the process of importing. 
                    // The error from the importer is not caught in TotalErrors, but is indicated in ErrorTypes.
                    // So if TotalErrors is 0, but ErrorTypes has an error, set TotalErrors to 1 to show it.
                    TotalErrors = ((x.NOOFERRORS == null ? 0 : x.NOOFERRORS) > 0) ? 
                        x.NOOFERRORS : x.ERRORTYPES != null ?
                            1 : 0
                });

            return queryableRunLogs;
        }

        private IQueryable<IMP_RUNLOG> QueryImportRunLogs(int companyId, int roleId)
        {
            return (from se in context.EMS_IMPORT_SECURITY
                    join mi in context.IMP_MASTERINPUTS on se.MASTERINPUTID equals mi.MASTERINPUTID
                    select new { se.ROLEID, mi.FILETYPE })
                .Where(x => x.ROLEID == roleId)
                .SelectMany(x => context.IMP_RUNLOG.Where(y => y.COMPANYID == companyId &&
                                                               y.FILENAME.ToLower().StartsWith((x.FILETYPE + "_").ToLower()) &&
                                                               y.HIDDENFLAG == "N"));
        }

        [Trace]
        private void CleanupCachedUploadLogData(int maxAgeInDays)
        {
            context.Database.ExecuteSqlCommand($@"
                DELETE FROM imp_errorlog_cache
                WHERE createdDate < (sysdate - interval '{maxAgeInDays}' day)");
        }

        [Trace]
        private ImportData GetCachedUploadLogData(int companyId, int runlogId)
        {
            // Check for an existing cached ImportData object
            Importer.IMP_ERRORLOG_CACHE cache = context.IMP_ERRORLOG_CACHE
                .SingleOrDefault(c => c.RUNLOGID == runlogId);

            if (cache == null)
            {
                return createAndCacheImportData();
            }


            try
            {
                var importData = SerializerHelper.BinaryDeserialize<ImportData>(cache.ERRORCACHE);

                if (importData.DataRows == null)
                {
                    return recreateImportDataCache();
                }

                return importData;
            }
            catch (Exception ex)
            {
                // Deserialization issue. Delete the cache and recreate it.
                Log.Warning(ex, "Error deserializing cached import data");
                return recreateImportDataCache();
            }

            // Local function which deletes the import data cache record and recreates it
            ImportData recreateImportDataCache()
            {
                context.IMP_ERRORLOG_CACHE.Remove(cache);
                context.SaveChanges();

                return createAndCacheImportData();
            }

            // Local function which creates import data and caches it in the database
            ImportData createAndCacheImportData()
            {
                ImportData importData = this.CreateUploadLogData(companyId, runlogId);

                using (var ms = new MemoryStream())
                {
                    var serializedImportData = SerializerHelper.BinarySerialize(importData);

                    cache = new Importer.IMP_ERRORLOG_CACHE()
                    {
                        RUNLOGID = runlogId,
                        ERRORCACHE = serializedImportData
                    };

                    context.IMP_ERRORLOG_CACHE.Add(cache);
                    context.SaveChanges();
                }

                return importData;
            }
        }

        [Trace]
        private ImportData CreateUploadLogData(int companyId, int runlogId)
        {
            var results = new ImportData();

            // Get dynamic sql query to retrieve the data.
            var sql = context.Database.SqlQuery<string>(
                $"select pkg_ems_workflow.F_UPLOAD_STAGING_QUERY({runlogId}) from dual").First();

            var match = Regex.Matches(sql, @"^.+ from\s+(?<tablename>\S+)\s+.*$").Cast<Match>().FirstOrDefault();
            var tableName = match?.Groups["tablename"].Value ?? "";

            DataTable table;
            using (var da = new OracleDataAdapter(sql, context.Database.Connection.ConnectionString))
            {
                DataSet dataset = new DataSet();
                da.Fill(dataset, tableName);
                table = dataset.Tables[tableName];
            }

            // Go through table collecting column names and data, and check for columns with no data
            var headings = new List<string>();
            var columns = new Dictionary<string, dynamic>();
            foreach (DataRow row in table.AsEnumerable().OrderBy(x => x["ROWNUM"]))
            {
                foreach (DataColumn col in table.Columns)
                {
                    if (!headings.Contains(col.ColumnName))
                    {
                        dynamic columnData = new ExpandoObject();
                        columnData.HasValue = false;
                        columnData.Data = new List<string>();

                        headings.Add(col.ColumnName);
                        columns.Add(col.ColumnName, columnData);
                    }

                    var value = row[col.ColumnName];
                    columns[col.ColumnName].Data.Add(value?.ToString() ?? string.Empty);
                    if (NotEmpty(value))
                    {
                        columns[col.ColumnName].HasValue = true;
                    }
                }
            }

            if (columns.Count > 0)
            {
                // Only include columns for which there exists data.
                var headingsWithData = headings.Where(x => columns[x].HasValue && !x.Equals("FILERECNUM")).ToList();
                // This boolean variable is used to switch between how errors are tagged to it's parent rows. If the flag is true we use the column FileRecNum in error table to match error
                bool mapErrorsByFileRecNum = false;

                // Check if there are errors associated with the data, but only if there is a file record number,
                // by which we will do best effort at matching error to data based on rownum.
                var errorData = GetUploadErrorLogs(companyId, runlogId);

                if (errorData.Any() && errorData.All(x => x.FileRecNum != 0 && x.FileRecNum != null))
                    mapErrorsByFileRecNum = true;

                var errorColumns = errorData.Any()
                    ? new List<string> { "KEY", "FIELD", "ERROR" }
                    : new List<string>();

                results.Headings = headingsWithData;
                results.ErrorColumns = errorColumns;
                results.DataRows = new List<ImportDataRow>();

                // Now add the data to results (which will follow immediately after the headings)
                var dataRowsByRowNum = new Dictionary<string, ImportDataRow>();
                int numberOfRows = columns.Values.FirstOrDefault()?.Data?.Count ?? 0;
                for (int i = 0; i < numberOfRows; i++)
                {
                    var dataRow = new ImportDataRow
                    {
                        Values = headingsWithData.Select(x => (string)columns[x].Data[i]).ToList(),
                        Errors = new List<List<string>>()
                    };
                    results.DataRows.Add(dataRow);
                    var rowNum = string.Empty;
                    // For error processing, provide an easy lookup by rownum or filerecnum.
                    if (mapErrorsByFileRecNum)
                        rowNum = (string)columns["FILERECNUM"].Data[i];
                    else
                        rowNum = (string)columns["ROWNUM"].Data[i];

                    dataRowsByRowNum.Add(rowNum, dataRow);
                }
                var errorsByRow = new Dictionary<string, List<ImportError>>();
                if (mapErrorsByFileRecNum)
                {
                    errorsByRow = errorData.GroupBy(x => x.FileRecNum.ToString()).ToDictionary(x => x.Key, y => y.ToList());

                }
                else
                {
                    errorsByRow = errorData.GroupBy(x => x.FileRowNumber.ToString()).ToDictionary(x => x.Key, y => y.ToList());
                }

                if (errorsByRow.Any())
                {
                    // Match each error to the appropriate data row
                    foreach (var errorKey in errorsByRow.Keys)
                    {
                        var errors = errorsByRow[errorKey];
                        var clientKeyValue = errors.First().ClientKeyValue;
                        var fieldValues = errors.Where(x => !string.IsNullOrEmpty(x.FieldValue)).Select(x => x.FieldValue).ToList();
                        string rowNumKey = null;

                        if (mapErrorsByFileRecNum)
                        {
                            rowNumKey = errorKey;
                        }
                        else
                        {
                            // First check if the data row that matches the error ROWNO also matches the ClientKeyValue
                            var dataValues = dataRowsByRowNum.ContainsKey(errorKey) ? dataRowsByRowNum[errorKey].Values : new List<string>();
                            if (!string.IsNullOrEmpty(clientKeyValue) && dataValues.Any(x => x.Equals(clientKeyValue)))
                            {
                                rowNumKey = errorKey;
                            }
                            else
                            {
                                // Next check if the ClientKeyValue AND all the FieldValues are found in a data row
                                if (!string.IsNullOrEmpty(clientKeyValue) && fieldValues.Any())
                                {
                                    foreach (var dataRowKey in dataRowsByRowNum.Keys)
                                    {
                                        dataValues = dataRowsByRowNum[dataRowKey].Values;
                                        if (dataValues.Any(x => x.Equals(clientKeyValue)) &&
                                            fieldValues.All(x => dataValues.Any(y => y.Equals(x))))
                                        {
                                            rowNumKey = dataRowKey;
                                            break;
                                        }
                                    }
                                }

                                // Next check if just the ClientKeyValue is found in a data row
                                if (rowNumKey == null && !string.IsNullOrEmpty(clientKeyValue))
                                {
                                    foreach (var dataRowKey in dataRowsByRowNum.Keys)
                                    {
                                        dataValues = dataRowsByRowNum[dataRowKey].Values;
                                        if (dataValues.Any(x => x.Equals(clientKeyValue)))
                                        {
                                            rowNumKey = dataRowKey;
                                            break;
                                        }
                                    }
                                }

                                // Next check if just the FieldValues are found in a data row
                                if (rowNumKey == null && fieldValues.Any())
                                {
                                    foreach (var dataRowKey in dataRowsByRowNum.Keys)
                                    {
                                        dataValues = dataRowsByRowNum[dataRowKey].Values;
                                        if (fieldValues.All(x => dataValues.Any(y => y.Equals(x))))
                                        {
                                            if (rowNumKey != null)
                                            {
                                                // If multiple data rows have all the field values, we do not have an exact match.
                                                // We will show the error at the bottom not associated with any one data row.
                                                rowNumKey = null;
                                                break;
                                            }
                                            rowNumKey = dataRowKey;
                                        }
                                    }
                                }
                            }
                        }

                        if (rowNumKey != null)
                        {
                            errors.ForEach(x =>
                            {
                                string error = !string.IsNullOrWhiteSpace(x.BasicErrorMessage)
                                    ? x.BasicErrorMessage
                                    : x.ImportErrorType.GetDescription();

                                dataRowsByRowNum[rowNumKey].Errors.Add(
                                    new List<string>
                                    {
                                        x.ClientKeyValue,
                                        x.FieldName,
                                        error
                                    });
                            });
                        }
                        else
                        {
                            // We could not match the errors to any data row, so add them at the bottom, unattached to a data row
                            var dataRow = new ImportDataRow
                            {
                                Values = results.Headings.Select(x => string.Empty).ToList(),
                                Errors = new List<List<string>>()
                            };
                            LinqExtensions.ForEach(errors.OrderBy(x => x.FieldName), x =>
                            {
                                string error = !string.IsNullOrWhiteSpace(x.BasicErrorMessage)
                                    ? x.BasicErrorMessage
                                    : x.ImportErrorType.GetDescription();

                                dataRow.Errors.Add(
                                    new List<string>
                                    {
                                        x.ClientKeyValue,
                                        x.FieldName,
                                        error
                                    });
                            });
                            results.DataRows.Add(dataRow);
                        }
                    }
                }
            }

            return results;
        }

        [Trace]
        public ISaveResult DeleteUploadLogs(int companyId, int id)
        {
            decimal decId = id.ToDecimal();

            var result = new SaveResult();
            try
            {
                var entities = context.IMP_RUNLOG.Where(x => x.COMPANYID == companyId && x.RUNLOGID == decId);
                context.IMP_RUNLOG.RemoveRange(entities);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to delete import logs");
                result.Errors.Add("Unable to delete import logs");
            }

            return result;
        }

        [Trace]
        public List<ImportError> GetUploadErrorLogs(int companyId, int importLogId)
        {
            var qEntities = context.IMP_ERRORLOG
                .Where(x => x.RUNLOGID == importLogId)
                .Select(x => new
                {
                    x.ERRORLOGID,
                    x.KEYVALUE,
                    x.ROWNO,
                    x.FIELDNAME,
                    x.FIELDVALUE,
                    x.ERRORTYPE,
                    x.ERRMSG,
                    x.ERRCODE,
                    x.FILERECNUM
                })
                .OrderBy(x => x.ROWNO);

            var translator = new WorkflowEnumTranslator();
            var errs = new List<ImportError>();

            foreach (var entity in qEntities)
            {
                var err = new ImportError()
                {
                    Id = entity.ERRORLOGID.ToInt(),
                    ClientKeyValue = entity.KEYVALUE,
                    FileRowNumber = entity.ROWNO.ToInt(),
                    FieldName = entity.FIELDNAME,
                    FieldValue = entity.FIELDVALUE,
                    ImportErrorType = translator.TranslateImportErrorType(entity.ERRORTYPE),
                    BasicErrorMessage = entity.ERRMSG ?? "",
                    ErrorCode = entity.ERRCODE.ToInt(),
                    FileRecNum = entity.FILERECNUM.ToInt()
                };

                errs.Add(err);
            }

            return errs;
        }

        [Trace]
        public Dictionary<int, string> GetUploadErrorTypes(int companyId, int importLogId)
        {
            var errLookups =
                context.EMS_IMP_ERROR_CODES.Where(
                        y =>
                            y.FILETYPE.ToLower() ==
                            context.IMP_RUNLOG.FirstOrDefault(x => x.RUNLOGID == importLogId)
                                .FILENAME.Substring(0,
                                    context.IMP_RUNLOG.FirstOrDefault(x => x.RUNLOGID == importLogId).FILENAME.IndexOf("_")).ToLower())
                    .Select(y => new
                    {
                        y.ERRORCODE,
                        y.ERRORMESSAGE
                    }).ToList();
            var retVals = new Dictionary<int, string>();
            foreach (var kvp in errLookups)
            {
                retVals.Add(kvp.ERRORCODE.ToInt(), kvp.ERRORMESSAGE);
            }
            return retVals;
        }

        [Trace]
        private bool NotEmpty(object obj)
        {
            return !string.IsNullOrWhiteSpace(obj?.ToString());
        }

        #region SMTP/Email Functionality

        /// <summary>
        /// get smtp server name
        /// </summary>
        /// <returns></returns>
        [Trace]
        private string GetSmtpServerName()
        {
            EMS_WORKFLOW_CONFIGURATION configuration = null;
            try
            {
                configuration = context.EMS_WORKFLOW_CONFIGURATIONS.First(a => a.STATUSCODE == "A");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to connect to email server");
            }

            //get the server
            var serverName = configuration == null ? ConfigurationManager.AppSettings["FallbackSMTPServer"] : configuration.SMTP_SERVER;

            //retur the server name string
            return serverName;
        }

        /// <summary>
        /// send email
        /// </summary>
        /// <param name="toEmailAddress"></param>
        /// <param name="fromEmailAddress"></param>
        /// <param name="subject"></param>
        /// <param name="plainMessage"></param>
        /// <param name="htmlMessage"></param>
        /// <param name="workflowQueueId"></param>
        /// <param name="messageTypeId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Trace]
        public string SendEmail(string toEmailAddress, string fromEmailAddress, string subject, string plainMessage, string htmlMessage, int? workflowQueueId, int? messageTypeId, int? companyId, int? userId, int? roleId)
        {
            //get server Name
            var serverName = GetSmtpServerName();

            var status = "SUCCCESS";

            if (!string.IsNullOrEmpty(serverName))
            {
                //sql to send email
                var sql = new StringBuilder();
                sql.Append("BEGIN ");
                sql.Append("html_email(");
                sql.Append("p_to => :p_to,");
                sql.Append("p_from => :p_from,");
                sql.Append("p_subject => :p_subject,");
                sql.Append("p_text => :p_text,");
                sql.Append("p_html => :p_html,");
                sql.Append("p_smtp_hostname => :p_smtp_hostname,");
                sql.Append("p_smtp_portnum => :p_smtp_portnum,");
                sql.Append("p_workflowqueueid => :p_workflowqueueid,");
                sql.Append("p_messagetypeid => :p_messagetypeid,");
                sql.Append("p_companyid => :p_companyid,");
                sql.Append("p_userid => :p_userid,");
                sql.Append("p_roleid => :p_roleid);");
                sql.Append(" END;");

                //parameters
                var paramTo = new OracleParameter("p_to", OracleDbType.Varchar2, ParameterDirection.Input) { Value = toEmailAddress };
                var paramFrom = new OracleParameter("p_from", OracleDbType.Varchar2, ParameterDirection.Input) { Value = fromEmailAddress };
                var paramSubject = new OracleParameter("p_subject", OracleDbType.Varchar2, ParameterDirection.Input) { Value = subject };
                var paramPlain = new OracleParameter("p_text", OracleDbType.Varchar2, ParameterDirection.Input) { Value = plainMessage };
                var paramHtml = new OracleParameter("p_html", OracleDbType.Varchar2, ParameterDirection.Input) { Value = htmlMessage };
                var paramHost = new OracleParameter("p_smtp_hostname", OracleDbType.Varchar2, ParameterDirection.Input) { Value = serverName };
                var paramPort = new OracleParameter("p_smtp_portnum", OracleDbType.Varchar2, ParameterDirection.Input) { Value = 25 };
                var paramWorkflowId = new OracleParameter("p_workflowqueueid", OracleDbType.Decimal, ParameterDirection.Input) { Value = workflowQueueId };
                var paramMessageTypeId = new OracleParameter("p_messagetypeid", OracleDbType.Decimal, ParameterDirection.Input) { Value = messageTypeId };
                var paramCompanyId = new OracleParameter("p_companyid", OracleDbType.Decimal, ParameterDirection.Input) { Value = companyId };
                var paramUserId = new OracleParameter("p_userid", OracleDbType.Decimal, ParameterDirection.Input) { Value = null };
                var paramRoleId = new OracleParameter("p_roleid", OracleDbType.Decimal, ParameterDirection.Input) { Value = null };

                try
                {
                    //initialize user accounts parameter
                    context.Database.ExecuteSqlCommand(sql.ToString(), paramTo, paramFrom, paramSubject, paramPlain,
                        paramHtml, paramHost, paramPort, paramWorkflowId, paramMessageTypeId, paramCompanyId, paramUserId,
                        paramRoleId);
                }
                catch (Exception ex)
                {
                    status = "Error executing procedure to send email";
                    //catch and log exception
                    Log.Error(ex, "Error executing procedure to send email");
                }
            }
            else
            {
                status = "Unable to send email";
                Log.Error("Error executing procedure to send email");
            }

            return status;
        }

        /// <summary>
        /// send login password notification email
        /// </summary>
        /// <param name="fromEmailAddress"></param>
        /// <param name="subject"></param>
        /// <param name="plainMessage"></param>
        /// <param name="targetGroup"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public string SendLoginPasswordNotification(string fromEmailAddress, string subject, string plainMessage, string targetGroup,
            int? companyId)
        {
            var status = "SUCCCESS";

            //sql to send email
            var sql = new StringBuilder();
            sql.Append("BEGIN ");
            sql.Append("pkg_ems_customer_svc.sp_loginpasswordnotification(incompanyid => :incompanyid,");
            sql.Append("infromemailaddress => :infromemailaddress,");
            sql.Append("insubject => :insubject,");
            sql.Append("intargetgroup => :intargetgroup,");
            sql.Append("inemailtext => :inemailtext);");
            sql.Append(" END;");

            //parameters
            var paramCompany = new OracleParameter("incompanyid", OracleDbType.Varchar2, ParameterDirection.Input) { Value = companyId };
            var paramFromAddress = new OracleParameter("infromemailaddress", OracleDbType.Varchar2, ParameterDirection.Input) { Value = fromEmailAddress };
            var paramSubject = new OracleParameter("insubject", OracleDbType.Varchar2, ParameterDirection.Input) { Value = subject };
            var paramTargetGroup = new OracleParameter("intargetgroup", OracleDbType.Varchar2, ParameterDirection.Input) { Value = targetGroup };
            var paramBody = new OracleParameter("inemailtext", OracleDbType.Varchar2, ParameterDirection.Input) { Value = plainMessage };

            try
            {
                //initialize user accounts parameter
                context.Database.ExecuteSqlCommand(sql.ToString(), paramCompany, paramFromAddress, paramSubject,
                    paramTargetGroup, paramBody);
            }
            catch (Exception ex)
            {
                status = "Error executing procedure to send email";
                //catch and log exception
                Log.Error(ex, status);
            }

            return status;
        }

        /// <summary>
        /// Get Equityholders with procedure
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public Tuple<int, List<WorkflowEmail>> GetWorkflowEmailHistory(int companyId, int pageSize, int pageNum,
            Dictionary<string, List<string>> filters = null, string sortColumn = "LASTMODDATETIME", bool sortDescending = true)
        {
            var workflowEmails = new List<WorkflowEmail>();
            var count = 0;

            var predicate = PredicateBuilder.True<EMS_WORKFLOW_EMAIL>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null && filters.Count > 0)
            {
                var filterPredicate = BuildWorkflowEmailFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var entities = (from emailhistory in context.EMS_WORKFLOW_EMAILS.AsExpandable().Where(predicate)
                            select new
                            {
                                emailhistory.EMAILID,
                                emailhistory.EMAILTO,
                                emailhistory.EMAILFROM,
                                emailhistory.EMAILSUBJECT,
                                emailhistory.STATUSCODE,
                                emailhistory.LASTATTEMPT,
                                emailhistory.LASTMODDATETIME
                            }).Sort(sortColumn.ToUpper(), sortDescending);

            count = entities.Count();

            var materializedEntities = entities.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToList();
            materializedEntities.ForEach(a =>
            {
                var email = new WorkflowEmail
                {
                    EmailID = a.EMAILID,
                    EmailTo = a.EMAILTO,
                    EmailFrom = a.EMAILFROM,
                    EmailSubject = a.EMAILSUBJECT,
                    StatusCode = a.STATUSCODE,
                    LastAttempt = a.LASTATTEMPT,
                    LastModDateTime = a.LASTMODDATETIME
                };

                switch (email.StatusCode)
                {
                    case "S":
                        email.StatusCode = "Sent";
                        break;
                    case "F":
                        email.StatusCode = "Failed";
                        break;
                    default:
                        email.StatusCode = "Active (Pending)";
                        break;
                }
                workflowEmails.Add(email);
            });

            var tuple = Tuple.Create(count, workflowEmails);
            return tuple;
        }

        #endregion SMTP/Email Functionality

        [Trace]
        private Expression<Func<EMS_WORKFLOW_EMAIL, bool>> BuildWorkflowEmailFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<EMS_WORKFLOW_EMAIL>();

            // emailID
            if (filters.ContainsKey("emailID"))
            {
                var searchItem = filters["emailID"].FirstOrDefault();
                decimal result;
                if (Decimal.TryParse(searchItem, out result))
                {
                    predicate = predicate.And(x => x.EMAILID.Equals(result));
                }
            }

            // lastModDateTime 
            if (filters.ContainsKey("lastModDateTime") && filters["lastModDateTime"].Count == 2)
            {
                var startDate = filters["lastModDateTime"][0].ToDateTime();
                var endDate = filters["lastModDateTime"][1].ToDateTime();
                predicate = predicate.And(x => x.LASTMODDATETIME >= startDate && x.LASTMODDATETIME <= endDate);
            }

            // emailFrom 
            if (filters.ContainsKey("emailFrom") && filters["emailFrom"].Count > 0)
            {
                var searchItem = filters["emailFrom"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMAILFROM.ToLower().Contains(searchItem));
            }

            // emailTo 
            if (filters.ContainsKey("emailTo") && filters["emailTo"].Count > 0)
            {
                var searchItem = filters["emailTo"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMAILTO.ToLower().Contains(searchItem));
            }

            // emailSubject 
            if (filters.ContainsKey("emailSubject") && filters["emailSubject"].Count > 0)
            {
                var searchItem = filters["emailSubject"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMAILSUBJECT.ToLower().Contains(searchItem));
            }

            // status code
            if (filters.ContainsKey("statusCode") && filters["statusCode"].Count > 0)
            {
                // map the human readable possible search stings back to the DB status codes
                var searchItem = filters["statusCode"].FirstOrDefault();
                if (!String.IsNullOrEmpty(searchItem) && "sent".Contains(searchItem.ToLower()) ||
                    "S".Equals(searchItem, StringComparison.OrdinalIgnoreCase))
                {
                    searchItem = "S";
                }
                else if (!String.IsNullOrEmpty(searchItem) && "active (pending)".Contains(searchItem.ToLower()) ||
                         "P".Equals(searchItem, StringComparison.OrdinalIgnoreCase) ||
                         "A".Equals(searchItem, StringComparison.OrdinalIgnoreCase))
                {
                    searchItem = "A";
                }
                else if (!String.IsNullOrEmpty(searchItem) && "failed".Contains(searchItem.ToLower()) ||
                         "F".Equals(searchItem, StringComparison.OrdinalIgnoreCase))
                {
                    searchItem = "F";
                }


                predicate = predicate.And(x => x.STATUSCODE.Equals(searchItem));
            }

            // lastAttempt 
            if (filters.ContainsKey("lastAttempt") && filters["lastAttempt"].Count == 2)
            {
                var startDate = filters["lastAttempt"][0].ToDateTime();
                var endDate = filters["lastAttempt"][1].ToDateTime();
                predicate = predicate.And(x => x.LASTATTEMPT >= startDate && x.LASTATTEMPT <= endDate);
            }

            return predicate;
        }

    }
}