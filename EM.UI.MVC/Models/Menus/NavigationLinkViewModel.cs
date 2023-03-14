using System.Collections.Generic;

namespace EM.UI.MVC.Models.Menus
{
    public class NavigationLinkViewModel : NavigationViewModelBase
    {
        public string Caption { get; set; }
        public int SortOrder { get; set; }
        public string Action { get; set; }
        public string Controller { get; set; }
        public string Area { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExternal { get; set; }
        public string ExternalURL { get; set; }
        public List<NavigationLinkViewModel> SubLinks { get; set; }

        public NavigationLinkViewModel()
        {
            SubLinks = new List<NavigationLinkViewModel>();
        }
    }
}