using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Brokers;
using EM.BusinessLogic.ESPPProvider;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Connectors;
using EM.Entities.Helpers;
using EM.Entities.Results;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPProviderRepository : SessionInfoRepository, IESPPProviderRepository
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public ESPPProviderRepository(IOracleContext databaseContext) : base(databaseContext) { }

        [Transaction]
        public List<ESPPProvider> GetProviderList()
        {
            var providers =
                (from n in context.EMS_CONNECTORS
                 join c in context.BS__EMS_COMPANIES on n.COMPANYID equals c.COMPANYID
                 join t in context.EMS_CONNECTOR_TYPES on n.CONNECTORTYPEID equals t.CONNECTORTYPEID
                 join i in context.EMS_CONNECTOR_INTERFACE_TYPES on n.CONNECTORINTERFACETYPEID equals i.CONNECTORINTERFACETYPEID
                 join r in context.EMS_CONNECTOR_RELATIONSHIPS on n.CONNECTORRELATIONSHIPID equals r.CONNECTORRELATIONSHIPID
                 where t.CONNECTORTYPECODE.ToLower() == "broker" && i.CONNECTORINTERFACETYPECODE.ToLower() == "boomi"
                 select new ESPPProvider
                 {
                     ConnectorId = n.CONNECTORID,
                     CompanyId = c.COMPANYID,
                     CompanyName = c.COMPANYNAME,
                     Relationship = r.CONNECTORRELATIONSHIPCODE
                 }).ToList();

            foreach (var p in providers)
            {
                p.ImportSchedule = CreateSchedule(
                    (from s in context.EMS_SCHEDULES
                     join n in context.EMS_CONNECTORS on s.SCHEDULEID equals n.IMPORTSCHEDULEID
                     where n.CONNECTORID == p.ConnectorId
                     select s).FirstOrDefault());

                p.ExportSchedule = CreateSchedule(
                    (from s in context.EMS_SCHEDULES
                     join n in context.EMS_CONNECTORS on s.SCHEDULEID equals n.EXPORTSCHEDULEID
                     where n.CONNECTORID == p.ConnectorId
                     select s).FirstOrDefault());
            }

            return providers;
        }

        [Transaction]
        public ISaveResult SaveConfiguration(ESPPProvider provider)
        {
            if (provider == null || provider.ConnectorId <= 0 || provider.CompanyId <= 0)
            {
                throw new ArgumentException("Provider is null or missing company id or connector id");
            }

            if (string.IsNullOrEmpty(provider.Relationship) ||
                provider.ImportSchedule == null || provider.ExportSchedule == null ||
                string.IsNullOrEmpty(provider.ImportSchedule.ScheduleSubCode) || string.IsNullOrEmpty(provider.ExportSchedule.ScheduleSubCode))
            {
                throw new ArgumentException("Configuration is missing connector relationship, import/export schedule times, or import/export schedule sub codes");
            }

            EMS_SCHEDULE importEmsSchedule = GetScheduleForUpdate(provider.ImportSchedule, provider.CompanyId);
            if (importEmsSchedule.SCHEDULEID == 0)
            {
                context.EMS_SCHEDULES.Add(importEmsSchedule);
            }

            EMS_SCHEDULE exportEmsSchedule = GetScheduleForUpdate(provider.ExportSchedule, provider.CompanyId);
            if (exportEmsSchedule.SCHEDULEID == 0)
            {
                context.EMS_SCHEDULES.Add(exportEmsSchedule);
            }

            EMS_CONNECTOR connector = GetConnectorForUpdate(provider, importEmsSchedule, exportEmsSchedule);
            connector.IMPORTSCHEDULEID = importEmsSchedule.SCHEDULEID;
            connector.EXPORTSCHEDULEID = exportEmsSchedule.SCHEDULEID;

            // Update company schedules under connector as necessary
            UpdateCompanySchedules(provider, importEmsSchedule, exportEmsSchedule);

            // Update company file schedules under connector as necessary
            UpdateCompanyFileSchedules(provider, importEmsSchedule, exportEmsSchedule);

            var result = new SaveResult();
            try
            {
                // Update schedules for ESPP provider
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception e)
            {
                Log.Error("Unable to save configuration for ESPP provider.", e);
                result.AddError($"Unable to save configuration for ESPP provider. {e.GetBaseException().Message}");
            }
            return result;
        }

        [Trace]
        private void UpdateCompanySchedules(ESPPProvider provider, EMS_SCHEDULE import, EMS_SCHEDULE export)
        {
            // Update import schedule times as necessary
            var companyImportSchedules =
                (from nc in context.EMS_CONNECTOR_COMPANY
                    join n in context.EMS_CONNECTORS on nc.CONNECTORID equals n.CONNECTORID
                    join s in context.EMS_SCHEDULES on nc.IMPORTSCHEDULEID equals s.SCHEDULEID
                    where nc.CONNECTORID == provider.ConnectorId && nc.IMPORTSCHEDULEID != n.IMPORTSCHEDULEID
                 select s).Distinct().ToList();

            foreach (var s in companyImportSchedules)
            {
                UpdateTime(s, import);
            }

            // Update export schedule times as necessary
            var companyExportSchedules =
                (from nc in context.EMS_CONNECTOR_COMPANY
                    join n in context.EMS_CONNECTORS on nc.CONNECTORID equals n.CONNECTORID
                    join s in context.EMS_SCHEDULES on nc.EXPORTSCHEDULEID equals s.SCHEDULEID
                    where nc.CONNECTORID == provider.ConnectorId && nc.EXPORTSCHEDULEID != n.EXPORTSCHEDULEID
                 select s).Distinct().ToList();

            foreach (var s in companyExportSchedules)
            {
                UpdateTime(s, export);
            }
        }

        [Trace]
        private void UpdateCompanyFileSchedules(ESPPProvider provider, EMS_SCHEDULE import, EMS_SCHEDULE export)
        {
            // Update import file schedule times as necessary
            var importFileSchedules =
                (from
                    ncf in context.EMS_CONNECTOR_COMPANY_FILES
                    join nf in context.EMS_CONNECTOR_FILES on ncf.CONNECTORFILEID equals nf.CONNECTORFILEID
                    join nft in context.EMS_CONNECTOR_FILE_TYPES on nf.CONNECTORFILETYPEID equals nft.CONNECTORFILETYPEID
                    join n in context.EMS_CONNECTORS on nft.CONNECTORID equals n.CONNECTORID
                    join nc in context.EMS_CONNECTOR_COMPANY on ncf.COMPANYID equals nc.COMPANYID
                    join s in context.EMS_SCHEDULES on ncf.SCHEDULEID equals s.SCHEDULEID
                 where nf.TRANSFERTYPECODE == "G" && n.CONNECTORID == provider.ConnectorId && ncf.SCHEDULEID != nc.IMPORTSCHEDULEID
                 select s).Distinct().ToList();

            foreach (var s in importFileSchedules)
            {
                UpdateTime(s, import);
            }

            // Update export file schedule times as necessary
            var exportFileSchedules =
                (from
                    ncf in context.EMS_CONNECTOR_COMPANY_FILES
                    join nf in context.EMS_CONNECTOR_FILES on ncf.CONNECTORFILEID equals nf.CONNECTORFILEID
                    join nft in context.EMS_CONNECTOR_FILE_TYPES on nf.CONNECTORFILETYPEID equals nft.CONNECTORFILETYPEID
                    join n in context.EMS_CONNECTORS on nft.CONNECTORID equals n.CONNECTORID
                    join nc in context.EMS_CONNECTOR_COMPANY on ncf.COMPANYID equals nc.COMPANYID
                    join s in context.EMS_SCHEDULES on ncf.SCHEDULEID equals s.SCHEDULEID
                 where nf.TRANSFERTYPECODE == "P" && n.CONNECTORID == provider.ConnectorId && ncf.SCHEDULEID != nc.EXPORTSCHEDULEID
                 select s).Distinct().ToList();

            foreach (var s in exportFileSchedules)
            {
                UpdateTime(s, export);
            }
        }

        [Trace]
        private void UpdateTime(EMS_SCHEDULE target, EMS_SCHEDULE source)
        {
            if (target.STARTDATETIME.TimeOfDay < source.STARTDATETIME.TimeOfDay)
            {
                target.STARTDATETIME = target.STARTDATETIME.Date.Add(source.STARTDATETIME.TimeOfDay); // Just set the time portion
            }

            if (source.ENDDATETIME != null)
            {
                if (target.ENDDATETIME == null)
                {
                    target.ENDDATETIME = source.ENDDATETIME;
                }
                else if (target.ENDDATETIME.Value.TimeOfDay > source.ENDDATETIME.Value.TimeOfDay)
                {
                    target.ENDDATETIME = target.ENDDATETIME.Value.Date.Add(source.ENDDATETIME.Value.TimeOfDay); // Just set the time portion
                }
            }
        }

        [Trace]
        private Schedule CreateSchedule(EMS_SCHEDULE s)
        {
            return new Schedule
            {
                Id = s.SCHEDULEID.ToInt(),
                ScheduleName = s.SCHEDULENAME,
                Description = s.DESCRIPTION,
                CompanyId = s.COMPANYID.ToInt(),
                ScheduleCode = s.SCHEDULECODE,
                ScheduleSubCode = s.SCHEDULESUBCODE,
                RepeatValueCode = s.REPEATVALUECODE,
                StartTime = s.STARTDATETIME.ToString("HH:mm"),
                EndTime = s.ENDDATETIME?.ToString("HH:mm") ?? string.Empty,
                LookBackDays = s.YTDSUPPCOMPLOOKBACKDAYS.ToInt(),
                ExcludeHolidays = s.EXCLUDEHOLIDAYSFLAG.Equals("Y", StringComparison.OrdinalIgnoreCase)
            };
        }

        [Trace]
        private EMS_SCHEDULE CreateEmsSchedule(Schedule s, decimal companyId)
        {
            var emsSchedule = context.EMS_SCHEDULES.Create();

            emsSchedule.COMPANYID = companyId;
            emsSchedule.SCHEDULEID = context.Database.SqlQuery<decimal>("select SEQ_EMS_SCHEDULE.nextval from dual").FirstOrDefault();
            emsSchedule.SCHEDULENAME = s.ScheduleName;
            emsSchedule.SCHEDULECODE = s.ScheduleCode;
            emsSchedule.SCHEDULESUBCODE = s.ScheduleSubCode;
            emsSchedule.REPEATVALUECODE = s.RepeatValueCode;
            emsSchedule.STARTDATETIME = ConvertTime(s.StartTime);
            emsSchedule.ENDDATETIME = ConvertTime(s.EndTime);
            emsSchedule.YTDSUPPCOMPLOOKBACKDAYS = s.LookBackDays;
            emsSchedule.DESCRIPTION = s.Description;
            emsSchedule.EXCLUDEHOLIDAYSFLAG = s.ExcludeHolidays ? "Y" : "N";

            return emsSchedule;
        }

        [Trace]
        private EMS_SCHEDULE GetScheduleForUpdate(Schedule s, decimal companyId)
        {
            EMS_SCHEDULE emsSchedule = null;
            if (s.Id > 0)
            {
                // Get from database if it already exists
                emsSchedule = context.EMS_SCHEDULES.FirstOrDefault(x => x.SCHEDULEID == s.Id);
                if (emsSchedule != null)
                {
                    emsSchedule.SCHEDULESUBCODE = s.ScheduleSubCode;
                    emsSchedule.STARTDATETIME = ConvertTime(s.StartTime);
                    emsSchedule.ENDDATETIME = ConvertTime(s.EndTime);
                }
            }

            if (emsSchedule == null)
            {
                // Create it if it does not
                emsSchedule = CreateEmsSchedule(s, companyId);
            }

            return emsSchedule;
        }

        [Trace]
        private EMS_CONNECTOR GetConnectorForUpdate(ESPPProvider provider, EMS_SCHEDULE importSchedule, EMS_SCHEDULE exportSchedule)
        {
            // Get connector and relationship from database. It must already exist.
            var emsConnector = context.EMS_CONNECTORS.FirstOrDefault(x => x.CONNECTORID == provider.ConnectorId);
            var relationship = context.EMS_CONNECTOR_RELATIONSHIPS.FirstOrDefault(x => x.CONNECTORRELATIONSHIPCODE == provider.Relationship);

            if (emsConnector == null || relationship == null)
            {
                throw new KeyNotFoundException($"Connector ({provider.ConnectorId}) or Relationship ({provider.Relationship}) not found in database");
            }

            emsConnector.EMS_CONNECTOR_RELATIONSHIP = relationship;
            return emsConnector;
        }

        [Trace]
        private DateTime ConvertTime(string time)
        {
            // Expects time as "HH:mm" on 24 hour clock
            return $"01/01/1990 {time ?? "00:00"}:00".ToDateTime();
        }
    }
}
