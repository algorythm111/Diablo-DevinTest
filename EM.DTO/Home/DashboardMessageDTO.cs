using System;

namespace EM.DTO.Home
{
    public class DashboardMessageDTO 
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string MessageTitle { get; set; }
        public string Message { get; set; }
        public string Widget { get; set; }
        public DateTime FirstDisplayDate { get; set; }
        public DateTime LastDisplayDate { get; set; }
    }
}
