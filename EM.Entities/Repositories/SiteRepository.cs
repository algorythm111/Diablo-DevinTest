using EM.BusinessLogic.Companies.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Home.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Menus;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Entities.Companies;
using EM.Entities.Helpers;
using EM.Entities.Home;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class SiteRepository : SessionInfoRepository, ISiteRepository
    {
        private readonly IUserRepository _userRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<SiteRepository>();

        private ILogger _logger;

        private ILogger Logger
        {
            get
            {
                if (_logger == null)
                {
                    _logger = Serilog.Log.Logger.ForContext<SiteRepository>();
                }
                return _logger;
            }
        }

        public SiteRepository(
            IOracleContext databaseContext,
            IUserRepository userRepository,
            IFeatureRepository featureRepository,
            ISchemaPropertiesRepository schemaPropertiesRepository)
            : base(databaseContext)
        {
            _userRepository = userRepository;
            _featureRepository = featureRepository;
            _schemaPropertiesRepository = schemaPropertiesRepository;
        }

        [Transaction]
        public List<string> GetAccessibleMenus(int roleId, int companyId, int userId)
        {
            var paths = context.EMS_VIEW_ROUTE_SECURITY.Where(x => x.ROLEID == roleId && x.VISIBLE != "N").Select(x => x.ROUTE).ToList();
            var enableAuditUI = context.EMS_COMPANY_EXTENDED.Where(x => x.COMPANYID == companyId).Select(x => x.ENABLEAUDITUI).FirstOrDefault();

            if (enableAuditUI?.ToUpper() == "N")
            {
                var itemToRemove = paths.SingleOrDefault(p => p == "REPORTS.AUDITLOGS");
                paths.Remove(itemToRemove);
            }

            // this path is only for 'United Technologies Corporation' but we don't have a CompanyId field in the DB
            // TODO this company does not exist any more? remove?
            if (companyId != 113271)
            {
                var itemToRemove = paths.SingleOrDefault(p => p == "SETTINGS.ACCOUNTING.RECHARGEDETAILS");
                paths.Remove(itemToRemove);
            }

            if (!_featureRepository.IsMulticurrencyEnabled(companyId))
            {
                var itemToRemove = paths.SingleOrDefault(p => p == "SETTINGS.UTILITIES.FOREIGNEXCHANGERATES");
                paths.Remove(itemToRemove);
            }

            var pleclearanceRequestFeature = _featureRepository.IsFeatureEnabled(FeatureCode.EnablePreClearance, companyId);

            if (!pleclearanceRequestFeature.Enabled)
            {
                paths.RemoveAll(p => p == "ADMINISTRATION.STATUS.PRECLEARANCEREQUESTS"
                                  || p == "ADMINISTRATION.COMMUNICATIONS.PRECLEARANCEATTESTATION");
            }

            var capTableAnalyticsFeature = _featureRepository.IsFeatureEnabled(FeatureCode.EnableCapTableAnalytics, companyId).Enabled
                && _userRepository.IsCapTableAnalyticsEnabled(userId);

            if (!capTableAnalyticsFeature)
            {
                paths.RemoveAll(p => p == "ADMINISTRATION.ANALYTICS" || p == "SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS" || p == "SETTINGS.PLANS.PLANDETAILS.RIGHTS");
            }

            var isOnboardingEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.Onboarding, companyId).Enabled;
            var isLongSharesEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled;
            var isDocumentManagementEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.DocumentManagement, companyId).Enabled;

            if (!isOnboardingEnabled)
            {
                paths.RemoveAll(p => p == "ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.ACTIVATIONNOTIFICATIONS");
            }

            if (!isOnboardingEnabled && !isLongSharesEnabled && !isDocumentManagementEnabled && !pleclearanceRequestFeature.Enabled)
            {
                paths.RemoveAll(
                    p => p == "ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.NOTIFICATIONSTATUS"
                      || p == "ADMINISTRATION.COMMUNICATION.NOTIFICATIONCENTER.AUTOMATEDNOTIFICATIONS");
            }

            return paths.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// get readonly menus for the role
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public List<string> GetReadonlyMenusForRole(int roleId)
        {
            var paths = context.EMS_VIEW_ROUTE_SECURITY
                .Where(x => x.ROLEID == roleId && x.VISIBLE != "N" && x.ISREADONLY == "Y").Select(x => x.ROUTE)
                .ToList();
            return paths;
        }

        [Transaction]
        public List<DashboardMessage> GetDashboardMessages(int roleId)
        {
            var today = DateTime.Now;
            var entities = (from hm in context.EMS_HOMEPAGE_MESSAGES
                            where hm.FIRSTDISPLAYDATE <= today
                            && today <= hm.LASTDISPLAYDATE
                            && hm.ROLEID == roleId
                            && (hm.WIDGET != "LGY" && hm.WIDGET != null)
                            orderby hm.FIRSTDISPLAYDATE ascending
                            select new
                            {
                                Id = hm.HOMEPAGEMSGID,
                                Role = hm.ROLEID,
                                FirstDisplayDate = hm.FIRSTDISPLAYDATE,
                                LastDisplayDate = hm.LASTDISPLAYDATE,
                                MessageTitle = hm.MESSAGETITLE,
                                Message = hm.MESSAGE,
                                Widget = hm.WIDGET
                            }).ToList();
            var dashboardMessages = new List<DashboardMessage>();
            foreach (var item in entities)
            {
                var dm = new DashboardMessage();
                dm.Id = item.Id.ToInt();
                dm.RoleId = item.Role.ToInt();
                dm.FirstDisplayDate = item.FirstDisplayDate;
                dm.LastDisplayDate = item.LastDisplayDate;
                dm.MessageTitle = item.MessageTitle;
                dm.Message = item.Message;
                dm.Widget = item.Widget == null ? WidgetEnum.Amt : WidgetEnumTranslator.Translate(item.Widget);

                dashboardMessages.Add(dm);
            }

            return dashboardMessages;
        }

        [Transaction]
        public ISaveResult SaveDashboardMessage(DashboardMessage messageItem)
        {
            var result = new SaveResult();
            EMS_HOMEPAGE_MESSAGE entity = null;
            if (messageItem.Id > 0)
            {
                entity = context.EMS_HOMEPAGE_MESSAGES.FirstOrDefault(x => x.HOMEPAGEMSGID == messageItem.Id);
            }
            else
            {
                entity = new EMS_HOMEPAGE_MESSAGE();
                var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_HOMEPAGEMSG.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
                entity.HOMEPAGEMSGID = key;
                messageItem.Id = key;
                result.CreatedIds.Add(key);
                context.EMS_HOMEPAGE_MESSAGES.Add(entity);
            }

            if (entity != null)
            {
                entity.FIRSTDISPLAYDATE = messageItem.FirstDisplayDate;
                entity.LASTDISPLAYDATE = messageItem.LastDisplayDate;
                entity.MESSAGE = messageItem.Message;
                entity.MESSAGETITLE = messageItem.MessageTitle;
                entity.ROLEID = messageItem.RoleId;
                entity.WIDGET = WidgetEnumTranslator.Translate(messageItem.Widget);

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error saving dashboard message");
                    result.Errors.Add("Error saving changes.");
                    return result;
                }
            }
            else
            {
                result.Errors.Add("Unable to find item to update ");
                return result;
            }

            return result;
        }

        [Transaction]
        public ISaveResult DeleteDashboardMessage(int messageId)
        {
            var result = new SaveResult();
            var entity = context.EMS_HOMEPAGE_MESSAGES.FirstOrDefault(x => x.HOMEPAGEMSGID == messageId);
            if (entity == null)
            {
                result.Errors.Add("Could not find the notification to delete.");
                return result;
            }

            context.EMS_HOMEPAGE_MESSAGES.Remove(entity);
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting dashboard message");
                result.Errors.Add("Error deleting dashboard message");
            }

            return result;
        }

        [Transaction]
        public List<DashboardMessage> GetAllDashboardMessages()
        {
            var today = DateTime.Now;
            var entities = (from hm in context.EMS_HOMEPAGE_MESSAGES
                            join rl in context.BS__EMS_ROLES on hm.ROLEID equals rl.ROLEID
                            select new
                            {
                                Id = hm.HOMEPAGEMSGID,
                                Role = hm.ROLEID,
                                RoleName = rl.ROLENAME,
                                FirstDisplayDate = hm.FIRSTDISPLAYDATE,
                                LastDisplayDate = hm.LASTDISPLAYDATE,
                                MessageTitle = hm.MESSAGETITLE,
                                Message = hm.MESSAGE,
                                Widget = hm.WIDGET
                            }).ToList();
            var dashboardMessages = new List<DashboardMessage>();
            foreach (var item in entities)
            {
                var dm = new DashboardMessage();
                dm.Id = item.Id.ToInt();
                dm.RoleId = item.Role.ToInt();
                dm.FirstDisplayDate = item.FirstDisplayDate;
                dm.LastDisplayDate = item.LastDisplayDate;
                dm.MessageTitle = item.MessageTitle;
                dm.Message = item.Message;
                dm.RoleName = item.RoleName;
                dm.Widget = item.Widget == null ? WidgetEnum.Amt : WidgetEnumTranslator.Translate(item.Widget);

                dashboardMessages.Add(dm);
            }

            return dashboardMessages;
        }

        [Transaction]
        public List<ESPPUploadStatus> GetESPPUploadStatus(int companyId)
        {
            var entities = context.IMP_RUNLOG.Where(x => x.COMPANYID == companyId && x.FILENAME.ToUpper().Contains("ESPP")).Select(x => new
            {
                x.RUNLOGID,
                x.ENDTIME,
                x.FILENAME,
                x.NOOFERRORS,
                x.ERRORTYPES,
                x.RECORDSREAD,
            }).OrderByDescending(x => x.RUNLOGID);

            var logs = new List<ESPPUploadStatus>();
            foreach (var entity in entities)
            {
                var entry = new ESPPUploadStatus();
                entry.Id = entity.RUNLOGID.ToInt();
                entry.EndTime = entity.ENDTIME;
                entry.FileName = entity.FILENAME;
                entry.RecordsReadFromFile = entity.RECORDSREAD?.ToInt() ?? 0;
                entry.TotalErrors = entity.NOOFERRORS?.ToInt() ?? 0;
                entry.ErrorTypes = string.IsNullOrWhiteSpace(entity.ERRORTYPES) ? "" : entity.ERRORTYPES;
                // errors come from either importer or the process of importing. 
                // The error from importer is not caugth even though there is one and only is indicated in ErrorTypes but TotalErros.
                // Therefore, when there is any error type, there is an error. 
                if (!string.IsNullOrEmpty(entry.ErrorTypes) && entry.TotalErrors == 0)
                {
                    entry.TotalErrors = 1;
                }
                logs.Add(entry);
            }
            return logs;
        }

        [Transaction]
        public List<ESPPMilestone> GetESPPMilestones(int companyId)
        {
            var today = DateTime.Now.Date;
            var enddate = today.AddDays(365);
            var OpBegin = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId && x.OFFERINGBEGINDATE >= today && x.OFFERINGBEGINDATE <= enddate)
                .Select(x => new { x.OFFERINGPERIODID, x.OFFERINGPERIODNUM, x.OFFERINGBEGINDATE, x.RESETDATE }).ToList();
            var dashboardMessages = new List<ESPPMilestone>();
            foreach (var item in OpBegin)
            {
                var dm = new ESPPMilestone();
                dm.Category = "O";
                dm.Name = "Begin date for OP " + item.OFFERINGPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = null;
                dm.MilestoneDate = item.OFFERINGBEGINDATE;
                if (dm.MilestoneDate >= today && item.RESETDATE == null)
                {
                    dashboardMessages.Add(dm);
                }

            }
            var OpEnd = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId && x.OFFERINGENDDATE >= today && x.OFFERINGENDDATE <= enddate)
                .Select(x => new { x.OFFERINGPERIODID, x.OFFERINGPERIODNUM, x.OFFERINGENDDATE, x.RESETDATE }).ToList();
            foreach (var item in OpEnd)
            {
                var dm = new ESPPMilestone();
                dm.Category = "O";
                dm.Name = "End date for OP " + item.OFFERINGPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = null;
                dm.MilestoneDate = item.OFFERINGENDDATE;
                if (dm.MilestoneDate >= today && item.RESETDATE == null)
                {
                    dashboardMessages.Add(dm);
                }
            }
            var PpBegin = context.ESPP_PURCHASE_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.PERIODBEGINDATE >= today && x.PERIODBEGINDATE <= enddate)
            .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.PURCHASEPERIODID, x.PURCHASEPERIODNUM, x.PERIODBEGINDATE, x.RESETDATE }).ToList();
            foreach (var item in PpBegin)
            {
                var dm = new ESPPMilestone();
                dm.Category = "P";
                dm.Name = "Begin date for OP " + item.OFFERINGPERIODNUM + ", PP " + item.PURCHASEPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = (int)item.PURCHASEPERIODID;
                dm.MilestoneDate = item.PERIODBEGINDATE;
                if (dm.MilestoneDate >= today && item.RESETDATE == null)
                {
                    dashboardMessages.Add(dm);
                }
            }
            var PpEnd = context.ESPP_PURCHASE_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.PERIODENDDATE >= today && x.PERIODENDDATE <= enddate)
            .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.PURCHASEPERIODID, x.PURCHASEPERIODNUM, x.PERIODENDDATE, x.RESETDATE }).ToList();
            foreach (var item in PpEnd)
            {
                var dm = new ESPPMilestone();
                dm.Category = "P";
                dm.Name = "End date for OP " + item.OFFERINGPERIODNUM + ", PP " + item.PURCHASEPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = (int)item.PURCHASEPERIODID;
                dm.MilestoneDate = item.PERIODENDDATE;
                if (dm.MilestoneDate >= today && item.RESETDATE == null)
                {
                    dashboardMessages.Add(dm);
                }
            }
            var PpPurchase = context.ESPP_PURCHASE_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.PURCHASEDATE >= today && x.PURCHASEDATE <= enddate)
            .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.PURCHASEPERIODID, x.PURCHASEPERIODNUM, x.PURCHASEDATE, x.RESETDATE }).ToList();
            foreach (var item in PpPurchase)
            {
                var dm = new ESPPMilestone();
                dm.Category = "P";
                dm.Name = "Purchase Date for OP " + item.OFFERINGPERIODNUM + ", PP " + item.PURCHASEPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = (int)item.PURCHASEPERIODID;
                dm.MilestoneDate = item.PURCHASEDATE;
                if (dm.MilestoneDate >= today && item.RESETDATE == null)
                {
                    dashboardMessages.Add(dm);
                }
            }
            var EpBegin = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.ENROLLMENTBEGINDATE >= today && x.ENROLLMENTBEGINDATE <= enddate)
            .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.ENROLLMENTPERIODID, x.ENROLLMENTNUMBER, x.ENROLLMENTBEGINDATE, x.ENROLLMENTENDDATE, x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM }).ToList();
            foreach (var item in EpBegin)
            {
                var dm = new ESPPMilestone();
                dm.Category = "E";
                dm.Name = "Enrollment Period Begin date for OP " + item.OFFERINGPERIODNUM;
                if (item.PURCHASEPERIODNUM != null)
                    dm.Name = dm.Name + ", PP " + item.PURCHASEPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = (int)item.ENROLLMENTPERIODID;
                dm.MilestoneDate = item.ENROLLMENTBEGINDATE;
                if (dm.MilestoneDate >= today)
                {
                    dashboardMessages.Add(dm);
                }
            }
            var EpEnd = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.ENROLLMENTENDDATE >= today && x.ENROLLMENTENDDATE <= enddate)
            .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.ENROLLMENTPERIODID, x.ENROLLMENTNUMBER, x.ENROLLMENTBEGINDATE, x.ENROLLMENTENDDATE, x.ESPP_PURCHASE_PERIOD.PURCHASEPERIODNUM }).ToList();
            foreach (var item in EpEnd)
            {
                var dm = new ESPPMilestone();
                dm.Category = "E";
                dm.Name = "Enrollment Period End date for OP " + item.OFFERINGPERIODNUM;
                if (item.PURCHASEPERIODNUM != null)
                    dm.Name = dm.Name + ", PP " + item.PURCHASEPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = (int)item.ENROLLMENTPERIODID;
                dm.MilestoneDate = item.ENROLLMENTENDDATE;
                if (dm.MilestoneDate >= today)
                {
                    dashboardMessages.Add(dm);
                }
            }

            var PpBeginFmv = context.ESPP_PURCHASE_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.PERIODBEGINDATE <= enddate)
                .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.PURCHASEPERIODID, x.PURCHASEPERIODNUM, x.PERIODBEGINDATE, x.FAIRMARKETVALUEATGRANTDATE, x.RESETDATE }).ToList();
            foreach (var item in PpBeginFmv)
            {
                if (item.FAIRMARKETVALUEATGRANTDATE == 0)
                {
                    var dm = new ESPPMilestone();
                    dm.Category = "P";
                    dm.Name = "Reminder to set PP begin date FMV for OP " + item.OFFERINGPERIODNUM + ", PP " +
                              item.PURCHASEPERIODNUM;
                    dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                    dm.PPEPId = (int)item.PURCHASEPERIODID;
                    dm.MilestoneDate = item.PERIODBEGINDATE;
                    if (dm.MilestoneDate >= today && item.RESETDATE == null)
                    {
                        dashboardMessages.Add(dm);
                    }
                }
            }

            var OpBeginFmv = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId && x.OFFERINGBEGINDATE <= enddate)
                .Select(x => new { x.OFFERINGPERIODID, x.OFFERINGPERIODNUM, x.OFFERINGBEGINDATE, x.FAIRMARKETVALUEATGRANTDATE, x.RESETDATE }).ToList();
            foreach (var item in OpBeginFmv)
            {
                if (item.FAIRMARKETVALUEATGRANTDATE == 0)
                {
                    var dm = new ESPPMilestone();
                    dm.Category = "O";
                    dm.Name = "Reminder to set OP begin date FMV for OP " + item.OFFERINGPERIODNUM;
                    dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                    dm.PPEPId = null;
                    dm.MilestoneDate = item.OFFERINGBEGINDATE;
                    if (dm.MilestoneDate >= today && item.RESETDATE == null)
                    {
                        dashboardMessages.Add(dm);
                    }
                }

            }

            var PpPurchaseFmv = context.ESPP_PURCHASE_PERIODS.Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId && x.PURCHASEDATE >= today && x.PURCHASEDATE <= enddate)
                .Select(x => new { x.OFFERINGPERIODID, x.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM, x.PURCHASEPERIODID, x.PURCHASEPERIODNUM, x.PURCHASEDATE, x.RESETDATE }).ToList();
            foreach (var item in PpPurchaseFmv)
            {
                var dm = new ESPPMilestone();
                dm.Category = "P";
                dm.Name = "Reminder to set purchase date FMV for OP " + item.OFFERINGPERIODNUM + ", PP " +
                            item.PURCHASEPERIODNUM;
                dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                dm.PPEPId = (int)item.PURCHASEPERIODID;
                dm.MilestoneDate = item.PURCHASEDATE;
                if (dm.MilestoneDate >= today && item.RESETDATE == null)
                {
                    dashboardMessages.Add(dm);
                }
            }

            var Ops = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId && x.OFFERINGBEGINDATE <= today && x.OFFERINGBEGINDATE <= enddate && x.ROLLFORWARDON == "E")
                 .Select(x => new { x.OFFERINGPERIODID, x.OFFERINGPERIODNUM, x.OFFERINGBEGINDATE, x.OFFERINGENDDATE, x.ESPPPLANID, x.RESETDATE }).ToList();
            foreach (var item in Ops)
            {
                var nextOP = context.ESPP_OFFERING_PERIODS.Where(x => x.COMPANYID == companyId && x.ESPPPLANID == item.ESPPPLANID && x.OFFERINGBEGINDATE > item.OFFERINGENDDATE).FirstOrDefault();

                if (nextOP is null)
                {
                    var dm = new ESPPMilestone();
                    dm.Category = "O";
                    dm.Name = "Reminder to create OP and enrollment period to roll forward enrollments from OP " + item.OFFERINGPERIODNUM;
                    dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                    dm.PPEPId = null;
                    dm.MilestoneDate = item.OFFERINGENDDATE;
                    if (dm.MilestoneDate >= today && item.RESETDATE == null)
                    {
                        dashboardMessages.Add(dm);
                    }
                }
                else
                {
                    var enrollmentPeriod = context.ESPP_ENROLLMENT_PERIODS.Where(x => x.OFFERINGPERIODID == nextOP.OFFERINGPERIODID).FirstOrDefault();

                    if (enrollmentPeriod is null)
                    {
                        var dm = new ESPPMilestone();
                        dm.Category = "O";
                        dm.Name = "Reminder to create enrollment period in OP " + nextOP.OFFERINGPERIODNUM + " to roll forward enrollments from OP " + item.OFFERINGPERIODNUM;
                        dm.OfferingPeriodId = (int)item.OFFERINGPERIODID;
                        dm.PPEPId = null;
                        dm.MilestoneDate = item.OFFERINGENDDATE;
                        if (dm.MilestoneDate >= today)
                        {
                            dashboardMessages.Add(dm);
                        }
                    }
                }
            }

            return dashboardMessages.OrderBy(x => x.MilestoneDate).ToList();
        }

        [Transaction]
        public byte[] DownloadImage(int imageType)
        {
            var companyId = 0; // Set to 0 since a company is required to fullfill table requirement. 
            var type = WidgetEnumTranslator.Translate((WidgetEnum)imageType);
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) &&
                "BAML".Equals(ConfigurationManager.AppSettings["CompanyName"], StringComparison.InvariantCultureIgnoreCase))
            {
                type = type + "-BAML";
            }
            var image = context.EMS_COMPANY_FILES.Where(f => f.TYPEID == 1 && f.COMPANYID == companyId && type.Equals(f.DESCR)).Join(context.EMS_COMPANY_FILE_DATA, f => f.FILEID, fd => fd.FILEID,
                (f, fd) => new { img = fd.DATA });
            return image.FirstOrDefault()?.img;
        }

        [Transaction]
        public ISaveResult UploadImage(int userId, string fileName, byte[] imageAsByteArray, int imageType)
        {
            var result = new SaveResult();
            var companyId = 0; // Set to 0 since a company is required to fullfill table requirement. 
            var type = WidgetEnumTranslator.Translate((WidgetEnum)imageType);
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) &&
                "BAML".Equals(ConfigurationManager.AppSettings["CompanyName"], StringComparison.InvariantCultureIgnoreCase))
            {
                type = type + "-BAML";
            }

            var file = context.EMS_COMPANY_FILES.FirstOrDefault(x => x.COMPANYID == companyId && x.DESCR.Equals(type));
            if (file == null)
            {
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_COMPANY_FILE.NEXTVAL FROM DUAL");
                file = new EMS_COMPANY_FILE
                {
                    FILEID = key.FirstOrDefault(),
                    COMPANYID = companyId,
                    DESCR = type,
                    CONTENTTYPE = "image"
                };
                context.EMS_COMPANY_FILES.Add(file);
            }

            file.TYPEID = (int)FileType.Image;
            file.FILESIZE = imageAsByteArray.Length;
            file.FILENAME = $"{type}.png";
            file.LASTMODUSERID = userId;
            file.LASTMODDATETIME = DateTime.Now.Date;

            var fileData = context.EMS_COMPANY_FILE_DATA.FirstOrDefault(x => x.COMPANYID == companyId && x.FILEID == file.FILEID);
            if (fileData == null)
            {
                fileData = new EMS_COMPANY_FILE_DATA
                {
                    FILEID = file.FILEID,
                    COMPANYID = companyId
                };
                context.EMS_COMPANY_FILE_DATA.Add(fileData);
            }
            fileData.DATA = imageAsByteArray.Length > 0 ? imageAsByteArray : null;

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to upload image");
                result.AddError("Unable to upload image");
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeleteImage(int userID, int imageType)
        {
            var result = new SaveResult();
            var companyId = 0; // Set to 0 since a company is required to fullfill table requirement. 
            var type = WidgetEnumTranslator.Translate((WidgetEnum)imageType);
            if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["CompanyName"]) &&
                "BAML".Equals(ConfigurationManager.AppSettings["CompanyName"], StringComparison.InvariantCultureIgnoreCase))
            {
                type = type + "-BAML";
            }
            using (var trans = context.Database.BeginTransaction())
            {

                var existing = context.EMS_COMPANY_FILES.FirstOrDefault(x => x.COMPANYID == companyId && x.DESCR == type);
                if (existing != null)
                {
                    var fileId = existing.FILEID;
                    context.EMS_COMPANY_FILES.Remove(existing);
                    var fileData = context.EMS_COMPANY_FILE_DATA.FirstOrDefault(x => x.COMPANYID == companyId && x.FILEID == fileId);
                    if (fileData != null)
                    {
                        context.EMS_COMPANY_FILE_DATA.Remove(fileData);
                    }
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error during image delete operation");
                    result.Errors.Add("Database error during delete operation");
                    trans.Rollback();
                }
            }
            return result;
        }

        [Transaction]
        public List<MenuItem> GetMenuItems(string suid, int companyId)
        {
            // no direct link between BS__EMS_WEB_SITE_SESSIONS and BS__EMS_ROLE_MENU_ITEMS, so we're using old school long form LINQ
            // the below will NOT perform well, but it's a small data set and we don't have much of a choice.
            var menus = from session in context.BS__EMS_WEB_SITE_SESSIONS
                        from menuRoleItems in context.BS__EMS_ROLE_MENU_ITEMS
                        from menuItem in context.BS__EMS_MENU_ITEMS
                        where session.ROLEID == menuRoleItems.ROLEID
                              && session.SUID == suid
                              && menuRoleItems.MENUID > 0
                              && menuRoleItems.VISIBLEFLAG.ToUpper() == "Y"
                              && menuRoleItems.MENUID == menuItem.MENUID
                        select new
                        {
                            menuRoleItems.ITEMLEVEL,
                            menuRoleItems.SORTORDER,
                            menuRoleItems.MENUID,
                            menuRoleItems.UPPERROLEMENUID,
                            menuItem.DESCRIPTION,
                            menuItem.CAPTION,
                            menuItem.URL,
                            menuRoleItems.COMPANYID,
                            menuRoleItems.VISIBLEPRODUCTITEMID,
                        };

            if (companyId != 0)
            {
                // make sure we own a product that has some menus
                var products =
                    context.EASIMGT_COMPANY_PRODUCTS.Where(
                        x =>
                            x.EASIMGT_PRODUCT_ITEM.PRODUCTTYPECODE == "P" &&
                            x.EASIMGT_PRODUCT_ITEM.PRODUCTITEMID == x.PRODUCTITEMID &&
                            x.COMPANYID == companyId).Select(x => x.EASIMGT_PRODUCT_ITEM.PRODUCTITEMID).ToList();

                menus = menus.Where(x => products.Contains(x.VISIBLEPRODUCTITEMID.Value) || x.VISIBLEPRODUCTITEMID == null);
                menus = menus.Where(x => x.COMPANYID == null || x.COMPANYID == companyId);
            }


            var results = menus.ToList();
            IEnumerable<MenuItem> nodes = results.RecursiveJoin(element => element.MENUID,
                element => element.UPPERROLEMENUID,
                (dynamic element, IEnumerable<MenuItem> children) => new MenuItem()
                {
                    Caption = element.CAPTION,
                    SubMenuItems = children,
                    Route = element.URL,
                    Description = element.DESCRIPTION,
                    SortOrder = (int)element.SORTORDER,
                    MenuID = (int)element.MENUID
                });
            var headers = nodes.ToList();


            // account for weirdness where the nesting is off by one level
            var acceptableSingleMenuItems = new List<string>();
            acceptableSingleMenuItems.Add("Company Securities");
            acceptableSingleMenuItems.Add("Reports");
            acceptableSingleMenuItems.Add("Direct User Assignment");
            acceptableSingleMenuItems.Add("Batch Reporting Console");
            acceptableSingleMenuItems.Add("Option Exercise Approval");
            var newHeaders = new List<MenuItem>();
            if (headers.Count == 1 && !acceptableSingleMenuItems.Contains(headers.First().Caption))
            {
                newHeaders.AddRange(headers[0].SubMenuItems);
                headers = newHeaders;
            }

            return headers;
        }

        [Transaction]
        public List<MenuSearchResult> SearchForLinks(string suid, int companyId, string prefixText, int searchLimit)
        {
            // heat up a temp table with a sproc. need to use a raw connection due to Oracle temp table handling.
            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                conn.Open();

                var p1 = new OracleParameter("in_companyid", OracleDbType.Decimal);
                var p2 = new OracleParameter("in_query", OracleDbType.Varchar2);
                p1.Value = companyId;
                p2.Value = prefixText;
                var parameters = new object[] { p1, p2 };
                string cmdtext = "pkg_ems_navigation.sp_get_nav_search_results";
                var cmd = new OracleCommand(cmdtext, conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();

                // need to raw query since oracle temp tables don't have models
                List<MenuSearchResult> results = new List<MenuSearchResult>();
                cmdtext = "select n.pagecode, pageid, navigationtext from ems_temp_nav_search_results n";
                cmd = new OracleCommand(cmdtext, conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var result = new MenuSearchResult();
                    result.PageCode = reader.GetValue(0).ToString();
                    result.PageId = reader.GetValue(1).ToString();
                    result.NavigationText = reader.GetValue(2).ToString();
                    results.Add(result);
                }
                reader.Close();

                string suidString = "suid=" + suid;
                foreach (var item in results)
                {
                    string navurl = @"\";
                    switch (item.PageCode)
                    {
                        case "EQHDTL":
                            navurl = string.Format("/sys/plan_admin/equityholder_detail.aspx?{0}&e={1}", suidString, item.PageId);
                            break;
                        case "SOGDTL":
                            navurl = string.Format("/sys/plan_admin/option_grant_detail.aspx?{0}&grt={1}", suidString, item.PageId);
                            break;
                        case "SOGVST":
                            navurl = string.Format("/sys/plan_admin/vesting_schedule_maintenance.aspx?{0}&grt={1}&CalledFrom=GRT&ReturnTo=option_grant_detail", suidString, item.PageId);
                            break;
                        case "SOGFVO":
                            navurl = string.Format("/sys/plan_admin/FVO_list.aspx?{0}&grt={1}", suidString, item.PageId);
                            break;
                        case "RSADTL":
                            navurl = string.Format("/sys/plan_admin/rs_award_detail.aspx?{0}&rsid={1}&CalledFrom=RSA", suidString, item.PageId);
                            break;
                        case "RSAVST":
                            navurl = string.Format("/sys/plan_admin/vesting_schedule_maintenance.aspx?{0}&rsid={1}&CalledFrom=RSA&ReturnTo=rs_award_detail", suidString, item.PageId);
                            break;
                        case "RPTLCH":
                            navurl = string.Format("/sys/reports/ems_reports_launch_page.aspx?{0}&rptid={1}", suidString, item.PageId);
                            break;
                        case "PLNDTL":
                            navurl = string.Format("/sys/plan_admin/plan_detail.aspx?{0}&pln={1}", suidString, item.PageId);
                            break;
                    }
                    if (navurl.Length != 1) item.NavigationURL = navurl;
                }

                conn.Close();

                return results;
            }

        }

        [Transaction]
        public string GetHomePageText(int roleId, string suid)
        {
            var message = context.Database.SqlQuery<string>("SELECT f_ems_homepagemsg(:roleid) FROM dual", roleId).FirstOrDefault() ?? "";
            message = message.Replace("[#SUID#]", suid); // this came from the old site, not sure what the use case is?
            return message;
        }

        [Transaction]
        public string GetVersionInfo()
        {
            try
            {
                Logger.Debug("Getting Version info");
                var appVersion = context.EMS_APP_VERSIONS.FirstOrDefault(a => a.RECTYPE == "B"
                    && a.INSTALL_DATE == context.EMS_APP_VERSIONS.Where(c => c.RECTYPE == "B" && !c.RELEASE_VERSION.ToUpper().Contains("AHMODS")).Max(b => b.INSTALL_DATE));

                var result = appVersion == null ? string.Empty : appVersion.RELEASE_VERSION;
                Logger.Debug("Retrieved version info {result}", result);

                return result;
            }
            catch (Exception ex)
            {
                Logger.Error(ex, "Failed to get version info!");
                throw;
            }
        }

        [Transaction]
        public IEnumerable<int> GetCustomCSSIds(string suid = "", int companyId = 0)
        {
            var companyIds = context.EMS_COMPANY_FILES.Where(x => x.COMPANYID == companyId && x.CONTENTTYPE == "text/css").Select(x => (int)x.COMPANYID).Distinct();
            var channelPartnerIds =
                context.BS__EMS_COMPANIES.Where(
                    x => x.COMPANYID == companyId && x.CHANNELPARTNERID.HasValue && x.CHANNELPARTNERID != 0)
                    .Select(x => (int)x.CHANNELPARTNERID).Distinct();
            var ids = new List<int>();
            ids.AddRange(companyIds);
            ids.AddRange(channelPartnerIds);

            return ids.Distinct();
        }

        [Transaction]
        public int GetChannelPartnerId(string urlDomainPrefix, int companyId = 0)
        {
            var entity =
                context.EMS_COMPANY_EXTENDED
                    .Where(x => x.VANITYURLPREFIX == urlDomainPrefix)
                    .Include(x => x.BS__EMS_COMPANY)
                    .Select(x => new
                    {
                        ChannelPartnerId = x.BS__EMS_COMPANY.CHANNELPARTNERID
                    }).FirstOrDefault();

            int channelPartnerId = 0;
            if (entity != null)
            {
                channelPartnerId = (entity.ChannelPartnerId ?? 0).ToInt();
            }

            if (channelPartnerId == 0 && companyId != 0)
            {
                var channelEntity =
                    context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                        .Select(x => x.CHANNELPARTNERID)
                        .FirstOrDefault();
                if (channelEntity.HasValue) channelPartnerId = channelEntity.Value.ToInt();
            }

            return channelPartnerId;
        }

        [Transaction]
        public bool IsNameReserved(string dnsSubDomain)
        {
            var count = context.EMS_DNS_RESERVED_NAMES.Count(x => x.NAME.ToLower() == dnsSubDomain.ToLower());
            return count > 0;
        }

        [Transaction]
        public SiteSessionConfig GetSiteSessionConfiguration(Uri request, string suid = "")
        {
            var config = new SiteSessionConfig(this, _userRepository, request, suid);
            var cssIds = GetCustomCSSIds(suid, config.CompanyId);
            var css = new List<string>();
            foreach (var item in cssIds)
            {
                var sb = new StringBuilder();
                sb.Append(config.WebFilePath);
                sb.Append(item);
                sb.Append(".css");
                css.Add(sb.ToString());
            }
            config.CSS = css;

            return config;
        }

        [Transaction]
        public string IsNewLoginEnabled()
        {
            var entity = context.EMS_APP_DEPLOYMENTS.FirstOrDefault(x => x.KEYNAME == "UXLOGIN");
            if (entity == null) return "N";
            if (entity.KEYVALUE.ToUpper() == "Y") return "Y";
            return "N";
        }

        [Transaction]
        public bool ShowClassicExperienceSwitcher(int companyId, int roleId)
        {
            var environmentFlag =
                context.Database.SqlQuery<string>(
                    "SELECT VALUE FROM EMS_SCHEMA_PROPERTY WHERE NAME = 'LEGACY_LOGIN_TO_DIABLO_REDIRECT'").FirstOrDefault();
            var companyLevelFlag =
                context.BS__EMS_COMPANY_ROLES.Where(x => x.ROLEID == roleId && x.COMPANYID == companyId)
                    .Select(x => x.ENABLECLASSICUX).FirstOrDefault();
            return environmentFlag == "ON" && companyLevelFlag == "Y";
        }

        public async Task<UserProfileDTO> GetSiteProfileInfoAsync(int companyId, int roleId, CancellationToken token = default)
        {
            var enableClassicQuery = context.BS__EMS_COMPANY_ROLES.AsNoTracking()
                .Where(cr => cr.COMPANYID == companyId && cr.ROLEID == roleId);
            return new UserProfileDTO
            {
                ReadonlyMenusForRole = await context.EMS_VIEW_ROUTE_SECURITY.AsNoTracking()
                    .Where(x => x.ROLEID == roleId && x.VISIBLE != "N" && x.ISREADONLY == "Y")
                    .Select(x => x.ROUTE)
                    .ToListAsync(token),
                ShowClassicExperienceSwitcher = await enableClassicQuery.AnyAsync(token) && 
                                                (await enableClassicQuery.Select(cr => cr.ENABLECLASSICUX).FirstAsync(token))
                                                    .Equals("Y", StringComparison.OrdinalIgnoreCase) && 
                                                _schemaPropertiesRepository.GetSchemaPropertyValueByName("LEGACY_LOGIN_TO_DIABLO_REDIRECT")
                                                    .Equals("ON", StringComparison.OrdinalIgnoreCase)
            };
        }
    }
}
