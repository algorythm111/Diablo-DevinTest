using System.Collections.Generic;

namespace EM.UI.MVC.Models.Menus
{
    public class MenuWrapperViewModel
    {
        public bool ShowCommunity { get; set; }
        public bool HasMultipleCompanies { get; set; }
        public bool HasMultipleRoles { get; set; }
        public List<MenuViewModel> Menus { get; set; }

        public MenuWrapperViewModel()
        {
            Menus = new List<MenuViewModel>();
            ShowCommunity = false;
            HasMultipleCompanies = false;
            HasMultipleRoles = false;
        }
    }
}