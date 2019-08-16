using System;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Home.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Home
{
    public class DashboardMessage : BaseEntity
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string MessageTitle { get; set; }
        public string Message { get; set; }
        public WidgetEnum Widget { get; set; }
        public DateTime FirstDisplayDate { get; set; }
        public DateTime LastDisplayDate { get; set; }
    }
}
