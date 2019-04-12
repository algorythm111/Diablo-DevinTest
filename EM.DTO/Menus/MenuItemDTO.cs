using System.Collections.Generic;

namespace EM.DTO.Menus
{
    public class MenuItemDTO
    {
        /// <summary>
        /// What people actually see
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Recursive array of itself for nested menus
        /// </summary>
        public IList<MenuItemDTO> SubMenuItems { get; set; }

        public string Route { get; set; }

        /// <summary>
        /// If an aspx page is in the URL, you will get redirected to the old site. Otherwise, this should be a relative MVC path
        /// </summary>
        public string Action { get; set; }

        /// <summary>
        /// MVC controller that the action belongs to. Set this in the Description field in the Menu Editor UI as the 2nd parameter (comma delimited)
        /// </summary>
        public string Controller { get; set; }

        /// <summary>
        /// MVC Area. Set this in the Description field in the Menu Editor UI as the 1st parameter (comma delimited)
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// Order to render the menu item
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Internal menu ID 
        /// </summary>
        public int MenuID { get; set; }

    }
}
