using System;
using System.Linq;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.ESPP;
using EM.Entities.Results;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories
{
    public class ESPPNotificationPreferenceRepository : SessionInfoRepository, IESPPNotificationPreferenceRepository
    {
        private static readonly log4net.ILog Log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        
        /// <summary>
        /// default constructor
        /// </summary>
        /// <param name="databaseContext"></param>
        /// <param name="documentRepository"></param>
        public ESPPNotificationPreferenceRepository(IOracleContext databaseContext) : base(databaseContext) { }


        #region notification center

        /// <summary>
        /// Gets ESPP Notification Preferences for a company
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public ESPPNotificationPreference GetESPPNotificationPreferences(int companyId, int userId, int roleId)
        {
            ESPPNotificationPreference preference;
            var dbResult = context.ESPP_NOTIFICATION_PREFERENCE.FirstOrDefault(np => np.COMPANYID == companyId);

            // first time that a user has come here, create and save a default record to start from
            if (dbResult == null)
            {
                preference = new ESPPNotificationPreference()
                {
                    NotificationPreferenceId = 0,
                    CompanyId  = companyId,
                    RoleId = roleId,
                    DefaultFromAddress = string.Empty,
                    EnableSendToParticipant = false,
                    EnableSendToRole = false,
                    EnableSendToEmail = false
                };

                var saveResult = SaveESPPNotificationPreferences(preference, companyId, userId, roleId);
                if (saveResult.Successful)
                {
                    preference.NotificationPreferenceId = saveResult.CreatedIds.First();
                }
            }
            else
            {
                preference = new ESPPNotificationPreference()
                {
                    NotificationPreferenceId = dbResult.NOTIFICATIONPREFERENCEID,
                    CompanyId = dbResult.COMPANYID,
                    RoleId = dbResult.ROLEID,
                    NotificationsEnabled = dbResult.NOTIFICATIONSENABLED == 1,
                    DefaultFromAddress = dbResult.DEFAULTFROMADDRESS,
                    EnableSendToParticipant = dbResult.ENABLESENDTOPARTICIPANT == 1,
                    EnableSendToRole = dbResult.ENABLESENDTOROLE == 1,
                    EnableSendToEmail = dbResult.ENABLESENDTOEMAIL == 1
                };
            }

            return preference;
        }

        /// <summary>
        /// Saves the ESPP Notification Preferences for a company
        /// </summary>
        /// <param name="notificationPreference"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [Transaction]
        public ISaveResult SaveESPPNotificationPreferences(ESPPNotificationPreference notificationPreference, int companyId, int userId, int roleId)
        {
            var preference = new ESPP_NOTIFICATION_PREFERENCE();
            var result = new SaveResult();

            //get a new ID if this is a first time save
            if (notificationPreference.NotificationPreferenceId == 0)
            {
                context.ESPP_NOTIFICATION_PREFERENCE.Add(preference);
                var key = context.Database.SqlQuery<int>("SELECT SEQ_ESPP_NOTIFICATION_PREF.NEXTVAL FROM DUAL").FirstOrDefault();
                preference.NOTIFICATIONPREFERENCEID = key;
                result.CreatedIds.Add(key);
            }
            else
            {
                preference = context.ESPP_NOTIFICATION_PREFERENCE.FirstOrDefault(np => np.COMPANYID == companyId);
            }

            // shouldn't be - but if it is, we need to bail out here
            if (preference == null || preference.NOTIFICATIONPREFERENCEID == 0)
            {
                Log.Error("Unable to find ESPP notification preference to update.");
                result.Errors.Add("Unable to find ESPP notification preference to update.");
                return result;
            }

            preference.COMPANYID = companyId;
            preference.ROLEID = roleId;
            preference.NOTIFICATIONSENABLED = notificationPreference.NotificationsEnabled ? 1 : 0;
            preference.DEFAULTFROMADDRESS = notificationPreference.DefaultFromAddress;
            preference.ENABLESENDTOPARTICIPANT = notificationPreference.EnableSendToParticipant ? 1 : 0;
            preference.ENABLESENDTOROLE = notificationPreference.EnableSendToRole ? 1 : 0;
            preference.ENABLESENDTOEMAIL = notificationPreference.EnableSendToEmail ? 1 : 0;
            preference.LASTMODUSERID = userId;
            preference.LASTMODDATETIME = DateTime.Now;

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error("Error saving ESPP Notification Preferences.", ex);
                result.Errors.Add("Unable to save changes to ESPP Notification Preferences.");
                return result;
            }
            return result;
        }
        
        #endregion notification center
    }
}