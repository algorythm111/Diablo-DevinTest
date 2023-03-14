using System.Collections.Generic;

namespace EM.UI.MVC.Models.Menus
{
    public class NavigationViewModel : NavigationViewModelBase
    {
        public List<NavigationLinkViewModel> NavigationLinks { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public int? BrokerPartnerId { get; set; }
        public string BrokerPartnerName { get; set; }

        public NavigationViewModel()
        {
            NavigationLinks = new List<NavigationLinkViewModel>();
        }
    }
}