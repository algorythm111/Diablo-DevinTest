using System.Collections.Generic;

namespace EM.UI.MVC.Models.Menus
{
    public class MenuViewModel
    {
        public string Caption { get; set; }
        public int SortOrder { get; set; }
        public string Action { get; set; }
        public string Controller { get; set; }
        public string Area { get; set; }
        public List<MenuViewModel> Children { get; set; }
        public bool UseOldSite { get; set; }
        public string OldSiteURL { get; set; }
        public bool UseExternalSite { get; set; }
        public string ExternalURL { get; set; }

        public string LoggedInCompany { get; set; }

        public MenuViewModel()
        {
            Children = new List<MenuViewModel>();
        }
    }
}