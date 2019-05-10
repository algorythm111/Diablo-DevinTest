using System;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Home.Enums;

namespace EM.Tests.Core.Factory
{
    public static class SiteFactory
    {
        public static DashboardMessage CreateDashboardMessage(int roleId, WidgetEnum widgetType, string messageText, string messageTitle = null)
        {
            return new DashboardMessage()
            {
                FirstDisplayDate = DateTime.Today.AddDays(-1),
                LastDisplayDate = DateTime.Today.AddDays(1),
                Widget = widgetType,
                Message = messageText,
                MessageTitle = messageTitle ?? messageText,
                RoleId = roleId,
            };
        }
    }
}
