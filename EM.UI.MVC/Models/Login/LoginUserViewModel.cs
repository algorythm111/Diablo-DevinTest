using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EM.UI.MVC.Models.Login
{
    public class LoginUserViewModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public string VersionInfo { get; set; }

        public string CommunityReturnURL { get; set; }

        public List<string> CustomCSS { get; set; }

        public LoginUserViewModel()
        {
            CustomCSS = new List<string>();
        }
    }
}