using Datadog.Trace.Annotations;
using EM.BusinessLogic.Communications;
using EM.BusinessLogic.Connectors;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.CustomImport;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.ESPPProvider;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Workflow;
using EM.DTO.Connectors;
using EM.DTO.Connectors.Enums;
using EM.Entities.Brokers;
using EM.Entities.Companies;
using EM.Entities.Connectors;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class ConnectorRepository : SessionInfoRepository, IConnectorRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ConnectorRepository>();

        public ConnectorRepository(IOracleContext databaseContext)
            : base(databaseContext)
        {
        }

        [Trace]
        public List<ConnectorRelationship> GetConnectorRelationships()
        {
            return
                (from r in context.EMS_CONNECTOR_RELATIONSHIPS
                 select new ConnectorRelationship
                 {
                     Id = (int)r.CONNECTORRELATIONSHIPID,
                     Code = r.CONNECTORRELATIONSHIPCODE,
                     Description = r.DESCRIPTION
                 }).ToList();
        }

        [Trace]
        public List<TransferJob> GetTransferJobs(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int pageSize, int page)
        {
            return GetTransferJobsByRole(companyId, connectorType, connectorInterfaceType, pageSize, page, 0);
        }

        [Trace]
        public List<TransferJob> GetTransferJobsByRole(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int pageSize, int page, int roleId, IEnumerable<string> esppPlanAdminFileDataTypes = null, bool esppFile = false)
        {
            var transfers = new List<TransferJob>();

            var entities = QueryTransferQueue(companyId, connectorType, connectorInterfaceType, roleId, esppPlanAdminFileDataTypes, esppFile)
                    .Select(x => new
                    {
                        x.TRANSFERQUEUEID,
                        x.QUEUETIMESTAMP,
                        DiplayName = x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.DISPLAYNAME,
                        Name = x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.NAME,
                        x.TRANSFERTYPECODE,
                        x.MANUALLYQUEUED,
                        x.EMS_TRANSFER_QUEUE_STATE.QUEUESTATECODE,
                        x.RETRYCOUNT,
                        x.LASTMODDATETIME,
                        x.COMMENTS,
                        x.RUNID,
                        ErrCount = (connectorType == ConnectorType.Broker) ? x.EMS_BROKER_VALIDATION_ERROR.Count : x.EMS_CONNECTOR_VALIDATION_ERROR.Count,
                        x.CONNECTORCOMPANYFILEID,
                        x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.CONNECTORFILEID,
                        x.EMS_CONNECTOR_COMPANY_FILE.APPROVEFLAG
                    }).OrderByDescending(x => x.QUEUETIMESTAMP);

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            foreach (var entity in materializedEntities)
            {
                var job = new TransferJob();
                job.Id = entity.TRANSFERQUEUEID.ToInt();
                job.ScheduleTime = entity.QUEUETIMESTAMP;
                job.FileTypeDiplayName = entity.DiplayName;
                job.FileType = entity.Name;
                job.TransferType = ConnectorEnumTranslator.TranslateTransferType(entity.TRANSFERTYPECODE, entity.MANUALLYQUEUED == "Y");
                job.Status = ConnectorEnumTranslator.TranslateTransferStatus(entity.QUEUESTATECODE, entity.ErrCount > 0);
                job.Retries = entity.RETRYCOUNT.ToInt();
                job.LastAttemptedTime = entity.LASTMODDATETIME;
                job.Message = entity.COMMENTS;
                job.HasErrors = entity.ErrCount > 0;
                job.RunId = entity.RUNID.ToInt();
                job.ConnectorCompanyFileId = entity.CONNECTORCOMPANYFILEID.ToInt();
                job.ConnectorFileId = entity.CONNECTORFILEID.ToInt();
                job.IsApproved = entity.APPROVEFLAG == "Y";
                transfers.Add(job);
            }

            return transfers;
        }

        public IQueryable<ImportStatusLogQueryResult> QueryCImpStatusLogs(int companyId, int roleId)
        {
            var validateEditQueueStatus = ConnectorEnumTranslator.TranslateTransferRequestType(TransferEditRequestType.Validate);
            var completedStateIds = new[] { (decimal)TransferQueueState.Completed, (decimal)TransferQueueState.Failed, (decimal)TransferQueueState.Cancelled };

            return QueryTransferQueue(companyId, ConnectorType.CommonIssuer, ConnectorInterfaceType.Boomi, roleId)
                    .Select(x => new ImportStatusLogQueryResult
                    {
                        Id = x.TRANSFERQUEUEID,
                        StartTime = x.QUEUETIMESTAMP,
                        EndTime = x.COMPLETIONTIMESTAMP,
                        FileName = context.CONTIMP_FILES.FirstOrDefault(y => y.QUEUEID == x.TRANSFERQUEUEID).SOURCEFILENAME,
                        FileType = x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.DISPLAYNAME,
                        RecordsReadFromFile = x.RECORDSREAD,
                        LoadingErrors = x.RECORDSREAD - context.EMS_CIMP_STAGING_ROW_DETAILS.Where(y => y.TRANSFERQUEUEID == x.TRANSFERQUEUEID).Count(),
                        RecordsProcessed = x.RECORDSREAD,
                        RecordsUploaded = x.RECORDSTRANSFERRED,
                        RecordsRejected = x.EMS_BROKER_VALIDATION_ERROR.GroupBy(y => y.FILERECNUM).Count(),
                        TotalErrors = x.EMS_BROKER_VALIDATION_ERROR.Count,
                        UploadedBy = x.BS__EMS_USER_CREATEDBY == null ? "" : x.BS__EMS_USER_CREATEDBY.LOGINID,
                        IsCustomImportFile = true,
                        // TODO find a better way to display edit queue status
                        Status = OracleFunctions.F_CONCAT(x.EMS_TRANSFER_QUEUE_STATE.QUEUESTATECODE,
                            x.EMS_TRANSFER_EDIT_QUEUE.Any(y => !completedStateIds.Contains(y.STATEID)) ?
                                x.EMS_TRANSFER_EDIT_QUEUE.FirstOrDefault(y => !completedStateIds.Contains(y.STATEID)).REQUESTTYPE == validateEditQueueStatus ? " (validating)" : " (re-submitted)"
                                : ""
                        ),
                        ErrorTypes = "", // ErrorTypes not available for custom imports yet
                        Comments = x.COMMENTS
                    });
        }

        [Trace]
        public int GetTransferJobCount(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType)
        {
            int count = 0;
            var companyConnectors = GetCompanyConnectors(companyId, connectorType, connectorInterfaceType);
            if (companyConnectors.Any())
            {
                var connectorIdsList = companyConnectors.Select(cc => cc.CONNECTORID).ToList();
                count = context.EMS_TRANSFER_QUEUE.Count(x => x.EMS_CONNECTOR_COMPANY_FILE.COMPANYID == companyId &&
                connectorIdsList.Contains(x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.CONNECTORID) &&
                x.QUEUETIMESTAMP.HasValue);
            }
            return count;
        }

        [Trace]
        public ISaveResult ExportData(int companyId, ExportType exportType, int connectorId, int brokerId, int userId, DateTime asOfDate, bool includePrevious, DateTime? startDate = null, DateTime? endDate = null, bool isDelta = false, bool includeFilters = true, bool esppFile = false, int? selectedFileTypeId = null)
        {
            const int exportRestrictTime = 30;
            var now = DateTime.Now;
            bool exportScheduled = false;
            var dest = ConnectorEnumTranslator.TranslateExportType(exportType);
            var result = new SaveResult();
            try
            {
                if (exportType != ExportType.ToIssuer)
                {
                    var exportSchedule = GetExportSchedule(companyId, connectorId);

                    if (exportSchedule != null)
                    {
                        var nextScheduleStartTime = GetNextScheduleTime(exportSchedule.SCHEDULEID, now, "S");

                        if (nextScheduleStartTime != null)
                        {
                            if ((nextScheduleStartTime - now)?.TotalMinutes <= exportRestrictTime)
                            {
                                exportScheduled = true;
                            }
                            else if (nextScheduleStartTime?.Date != now.Date)
                            {
                                var nextScheduleEndTime = GetNextScheduleTime(exportSchedule.SCHEDULEID, now, "E");

                                if (nextScheduleEndTime?.Date == now.Date && (now.TimeOfDay - nextScheduleStartTime?.TimeOfDay)?.TotalMinutes <= exportRestrictTime)
                                {
                                    exportScheduled = true;
                                }
                            }
                        }

                        if (exportScheduled)
                        {
                            result.AddError($"Export Operation Scheduled Start time is within {exportRestrictTime} minutes");
                            return result;
                        }
                    }
                }

                var p1 = new OracleParameter("in_connectorid", connectorId);
                var p2 = new OracleParameter("in_companyid", companyId);
                var p3 = new OracleParameter("in_destinationcode", dest);
                var p4 = new OracleParameter("in_userid", userId);
                var p5 = new OracleParameter("in_asofdate", asOfDate);
                var p6 = new OracleParameter("in_begindate", startDate);
                var p7 = new OracleParameter("in_enddate", endDate);
                var p8 = new OracleParameter("in_exportsentitems", (includePrevious) ? "Y" : "N");
                var p9 = new OracleParameter("in_isdelta", isDelta ? "Y" : "N");
                var p10 = new OracleParameter("in_includeFilters", includeFilters ? "Y" : "N");
                var p11 = new OracleParameter("in_esppfile", esppFile ? "Y" : "N");
                var p12 = new OracleParameter("in_selectedfiletypeid", selectedFileTypeId);
                var p13 = new OracleParameter("out_runid", OracleDbType.Int32);
                var p14 = new OracleParameter("out_filecount", OracleDbType.Int32);
                var p15 = new OracleParameter("out_errormessages", OracleDbType.Varchar2, 4000);

                p13.Direction = ParameterDirection.Output;
                p14.Direction = ParameterDirection.Output;
                p15.Direction = ParameterDirection.Output;

                var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12, p13, p14, p15 };

                context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_ems_connector_interface.sp_export_now(" +
                    "in_connectorid => :in_connectorid, " +
                    "in_companyid => :in_companyid, " +
                    "in_destinationcode => :in_destinationcode, " +
                    "in_userid => :in_userid, " +
                    "in_asofdate => :in_asofdate, " +
                    "in_begindate => :in_begindate, " +
                    "in_enddate => :in_enddate, " +
                    "in_exportsentitems => :in_exportsentitems, " +
                    "in_isdelta => :in_isdelta, " +
                    "in_includeFilters => :in_includeFilters, " +
                    "in_esppfile => :in_esppfile, " +
                    "in_selectedfiletypeid => :in_selectedfiletypeid, " +
                    "out_runid => :out_runid, " +
                    "out_filecount => :out_filecount, " +
                    "out_errormessages => :out_errormessages " +
                    "); END;", parameters);

                if (p14.Value != null && p14.Value.ToInt() == 0)
                {
                    Log.Error("No files are selected for export");
                    result.AddError("No files are selected for export");
                }
                else if (!string.IsNullOrEmpty(((OracleString)p15.Value).IsNull ? string.Empty : p15.Value.ToString()))
                {
                    result.AddError(p15.Value.ToString());
                }
                else if (p13.Value != null)
                {
                    result.CreatedIds.Add(p13.Value.ToInt());
                    if (result.CreatedIds.First() == 0) result.AddError("Import/Export Operations Currently Pending");
                }

                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to process export");
                result.AddError("Error submitting export job");
            }

            return result;
        }

        [Trace]
        public ISaveResult ExportData(List<int> fields, int companyId, ExportType exportType, int connectorId, int brokerId, int userId, DateTime asOfDate, bool includePrevious, DateTime? startDate = null, DateTime? endDate = null, bool isDelta = false, bool includeFilters = true)
        {
            const int exportRestrictTime = 30;
            var now = DateTime.Now;
            bool exportScheduled = false;
            var dest = ConnectorEnumTranslator.TranslateExportType(exportType);
            var result = new SaveResult();
            try
            {
                if (exportType != ExportType.ToIssuer)
                {
                    var exportSchedule = GetExportSchedule(companyId, connectorId);

                    if (exportSchedule != null)
                    {
                        var nextScheduleStartTime = GetNextScheduleTime(exportSchedule.SCHEDULEID, now, "S");

                        if (nextScheduleStartTime != null)
                        {
                            if ((nextScheduleStartTime - now)?.TotalMinutes <= exportRestrictTime)
                            {
                                exportScheduled = true;
                            }
                            else if (nextScheduleStartTime?.Date != now.Date)
                            {
                                var nextScheduleEndTime = GetNextScheduleTime(exportSchedule.SCHEDULEID, now, "E");

                                if (nextScheduleEndTime?.Date == now.Date && (now.TimeOfDay - nextScheduleStartTime?.TimeOfDay)?.TotalMinutes <= exportRestrictTime)
                                {
                                    exportScheduled = true;
                                }
                            }
                        }

                        if (exportScheduled)
                        {
                            result.AddError($"Export Operation Scheduled Start time is within {exportRestrictTime} minutes");
                            return result;
                        }
                    }
                }

                return this.ExportDataByFileIds(fields, companyId, exportType, connectorId, brokerId, userId, asOfDate, includePrevious, startDate, endDate, isDelta, includeFilters);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to process export");
                result.AddError("Error submitting export job");
            }

            return result;
        }


        [Trace]
        public ISaveResult ExportDataByFileIds(List<int> fileIds, int companyId, ExportType exportType, int connectorId, int brokerId, int userId, DateTime asOfDate, bool includePrevious, DateTime? startDate = null, DateTime? endDate = null, bool isDelta = false, bool includeFilters = true)
        {
            var dest = ConnectorEnumTranslator.TranslateExportType(exportType);
            var result = new SaveResult();

            try
            {
                var p1 = new OracleParameter("in_fileids", OracleDbType.Int32);
                p1.Direction = ParameterDirection.Input;
                p1.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                p1.Value = fileIds.ToArray();
                p1.Size = fileIds.Count;

                var p2 = new OracleParameter("in_connectorid", connectorId);
                var p3 = new OracleParameter("in_companyid", companyId);
                var p4 = new OracleParameter("in_destinationcode", dest);
                var p5 = new OracleParameter("in_userid", userId);
                var p6 = new OracleParameter("in_asofdate", asOfDate);
                var p7 = new OracleParameter("in_begindate", startDate);
                var p8 = new OracleParameter("in_enddate", endDate);
                var p9 = new OracleParameter("in_exportsentitems", (includePrevious) ? "Y" : "N");
                var p10 = new OracleParameter("in_isdelta", isDelta ? "Y" : "N");
                var p11 = new OracleParameter("in_includeFilters", includeFilters ? "Y" : "N");

                var p12 = new OracleParameter("out_runid", OracleDbType.Int32);
                p12.Direction = ParameterDirection.Output;

                var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12 };

                context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_ems_connector_interface.sp_export_by_fileids(" +
                    "in_fileids => :in_fileids, " +
                    "in_connectorid => :in_connectorid, " +
                    "in_companyid => :in_companyid, " +
                    "in_destinationcode => :in_destinationcode, " +
                    "in_userid => :in_userid, " +
                    "in_asofdate => :in_asofdate, " +
                    "in_begindate => :in_begindate, " +
                    "in_enddate => :in_enddate, " +
                    "in_exportsentitems => :in_exportsentitems, " +
                    "in_isdelta => :in_isdelta, " +
                    "in_includeFilters => :in_includeFilters, " +
                    "out_runid => :out_runid); " +
                    "END;", parameters);
                
                if (p12.Value != null)
                {
                    result.CreatedIds.Add(p12.Value.ToInt());
                    if (result.CreatedIds.First() == 0) result.AddError("Import/Export Operations Currently Pending");
                }
                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to process export");
                result.AddError("Error submitting export job");
            }

            return result;
        }

        [Trace]
        public ConnectorCompanyProfile GetConnectorCompanyProfile(int companyId, ConnectorType connectorType, decimal? connectorId = null)
        {
            //gets the connector for the specified company / broker pairing
            DateTime now = DateTime.Now;
            string connector = ConnectorEnumTranslator.TranslateConnectorType(connectorType);
            var entity =
                context.EMS_CONNECTOR_COMPANY.Where(
                        x =>
                            x.COMPANYID == companyId && x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE == connector && (!connectorId.HasValue || x.CONNECTORID == connectorId.Value))
                    .Select(x => new
                    {
                        x.CONNECTORID,
                        x.ENABLED,
                        x.AUTOAPPROVEFLAG,
                        x.ONETIMEAPPROVEFLAG,
                        x.IMPORTSCHEDULEID,
                        x.EXPORTSCHEDULEID,
                        x.RELEASELOOKBACKDAYS,
                        x.RELEASELOOKFORWARDDAYS,
                        x.RELEASEEXPORTEMPTYFILE,
                        x.CONNECTORCLIENTID,
                        x.INIMPLEMENTATION,
                        x.FILENAMEPREFIX,
                        x.FILENAMECOMPANYIDENTIFIER,
                        x.USEBANKEDSHARESMODEL,
                        x.BOFALEPNUMBER,
                        x.BS__EMS_COMPANY.PARTICIPANTTAXLOCATIONCODE,
                        ConnectorCompanyId = x.EMS_CONNECTOR.COMPANYID,
                        x.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE,
                        ConnectorCompanyName = x.EMS_CONNECTOR.BS__EMS_COMPANY.COMPANYNAME,
                        ConnectorClientCompanyId = x.EMS_CONNECTOR.BS__EMS_COMPANY.CLIENTCOMPANYID,
                        EnableLooksExport = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableRsReleaseLookbackAheadDuration" && y.VALUE == "True"),
                        EnableESPP = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableESPP" && y.VALUE == "True"),
                        IncludeSent = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableIncludeSentRecords" && y.VALUE == "True"),
                        EnableLooksConfig = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableRsReleaseLookbackAhead" && y.VALUE == "True"),
                        EnableExportLooksConfig = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableExportLookbackAhead" && y.VALUE == "True"),
                        EnableExportLooksExportNow = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableExportLookbackAheadDuration" && y.VALUE == "True"),
                        ShowExportEmptyFileField = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowExportEmptyFileField" && y.VALUE == "True"),
                        ShowUseBankSharesModelField = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowUseBankSharesModelField" && y.VALUE == "True"),
                        ShowExportFileNamePrefixField = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowExportFileNamePrefixField" && y.VALUE == "True"),
                        ShowEnableDisableExportsModal = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowEnableDisableExportsModal" && y.VALUE == "True"),
                        EnableDeltaExport = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableDeltaExport" && y.VALUE == "True"),
                        EnableEsppNGIntegrationsPage = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableEsppNGIntegrationsPage" && y.VALUE == "True"),
                        ShowIncludeFilters = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowIncludeFilters" && y.VALUE == "True"),
                        HideIncludePreviouslySentRecords = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "HideIncludePreviouslySentRecords" && y.VALUE == "True"),
                        NextAsOfDate = OracleFunctions.F_EMS_GET_NEXT_AS_OF_DATE(now),
                        BrokerImportFileName = OracleFunctions.F_GET_CONNECTOR_COMPANY_PROP(x.CONNECTORID, companyId, "ImportFileName"),
                        ProcessInboundReleases = OracleFunctions.F_GET_CONNECTOR_COMPANY_PROP(x.CONNECTORID, companyId, "ProcessInboundReleases"),
                    }).FirstOrDefault();
            if (entity == null) throw new NullReferenceException("Missing company connector");

            var profile = new ConnectorCompanyProfile
            {
                ConnectorType = connectorType,
                ConnectorInterfaceType = (ConnectorInterfaceType)Enum.Parse(typeof(ConnectorInterfaceType), entity.CONNECTORINTERFACETYPECODE),
                ConnectorCompanyId = entity.ConnectorCompanyId.ToInt(),
                ConnectorCompanyName = entity.ConnectorCompanyName,
                ConnectorClientCompanyId = entity.ConnectorClientCompanyId
            };

            if (profile.ConnectorInterfaceType == ConnectorInterfaceType.UDBI)
            {
                profile = GetUDBIProfile(companyId, profile);
                return profile;
            }

            var importSchedule = context.EMS_SCHEDULES.Where(x => x.SCHEDULEID == entity.IMPORTSCHEDULEID).Select(x => new
            {
                Id = x.SCHEDULEID,
                Name = x.SCHEDULENAME,
                ScheduleCode = x.SCHEDULECODE,
                Frequency = x.SCHEDULESUBCODE,
                Start = x.STARTDATETIME,
                End = x.ENDDATETIME
            }).FirstOrDefault();

            var exportSchedule = context.EMS_SCHEDULES.Where(x => x.SCHEDULEID == entity.EXPORTSCHEDULEID).Select(x => new
            {
                Id = x.SCHEDULEID,
                Name = x.SCHEDULENAME,
                ScheduleCode = x.SCHEDULECODE,
                Frequency = x.SCHEDULESUBCODE,
                Start = x.STARTDATETIME,
                End = x.ENDDATETIME
            }).FirstOrDefault();

            var issuerHasEspp =
                (from p in context.ESPP_PLANS
                 join s in context.BS__EMS_SECURITIES on p.SECURITYID equals s.SECURITYID
                 join c in context.BS__EMS_COMPANIES on s.COMPANYID equals c.COMPANYID
                 where s.COMPANYID == companyId
                 select p).ToList().Count() > 0;

            profile.ConnectorId = entity.CONNECTORID.ToInt();
            profile.AutomaticApproval = entity.AUTOAPPROVEFLAG == "Y";
            profile.OneTimeApproval = entity.ONETIMEAPPROVEFLAG == "Y";
            profile.Enabled = entity.ENABLED == "Y";
            profile.ImportScheduleId = entity.IMPORTSCHEDULEID?.ToInt();
            profile.ExportScheduleId = entity.EXPORTSCHEDULEID?.ToInt();
            profile.ReleaseLookbackDays = entity.RELEASELOOKBACKDAYS?.ToInt();
            profile.ReleaseLookForwardDays = entity.RELEASELOOKFORWARDDAYS?.ToInt();
            profile.ExportEmptyFile = entity.RELEASEEXPORTEMPTYFILE == "Y";
            profile.ConnectorClientId = entity.CONNECTORCLIENTID ?? "";
            profile.InImplementation = entity.INIMPLEMENTATION == "Y";
            profile.FileNamePrefix = entity.FILENAMEPREFIX ?? "";
            profile.FileNameCompanyIdentifier = entity.FILENAMECOMPANYIDENTIFIER;
            profile.TaxLookupLocation = entity.PARTICIPANTTAXLOCATIONCODE == "W" ? TaxAddressApplication.Work : TaxAddressApplication.Home;
            profile.ConnectorDataFilters = GetConnectorDataFilters(companyId);
            profile.ImportScheduleId = importSchedule?.Id.ToInt();
            profile.ImportScheduleName = importSchedule?.Name;
            profile.ImportScheduleFrequency = string.Concat(importSchedule?.ScheduleCode, (importSchedule?.Frequency == "Weekdays") ? " excluding weekends and holidays" : "");
            profile.ImportScheduleStart = (importSchedule?.Start != null) ? importSchedule.Start.ToString() : "";
            profile.ImportScheduleEnd = (importSchedule?.End != null) ? importSchedule.End.ToString() : "";
            profile.ExportScheduleId = exportSchedule?.Id.ToInt();
            profile.ExportScheduleName = exportSchedule?.Name;
            profile.ExportScheduleFrequency = string.Concat(exportSchedule?.ScheduleCode, (exportSchedule?.Frequency == "Weekdays") ? " excluding weekends and holidays" : "");
            profile.ExportScheduleStart = (exportSchedule?.Start != null) ? exportSchedule.Start.ToString() : "";
            profile.ExportScheduleEnd = (exportSchedule?.End != null) ? exportSchedule.End.ToString() : "";
            profile.ExportNextAsOfDate = (entity.NextAsOfDate != null) ? entity.NextAsOfDate.ToString() : DateTime.Now.ToShortDateString();
            profile.EnableRsReleaseLookbackAheadExport = entity.EnableLooksExport;
            profile.EnableRsReleaseLookbackAheadConfiguration = entity.EnableLooksConfig;
            profile.EnableESPP = entity.EnableESPP & issuerHasEspp;
            profile.EnableIncludeSentRecords = entity.IncludeSent;
            profile.EnableExportLookbackAhead = entity.EnableExportLooksConfig;
            profile.EnableExportLookbackAheadDuration = entity.EnableExportLooksExportNow;
            profile.UseBankedSharesModel = entity.USEBANKEDSHARESMODEL == "Y";
            profile.ShowExportEmptyFileField = entity.ShowExportEmptyFileField;
            profile.ShowExportFileNamePrefixField = entity.ShowExportFileNamePrefixField;
            profile.ShowEnableDisableExportsModal = entity.ShowEnableDisableExportsModal;
            profile.ShowUseBankSharesModelField = entity.ShowUseBankSharesModelField;
            profile.BofALEPNumber = entity.BOFALEPNUMBER ?? "";
            profile.BrokerImportFileName = entity.BrokerImportFileName;
            profile.ProcessInboundReleases = entity.ProcessInboundReleases == "Y";
            profile.EnableDeltaExport = entity.EnableDeltaExport;
            profile.EnableEsppNGIntegrationsPage = entity.EnableEsppNGIntegrationsPage;
            profile.ShowIncludeFilters = entity.ShowIncludeFilters;
            profile.HideIncludePreviouslySentRecords = entity.HideIncludePreviouslySentRecords;

            var exports =
                (from cf in context.EMS_CONNECTOR_FILES
                 join ccf in context.EMS_CONNECTOR_COMPANY_FILES on
                      cf.CONNECTORFILEID equals ccf.CONNECTORFILEID
                 join cft in context.EMS_CONNECTOR_FILE_TYPES on
                      cf.CONNECTORFILETYPEID equals cft.CONNECTORFILETYPEID
                 where ccf.COMPANYID == companyId
                   && cft.CONNECTORID == profile.ConnectorId
                   && cf.TRANSFERTYPECODE == "P"
                 select ccf).ToList();

            profile.NextWindowApproved = true;

            foreach (var export in exports)
            {
                if (export.APPROVEFLAG == "Y") continue;
                profile.NextWindowApproved = false;
                break;
            }

            int exportCount = 0;
            int importCount = 0;
            var allExports = context.EMS_CONNECTOR_COMPANY_FILES.Where(x => x.COMPANYID == companyId &&
                                                                       x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.CONNECTORID == profile.ConnectorId)
                                                                .Select(x => new
                                                                {
                                                                    x.EMS_CONNECTOR_FILE.OPTIONAL,
                                                                    x.CONNECTORCOMPANYFILEID,
                                                                    x.CONNECTORFILEID,
                                                                    x.FILENAME,
                                                                    x.EMS_CONNECTOR_FILE.DESCRIPTION,
                                                                    x.APPROVEFLAG,
                                                                    x.APPROVALDATE,
                                                                    x.INCLUDED,
                                                                    x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE
                                                                }).ToList();
            foreach (var item in allExports)
            {
                exportCount += item.TRANSFERTYPECODE == "P" ? 1 : 0;
                importCount += item.TRANSFERTYPECODE == "G" ? 1 : 0;
                var export = new ExportFileDefinition();
                export.ConnectorCompanyFileId = item.CONNECTORCOMPANYFILEID.ToInt();
                export.ConnectorFileId = item.CONNECTORFILEID.ToInt();
                export.IsOptional = item.OPTIONAL == "Y";
                export.FileName = item.FILENAME;
                export.Description = item.DESCRIPTION;
                export.IsApproved = item.APPROVEFLAG == "Y";
                export.ApprovalDate = item.APPROVALDATE;
                export.IsIncluded = item.INCLUDED == "Y";
                profile.ExportFileDefinitions.Add(export);
            }
            profile.ExportCount = exportCount;
            profile.ImportCount = importCount;
            profile.ExternalMapCount = context.Database.SqlQuery<int>("select count(*) from ems_connector_folder cf where cf.connectorid = :CONNECTORID and cf.Direction = 'Export'", profile.ConnectorId).FirstOrDefault();
            profile.QueueCount = GetInProgressQueueCount(companyId, profile.ConnectorId);

            return profile;
        }

        [Trace]
        public ConnectorCompanyProfile GetConnectorCompanyProfile(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType)
        {
            //gets the connector for the specified company / broker pairing
            DateTime now = DateTime.Now;
            string translateConnectorType = ConnectorEnumTranslator.TranslateConnectorType(connectorType);
            string translateConnectorInterfaceType = ConnectorEnumTranslator.TranslateConnectorInterfaceType(connectorInterfaceType);
            var entity =
                context.EMS_CONNECTOR_COMPANY.Where(
                        x =>
                            x.COMPANYID == companyId && x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE == translateConnectorType &&
                            x.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE == translateConnectorInterfaceType)
                    .Select(x => new
                    {
                        x.CONNECTORID,
                        x.ENABLED,
                        x.AUTOAPPROVEFLAG,
                        x.ONETIMEAPPROVEFLAG,
                        x.IMPORTSCHEDULEID,
                        x.EXPORTSCHEDULEID,
                        x.RELEASELOOKBACKDAYS,
                        x.RELEASELOOKFORWARDDAYS,
                        x.RELEASEEXPORTEMPTYFILE,
                        x.CONNECTORCLIENTID,
                        x.INIMPLEMENTATION,
                        x.FILENAMEPREFIX,
                        x.FILENAMECOMPANYIDENTIFIER,
                        x.USEBANKEDSHARESMODEL,
                        x.BOFALEPNUMBER,
                        x.BS__EMS_COMPANY.PARTICIPANTTAXLOCATIONCODE,
                        ConnectorCompanyId = x.EMS_CONNECTOR.COMPANYID,
                        x.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE,
                        ConnectorCompanyName = x.EMS_CONNECTOR.BS__EMS_COMPANY.COMPANYNAME,
                        ConnectorClientCompanyId = x.EMS_CONNECTOR.BS__EMS_COMPANY.CLIENTCOMPANYID,
                        EnableLooksExport = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableRsReleaseLookbackAheadDuration" && y.VALUE == "True"),
                        EnableESPP = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableESPP" && y.VALUE == "True"),
                        IncludeSent = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableIncludeSentRecords" && y.VALUE == "True"),
                        EnableLooksConfig = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableRsReleaseLookbackAhead" && y.VALUE == "True"),
                        EnableExportLooksConfig = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableExportLookbackAhead" && y.VALUE == "True"),
                        EnableExportLooksExportNow = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "EnableExportLookbackAheadDuration" && y.VALUE == "True"),
                        ShowExportEmptyFileField = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowExportEmptyFileField" && y.VALUE == "True"),
                        ShowUseBankSharesModelField = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowUseBankSharesModelField" && y.VALUE == "True"),
                        ShowExportFileNamePrefixField = x.EMS_CONNECTOR.EMS_CONNECTOR_PROPERTY.Any(y => y.KEY == "ShowExportFileNamePrefixField" && y.VALUE == "True"),
                        NextAsOfDate = OracleFunctions.F_EMS_GET_NEXT_AS_OF_DATE(now),
                        BrokerImportFileName = OracleFunctions.F_GET_CONNECTOR_COMPANY_PROP(x.CONNECTORID, companyId, "ImportFileName"),
                        ProcessInboundReleases = OracleFunctions.F_GET_CONNECTOR_COMPANY_PROP(x.CONNECTORID, companyId, "ProcessInboundReleases"),
                    }).FirstOrDefault();
            if (entity == null) throw new NullReferenceException("Missing company connector");

            var profile = new ConnectorCompanyProfile
            {
                ConnectorType = connectorType,
                ConnectorInterfaceType = (ConnectorInterfaceType)Enum.Parse(typeof(ConnectorInterfaceType), entity.CONNECTORINTERFACETYPECODE),
                ConnectorCompanyId = entity.ConnectorCompanyId.ToInt(),
                ConnectorCompanyName = entity.ConnectorCompanyName,
                ConnectorClientCompanyId = entity.ConnectorClientCompanyId
            };

            if (profile.ConnectorInterfaceType == ConnectorInterfaceType.UDBI)
            {
                profile = GetUDBIProfile(companyId, profile);
                return profile;
            }

            var importSchedule = context.EMS_SCHEDULES.Where(x => x.SCHEDULEID == entity.IMPORTSCHEDULEID).Select(x => new
            {
                Id = x.SCHEDULEID,
                Name = x.SCHEDULENAME,
                ScheduleCode = x.SCHEDULECODE,
                Frequency = x.SCHEDULESUBCODE,
                Start = x.STARTDATETIME,
                End = x.ENDDATETIME
            }).FirstOrDefault();

            var exportSchedule = context.EMS_SCHEDULES.Where(x => x.SCHEDULEID == entity.EXPORTSCHEDULEID).Select(x => new
            {
                Id = x.SCHEDULEID,
                Name = x.SCHEDULENAME,
                ScheduleCode = x.SCHEDULECODE,
                Frequency = x.SCHEDULESUBCODE,
                Start = x.STARTDATETIME,
                End = x.ENDDATETIME
            }).FirstOrDefault();

            var issuerHasEspp =
                (from p in context.ESPP_PLANS
                 join s in context.BS__EMS_SECURITIES on p.SECURITYID equals s.SECURITYID
                 join c in context.BS__EMS_COMPANIES on s.COMPANYID equals c.COMPANYID
                 where s.COMPANYID == companyId
                 select p).ToList().Count() > 0;

            profile.ConnectorId = entity.CONNECTORID.ToInt();
            profile.AutomaticApproval = entity.AUTOAPPROVEFLAG == "Y";
            profile.OneTimeApproval = entity.ONETIMEAPPROVEFLAG == "Y";
            profile.Enabled = entity.ENABLED == "Y";
            profile.ImportScheduleId = entity.IMPORTSCHEDULEID?.ToInt();
            profile.ExportScheduleId = entity.EXPORTSCHEDULEID?.ToInt();
            profile.ReleaseLookbackDays = entity.RELEASELOOKBACKDAYS?.ToInt();
            profile.ReleaseLookForwardDays = entity.RELEASELOOKFORWARDDAYS?.ToInt();
            profile.ExportEmptyFile = entity.RELEASEEXPORTEMPTYFILE == "Y";
            profile.ConnectorClientId = entity.CONNECTORCLIENTID ?? "";
            profile.InImplementation = entity.INIMPLEMENTATION == "Y";
            profile.FileNamePrefix = entity.FILENAMEPREFIX ?? "";
            profile.FileNameCompanyIdentifier = entity.FILENAMECOMPANYIDENTIFIER;
            profile.TaxLookupLocation = entity.PARTICIPANTTAXLOCATIONCODE == "W" ? TaxAddressApplication.Work : TaxAddressApplication.Home;
            profile.ConnectorDataFilters = GetConnectorDataFilters(companyId);
            profile.ImportScheduleId = importSchedule?.Id.ToInt();
            profile.ImportScheduleName = importSchedule?.Name;
            profile.ImportScheduleFrequency = string.Concat(importSchedule?.ScheduleCode, (importSchedule?.Frequency == "Weekdays") ? " excluding weekends and holidays" : "");
            profile.ImportScheduleStart = (importSchedule?.Start != null) ? importSchedule.Start.ToString() : "";
            profile.ImportScheduleEnd = (importSchedule?.End != null) ? importSchedule.End.ToString() : "";
            profile.ExportScheduleId = exportSchedule?.Id.ToInt();
            profile.ExportScheduleName = exportSchedule?.Name;
            profile.ExportScheduleFrequency = string.Concat(exportSchedule?.ScheduleCode, (exportSchedule?.Frequency == "Weekdays") ? " excluding weekends and holidays" : "");
            profile.ExportScheduleStart = (exportSchedule?.Start != null) ? exportSchedule.Start.ToString() : "";
            profile.ExportScheduleEnd = (exportSchedule?.End != null) ? exportSchedule.End.ToString() : "";
            profile.ExportNextAsOfDate = (entity.NextAsOfDate != null) ? entity.NextAsOfDate.ToString() : DateTime.Now.ToShortDateString();
            profile.EnableRsReleaseLookbackAheadExport = entity.EnableLooksExport;
            profile.EnableRsReleaseLookbackAheadConfiguration = entity.EnableLooksConfig;
            profile.EnableESPP = entity.EnableESPP & issuerHasEspp;
            profile.EnableIncludeSentRecords = entity.IncludeSent;
            profile.EnableExportLookbackAhead = entity.EnableExportLooksConfig;
            profile.EnableExportLookbackAheadDuration = entity.EnableExportLooksExportNow;
            profile.UseBankedSharesModel = entity.USEBANKEDSHARESMODEL == "Y";
            profile.ShowExportEmptyFileField = entity.ShowExportEmptyFileField;
            profile.ShowExportFileNamePrefixField = entity.ShowExportFileNamePrefixField;
            profile.ShowUseBankSharesModelField = entity.ShowUseBankSharesModelField;
            profile.BofALEPNumber = entity.BOFALEPNUMBER ?? "";
            profile.BrokerImportFileName = entity.BrokerImportFileName;
            profile.ProcessInboundReleases = entity.ProcessInboundReleases == "Y";

            var exports =
                (from cf in context.EMS_CONNECTOR_FILES
                 join ccf in context.EMS_CONNECTOR_COMPANY_FILES on
                      cf.CONNECTORFILEID equals ccf.CONNECTORFILEID
                 join cft in context.EMS_CONNECTOR_FILE_TYPES on
                      cf.CONNECTORFILETYPEID equals cft.CONNECTORFILETYPEID
                 where ccf.COMPANYID == companyId
                   && cft.CONNECTORID == profile.ConnectorId
                   && cf.TRANSFERTYPECODE == "P"
                 select ccf).ToList();

            profile.NextWindowApproved = true;

            foreach (var export in exports)
            {
                if (export.APPROVEFLAG == "Y") continue;
                profile.NextWindowApproved = false;
                break;
            }

            int exportCount = 0;
            int importCount = 0;
            var allExports = context.EMS_CONNECTOR_COMPANY_FILES.Where(x => x.COMPANYID == companyId &&
                                                                       x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.CONNECTORID == profile.ConnectorId)
                                                                .Select(x => new
                                                                {
                                                                    x.EMS_CONNECTOR_FILE.OPTIONAL,
                                                                    x.CONNECTORCOMPANYFILEID,
                                                                    x.CONNECTORFILEID,
                                                                    x.FILENAME,
                                                                    x.EMS_CONNECTOR_FILE.DESCRIPTION,
                                                                    x.APPROVEFLAG,
                                                                    x.APPROVALDATE,
                                                                    x.INCLUDED,
                                                                    x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE
                                                                }).ToList();
            foreach (var item in allExports)
            {
                exportCount += item.TRANSFERTYPECODE == "P" ? 1 : 0;
                importCount += item.TRANSFERTYPECODE == "G" ? 1 : 0;
                var export = new ExportFileDefinition();
                export.ConnectorCompanyFileId = item.CONNECTORCOMPANYFILEID.ToInt();
                export.ConnectorFileId = item.CONNECTORFILEID.ToInt();
                export.IsOptional = item.OPTIONAL == "Y";
                export.FileName = item.FILENAME;
                export.Description = item.DESCRIPTION;
                export.IsApproved = item.APPROVEFLAG == "Y";
                export.ApprovalDate = item.APPROVALDATE;
                export.IsIncluded = item.INCLUDED == "Y";
                profile.ExportFileDefinitions.Add(export);
            }
            profile.ExportCount = exportCount;
            profile.ImportCount = importCount;
            profile.ExternalMapCount = context.Database.SqlQuery<int>("select count(*) from ems_connector_folder cf where cf.connectorid = :CONNECTORID and cf.Direction = 'Export'", profile.ConnectorId).FirstOrDefault();
            profile.QueueCount = GetInProgressQueueCount(companyId, profile.ConnectorId);

            return profile;
        }

        [Trace]
        public ISaveResult UpdateConnectorCompanyProfile(int companyId, int userId, ConnectorType connectorType, ConnectorCompanyProfile profile)
        {
            var result = new SaveResult();
            var entity = GetConnectorCompany(companyId, connectorType);
            if (entity == null)
            {
                result.AddError("Could not locate connector");
                return result;
            }

            if (entity.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE == ConnectorInterfaceType.UDBI.ToString())
            {
                result.RecordsChanged = UpdateUDBIApproval(companyId, userId, profile);
                return result;
            }


            entity.AUTOAPPROVEFLAG = profile.AutomaticApproval ? "Y" : "N";
            entity.ENABLED = profile.Enabled ? "Y" : "N";
            entity.RELEASELOOKBACKDAYS = profile.ReleaseLookbackDays;
            entity.RELEASELOOKFORWARDDAYS = profile.ReleaseLookForwardDays;
            entity.INIMPLEMENTATION = profile.InImplementation ? "Y" : "N";
            entity.FILENAMEPREFIX = profile.FileNamePrefix;
            entity.FILENAMECOMPANYIDENTIFIER = profile.FileNameCompanyIdentifier;
            entity.USEBANKEDSHARESMODEL = profile.UseBankedSharesModel ? "Y" : "N";
            entity.RELEASEEXPORTEMPTYFILE = profile.ExportEmptyFile ? "Y" : "N";
            entity.CONNECTORCLIENTID = profile.ConnectorClientId;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.BOFALEPNUMBER = profile.BofALEPNumber;

            var company = context.BS__EMS_COMPANIES.First(x => x.COMPANYID == companyId);
            company.PARTICIPANTTAXLOCATIONCODE = profile.TaxLookupLocation == TaxAddressApplication.Home ? "R" : "W";

            // schedules
            var importSchedule = context.EMS_SCHEDULES.FirstOrDefault(x => x.SCHEDULEID == profile.ImportScheduleId);
            DateTime _tempDateTime;
            if (importSchedule != null)
            {
                if (string.IsNullOrWhiteSpace(profile.ImportScheduleStart))
                {
                    importSchedule.STARTDATETIME = new DateTime(1990, 1, 1);
                }
                else
                {
                    _tempDateTime = Convert.ToDateTime(profile.ImportScheduleStart);
                    importSchedule.STARTDATETIME = new DateTime(1990, 1, 1, _tempDateTime.Hour, _tempDateTime.Minute, 0);
                }
            }

            var exportSchedule = context.EMS_SCHEDULES.FirstOrDefault(x => x.SCHEDULEID == profile.ExportScheduleId);
            if (exportSchedule != null)
            {
                if (string.IsNullOrWhiteSpace(profile.ExportScheduleStart))
                {
                    exportSchedule.STARTDATETIME = new DateTime(1990, 1, 1);
                }
                else
                {
                    _tempDateTime = Convert.ToDateTime(profile.ExportScheduleStart);
                    exportSchedule.STARTDATETIME = new DateTime(1990, 1, 1, _tempDateTime.Hour, _tempDateTime.Minute, 0);
                }
            }

            // if we have filters that don't exist, torch them
            var killIds = profile.ConnectorDataFilters.Select(x => x.Id.ToDecimal());
            var badFilters = context.EMS_COMPANY_FILE_FILTERS.Where(x => x.COMPANYID == companyId && !killIds.Contains(x.COMPANYFILEFILTERID));
            context.EMS_COMPANY_FILE_FILTERS.RemoveRange(badFilters);

            // update remaining filters
            foreach (var filter in profile.ConnectorDataFilters)
            {
                UpdateDataFilter(companyId, userId, filter);
            }

            // update inclusion of optional files
            var optionalFiles = profile.ExportFileDefinitions.Where(x => x.IsOptional).ToList();
            foreach (var file in optionalFiles)
            {
                var fileEntity =
                    context.EMS_CONNECTOR_COMPANY_FILES.First(x => x.COMPANYID == companyId && x.CONNECTORCOMPANYFILEID == file.ConnectorCompanyFileId &&
                            x.CONNECTORFILEID == file.ConnectorFileId);
                fileEntity.INCLUDED = file.IsIncluded ? "Y" : "N";
            }

            // update company connector properties
            SetConnectorCompanyPropValueIfKeyExists(entity.CONNECTORID, companyId, "ImportFileName", profile.BrokerImportFileName, userId);
            SetConnectorCompanyPropValueIfKeyExists(entity.CONNECTORID, companyId, "ProcessInboundReleases", profile.ProcessInboundReleases ?? false ? "Y" : "N", userId);

            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to update company broker connector profile");
                result.AddError("Unable to update company broker connector profile");
            }

            return result;
        }

        private void SetConnectorCompanyPropValueIfKeyExists(decimal connectorId, int companyId, string key, string value, int userId)
        {
            var entityConnectorCompanyProp = context.EMS_CONNECTOR_COMPANY_PROP
                .FirstOrDefault(x =>
                    x.COMPANYID == companyId &&
                    x.EMS_CONNECTOR_KEY.CONNECTORID == connectorId &&
                    x.EMS_CONNECTOR_KEY.EMS_CONNECTOR_KEYNAME.KEYNAME == key);

            if (entityConnectorCompanyProp == null)
            {
                var connectorKeyId = context.EMS_CONNECTOR_KEYS
                    .SingleOrDefault(k => k.CONNECTORID == connectorId && k.EMS_CONNECTOR_KEYNAME.KEYNAME == key)
                    ?.CONNECTORKEYID;

                if (connectorKeyId != null)
                {
                    context.EMS_CONNECTOR_COMPANY_PROP.Add(new EMS_CONNECTOR_COMPANY_PROP
                    {
                        COMPANYID = companyId,
                        CONNECTORKEYID = connectorKeyId.Value,
                        VALUE = value,
                        LASTMODIFIEDDATE = DateTime.Now,
                        LASTMODIFIEDUSER = userId
                    });
                }
            }
            else
            {
                entityConnectorCompanyProp.VALUE = value;
            }
        }

        [Trace]
        public ISaveResult SetTransferApproval(int companyId, int userId, int connectorId, bool isApproved)
        {
            var affectedFiles =
                context.EMS_CONNECTOR_COMPANY.Where(x => x.COMPANYID == companyId && x.CONNECTORID == connectorId)
                    .SelectMany(
                        company =>
                            company.EMS_CONNECTOR.EMS_CONNECTOR_FILE_TYPE.SelectMany(
                                filetype => filetype.EMS_CONNECTOR_FILE.SelectMany(
                                    connectorfile => connectorfile.EMS_CONNECTOR_COMPANY_FILE.Select(z => z.CONNECTORCOMPANYFILEID))))
                    .ToList();

            var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => affectedFiles.Contains(x.CONNECTORCOMPANYFILEID));
            if (!isApproved)
            {
                predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE != "X");
            }

            var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

            var approvalDate = DateTime.Now;
            foreach (var entity in entities.ToList())
            {
                entity.APPROVEFLAG = isApproved ? "Y" : "N";
                entity.APPROVALDATE = approvalDate;
                entity.LASTMODDATETIME = approvalDate;
                entity.LASTMODUSERID = userId;
            }

            {
                var entity = context.EMS_CONNECTOR_COMPANY.FirstOrDefault(x => x.COMPANYID == companyId && x.CONNECTORID == connectorId);
                if (entity != null)
                {
                    entity.ONETIMEAPPROVEFLAG = isApproved ? "Y" : "N";
                }
            }

            var result = new SaveResult();
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating approvals");
                result.AddError("Error updating approvals");
            }

            return result;
        }

        [Trace]
        public Dictionary<int, string> GetImportFileTypes(int companyId, int connectorId)
        {
            var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId);
            predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE == "G");
            predicate = predicate.And(x => x.INCLUDEDINMANUAL == "Y");

            var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

            var results = new Dictionary<int, string>();
            foreach (var entity in entities)
            {
                results.Add(entity.CONNECTORCOMPANYFILEID.ToInt(), entity.EMS_CONNECTOR_FILE.DISPLAYNAME);
            }
            return results;
        }

        [Trace]
        public Dictionary<int, string> GetEsppExportFileTypes(int companyId, int connectorId)
        {
            var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId);
            predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE == "P");
            predicate = predicate.And(x => x.INCLUDEDINMANUAL == "Y");
            predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.ESPPFILE == "Y");

            var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

            var results = new Dictionary<int, string>();
            foreach (var entity in entities)
            {
                results.Add(entity.CONNECTORCOMPANYFILEID.ToInt(), entity.EMS_CONNECTOR_FILE.DISPLAYNAME);
            }
            return results;
        }

        [Trace]
        public ISaveResult ImportFile(int companyId, int userId, ConnectorCompanyProfile connector, int fileTypeId, byte[] file, string fileName = "", int? layoutId = null)
        {
            var result = new SaveResult();
            // Combines path of the user's temporary folder and the rendom file name to create the full path
            var randomFileFullPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                // stage the uploaded file in a temporary spot
                File.WriteAllBytes(randomFileFullPath, file);

                var clientCompanyId =
                    context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                        .Select(x => x.CLIENTCOMPANYID)
                        .FirstOrDefault() ?? "";

                var importFileName = GetUniqueFileName(clientCompanyId, fileTypeId, connector.ConnectorType, connector.ConnectorInterfaceType, connector.ConnectorClientId);
                var importFolderPath = context.EMS_SCHEMA_PROPERTIES.Where(x => x.NAME == "CONTINUOUS_IMPORT_ROOT").Select(x => x.VALUE).FirstOrDefault() ?? "";
                importFolderPath = Path.Combine(importFolderPath, string.Format("Imp{0}", DateTime.Today.ToString("yyyy-MM-dd")));
                var destFileFullPath = Path.Combine(importFolderPath, importFileName);
                var fileCopySuccess = ImportFileCopy(randomFileFullPath, importFolderPath, destFileFullPath);
                var sourceFileName = string.IsNullOrEmpty(fileName) ? Path.GetFileName(randomFileFullPath) : fileName;
                var shaHash = string.Empty;

                if (fileCopySuccess)
                {
                    var p1 = new OracleParameter("in_connectorid", connector.ConnectorId);
                    var p2 = new OracleParameter("in_companyid", companyId);
                    var p3 = new OracleParameter("in_connectorcompanyfileid", fileTypeId);
                    var p4 = new OracleParameter("in_sourcefolder", Path.GetDirectoryName(randomFileFullPath));
                    var p5 = new OracleParameter("in_guidfolder", importFolderPath);
                    var p6 = new OracleParameter("in_sourcefilename", sourceFileName);
                    var p7 = new OracleParameter("in_guidfilename", importFileName);
                    var p8 = new OracleParameter("in_filesize", GetFileLength(randomFileFullPath, ref shaHash));
                    var p9 = new OracleParameter("in_filehash", shaHash);
                    var p10 = new OracleParameter("in_userid", userId);
                    var p11 = new OracleParameter("in_cimplayoutid", layoutId);
                    var p12 = new OracleParameter("out_RunID", OracleDbType.Decimal, ParameterDirection.Output);
                    var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11, p12 };

                    context.Database.ExecuteSqlCommand(
                        "BEGIN pkg_ems_connector_interface.sp_import_now(" +
                            "in_connectorid => :in_connectorid," +
                            "in_companyid => :in_companyid," +
                            "in_connectorcompanyfileid => :in_connectorcompanyfileid," +
                            "in_sourcefolder => :in_sourcefolder," +
                            "in_guidfolder => :in_guidfolder," +
                            "in_sourcefilename => :in_sourcefilename," +
                            "in_guidfilename => :in_guidfilename," +
                            "in_filesize => :in_filesize," +
                            "in_filehash => :in_filehash," +
                            "in_userid => :in_userid," +
                            "in_cimplayoutid => :in_cimplayoutid," +
                            "out_runid => :out_runid" +
                        "); END;",
                        parameters);
                    if (p5.Value != null) result.CreatedIds.Add(p12.Value.ToInt());
                    result.RecordsChanged++;
                }
                else
                {
                    result.AddError("Unable to import file");
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error importing file");
                result.AddError("Error importing file");
            }
            finally
            {
                if (File.Exists(randomFileFullPath))
                {
                    File.Delete(randomFileFullPath);
                }
            }

            return result;
        }

        [Trace]
        private string GetUniqueFileName(string clientCompanyId, int connectorCompanyFileId, ConnectorType connectorType,
                                         ConnectorInterfaceType connectorInterfaceType, string connectorClientCompanyId)
        {
            //GUIDFiles will be named using the following format:
            //•<ClientCompanyID>.<FileType>.<ConnectorType>.<ConnectorInterfaceType>.<ConnectorClientCompanyID>.<TimeStamp>.<GUID>
            //•<ClientCompanyID> = ClientCompanyID of the Issuer
            //•<ConnectorType> = String representing the type of connector (Broker, Issuer, Provider)
            //•<ConnectorInterfaceType> = String representing the type of interface used by the connector (AutoEx, BDBI, UDBI, Boomi)
            //•<FileType> = The name derived from joining the Connector_File.Type field to the Connector_File_Type table (note that this name will have to be scrubbed to remove characters not allowed in file names (\/:*?"<>|).
            //•<TimeStamp> = The time that the import file placed in the Import File Store (YYYYMMDDHHMMSS)
            //•<ConnectorClientCompanyID> = The ClientCompanyID of the connector. For example, the broker ClientCompanyID for broker connectors.
            //•<GUID> = Unique identifier generated by the .Net API.  The GUID is formatted as a string with the "D" format specification (00000000-0000-0000-0000-000000000000) and can will therefore be 36 characters (32 + 4 hyphens).
            //•Sample File Names•Aud100902.Option.Broker.BDBI.Fid2016.20170125042345.84395687-6533-3337-635688743653.txt
            //•Avi94063.Demog.Issuer.Boomi.Avi94063.20170125042345.54645364-5342-7496-874630398379.txt
            //Actual Result: CCID.Demog.Provider.Boomi.CCCID0.20170227143804.3745b33e-2668-45f8-bca1-4c5ddbc3f2b8.txt

            var _connectorCompanyFile = context.EMS_CONNECTOR_COMPANY_FILES.Where(x => x.CONNECTORCOMPANYFILEID == connectorCompanyFileId).FirstOrDefault();
            if (_connectorCompanyFile == null)
            {
                throw new KeyNotFoundException("Connector company file not found (ConnectorCompanyFileId: " + connectorCompanyFileId.ToString() + ").");
            }
            var _type = context.EMS_CONNECTOR_FILES.Where(x => x.CONNECTORFILEID == _connectorCompanyFile.CONNECTORFILEID).Select(x => x.EMS_CONNECTOR_FILE_TYPE).FirstOrDefault();
            if (_type == null)
            {
                throw new KeyNotFoundException("Connector file type not found (ConnectorFileId: " + _connectorCompanyFile.CONNECTORFILEID.ToString() + ").");
            }
            var _code = context.EMS_CONNECTOR_FILE_DATATYPES.Where(x => x.CONNECTORFILEDATATYPEID == _type.CONNECTORFILEDATATYPEID).Select(x => x.CODE).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(_code))
            {
                throw new InvalidOperationException("Connector file data type code is null or whitespace (ConnectorFileDataTypeId: " + (_type.CONNECTORFILEDATATYPEID.HasValue ? _type.CONNECTORFILEDATATYPEID.Value.ToString() : "null") + ").");
            }
            string extension = GetExtension(_connectorCompanyFile.FILENAME);
            var _inImplementation = (context.EMS_CONNECTOR_COMPANY.Where(x => x.CONNECTORID == _type.CONNECTORID && x.COMPANYID == _connectorCompanyFile.COMPANYID)
                .Select(x => x.INIMPLEMENTATION).FirstOrDefault() ?? "N").Equals("Y", StringComparison.InvariantCultureIgnoreCase);
            if (_inImplementation)
            {
                string _temp = GetExtension(_connectorCompanyFile.IMPLEMENTATIONFILENAME);
                if (!string.IsNullOrWhiteSpace(_temp))
                {
                    extension = _temp;
                }
            }
            if (string.IsNullOrWhiteSpace(extension))
            {
                extension = @".txt";
            }

            const string sFormat = @"{0}.{1}.{2}.{3}.{4}.{5}.{6}{7}";
            const string sFormatTime = @"yyyyMMddHHmmss";

            return string.Format(sFormat, clientCompanyId, _code, connectorType, connectorInterfaceType,
                    connectorClientCompanyId, DateTime.Now.ToString(sFormatTime), Guid.NewGuid(), extension);
        }

        [Trace]
        private string GetExtension(string fileName)
        {
            if (fileName == null)
            {
                return null;
            }
            int _lastIndex = fileName.LastIndexOf(".");
            if (_lastIndex < 0)
            {
                return string.Empty;
            }
            return fileName.Substring(_lastIndex);
        }

        [Trace]
        private static long GetFileLength(string filename, ref string hashOut)
        {
            var fi = new FileInfo(filename);
            hashOut = GetHash(filename);
            return fi.Length;
        }

        [Trace]
        private static string GetHash(string filename)
        {
            var sha = new SHA256Managed();
            var fileBytes = File.ReadAllBytes(filename);
            var hash = sha.ComputeHash(fileBytes);
            return hash.ToString();
        }

        [Trace]
        public List<TransferJobError> GetTransferErrors(int companyId, int transferId, int connectorFileId, ConnectorType connectorType)
        {
            if (connectorType == ConnectorType.Issuer)
            {
                return GetConnectorValidationErrors(transferId);
            }
            else
            {
                var entities =
                    context.EMS_BROKER_VALIDATION_ERRORS.Where(
                        x =>
                            x.CONNECTORFILEID == connectorFileId && x.TRANSFERQUEUEID == transferId &&
                            x.COMPANYID == companyId).Select(x => new
                            {
                                x.EXPORTKEY,
                                x.ERRORTEXT,
                                x.SEVERITY,
                                x.EXPORTTYPE,
                                x.FILERECNUM,
                                x.FIELDNAME,
                                x.RECORDTYPE
                            }).ToList();

                string exportKeyName = "";
                switch (connectorFileId)
                {
                    // this switch statement is awful. see broker_interface_file_transfers.aspx.vb line 251
                    case 26:
                        exportKeyName = "ParticipantID";
                        break;
                    case 27:
                        exportKeyName = "ParticipantID";
                        break;
                    case 28:
                        exportKeyName = "GrantNumber";
                        break;
                    case 29:
                        exportKeyName = "GrantNumber";
                        break;
                    case 30:
                        exportKeyName = "GrantNumber";
                        break;
                    case 31:
                        exportKeyName = "ClientGrantID";
                        break;
                    case 32:
                        exportKeyName = "AwardNumber";
                        break;
                    case 34:
                        exportKeyName = "ParticipantID";
                        break;
                }

                var exportKeyNames = GetExportKeyNames();

                var errList = new List<TransferJobError>();
                foreach (var entity in entities)
                {
                    var errTexts = entity.ERRORTEXT?.Split(',').ToList();
                    if (!errTexts?.Any() ?? true)
                    {
                        errTexts = new List<string>
                        {
                            "This record failed validation"
                        };
                    }
                    var err = new TransferJobError();

                    var validationKeyname = String.IsNullOrEmpty(exportKeyName)
                        ? exportKeyNames.FirstOrDefault(x => x.CONNECTORFILEID == connectorFileId || x.EXPORTTYPE == entity.EXPORTTYPE)
                        : null;
                    err.Field = validationKeyname?.EXPORTKEYNAME ?? exportKeyName;

                    err.ErrorType = entity.SEVERITY;
                    err.ErrorKey = entity.EXPORTKEY;
                    err.Message = string.Join(", ", errTexts);
                    err.FileRecNum = entity.FILERECNUM;
                    err.FieldName = entity.FIELDNAME;
                    err.RecordType = entity.RECORDTYPE;
                    errList.Add(err);
                }

                return errList;
            }
        }

        [Trace]
        public async Task<TransferErrorRows> GetTransferErrorRows(int companyId, int transferId)
        {
            var result = new TransferErrorRows
            {
                IsVerifiedOrSubmitted = !await CheckActiveEditTransfer(companyId, transferId)
            };

            var validationErrors = await context.EMS_BROKER_VALIDATION_ERRORS
                                          .Join(context.EMS_CIMP_STAGING_ROW_DETAILS,
                                            bve => new { TransferQueueId = (int)bve.TRANSFERQUEUEID, FileRecNum = (int)bve.FILERECNUM },
                                            ecsr => new { TransferQueueId = (int)ecsr.TRANSFERQUEUEID, FileRecNum = (int)ecsr.FILERECNUM },
                                            (bve, ecsr) =>
                                                new
                                                {
                                                    TransferQueueId = ecsr.TRANSFERQUEUEID,
                                                    FileRecNum = (int)ecsr.FILERECNUM,
                                                    ValidationError = bve.ERRORTEXT,
                                                    Status = ecsr.STATUS,
                                                    CompanyId = ecsr.EMS_TRANSFER_QUEUE.EMS_CONNECTOR_COMPANY_FILE.COMPANYID,
                                                })
                                          .Where(x => x.Status != "I" &&
                                                      x.TransferQueueId == transferId &&
                                                      x.CompanyId == companyId)
                                          .GroupBy(x => x.FileRecNum)
                                          .ToDictionaryAsync(x => x.Key,
                                                        x => x.Select(y => y.ValidationError).ToList());

            var cImpStagings = await context.EMS_CIMP_STAGINGS
                                        .Join(context.EMS_CIMP_STAGING_ROW_DETAILS,
                                            ecs => new { TransferQueueId = (int)ecs.TRANSFERQUEUEID, FileRecNum = (int)ecs.FILERECNUM },
                                            ecsr => new { TransferQueueId = (int)ecsr.TRANSFERQUEUEID, FileRecNum = (int)ecsr.FILERECNUM },
                                            (ecs, ecsr) =>
                                                new
                                                {
                                                    FileRecNum = (int)ecs.FILERECNUM,
                                                    TransferQueueId = ecs.TRANSFERQUEUEID,
                                                    CompanyId = ecsr.EMS_TRANSFER_QUEUE.EMS_CONNECTOR_COMPANY_FILE.COMPANYID,
                                                    CImpLayoutColumnId = ecs.CIMPLAYOUTCOLUMNID,
                                                    Value = ecs.VALUE,
                                                    Status = ecsr.STATUS
                                                })
                                        .Where(x => x.Status != "I" &&
                                                    x.TransferQueueId == transferId &&
                                                    x.CompanyId == companyId)
                                        .GroupBy(y => y.FileRecNum)
                                        .ToListAsync();

            var cImpLayoutColumns = await context.EMS_CIMP_LAYOUT_COLUMNS
                                        .Join(context.EMS_TRANSFER_QUEUE,
                                            eclc => eclc.CIMPLAYOUTID,
                                            etq => etq.CIMPLAYOUTID,
                                            (eclc, etq) =>
                                                new
                                                {
                                                    TransferQueueId = etq.TRANSFERQUEUEID,
                                                    CompanyId = etq.EMS_CONNECTOR_COMPANY_FILE.COMPANYID,
                                                    CImpLayoutColumnId = eclc.CIMPLAYOUTCOLUMNID,
                                                    Title = eclc.TITLE,
                                                    RequirementType = eclc.EMS_CIMP_COLUMN.REQUIREMENTTYPE,
                                                    OperationType = eclc.EMS_CIMP_LAYOUT.OPERATIONTYPE,
                                                    ColumnOrder = eclc.COLUMNORDER
                                                })
                                        .Where(x =>
                                                 x.TransferQueueId == transferId &&
                                                 x.CompanyId == companyId)
                                        .ToListAsync();

            result.Columns = cImpLayoutColumns.OrderBy(x => x.ColumnOrder)
                                .Select(
                                    x => new ColumnMeta
                                    {
                                        Key = x.CImpLayoutColumnId.ToString(),
                                        DisplayName = x.Title,
                                        IsRequired = x.RequirementType == RequirementTypeConstants.Key || (x.OperationType == CustomImportOperationType.Insert && x.RequirementType == RequirementTypeConstants.NotNull),
                                    })
                                .ToList();

            result.Rows = cImpStagings
                                .Select(y =>
                                    new ErrorRow
                                    {
                                        RecNum = y.Key,
                                        Errors = validationErrors.TryGetValue(y.Key, out var errors)
                                                    ? errors
                                                    //Incase of transfer edit cancellation 
                                                    //Adding "Error details not available" message for rows that are not valid but still don't have errors
                                                    : (y.First().Status != "V"
                                                        ? new List<string> { "Error details not available" }
                                                        : new List<string>()),
                                        Row = y.ToDictionary(p => (int)p.CImpLayoutColumnId, q => q.Value)
                                    }
                                ).OrderBy(x => x.RecNum).ToList();
            return result;
        }

        public async Task<ISaveResult> StageImportDataAsync(int companyId, int userId, int transferQueueId, TransferEdit transferEdit, CancellationToken cancellationToken)
        {
            var result = new SaveResult();
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    var transfer = await context.EMS_TRANSFER_QUEUE
                        .FirstOrDefaultAsync(x => x.EMS_CONNECTOR_COMPANY_FILE.COMPANYID == companyId && x.TRANSFERQUEUEID == transferQueueId);

                    if (transfer == null)
                    {
                        result.AddError("Transfer not found");
                        return result;
                    }

                    var isActiveTransfer = await CheckActiveEditTransfer(companyId, transferQueueId, cancellationToken);

                    if (isActiveTransfer)
                    {
                        result.AddError("Data processing is in progress. Can’t process your data right now, please refresh the page to see updated data");
                        return result;
                    }

                    context.EMS_TRANSFER_EDIT_QUEUE.Add(new EMS_TRANSFER_EDIT_QUEUE
                    {
                        TRANSFERQUEUEID = transferQueueId,
                        REQUESTEDBY = userId,
                        STATEID = (decimal)TransferQueueState.Pending,
                        QUEUETIMESTAMP = DateTime.Now,
                        REQUESTTYPE = ConnectorEnumTranslator.TranslateTransferRequestType(transferEdit.RequestType)
                    });

                    result.RecordsChanged += await context.SaveChangesAsync(cancellationToken);

                    var stageItems = new List<CImpStageItem>();

                    foreach (var row in transferEdit.Items)
                    {
                        stageItems.AddRange(row.Row.Select(x => new CImpStageItem
                        {
                            TransferQueueId = transferQueueId,
                            FileRecNum = row.RecNum,
                            CImpLayoutColumnId = x.Key,
                            Value = x.Value,
                        }));
                    }

                    var parameters = new[] {
                                new OracleParameter { ParameterName = "in_json", Value = JsonConvert.SerializeObject(stageItems), OracleDbType = OracleDbType.Clob }
                            };

                    var sql = @"BEGIN SP_EMS_CIMP_STAGE_DATA(IN_JSON_CLOB => :in_json); END;";

                    await context.Database.ExecuteSqlCommandAsync(sql, cancellationToken, parameters);
                    if (!cancellationToken.IsCancellationRequested)
                    {
                        transaction.Commit();
                    }
                    else
                    {
                        throw new OperationCanceledException();
                    }
                }
                catch (OperationCanceledException ex)
                {
                    Log.Information(ex, "Client closed connection while staging data of {TransferQueueId}", transferQueueId);
                    transaction.Rollback();
                }
                catch (Exception ex)
                {
                    result.AddError("Error while staging items");
                    Log.Error(ex, "Error while staging items for {TransferQueueId}", transferQueueId);
                    transaction.Rollback();
                }
            }

            return result;
        }

        public async Task<ISaveResult> CancelActiveTransferEditValidationRequest(int companyId, int transferId)
        {
            var result = new SaveResult();
            try
            {
                var activeRequest = context.EMS_TRANSFER_EDIT_QUEUE
                    .FirstOrDefault(x => x.TRANSFERQUEUEID == transferId
                                        && x.REQUESTTYPE == "V"
                                        && !new[] { (decimal)TransferQueueState.Completed, (decimal)TransferQueueState.Failed, (decimal)TransferQueueState.Cancelled }.Contains(x.STATEID));

                if (activeRequest != null)
                {
                    activeRequest.STATEID = (decimal)TransferQueueState.Cancelled;
                }
                result.RecordsChanged = await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while cancelling active edit transfer for {TransferId}", transferId);
                result.AddError("Error while cancelling validation request");
            }

            return result;
        }

        public async Task<bool> CheckActiveEditTransfer(int companyId, int transferId, CancellationToken cancellationToken = default)
        {
            try
            {
                // TODO use TransferQueueState enum or fetch states every time?
                return await context.EMS_TRANSFER_EDIT_QUEUE
                    .AnyAsync(x => x.TRANSFERQUEUEID == transferId &&
                                      !new[] { (decimal)TransferQueueState.Completed, (decimal)TransferQueueState.Failed, (decimal)TransferQueueState.Cancelled }.Contains(x.STATEID), cancellationToken);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while fetching active edit transfer for {TransferId}", transferId);
                throw;
            }
        }

        private List<EMS_BROKER_VALIDATION_KEYNAME> GetExportKeyNames()
        {
            return context.EMS_BROKER_VALIDATION_KEYNAME.ToList();
        }

        [Trace]
        public List<ConnectorFile> GetConnectorFiles(int connectorId, int companyId, string transferTypeCode)
        {
            var files =
                context.EMS_CONNECTOR_COMPANY.Where(x => x.COMPANYID == companyId && x.CONNECTORID == connectorId)
                    .SelectMany(
                        company =>
                            company.EMS_CONNECTOR.EMS_CONNECTOR_FILE_TYPE.SelectMany(
                                filetype => filetype.EMS_CONNECTOR_FILE.SelectMany(
                                    connectorfile => connectorfile.EMS_CONNECTOR_COMPANY_FILE.Select(z => z.CONNECTORCOMPANYFILEID))))
                    .ToList();

            var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => files.Contains(x.CONNECTORCOMPANYFILEID));
            predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE == transferTypeCode);

            var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

            return entities.ToList().Select(entity => new ConnectorFile
            {
                ConnectorFileId = Convert.ToInt32(entity.EMS_CONNECTOR_FILE.CONNECTORFILEID),
                Name = entity.EMS_CONNECTOR_FILE.NAME,
                Description = entity.EMS_CONNECTOR_FILE.DESCRIPTION,
                DisplayName = entity.EMS_CONNECTOR_FILE.DISPLAYNAME,
                FileNameTemplate = entity.EMS_CONNECTOR_FILE.TEMPLATEFILENAME,
                Optional = entity.EMS_CONNECTOR_FILE.OPTIONAL,
                CacheTableName = string.Empty,
                Included = entity.INCLUDED == "Y",
                ConnectorCompanyFileId = entity.CONNECTORCOMPANYFILEID.ToInt()
            }).ToList();
        }

        [Trace]
        public List<ConnectorCompanyFile> GetConnectorCompanyFiles(int connectorId, int companyId, bool includeConfigurablesOnly, bool esppFile = false)
        {
            List<ConnectorCompanyFile> connectorCompanyFiles = new List<ConnectorCompanyFile>();
            try
            {

                var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
                predicate = predicate.And(x => x.COMPANYID == companyId);
                predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId);
                predicate = predicate.And(x => (x.EMS_CONNECTOR_FILE.ESPPFILE == "Y") == esppFile);
                if (includeConfigurablesOnly)
                {
                    predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.ISTRANSFERMODECONFIGURABLE == "Y");
                }

                var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

                var connectorCompanayFiles = entities.Select(x => new
                {
                    x.CONNECTORCOMPANYFILEID,
                    x.FILENAME,
                    x.EMS_CONNECTOR_FILE.NAME,
                    x.INCLUDED,
                    x.TRANSFERPARMS,
                    x.INCLUDEDINMANUAL,
                    x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE
                }).ToList();

                connectorCompanayFiles.ForEach(ncf =>
                {
                    FilterConfigurationDefinition filter = ncf.TRANSFERPARMS != null
                        ? ConvertFilterConfigurationToObj(ncf.TRANSFERPARMS)
                        : new FilterConfigurationDefinition();

                    var ncfObject = new ConnectorCompanyFile();

                    ncfObject.ConnectorCompanyFileId = ncf.CONNECTORCOMPANYFILEID.ToInt();
                    ncfObject.FileName = ncf.NAME;
                    if (filter != null)
                    {
                        if (filter.FileID != null)
                        {
                            ncfObject.FileName = filter.FileID;
                        }

                    }
                    ncfObject.Included = ncf.INCLUDED == "Y";
                    ncfObject.IncludedInManual = ncf.INCLUDEDINMANUAL == "Y";
                    ncfObject.TransferType = ncf.TRANSFERTYPECODE;
                    connectorCompanyFiles.Add(ncfObject);
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get connector company files");
            }

            return connectorCompanyFiles;
        }

        [Trace]
        public ISaveResult EnableDisableCompanyFiles(int connectorId, int companyId, string transferTypeCode, int userId, int[] enabledFiles)
        {
            var result = new SaveResult();

            try
            {
                var convertedIds = enabledFiles.Select(id => id.ToDecimal()).ToList();

                var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
                predicate = predicate.And(x => x.COMPANYID == companyId);
                predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId);
                if (transferTypeCode != "ALL")
                {
                    predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE == transferTypeCode);
                }
                var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

                foreach (var entity in entities)
                {
                    var previouslyIncluded = entity.INCLUDED;

                    entity.INCLUDED = convertedIds.Contains(entity.CONNECTORCOMPANYFILEID) ? "Y" : "N";

                    var isUpdated = previouslyIncluded != entity.INCLUDED;

                    if (isUpdated)
                    {
                        entity.LASTMODDATETIME = DateTime.Now;
                        entity.LASTMODUSERID = userId;
                    }
                }

                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while enabling/disabling connector company files.");
                result.Errors.Add("Error while enabling/disabling connector company files.");
            }

            return result;
        }

        [Trace]
        public ISaveResult UpdateConnectorFilesTransferMode(int connectorId, int companyId, int userId, CompanyFileTransferModeDTO enabledFileIds)
        {
            var result = new SaveResult();

            try
            {
                var entities = context.EMS_CONNECTOR_COMPANY_FILES.Where(x =>
                    x.COMPANYID == companyId
                    && x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId
                    && x.EMS_CONNECTOR_FILE.ISTRANSFERMODECONFIGURABLE == "Y"
                    && ((x.EMS_CONNECTOR_FILE.ESPPFILE == "Y") == enabledFileIds.EsppFile));

                foreach (var entity in entities)
                {
                    var enabledTransferModes = enabledFileIds.GetEnabledTransferModes(Convert.ToInt32(entity.CONNECTORCOMPANYFILEID)).ToArray();

                    var previouslyIncluded = entity.INCLUDED;
                    var previouslyIncludedInManual = entity.INCLUDEDINMANUAL;

                    entity.INCLUDED = enabledTransferModes.Contains(TransferMode.Scheduled) ? "Y" : "N";
                    entity.INCLUDEDINMANUAL = enabledTransferModes.Contains(TransferMode.Manual) ? "Y" : "N";

                    var isUpdated = previouslyIncluded != entity.INCLUDED ||
                                    previouslyIncludedInManual != entity.INCLUDEDINMANUAL;

                    if (isUpdated)
                    {
                        entity.LASTMODDATETIME = DateTime.Now;
                        entity.LASTMODUSERID = userId;
                    }
                }

                // Update EMS_TRANSFER_MANUAL_HOLD table
                var manualHoldEntity = context.EMS_TRANSFER_MANUAL_HOLDS.FirstOrDefault(x => x.COMPANYID == companyId);

                if (!enabledFileIds.HoldIndefinitely && !enabledFileIds.HoldUntilTime)
                {
                    // If no hold option is selected, remove the entry
                    if (manualHoldEntity != null)
                    {
                        context.EMS_TRANSFER_MANUAL_HOLDS.Remove(manualHoldEntity);
                    }
                }
                else
                {
                    if (manualHoldEntity == null)
                    {
                        // Insert new record if it doesn't exist
                        manualHoldEntity = new EMS_TRANSFER_MANUAL_HOLD
                        {
                            COMPANYID = companyId
                        };
                        context.EMS_TRANSFER_MANUAL_HOLDS.Add(manualHoldEntity);
                    }

                    if (enabledFileIds.HoldUntilTime)
                    {
                        // Calculate 8 PM EST in UTC
                        var easternNow = DateTime.UtcNow.ConvertToTimeZone("UTC", "Eastern Standard Time");
                        manualHoldEntity.ENDSAT = new DateTime(
                                                easternNow.Year,
                                                easternNow.Month,
                                                easternNow.Day,
                                                20, 0, 0, DateTimeKind.Unspecified).ConvertToTimeZone("Eastern Standard Time", "UTC");
                    }
                    else
                    {
                        manualHoldEntity.ENDSAT = null;
                    }

                    manualHoldEntity.LASTMODDATETIME = DateTime.Now;
                    manualHoldEntity.LASTMODBYUSERID = userId;
                }

                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while enabling/disabling connector company files.");
                result.Errors.Add("Error while enabling/disabling connector company files.");
            }

            return result;
        }


        [Trace]
        public ManualHoldExportOption GetOrUpdateManualHold(int companyId)
        {
            var response = new ManualHoldExportOption();

            try
            {
                var entity = context.EMS_TRANSFER_MANUAL_HOLDS.FirstOrDefault(x => x.COMPANYID == companyId);

                if (entity != null)
                {
                    var now = DateTime.UtcNow.ConvertToTimeZone("UTC", "Eastern Standard Time");
                    var endsAtLocal = entity.ENDSAT.HasValue
                                        ? entity.ENDSAT.Value.ConvertToTimeZone("UTC", "Eastern Standard Time")
                                        : (DateTime?)null;

                    if (entity.ENDSAT == null)
                    {
                        // EndsAt is null, show "Hold Indefinitely"
                        response.HoldIndefinitely = true;
                    }
                    else if (endsAtLocal.Value.Date == now.Date && now < endsAtLocal.Value)
                    {
                        // EndsAt is today, show "Hold Till 8PM"
                        response.HoldUntilTime = true;
                    }
                    else if (endsAtLocal.Value.Date < now.Date)
                    {
                        // EndsAt is a previous day, consider it void and remove the entry
                        if (entity != null)
                        {
                            context.EMS_TRANSFER_MANUAL_HOLDS.Remove(entity);
                            context.SaveChanges(); // Save changes to ensure the entry is removed before adding a new one
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while retrieving manual hold entry for CompanyId: {CompanyId}", companyId);
                throw new InvalidOperationException("An error occurred while retrieving the manual hold entry.", ex);
            }

            return response;
        }

        [Trace]
        public int GetActiveExportFileCount(int companyId, int connectorId)
        {
            int activeCount = context.Database.SqlQuery<int>("select pkg_ems_connector_interface.F_GET_COUNT_ACTIVE_ITEMS(:connectorId, :companyId) from dual", connectorId, companyId).FirstOrDefault();
            return activeCount;
        }

        [Trace]
        public List<FilterConfigurationDefinition> GetCompanyFileFiltersForExport(int companyId, int connectorId)
        {
            var result = new SaveResult();
            List<FilterConfigurationDefinition> fileFilters = new List<FilterConfigurationDefinition>();
            try
            {
                var p1 = new OracleParameter("in_connectorid", connectorId);
                var p2 = new OracleParameter("in_companyid", companyId);
                var p3 = new OracleParameter("out_fileSet", OracleDbType.RefCursor);
                p3.Direction = ParameterDirection.Output;

                var parameters = new object[] { p1, p2, p3 };
                var fileIds = context.Database.SqlQuery<decimal>(
                                "BEGIN pkg_ems_connector_interface.sp_get_export_now_fileids(" +
                                "in_connectorid => :in_connectorid, " +
                                "in_companyid => :in_companyid, " +
                                "out_fileIds => :out_fileSet); " +
                                "END;", parameters).ToList();

                var entities =
                    (from ncf in context.EMS_CONNECTOR_COMPANY_FILES
                     join nc in context.EMS_CONNECTOR_COMPANY on ncf.COMPANYID equals nc.COMPANYID
                     join nft in context.EMS_CONNECTOR_FILE_TYPES on nc.CONNECTORID equals nft.CONNECTORID
                     join nf in context.EMS_CONNECTOR_FILES on nft.CONNECTORFILETYPEID equals nf.CONNECTORFILETYPEID
                     join ndt in context.EMS_CONNECTOR_FILE_DATATYPES on nft.CONNECTORFILEDATATYPEID equals ndt.CONNECTORFILEDATATYPEID
                     where ncf.CONNECTORFILEID == nf.CONNECTORFILEID && fileIds.Contains(ncf.CONNECTORCOMPANYFILEID)
                     select new
                     {
                         ncf.CONNECTORCOMPANYFILEID,
                         ncf.FILENAME,
                         ndt.DISPLAYNAME,
                         ncf.TRANSFERPARMS
                     }).ToList();

                entities.ForEach(x =>
                {
                    FilterConfigurationDefinition filter = x.TRANSFERPARMS != null
                        ? ConvertFilterConfigurationToObj(x.TRANSFERPARMS)
                        : new FilterConfigurationDefinition();

                    filter.ConnectorCompanyFileId = x.CONNECTORCOMPANYFILEID.ToInt();
                    filter.FileName = x.FILENAME;
                    filter.FileTypeName = x.DISPLAYNAME;

                    fileFilters.Add(filter);
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to process export");
                result.AddError("Exception getting company file filter information for export request.");
            }

            return fileFilters;
        }

        [Trace]
        public ISaveResult CancelPendingTransfers(int companyId)
        {
            throw new NotImplementedException();
        }

        [Trace]
        public ISaveResult DeleteFilterConfiguration(int companyId, int connectorId, NameValueCollection filterRemovalCollection)
        {
            var result = new SaveResult();
            if (filterRemovalCollection.Count == 0)
            {
                return result;
            }
            try
            {
                var entities = context.EMS_CONNECTOR_COMPANY_FILES.
                    Where(x => x.COMPANYID == companyId && x.EMS_CONNECTOR_FILE.NAME.Contains("BAML ESPP Enrollment")).ToList();
                var filterIds = filterRemovalCollection.AllKeys.SelectMany(filterRemovalCollection.GetValues, (k, v) => v);

                foreach (var entity in entities)
                {
                    if (filterIds.FirstOrDefault(x => x == entity.CONNECTORCOMPANYFILEID.ToString()) != null)
                    {
                        var scheduleEntity =
                            context.EMS_SCHEDULES.FirstOrDefault(x => x.SCHEDULEID == entity.SCHEDULEID);
                        context.EMS_CONNECTOR_COMPANY_FILES.Remove(entity);
                        // Remove associated schedule 
                        if (scheduleEntity != null)
                        {
                            context.EMS_SCHEDULES.Remove(scheduleEntity);
                        }
                    }
                }

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating file filters");
                result.AddError("Error updating file filters");
            }

            return result;
        }

        [Trace]
        public ISaveResult CreateUpdateFilterConfiguration(int companyId, int userId, ConnectorCompanyProfile connector, FilterConfigurationDefinition filterConfiguration)
        {
            var result = new SaveResult();
            try
            {
                if (filterConfiguration.StartDateTime == null)
                {
                    result.AddError("Error updating file filters. Missing start date & time.");
                    return result;
                }

                DateTime startDateTime = DateTime.ParseExact(filterConfiguration.StartDateTime, "MMM dd yyyy HH:mm", CultureInfo.InvariantCulture);
                DateTime? newLookBackBaseline = null;
                var fileName = filterConfiguration.FileName;

                if (filterConfiguration.LookBackDateTime != null)
                {
                    newLookBackBaseline = DateTime.ParseExact(filterConfiguration.LookBackDateTime, "MMM dd yyyy HH:mm", CultureInfo.InvariantCulture);
                }

                // Update Allocation file to unapproved
                var allocFile =
                    context.EMS_CONNECTOR_COMPANY_FILES
                        .FirstOrDefault(x => x.EMS_CONNECTOR_FILE.NAME.Contains("BAML ESPP Allocation")
                                             && x.COMPANYID == companyId);
                if (allocFile != null)
                {
                    allocFile.APPROVEFLAG = "N";
                }

                if (filterConfiguration.ConnectorCompanyFileId != null)
                {
                    // Update Filters
                    var updateFilter = context.EMS_CONNECTOR_COMPANY_FILES.FirstOrDefault(x =>
                        x.COMPANYID == companyId && x.CONNECTORCOMPANYFILEID == filterConfiguration.ConnectorCompanyFileId);
                    if (updateFilter != null)
                    {
                        SetDefaultFilterConfiguration(filterConfiguration.Type, updateFilter, filterConfiguration.FileName);
                        updateFilter.TRANSFERPARMS = ConvertFilterConfigurationToString(filterConfiguration);
                        updateFilter.LASTMODUSERID = userId;
                        updateFilter.LASTMODDATETIME = DateTime.Now;
                        updateFilter.LASTRUNDATETIME = newLookBackBaseline;

                        //update schedule
                        var updateSchedule = context.EMS_SCHEDULES.FirstOrDefault(x => x.SCHEDULEID == updateFilter.SCHEDULEID);

                        if (updateSchedule != null)
                        {
                            var updatedFilterConfig = ConvertFilterConfigurationToObj(updateFilter.TRANSFERPARMS);

                            // Set schedule code, sub code, and repeat value
                            SetScheduleCodes(filterConfiguration, updateSchedule);

                            updateSchedule.STARTDATETIME = startDateTime;

                            if (!string.IsNullOrEmpty(connector.ExportScheduleStart) && !string.IsNullOrEmpty(connector.ExportScheduleEnd))
                            {
                                updateSchedule.ENDDATETIME = startDateTime.Date + DateTime.ParseExact(connector.ExportScheduleEnd, "M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).TimeOfDay;
                            }
                            else
                            {
                                var exportSchedule = GetBrokerExportSchedule(connector.ConnectorId);
                                if (exportSchedule != null)
                                {
                                    updateSchedule.ENDDATETIME = startDateTime.Date + exportSchedule.ENDDATETIME?.TimeOfDay;
                                }
                                else
                                {
                                    result.AddError("Error updating file filter. There is no export schedule configured for the connector nor the connector company.");
                                    return result;
                                }
                            }

                            updateSchedule.DESCRIPTION = updatedFilterConfig.FileID;
                        }
                    }
                }
                else
                {
                    //create a new schedule
                    var newSchedule = context.EMS_SCHEDULES.Create();
                    newSchedule.COMPANYID = companyId;
                    newSchedule.SCHEDULEID = context.Database.SqlQuery<decimal>("SELECT SEQ_EMS_SCHEDULE.NEXTVAL FROM DUAL").FirstOrDefault();
                    newSchedule.SCHEDULENAME = newSchedule.SCHEDULEID.ToString();

                    // Set schedule code, sub code, and repeat value
                    SetScheduleCodes(filterConfiguration, newSchedule);

                    newSchedule.STARTDATETIME = startDateTime;
                    if (!string.IsNullOrEmpty(connector.ExportScheduleStart) && !string.IsNullOrEmpty(connector.ExportScheduleEnd))
                    {
                        // Adds company level export window 
                        newSchedule.ENDDATETIME = startDateTime.Date + DateTime.ParseExact(connector.ExportScheduleEnd, "M/d/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).TimeOfDay;
                    }
                    else
                    {
                        // Add broker level export window if no company level exists 
                        var exportSchedule = GetBrokerExportSchedule(connector.ConnectorId);
                        if (exportSchedule != null)
                        {
                            newSchedule.ENDDATETIME = startDateTime.Date + exportSchedule.ENDDATETIME?.TimeOfDay;
                        }
                        else
                        {
                            result.AddError("Error creating file filter. There is no export schedule configured for the connector nor the connector company.");
                            return result;
                        }
                    }
                    newSchedule.YTDSUPPCOMPLOOKBACKDAYS = null;
                    newSchedule.DESCRIPTION = filterConfiguration.FileID;
                    newSchedule.EXCLUDEHOLIDAYSFLAG = "N";
                    context.EMS_SCHEDULES.Add(newSchedule);

                    // Create new filter
                    var newFilter = context.EMS_CONNECTOR_COMPANY_FILES.Create();
                    SetDefaultFilterConfiguration(filterConfiguration.Type, newFilter, filterConfiguration.FileName);
                    newFilter.CONNECTORCOMPANYFILEID = context.Database.SqlQuery<decimal>("SELECT SEQ_CONNECTOR_COMPANY_FILE.NEXTVAL FROM DUAL").FirstOrDefault();
                    newFilter.COMPANYID = companyId;
                    newFilter.SCHEDULEID = newSchedule.SCHEDULEID;
                    newFilter.APPROVEFLAG = "Y";
                    newFilter.FILTERSTOREDPROCEDURE = context.EMS_CONNECTOR_FILES.Where(x => x.CONNECTORFILEID == newFilter.CONNECTORFILEID)
                        .Select(x => x.FILTERSTOREDPROCEDURE).FirstOrDefault();
                    newFilter.LASTMODDATETIME = DateTime.Now;
                    newFilter.LASTMODUSERID = userId;
                    newFilter.LASTRUNDATETIME = newLookBackBaseline;
                    newFilter.ENABLED = "Y";
                    newFilter.INCLUDED = "N"; // Should default to 'N' so no files get sent automatically to the client
                    newFilter.TRANSFERPARMS = ConvertFilterConfigurationToString(filterConfiguration);
                    context.EMS_CONNECTOR_COMPANY_FILES.Add(newFilter);
                }

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating file filters");
                result.AddError("Error updating file filters");
            }

            return result;
        }

        [Trace]
        public List<FilterConfigurationDefinition> GetFilterConfigurations(int companyId, ConnectorCompanyProfile connector)
        {
            List<FilterConfigurationDefinition> filterList = new List<FilterConfigurationDefinition>();
            string exportStart = null;
            string exportEnd = null;

            var entities =
                context.EMS_CONNECTOR_COMPANY_FILES
                    .Where(x => x.EMS_CONNECTOR_FILE.NAME.Contains("BAML ESPP Enrollment") && x.COMPANYID == companyId && x.TRANSFERPARMS != null)
                    .Select(x => new { x.TRANSFERPARMS, x.CONNECTORCOMPANYFILEID, x.FILENAME, x.SCHEDULEID, x.LASTRUNDATETIME }).ToList();
            foreach (var entity in entities)
            {
                var filterConfigObj = ConvertFilterConfigurationToObj(entity.TRANSFERPARMS);
                var scheduleEntity = context.EMS_SCHEDULES.FirstOrDefault(x => x.SCHEDULEID == entity.SCHEDULEID);
                if (filterConfigObj != null)
                {
                    filterConfigObj.ConnectorCompanyFileId = entity.CONNECTORCOMPANYFILEID.ToInt();
                    filterConfigObj.FileName = entity.FILENAME;
                    if (scheduleEntity != null)
                    {
                        filterConfigObj.StartDateTime = scheduleEntity.STARTDATETIME.ToString();
                    }
                }
                else
                {
                    filterConfigObj = new FilterConfigurationDefinition
                    {
                        ConnectorCompanyFileId = entity.CONNECTORCOMPANYFILEID.ToInt(),
                        FileName = entity.FILENAME
                    };
                }
                filterConfigObj.LookBackDateTime = entity.LASTRUNDATETIME?.ToString();
                filterList.Add(filterConfigObj);
            }

            var standardDefaultFilter = ESPPFilterType.Standard.GetDescription();
            var defaultConfig = context.EMS_CONNECTOR_FILES.Where(x => x.NAME == standardDefaultFilter)
                .Select(x => x.TRANSFERPARMS).FirstOrDefault();
            if (defaultConfig != null)
            {
                var filterConfigObj = ConvertFilterConfigurationToObj(defaultConfig);
                if (filterConfigObj != null)
                {
                    filterConfigObj.ConnectorCompanyFileId = null;
                    filterConfigObj.FileName = null;
                    filterList.Add(new FilterConfigurationDefinition() { DefaultFilter = filterConfigObj });
                }
            }

            // Sets up the start time restriction for file exports, looks to company level first and if none found then goes to broker level to get start and end time window. 
            if (!string.IsNullOrEmpty(connector.ExportScheduleStart) && !string.IsNullOrEmpty(connector.ExportScheduleEnd))
            {
                exportStart = connector.ExportScheduleStart;
                exportEnd = connector.ExportScheduleEnd;
            }
            else
            {
                var exportSchedule = GetBrokerExportSchedule(connector.ConnectorId);
                exportStart = exportSchedule?.STARTDATETIME.ToString();
                exportEnd = exportSchedule?.ENDDATETIME.ToString();
            }

            // Sets companies list of allowed site Id's 
            var p1 = new OracleParameter("inconnectorid", connector.ConnectorId);
            var p2 = new OracleParameter("incompanyid", companyId);
            var parameters = new object[] { p1, p2 };
            List<string> siteList = new List<string>();

            var sql = @"select distinct p.value
                          from ems_connector_eqholder_prop p
                         inner join ems_connector_key k
                            on p.connectorkeyid = k.connectorkeyid
                         inner join ems_connector_keyname n
                            on k.connectorkeynameid = n.connectorkeynameid
                         inner join ems_equityholder e
                            on p.equityholderid = e.equityholderid
                         inner join bs__ems_company c
                            on e.companyid = c.companyid
                         where k.connectorid = :inconnectorid
                            and n.keyname = 'PAYROLL SITE ID'
                            and c.companyid = :incompanyid";
            try
            {
                siteList = context.Database.SqlQuery<string>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error getting site id's: ");
            }

            if (!string.IsNullOrEmpty(exportStart) && !string.IsNullOrEmpty(exportEnd))
            {
                var filterConfigObj = new FilterConfigurationDefinition();
                filterConfigObj.ConnectorCompanyFileId = null;
                filterConfigObj.FileName = null;
                filterConfigObj.FileStartRange = exportStart;
                filterConfigObj.FileEndRange = exportEnd;
                filterConfigObj.AllowedSiteIds = siteList;
                filterList.Add(new FilterConfigurationDefinition() { DefaultConfiguration = filterConfigObj });
            }

            return filterList;
        }

        [Trace]
        public Connector GetConnectorById(int connectorId)
        {
            throw new NotImplementedException();
        }

        [Trace]
        private EMS_SCHEDULE GetBrokerExportSchedule(int connectorId)
        {
            EMS_SCHEDULE exportSchedule = null;
            var entity = context.EMS_CONNECTORS.FirstOrDefault(x => x.CONNECTORID == connectorId);
            if (entity != null)
            {
                exportSchedule = context.EMS_SCHEDULES.Where(x => x.SCHEDULEID == entity.EXPORTSCHEDULEID).FirstOrDefault();
            }
            return exportSchedule;
        }

        [Trace]
        private void UpdateDataFilter(int companyId, int userId, ConnectorDataFilter filter)
        {
            var entity = context.EMS_COMPANY_FILE_FILTERS.FirstOrDefault(x => x.COMPANYID == companyId && x.COMPANYFILEFILTERID == filter.Id);
            if (entity == null)
            {
                entity = new EMS_COMPANY_FILE_FILTER();
                entity.COMPANYFILEFILTERID = context.Database.SqlQuery<decimal>("SELECT SEQ_COMPANY_FILE_FILTER.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
                entity.COMPANYID = companyId;
                context.EMS_COMPANY_FILE_FILTERS.Add(entity);
            }

            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.FILTERNAME = filter.Name;
            entity.FILTERTYPE = filter.FilterType == ConnectorFilterType.Exclude ? "X" : "I";
            entity.FILTERCATEGORY = ConnectorEnumTranslator.TranslateConnectorFilterCategory(filter.FilterCategory);
            entity.ACTIVEFLAG = filter.IsEnabled ? "Y" : "N";
            entity.GRANTDATESTART = filter.StartDate;
            entity.GRANTDATEEND = filter.EndDate;

            var parsedValues = "\"" + string.Join("\",\"", filter.SelectedValues) + "\"";

            switch (filter.FilterCategory)
            {
                case ConnectorFilterCategory.ParticipantBranch:
                    entity.BRANCHES = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantCompensationSource:
                    entity.COMPENSATIONSOURCES = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantDepartment:
                    entity.DEPARTMENTS = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantSection:
                    entity.SECTIONS = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantSecurityHolderCategory:
                    entity.SECURITYHOLDERCATEGORIES = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantSubsidiary:
                    entity.SUBSIDIARIES = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode1:
                    entity.USERCODE1 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode2:
                    entity.USERCODE2 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode3:
                    entity.USERCODE3 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode4:
                    entity.USERCODE4 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode5:
                    entity.USERCODE5 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode6:
                    entity.USERCODE6 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode7:
                    entity.USERCODE7 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode8:
                    entity.USERCODE8 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode9:
                    entity.USERCODE9 = parsedValues;
                    break;
                case ConnectorFilterCategory.ParticipantUserCode10:
                    entity.USERCODE10 = parsedValues;
                    break;
                case ConnectorFilterCategory.GrantAwardType:
                    entity.AWARDTYPES = parsedValues;
                    break;
                case ConnectorFilterCategory.GrantAwardLabel:
                    entity.AWARDLABELS = parsedValues;
                    break;
                case ConnectorFilterCategory.StockOptionPlan:
                    entity.PLANS = parsedValues;
                    break;
                case ConnectorFilterCategory.GrantStatus:
                    entity.GRANTSTATUSES = parsedValues;
                    break;
                case ConnectorFilterCategory.GrantField1:
                    entity.GRANTFIELD1 = parsedValues;
                    break;
            }
        }

        [Trace]
        private List<ConnectorDataFilter> GetConnectorDataFilters(int companyId)
        {
            var entities = context.EMS_COMPANY_FILE_FILTERS.Where(x => x.COMPANYID == companyId).ToList();

            var filters = new List<ConnectorDataFilter>();
            foreach (var entity in entities)
            {
                var filter = new ConnectorDataFilter();
                filter.Id = entity.COMPANYFILEFILTERID.ToInt();
                filter.FilterType = ConnectorEnumTranslator.TranslateConnectorFilterType(entity.FILTERTYPE);
                filter.FilterCategory = ConnectorEnumTranslator.TranslateConnectorFilterCategory(entity.FILTERCATEGORY);
                filter.Name = entity.FILTERNAME;
                filter.IsEnabled = entity.ACTIVEFLAG == "Y";
                filter.StartDate = entity.GRANTDATESTART;
                filter.EndDate = entity.GRANTDATEEND;
                switch (filter.FilterCategory)
                {
                    case ConnectorFilterCategory.GrantAwardType:
                        filter.SelectedValues = ParseFilterValues(entity.AWARDTYPES);
                        break;
                    case ConnectorFilterCategory.GrantAwardLabel:
                        filter.SelectedValues = ParseFilterValues(entity.AWARDLABELS);
                        break;
                    case ConnectorFilterCategory.ParticipantBranch:
                        filter.SelectedValues = ParseFilterValues(entity.BRANCHES);
                        break;
                    case ConnectorFilterCategory.ParticipantCompensationSource:
                        filter.SelectedValues = ParseFilterValues(entity.COMPENSATIONSOURCES);
                        break;
                    case ConnectorFilterCategory.ParticipantDepartment:
                        filter.SelectedValues = ParseFilterValues(entity.DEPARTMENTS);
                        break;
                    case ConnectorFilterCategory.ParticipantSection:
                        filter.SelectedValues = ParseFilterValues(entity.SECTIONS);
                        break;
                    case ConnectorFilterCategory.ParticipantSecurityHolderCategory:
                        filter.SelectedValues = ParseFilterValues(entity.SECURITYHOLDERCATEGORIES);
                        break;
                    case ConnectorFilterCategory.ParticipantSubsidiary:
                        filter.SelectedValues = ParseFilterValues(entity.SUBSIDIARIES);
                        break;
                    case ConnectorFilterCategory.StockOptionPlan:
                        filter.SelectedValues = ParseFilterValues(entity.PLANS);
                        break;

                    case ConnectorFilterCategory.ParticipantUserCode1:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE1);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode2:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE2);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode3:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE3);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode4:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE4);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode5:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE5);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode6:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE6);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode7:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE7);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode8:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE8);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode9:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE9);
                        break;
                    case ConnectorFilterCategory.ParticipantUserCode10:
                        filter.SelectedValues = ParseFilterValues(entity.USERCODE10);
                        break;
                    case ConnectorFilterCategory.GrantStatus:
                        filter.SelectedValues = ParseFilterValues(entity.GRANTSTATUSES);
                        break;
                    case ConnectorFilterCategory.GrantField1:
                        filter.SelectedValues = ParseFilterValues(entity.GRANTFIELD1);
                        break;
                }


                filters.Add(filter);
            }

            return filters;
        }

        [Trace]
        private List<string> ParseFilterValues(string lousyOracleString)
        {
            var tokenString = lousyOracleString.Replace("\",\" ", "¤");
            tokenString = tokenString.Replace("\",\"", "¤");
            tokenString = tokenString.Replace("\", \"", "¤");
            var splitted = tokenString.Split('¤');
            var result = new List<string>();
            foreach (var item in splitted)
            {
                if (item.Length < 1) continue;
                string parseItem = item.Trim();
                if (item.Substring(0, 1) == "\"") parseItem = item.Substring(1);
                if (parseItem.Substring(parseItem.Length - 1, 1) == "\"") parseItem = parseItem.Substring(0, parseItem.Length - 1);
                result.Add(parseItem.Trim());
            }
            return result;
        }

        [Trace]
        private void SetScheduleCodes(FilterConfigurationDefinition filterConfiguration, EMS_SCHEDULE updateSchedule)
        {
            if (filterConfiguration.ScheduleType == "Weekly" || filterConfiguration.ScheduleType == "Bi-weekly")
            {
                updateSchedule.SCHEDULECODE = "Weekly";
                updateSchedule.SCHEDULESUBCODE = filterConfiguration.ScheduleDay;
                updateSchedule.REPEATVALUECODE = filterConfiguration.ScheduleType == "Bi-weekly" ? "2" : null;
            }
            else if (filterConfiguration.ScheduleType == "Monthly" || filterConfiguration.ScheduleType == "Quarterly")
            {
                updateSchedule.SCHEDULECODE = "Monthly";
                if (int.TryParse(filterConfiguration.ScheduleDay, out int day))
                {
                    updateSchedule.SCHEDULESUBCODE = "Day";
                    updateSchedule.REPEATVALUECODE = filterConfiguration.ScheduleType == "Quarterly"
                        ? filterConfiguration.ScheduleDay + ",3"
                        : filterConfiguration.ScheduleDay;
                }
                else
                {
                    var codes = filterConfiguration.ScheduleDay.Split('|');
                    updateSchedule.SCHEDULESUBCODE = codes[0];
                    updateSchedule.REPEATVALUECODE = filterConfiguration.ScheduleType == "Quarterly"
                        ? codes[1] + ",3"
                        : codes[1];
                }
            }
            else if (filterConfiguration.ScheduleType == "Semimonthly")
            {
                updateSchedule.SCHEDULECODE = "Semimonthly";
                // Ensure ScheduleSubCode and REpeatValueCode are clear
                updateSchedule.SCHEDULESUBCODE = string.Empty;
                updateSchedule.REPEATVALUECODE = string.Empty;
                // Semimonthly takes multiple schedule codes and repeat values. Iterate through them and concatenate.
                string[] values = filterConfiguration.ScheduleDay.Split(';');
                foreach (string value in values)
                {
                    if (int.TryParse(value, out int day))
                    {
                        // User selected a day of month
                        updateSchedule.SCHEDULESUBCODE += string.IsNullOrEmpty(updateSchedule.SCHEDULESUBCODE) ? "Day" : ",Day";
                        updateSchedule.REPEATVALUECODE += string.IsNullOrEmpty(updateSchedule.REPEATVALUECODE) ? day.ToString() : $",{day}";
                    }
                    else
                    {
                        // User selected a dynamic value (eg: first monday)
                        string[] codes = value.Split('|');
                        updateSchedule.SCHEDULESUBCODE += string.IsNullOrEmpty(updateSchedule.SCHEDULESUBCODE) ? codes[0] : $",{codes[0]}";
                        updateSchedule.REPEATVALUECODE += string.IsNullOrEmpty(updateSchedule.REPEATVALUECODE) ? codes[1] : $",{codes[1]}";
                    }
                }
            }
            else if (filterConfiguration.ScheduleType == "Prior to Purchase Date")
            {
                updateSchedule.SCHEDULECODE = filterConfiguration.ScheduleType;
                updateSchedule.SCHEDULESUBCODE = "Business Days";
                updateSchedule.REPEATVALUECODE = filterConfiguration.ScheduleDay;
            }
            else
            {
                updateSchedule.SCHEDULECODE = filterConfiguration.ScheduleType;
                updateSchedule.SCHEDULESUBCODE = filterConfiguration.ScheduleDay;
                updateSchedule.REPEATVALUECODE = null;
            }
        }

        [Trace]
        private bool ImportFileCopy(string source, string destination, string file)
        {
            try
            {
                if (!Directory.Exists(destination))
                {
                    Directory.CreateDirectory(destination);
                }

                File.Copy(source, file, true);
                return true;
            }
            catch (SystemException exception)
            {
                Log.Error(exception, "An error occurred during an import file copy operation");
                return false;
            }
        }

        [Trace]
        private FilterConfigurationDefinition ConvertFilterConfigurationToObj(string filterConfigJson)
        {
            var filterConfigObj = JsonConvert.DeserializeObject<FilterConfigurationDefinition>(filterConfigJson ?? "");
            if (filterConfigObj != null)
            {
                string[] schedule = filterConfigObj.Schedule.Split('=');
                string[] siteIds = filterConfigObj.SiteID.ToString().Split('-');
                filterConfigObj.SiteID = siteIds;
                string[] filters = filterConfigObj.Filter.ToString().Split('-');
                filterConfigObj.Filter = filters;
                filterConfigObj.Schedule = null;
                filterConfigObj.ScheduleType = schedule.Length > 0 ? schedule[0] : "";
                filterConfigObj.ScheduleDay = schedule.Length > 1 ? schedule[1] : "";
            }

            return filterConfigObj;
        }

        [Trace]
        private string ConvertFilterConfigurationToString(FilterConfigurationDefinition filterConfig)
        {
            var returnValueFilterConfig = new FilterConfigurationDefinition
            {
                Type = filterConfig.Type,
                SiteID = string.Join("-", JsonConvert.DeserializeObject<string[]>(filterConfig.SiteID.ToString())),
                Filter = string.Join("-", JsonConvert.DeserializeObject<string[]>(filterConfig.Filter.ToString())),
                Schedule = filterConfig.ScheduleType + (filterConfig.ScheduleDay != null
                               ? "=" + filterConfig.ScheduleDay
                               : string.Empty),
                Format = filterConfig.Format,
                HeaderFooter = filterConfig.HeaderFooter,
                HolidayProcessing = filterConfig.HolidayProcessing,
                UseDateRangeLookback = filterConfig.UseDateRangeLookback,
                LookBackDateTime = filterConfig.LookBackDateTime,
                FileID = filterConfig.FileID,
            };
            return JsonConvert.SerializeObject(returnValueFilterConfig).ToString();
        }

        [Trace]
        private void SetDefaultFilterConfiguration(string type, EMS_CONNECTOR_COMPANY_FILE entity, string fileName)
        {
            var esppTranslator = new ESPPEnumTranslator();
            var filterType = esppTranslator.TranslateESPPFilterType(type).GetDescription();
            var connector = context.EMS_CONNECTOR_FILES
                .Where(x => x.NAME == filterType)
                .Select(x => x.CONNECTORFILEID).FirstOrDefault();
            entity.CONNECTORFILEID = connector;
            entity.FILENAME = fileName;

        }

        [Trace]
        private EMS_CONNECTOR_COMPANY GetConnectorCompany(int companyId, ConnectorType connectorType)
        {
            var connectorCompany = new EMS_CONNECTOR_COMPANY();
            connectorCompany = context.EMS_CONNECTOR_COMPANY
                .FirstOrDefault(x => x.COMPANYID == companyId &&
                                     x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE == connectorType.ToString());

            return connectorCompany;
        }

        [Trace]
        private List<EMS_CONNECTOR_COMPANY> GetCompanyConnectors(int companyId, ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType)
        {
            return context.EMS_CONNECTOR_COMPANY
                                      .Where(x => x.COMPANYID == companyId && x.EMS_CONNECTOR.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE == connectorInterfaceType.ToString() &&
                                                           x.EMS_CONNECTOR.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE == connectorType.ToString()).ToList();
        }

        [Trace]
        private ConnectorCompanyProfile GetUDBIProfile(int companyId, ConnectorCompanyProfile profile)
        {
            // Set up UDBI Client 
            int count = context.EMS_AUTOEX_COMPANY_LISTS.Count(x => x.COMPANYID == companyId && x.BROKERID == profile.ConnectorCompanyId);

            var p1 = new OracleParameter("COMPANYID", companyId);
            var p2 = new OracleParameter("BROKERID", profile.ConnectorCompanyId);
            var parameters = new object[] { p1, p2 };

            if (count != 1)
            {
                if (count > 1)
                {
                    // Delete existing records for the UDBI client
                    var deletesql = $@"DELETE FROM EMS_AUTOEX_COMPANY_LIST 
                                       WHERE COMPANYID = :COMPANYID 
                                         AND BROKERID  = :BROKERID ";
                    context.Database.ExecuteSqlCommand(deletesql, parameters);
                }

                // Insert one record 
                var insertsql = $@"INSERT INTO EMS_AUTOEX_COMPANY_LIST
                                   (AUTOEXID, COMPANYID, BROKERID, EXTRACTNAME, FTPREQUESTTYPE, 
                                    DESCRIPTION, SQLCLASSNAME, SQLPROPERTYNAME, MASTERINPUTID, 
                                    FILENAME, APPROVED, SORTORDER)
                                   SELECT SEQ_EMS_AUTOEX_COMPANY_LIST.NEXTVAL, 
                                          :COMPANYID, 
                                          :BROKERID, 
                                          'DBI', 
                                          'X',
                                          'Direct Broker Interface XML Web Service',
                                          'web_data.DBI_Data', ' ', 1, NULL, 'N', 1 
                                     FROM DUAL ";
                context.Database.ExecuteSqlCommand(insertsql, parameters);
            }
            else
            {
                // Update/Reset existing record
                var updatesql = $@"UPDATE EMS_AUTOEX_COMPANY_LIST 
                                      SET APPROVED = CASE WHEN NVL(APPROVALDATE, TRUNC(SYSDATE) - 1) < TRUNC(SYSDATE) THEN 'N' ELSE APPROVED END,
                                          APPROVALDATE = CASE WHEN NVL(APPROVALDATE, TRUNC(SYSDATE) - 1) < TRUNC(SYSDATE) THEN NULL ELSE APPROVALDATE END
                                    WHERE COMPANYID = :COMPANYID
                                      AND BROKERID  = :BROKERID ";
                context.Database.ExecuteSqlCommand(updatesql, parameters);
            }

            // Get UDBI Data
            var UDBIDataSql = $@"SELECT A.AUTOEXID, A.COMPANYID, A.DESCRIPTION, A.MASTERINPUTID,
                                        DECODE(A.APPROVED, 'N', ' ', F_EMS_USER_NAME(A.APPROVALUSERID)) APPROVEDBY, A.APPROVED,
                                        TO_CHAR(APPROVALDATE, 'MM/DD/YYYY') || ' ' || TO_CHAR(APPROVALDATE, 'HH:MI AM') APPROVALDATETIME, 
                                        NVL(TO_CHAR(STARTDATE, 'MM/DD/YYYY'), '') STARTDATE, NVL(TO_CHAR(ENDDATE, 'MM/DD/YYYY'), '') ENDDATE, 
                                        NVL(TO_CHAR(L.LASTRUNDATE, 'HH:MI AM MM/DD/YYYY'), ' ') LASTRUN, TOBROKERROUTINGCODE
                                   FROM EMS_AUTOEX_COMPANY_LIST A, BS__EMS_COMPANY B, 
                                        (SELECT AUTOEXID, COMPANYID, MAX(REQUESTDATE)LASTRUNDATE
                                           FROM EMS_AUTOEXSVC
                                          WHERE COMPANYID = :companyId
                                          GROUP BY AUTOEXID, COMPANYID) L
                                  WHERE A.COMPANYID = :companyId
                                    AND A.BROKERID = :brokerId
                                    AND A.FTPREQUESTTYPE = 'X'
                                    AND B.COMPANYID = A.BROKERID
                                    AND L.AUTOEXID(+) = A.AUTOEXID
                                    AND L.COMPANYID(+) = A.COMPANYID
                                  ORDER BY SORTORDER ";

            var UDBIDataTable = new DataTable("UDBI Data");
            using (var cmd = new OracleCommand(UDBIDataSql, context.Database.Connection as OracleConnection))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("companyId", OracleDbType.Decimal).Value = companyId;
                cmd.Parameters.Add("brokerId", OracleDbType.Decimal).Value = profile.ConnectorCompanyId;
                new OracleDataAdapter(cmd).Fill(UDBIDataTable);
            }

            if (UDBIDataTable.Rows != null && UDBIDataTable.Rows.Count > 0)
            {
                DataRow row = UDBIDataTable.Rows[0];
                profile.UDBIDescription = row.Field<string>("DESCRIPTION");
                profile.ReleaseStartDate = row.Field<string>("STARTDATE");
                profile.ReleaseEndDate = row.Field<string>("ENDDATE");
                profile.FileDestination = row.Field<string>("TOBROKERROUTINGCODE");
                profile.ApprovalDateTime = row.Field<string>("APPROVALDATETIME");
                profile.ApprovedBy = row.Field<string>("APPROVEDBY");
                profile.ApprovedFlag = row.Field<string>("APPROVED");
                profile.LastRunDate = row.Field<string>("LASTRUN");
            }

            return profile;
        }

        [Trace]
        private int UpdateUDBIApproval(int companyId, int userId, ConnectorCompanyProfile profile)
        {
            int result = -1;

            var p1 = new OracleParameter("APPROVED", profile.ApprovedFlag);
            var p2 = new OracleParameter("FILEDESTINATION", profile.FileDestination);
            var p3 = new OracleParameter("APPROVALDATE", DBNull.Value);
            var p4 = new OracleParameter("APPROVALUSERID", DBNull.Value);
            var p5 = new OracleParameter("STARTDATE", DBNull.Value);
            var p6 = new OracleParameter("ENDDATE", DBNull.Value);
            var p7 = new OracleParameter("LASTMODUSERID", userId);
            var p8 = new OracleParameter("COMPANYID", companyId);
            var p9 = new OracleParameter("BROKERID", profile.ConnectorCompanyId);

            if (profile.ApprovedFlag == "Y")
            {
                p3 = new OracleParameter("APPROVALDATE", DateTime.Now);
                p4 = new OracleParameter("APPROVALUSERID", userId);
                p5 = new OracleParameter("STARTDATE", Convert.ToDateTime(profile.ReleaseStartDate));
                p6 = new OracleParameter("ENDDATE", Convert.ToDateTime(profile.ReleaseEndDate));
            }

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p9 };
            var updsql = $@"UPDATE EMS_AUTOEX_COMPANY_LIST 
                               SET APPROVED = :APPROVED,
                                   TOBROKERROUTINGCODE = :FILEDESTINATION,
                                   APPROVALDATE = :APPROVALDATE,
                                   APPROVALUSERID = :APPROVALUSERID,
                                   STARTDATE = :STARTDATE,
                                   ENDDATE = :ENDDATE,
                                   LASTMODUSERID = :LASTMODUSERID,
                                   LASTMODDATETIME = SYSDATE
                             WHERE COMPANYID = :COMPANYID
                              AND BROKERID = :BROKERID";

            result = context.Database.ExecuteSqlCommand(updsql, parameters);
            if (result > 0)
            {
                var clientID = context.Database.SqlQuery<string>("SELECT CLIENTCOMPANYID FROM BS__EMS_COMPANY WHERE COMPANYID =:COMPANYID ", companyId).FirstOrDefault();

                p1 = new OracleParameter("pEasiClientID", clientID);
                p2 = new OracleParameter("pApprovalStatus", ((profile.ApprovedFlag == "Y") ? "Approved" : "Unapproved"));
                parameters = new object[] { p1, p2 };

                context.Database.ExecuteSqlCommand("BEGIN UDBI_UTILITIES_PKG.SetUDBIApproval(pEasiClientID => :pEasiClientID, pApprovalStatus => :pApprovalStatus); END;", parameters);

            }
            return result;
        }

        [Trace]
        private int GetInProgressQueueCount(int companyId, int connectorId)
        {
            int queueCount = 0;

            queueCount = context.EMS_TRANSFER_QUEUE.Count(x => x.EMS_CONNECTOR_COMPANY_FILE.COMPANYID == companyId &&
                                                               x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.CONNECTORID == connectorId &&
                                                               !x.EMS_TRANSFER_QUEUE_STATE.QUEUESTATECODE.Equals("Completed", StringComparison.InvariantCultureIgnoreCase) &&
                                                               !x.EMS_TRANSFER_QUEUE_STATE.QUEUESTATECODE.Equals("Failed", StringComparison.InvariantCultureIgnoreCase) &&
                                                               x.QUEUETIMESTAMP == DateTime.Now);
            return queueCount;
        }

        [Trace]
        private List<TransferJobError> GetConnectorValidationErrors(int transferId)
        {
            var entities =
                context.EMS_CONNECTOR_VALIDATION_ERRORS.Where(x => x.TRANSFERQUEUEID == transferId)
                                                       .Select(x => new
                                                       {
                                                           x.KEYNAME,
                                                           x.KEYVALUE,
                                                           x.MESSAGE,
                                                           x.SEVERITY
                                                       }).ToList();

            var errList = new List<TransferJobError>();
            foreach (var entity in entities)
            {
                var err = new TransferJobError();
                err.Field = entity.KEYNAME;
                err.ErrorType = entity.SEVERITY;
                err.ErrorKey = entity.KEYVALUE;
                err.Message = entity.MESSAGE;
                errList.Add(err);
            }
            return errList;
        }

        private EMS_SCHEDULE GetExportSchedule(int companyId, int connectorId)
        {
            var exportSchedule =
                (from s in context.EMS_SCHEDULES
                 join c in context.EMS_CONNECTOR_COMPANY on s.SCHEDULEID equals c.EXPORTSCHEDULEID
                 join nft in context.EMS_CONNECTOR_FILE_TYPES on c.CONNECTORID equals nft.CONNECTORID
                 join nf in context.EMS_CONNECTOR_FILES on nft.CONNECTORFILETYPEID equals nf.CONNECTORFILETYPEID
                 join ncf in context.EMS_CONNECTOR_COMPANY_FILES on new { CONNECTORFILEID = nf.CONNECTORFILEID, CompanyId = c.COMPANYID } equals new { CONNECTORFILEID = ncf.CONNECTORFILEID, CompanyId = ncf.COMPANYID }
                 where c.COMPANYID.Equals(companyId) && c.CONNECTORID.Equals(connectorId) &&
                     c.ENABLED.ToUpper().Equals("Y") && nf.ENABLED.ToUpper().Equals("Y") &&
                     ncf.ENABLED.ToUpper().Equals("Y") && nf.TRANSFERTYPECODE.ToUpper().Equals("P") &&
                     ncf.APPROVEFLAG.ToUpper().Equals("Y") && ncf.INCLUDED.ToUpper().Equals("Y") &&
                    !context.EMS_TRANSFER_QUEUE.Any(q => q.QUEUETIMESTAMP >= DateTime.Now &&
                        (q.MANUALLYQUEUED == null || !q.MANUALLYQUEUED.ToUpper().Equals("Y")) &&
                        q.CONNECTORCOMPANYFILEID.Equals(ncf.CONNECTORCOMPANYFILEID))
                 select s).FirstOrDefault();

            return exportSchedule;
        }

        private DateTime? GetNextScheduleTime(decimal scheduleId, DateTime currDate, string startEndFlag)
        {
            var result = context.EMS_SCHEDULES.Where(x => x.SCHEDULEID == scheduleId)
                            .Select(x => OracleFunctions.F_EMS_GET_NEXT_SCHEDULE_TIME(scheduleId, currDate, startEndFlag))
                            .FirstOrDefault();

            return result;
        }

        private IQueryable<EMS_TRANSFER_QUEUE> QueryTransferQueue(
            int companyId,
            ConnectorType connectorType,
            ConnectorInterfaceType connectorInterfaceType,
            int roleId,
            IEnumerable<string> esppPlanAdminFileDataTypes = null,
            bool esppFile = false)
        {
            IQueryable<EMS_TRANSFER_QUEUE> transfers = new List<EMS_TRANSFER_QUEUE>().AsQueryable();
            var companyConnectors = GetCompanyConnectors(companyId, connectorType, connectorInterfaceType);
            if (esppPlanAdminFileDataTypes is null)
            {
                esppPlanAdminFileDataTypes = new[]
                {
                    "HRPCDemog",
                    "HRPCDemogYTDComp",
                    "HRPCDemogYTDTxWthg",
                    "HRPCDemogYTDTxWthgComp",
                    "HRPCESPPEligibility",
                    "HRPCESPPPayroll",
                    "HRPCESPPContrib"
                };
            }

            if (companyConnectors.Any())
            {
                var connectorIdsList = companyConnectors.Select(cc => cc.CONNECTORID).ToList();
                var fileDataTypes = roleId == 0 ? Array.Empty<string>() : esppPlanAdminFileDataTypes.ToArray();

                transfers = context.EMS_TRANSFER_QUEUE.Where(x => x.EMS_CONNECTOR_COMPANY_FILE.COMPANYID == companyId &&
                                    connectorIdsList.Contains(x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR.CONNECTORID) &&
                                    x.QUEUETIMESTAMP.HasValue &&
                                    (esppFile == true || x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.ESPPFILE == "N"))
                            .Where(x => roleId == 0
                                        || (roleId == (int)EM.BusinessLogic.Enums.RoleEnum.Stock_Option_Admin
                                        || !fileDataTypes.Any()
                                        || (roleId == (int)EM.BusinessLogic.Enums.RoleEnum.ESPP_Plan_Admin
                                        && (fileDataTypes.Contains(x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR_FILE_DATATYPE.CODE)
                                            || esppFile == true && x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.ESPPFILE == "Y"))));
            }

            return transfers;
        }

        [Trace]
        public string GetConnectorCompanies(ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType)
        {
            var entities =
                (from c in context.BS__EMS_COMPANIES
                 join nc in context.EMS_CONNECTOR_COMPANY on c.COMPANYID equals nc.COMPANYID
                 join n in context.EMS_CONNECTORS on nc.CONNECTORID equals n.CONNECTORID
                 where n.CONNECTORTYPEID == (Int32)connectorType && n.CONNECTORINTERFACETYPEID == (Int32)connectorInterfaceType
                 select new
                 {
                     c.COMPANYID,
                     c.COMPANYNAME
                 })
                .OrderBy(x => x.COMPANYNAME)
                .ToList();

            return entities.ToJsonString();
        }

        [Trace]
        public List<ESPPTransferFile> GetConnectorCompanyTransferFiles(ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int? companyId, DateTime? fromDate, DateTime? toDate)
        {
            var transferFiles = new List<ESPPTransferFile>();

            companyId = companyId ?? 0;
            fromDate = fromDate ?? DateTime.Now.Date;
            toDate = toDate ?? DateTime.Now.AddDays(1).Date;

            var entities =
                (from
                     tq in context.EMS_TRANSFER_QUEUE
                 join ncf in context.EMS_CONNECTOR_COMPANY_FILES on tq.CONNECTORCOMPANYFILEID equals ncf.CONNECTORCOMPANYFILEID
                 join nf in context.EMS_CONNECTOR_FILES on ncf.CONNECTORFILEID equals nf.CONNECTORFILEID
                 join nft in context.EMS_CONNECTOR_FILE_TYPES on nf.CONNECTORFILETYPEID equals nft.CONNECTORFILETYPEID
                 join n in context.EMS_CONNECTORS on nft.CONNECTORID equals n.CONNECTORID
                 join c1 in context.BS__EMS_COMPANIES on ncf.COMPANYID equals c1.COMPANYID
                 join c2 in context.BS__EMS_COMPANIES on n.COMPANYID equals c2.COMPANYID
                 join tqs in context.EMS_TRANSFER_QUEUE_STATE on tq.QUEUESTATEID equals tqs.QUEUESTATEID
                 where
                     (ncf.COMPANYID == companyId || companyId == 0) &&
                     n.CONNECTORTYPEID == (int)connectorType && n.CONNECTORINTERFACETYPEID == (int)connectorInterfaceType &&
                     tq.QUEUETIMESTAMP >= fromDate && tq.QUEUETIMESTAMP <= toDate
                 orderby c1.COMPANYNAME, nf.DISPLAYNAME, tq.QUEUETIMESTAMP
                 select new
                 {
                     n.CONNECTORID,
                     PROVIDERNAME = c2.COMPANYNAME,
                     c1.COMPANYNAME,
                     c1.COMPANYID,
                     ncf.CONNECTORCOMPANYFILEID,
                     nf.DISPLAYNAME,
                     nf.TRANSFERTYPECODE,
                     ncf.FILENAME,
                     ncf.TRANSFERPARMS,
                     tqs.QUEUESTATECODE,
                     tq.RETRYCOUNT,
                     tq.DESTINATIONCODE,
                     tq.MANUALLYQUEUED,
                     nf.MAXRETRYCOUNT,
                     tq.QUEUETIMESTAMP,
                     tq.ASOFDATE
                 }).ToList();

            entities.ForEach(x =>
            {
                FilterConfigurationDefinition filter = x.TRANSFERPARMS != null
                    ? ConvertFilterConfigurationToObj(x.TRANSFERPARMS)
                    : new FilterConfigurationDefinition();
                var fileName = filter?.FileID ?? x.DISPLAYNAME;
                var fileTemplate = x.FILENAME;
                var transferType = x.TRANSFERTYPECODE == "G"
                    ? "Import"
                    : x.TRANSFERTYPECODE == "P"
                        ? "Export"
                        : "Partial Bundle";
                var manuallyQueued = x.MANUALLYQUEUED == "Y";
                var destination = x.DESTINATIONCODE == "K" ? "Broker" : "Issuer";  // K = Broker, E = Issuer

                var fileInfo = new ESPPTransferFile
                {
                    ConnectorId = x.CONNECTORID,
                    ProviderName = x.PROVIDERNAME,
                    CompanyName = x.COMPANYNAME,
                    CompanyId = x.COMPANYID,
                    FileId = x.CONNECTORCOMPANYFILEID,
                    FileName = fileName,
                    FileNameTemplate = fileTemplate,
                    TransferType = transferType,
                    ManuallyQueued = manuallyQueued,
                    TransferStatus = x.QUEUESTATECODE,
                    Destination = destination,
                    RetryCount = x.RETRYCOUNT,
                    MaxRetryCount = x.MAXRETRYCOUNT,
                    TransferTime = x.QUEUETIMESTAMP,
                    AsOfDate = x.ASOFDATE
                };

                transferFiles.Add(fileInfo);
            });
            return transferFiles;
        }

        [Trace]
        public List<ESPPTransferStatusEvent> GetConnectorCompanyTransferStatus(ConnectorType connectorType, ConnectorInterfaceType connectorInterfaceType, int? companyId, int? fileId, DateTime? fromDate, DateTime? toDate)
        {
            var transferStatuses = new List<ESPPTransferStatusEvent>();

            companyId = companyId ?? 0;
            fileId = fileId ?? 0;
            fromDate = fromDate ?? DateTime.Now.Date;
            toDate = toDate ?? DateTime.Now.AddDays(1).Date;

            var entities =
                (from
                     tq in context.EMS_TRANSFER_QUEUE
                 join evl in context.EMS_TRANSFER_EVENT_LOGS on tq.TRANSFERQUEUEID equals evl.TRANSFERQUEUEID
                 join et in context.EMS_EVENT_TYPES on evl.EVENTTYPEID equals et.EVENTTYPEID
                 join es in context.EMS_EVENT_STATUS on evl.EVENTSTATUSID equals es.EVENTSTATUSID
                 join ncf in context.EMS_CONNECTOR_COMPANY_FILES on tq.CONNECTORCOMPANYFILEID equals ncf.CONNECTORCOMPANYFILEID
                 join nf in context.EMS_CONNECTOR_FILES on ncf.CONNECTORFILEID equals nf.CONNECTORFILEID
                 join nft in context.EMS_CONNECTOR_FILE_TYPES on nf.CONNECTORFILETYPEID equals nft.CONNECTORFILETYPEID
                 join n in context.EMS_CONNECTORS on nft.CONNECTORID equals n.CONNECTORID
                 join c1 in context.BS__EMS_COMPANIES on ncf.COMPANYID equals c1.COMPANYID
                 join c2 in context.BS__EMS_COMPANIES on n.COMPANYID equals c2.COMPANYID
                 where
                     (ncf.COMPANYID == companyId || companyId == 0) &&
                     (ncf.CONNECTORCOMPANYFILEID == fileId || fileId == 0) &&
                     n.CONNECTORTYPEID == (int)connectorType && n.CONNECTORINTERFACETYPEID == (int)connectorInterfaceType &&
                     evl.TIMESTAMP >= fromDate && evl.TIMESTAMP <= toDate
                 orderby c1.COMPANYNAME, nf.DISPLAYNAME, evl.TRANSFEREVENTLOGID
                 select new
                 {
                     n.CONNECTORID,
                     PROVIDERNAME = c2.COMPANYNAME,
                     c1.COMPANYNAME,
                     c1.COMPANYID,
                     ncf.CONNECTORCOMPANYFILEID,
                     nf.DISPLAYNAME,
                     nf.TRANSFERTYPECODE,
                     ncf.TRANSFERPARMS,
                     evl.TRANSFEREVENTLOGID,
                     et.EVENTNAME,
                     EVENTSTATUS = es.DESCRIPTION,
                     evl.RETRYCOUNT,
                     nf.MAXRETRYCOUNT,
                     evl.TIMESTAMP,
                     evl.DETAILS
                 }).ToList();

            entities.ForEach(x =>
            {
                FilterConfigurationDefinition filter = x.TRANSFERPARMS != null
                    ? ConvertFilterConfigurationToObj(x.TRANSFERPARMS)
                    : new FilterConfigurationDefinition();
                var fileName = filter?.FileID ?? x.DISPLAYNAME;
                var transferType = x.TRANSFERTYPECODE == "G"
                    ? "Import"
                    : x.TRANSFERTYPECODE == "P"
                        ? "Export"
                        : "Partial Bundle";

                var transferStatus = new ESPPTransferStatusEvent
                {
                    ConnectorId = x.CONNECTORID,
                    ProviderName = x.PROVIDERNAME,
                    CompanyName = x.COMPANYNAME,
                    CompanyId = x.COMPANYID,
                    FileId = x.CONNECTORCOMPANYFILEID,
                    FileName = fileName,
                    //TransferType = transferType,
                    TransferEventLogId = x.TRANSFEREVENTLOGID,
                    EventName = x.EVENTNAME,
                    EventStatus = x.EVENTSTATUS,
                    RetryCount = x.RETRYCOUNT,
                    MaxRetryCount = x.MAXRETRYCOUNT,
                    EventTime = x.TIMESTAMP,
                    EventMessage = x.DETAILS
                };

                transferStatuses.Add(transferStatus);
            });
            return transferStatuses;
        }

        [Trace]
        public Document DownloadFile(int companyId, int transferQueueId)
        {
            //get ftp information
            var ftpInfo = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                ClientCompanyId = x.CLIENTCOMPANYID,
                FtpPassword = x.FTPPASSWORD
            }).FirstOrDefault();

            // UNC Path
            var deploymentInfo =
            context.EMS_APP_DEPLOYMENTS.Where(x => x.KEYNAME.ToLower() == "secureftppath").Select(x => new
            {
                KeyValue = x.KEYVALUE
            }).FirstOrDefault();

            var transferName = (from tq in context.EMS_TRANSFER_QUEUE
                                join ccf in context.EMS_CONNECTOR_COMPANY_FILES on tq.CONNECTORCOMPANYFILEID equals ccf.CONNECTORCOMPANYFILEID
                                join cf in context.EMS_CONNECTOR_FILES on ccf.CONNECTORFILEID equals cf.CONNECTORFILEID
                                where tq.TRANSFERQUEUEID == transferQueueId
                                select cf.NAME).FirstOrDefault();
            if (string.IsNullOrEmpty(transferName)) return null;
            var directory = $"{deploymentInfo?.KeyValue}\\{ftpInfo?.ClientCompanyId}\\RejectedImportRecords\\{transferName}\\";
            var textFileName = $"Rejected_{transferName}_" + transferQueueId + ".txt";
            var excelFileName = textFileName.Replace(".txt", ".xlsx");
            if (File.Exists(Path.Combine(directory, textFileName)))
                return GetDocumentData(textFileName, directory);
            else if (File.Exists(Path.Combine(directory, excelFileName)))
                return GetDocumentData(excelFileName, directory);
            else
                return null;
        }

        public async Task<List<ConnectorCompanyFile>> GetConnectorCompanyFiles(int companyId, int connectorId, string connectorCompanyCode, CancellationToken cancellationToken = default)
        {
            var connectorCompanyFiles = new List<ConnectorCompanyFile>();
            try
            {
                var predicate = PredicateBuilder.True<EMS_CONNECTOR_COMPANY_FILE>();
                predicate = predicate.And(x => x.COMPANYID == companyId);
                predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId);
                // For now return only ESPP Purchase export as per requirements
                predicate = predicate.And(x => x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR_FILE_DATATYPE.CODE.ToLower() == connectorCompanyCode.ToLower().Trim());

                var entities = context.EMS_CONNECTOR_COMPANY_FILES.AsExpandable().Where(predicate);

                var connectorCompanayFiles = await entities.Select(x => new
                {
                    x.CONNECTORCOMPANYFILEID,
                    x.FILENAME,
                    x.EMS_CONNECTOR_FILE.NAME,
                    x.INCLUDED,
                    x.TRANSFERPARMS,
                    x.INCLUDEDINMANUAL,
                    x.EMS_CONNECTOR_FILE.TRANSFERTYPECODE
                }).ToListAsync(cancellationToken);

                connectorCompanayFiles.ForEach(ncf =>
                {
                    FilterConfigurationDefinition filter = ncf.TRANSFERPARMS != null
                        ? ConvertFilterConfigurationToObj(ncf.TRANSFERPARMS)
                        : new FilterConfigurationDefinition();

                    var ncfObject = new ConnectorCompanyFile();

                    ncfObject.ConnectorCompanyFileId = ncf.CONNECTORCOMPANYFILEID.ToInt();
                    ncfObject.FileName = ncf.NAME;
                    if (filter != null)
                    {
                        if (filter.FileID != null)
                        {
                            ncfObject.FileName = filter.FileID;
                        }

                    }
                    ncfObject.Included = ncf.INCLUDED == "Y";
                    ncfObject.IncludedInManual = ncf.INCLUDEDINMANUAL == "Y";
                    ncfObject.TransferType = ncf.TRANSFERTYPECODE;
                    connectorCompanyFiles.Add(ncfObject);
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get connector company files");
            }

            return connectorCompanyFiles;
        }

        public async Task<bool> IsScheduledEsppPurchaseExportToBrokerAlreadyExist(int companyId, int connectorId, DateTime scheduleDate, CancellationToken cancellationToken = default)
        {
            // 1. Get the difference between the server's timezone and the Eastern timezone
            var easternTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            var serverTimeZone = TimeZoneInfo.Local;
            var easternTime = TimeZoneInfo.ConvertTime(scheduleDate, easternTimeZone);
            var serverTime = TimeZoneInfo.ConvertTime(scheduleDate, serverTimeZone);
            var timeDifference = serverTime - easternTime;

            // 2. Select datetime range in EST between current day 00:00 AM EST until next day 00:00 AM EST
            var easternDayStart = new DateTime(easternTime.Year, easternTime.Month, easternTime.Day, 0, 0, 0, DateTimeKind.Unspecified);
            var easternDayEnd = easternDayStart.AddDays(1);

            // 3. Make adjustment based on the time difference
            var adjustedServerDayStart = easternDayStart + timeDifference;
            var adjustedServerDayEnd = easternDayEnd + timeDifference;

            // 4. Compare x.QUEUETIMESTAMP which is in local timezone with adjusted time range
            return await context.EMS_TRANSFER_QUEUE.Where(x => x.EMS_CONNECTOR_COMPANY_FILE.COMPANYID == companyId &&
                                                               x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId &&
                                                               x.EMS_CONNECTOR_COMPANY_FILE.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.EMS_CONNECTOR_FILE_DATATYPE.CODE == "ESPPPurchase" &&
                                                               x.DESTINATIONCODE != "E" &&
                                                               x.QUEUETIMESTAMP != null &&
                                                               x.QUEUETIMESTAMP >= adjustedServerDayStart &&
                                                               x.QUEUETIMESTAMP < adjustedServerDayEnd &&
                                                               x.QUEUESTATEID != 10).AnyAsync(cancellationToken);
        }

        public async Task<ISaveResult> ScheduleEsppPurchaseExport(int connectorCompanyFileId, int connectorId, int companyId, ExportType exportCode, int userId, DateTime asOfDate, DateTime purchaseDate, string ticker, CancellationToken cancellationToken = default)
        {
            var dest = ConnectorEnumTranslator.TranslateExportType(exportCode);
            var result = new SaveResult();

            try
            {
                var p1 = new OracleParameter("in_connectorcompanyfileid", connectorCompanyFileId);
                var p2 = new OracleParameter("in_connectorid", connectorId);
                var p3 = new OracleParameter("in_companyid", companyId);
                var p4 = new OracleParameter("in_destinationcode", dest);
                var p5 = new OracleParameter("in_userid", userId);
                var p6 = new OracleParameter("in_asofdate", asOfDate);
                var p7 = new OracleParameter("in_purchasedate", purchaseDate);
                var p8 = new OracleParameter("in_ticker", ticker);
                var p10 = new OracleParameter("out_runid", OracleDbType.Int32);
                p10.Direction = ParameterDirection.Output;
                var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8, p10 };

                await context.Database.ExecuteSqlCommandAsync(
                    "BEGIN pkg_ems_connector_interface.sp_schedule_espp_purchase_export(" +
                    "in_connectorcompanyfileid => :in_connectorcompanyfileid, " +
                    "in_connectorid => :in_connectorid, " +
                    "in_companyid => :in_companyid, " +
                    "in_destinationcode => :in_destinationcode, " +
                    "in_userid => :in_userid, " +
                    "in_asofdate => :in_asofdate, " +
                    "in_purchasedate => :in_purchasedate, " +
                    "in_ticker => :in_ticker, " +
                    "out_runid => :out_runid); " +
                    "END;", cancellationToken, parameters);
                if (p10.Value != null)
                {
                    result.CreatedIds.Add(p10.Value.ToInt());
                    if (result.CreatedIds.First() == 0) result.AddError("Import/Export Operations Currently Pending");
                }
                result.RecordsChanged++;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to schedule export");
                result.AddError("Error submitting schedule export");
            }

            return result;
        }

        public void UpdateQueuedEsppPurchaseRecordsToPendingState()
        {
            var sql = @"
                DECLARE
                  l_connectorid     ems_connector.connectorid%type;
                BEGIN
                    IF (F_DBA_GET_EMENVIRONMENT != 'BAML') THEN
                        --Select ConnectorId for NextGen
                        select con.connectorid into l_connectorid
                            from ems_connector con
                        inner join bs__ems_company com
                            on con.companyid = com.companyid
                        inner join EMS_CONNECTOR_TYPE contype
                            on contype.connectortypeid = con.connectortypeid
                        inner join EMS_CONNECTOR_INTERFACE_TYPE conint
                            on con.connectorinterfacetypeid = conint.connectorinterfacetypeid
                        where upper(com.CLIENTCOMPANYID) = 'NEXTGEN111111'
                            and con.connectortypeid = 1
                            and conint.Connectorinterfacetypecode = 'BDBI';

	                    UPDATE EMS_TRANSFER_QUEUE
	                    SET QUEUESTATEID = 3
	                    WHERE EMS_TRANSFER_QUEUE.TRANSFERQUEUEID IN (
		                    SELECT etq.TRANSFERQUEUEID FROM EMS_TRANSFER_QUEUE etq
		                    LEFT JOIN EMS_CONNECTOR_COMPANY_FILE eccf ON eccf.CONNECTORCOMPANYFILEID = etq.CONNECTORCOMPANYFILEID
		                    LEFT JOIN EMS_CONNECTOR_FILE ecf ON ecf.CONNECTORFILEID = eccf.CONNECTORFILEID
		                    LEFT JOIN EMS_CONNECTOR_FILE_TYPE ecft ON ecft.CONNECTORFILETYPEID = ecf.CONNECTORFILETYPEID
		                    LEFT JOIN EMS_CONNECTOR_FILE_DATATYPE ecfd ON ecfd.CONNECTORFILEDATATYPEID = ecft.CONNECTORFILEDATATYPEID
		                    LEFT JOIN EMS_CONNECTOR ec ON ec.CONNECTORID = ecft.CONNECTORID
		                    WHERE ecfd.CODE = 'ESPPPurchase' AND ecf.TRANSFERTYPECODE = 'P' AND etq.QUEUESTATEID = 1 AND ec.CONNECTORID = l_connectorid
	                    );

                        COMMIT;
                    END IF;
                END;
            ";

            context.Database.ExecuteSqlCommand(sql);
        }

        public Task<bool> IsConnectorCompanyFileIdExist(int companyId, int connectorId, int connectorCompanyFileId)
        {
            return context.EMS_CONNECTOR_COMPANY_FILES.Where(x => x.COMPANYID == companyId && x.CONNECTORCOMPANYFILEID == connectorCompanyFileId && x.EMS_CONNECTOR_FILE.EMS_CONNECTOR_FILE_TYPE.CONNECTORID == connectorId).AnyAsync();
        }

        private Document GetDocumentData(string fileName, string directory)
        {
            var document = new Document
            {
                FileName = fileName
            };

            using (var input = new MemoryStream(File.ReadAllBytes(Path.Combine(directory, fileName))))
            {
                using (var ms = new MemoryStream())
                {
                    input.CopyTo(ms);
                    document.DocumentData = ms.ToArray();
                }
            }
            return document;
        }
    }
}