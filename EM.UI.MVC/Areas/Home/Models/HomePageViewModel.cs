using System.Collections.Generic;
using System.Web;
using EM.DTO.Users;

namespace EM.UI.MVC.Areas.Home.Models
{
    public class HomePageViewModel
    {
        public HtmlString HomePageText { get; set; }
        public string AlertText { get; set; }
        public List<UserMessageDTO> UserMessages { get; set; }
        public string SUID { get; set; }
        public List<string> CustomCSS { get; set; }
        public bool IsSOA { get; set; }

        public HomePageViewModel()
        {
            UserMessages = new List<UserMessageDTO>();
            CustomCSS = new List<string>();
            IsSOA = false;
        }

        public bool HasAlerts()
        {
            return AlertText != null;
        }

        public bool HasUserMsgs()
        {
            return UserMessages.Count > 0;
        }
    }
}