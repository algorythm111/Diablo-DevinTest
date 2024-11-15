using System;
using System.Collections.Generic;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Menus
{
    public class MenuItem
    {
        /// <summary>
        /// What people actually see
        /// </summary>
        public string Caption { get; set; }

        /// <summary>
        /// Recursive array of itself for nested menus
        /// </summary>
        public IEnumerable<MenuItem> SubMenuItems { get; set; }

        /// <summary>
        /// If an aspx page is in the URL, you will get redirected to the old site. Otherwise, this should be a relative path to an MVC action
        /// This is the URL field in the UI
        /// </summary>
        public string Route { get; set; }

        /// <summary>
        /// This is the Description field in the UI. Not used in the new site other than a data carrier split into the action/controller/area
        /// </summary>
        public string Description
        {
            get { return _description; }
            set { _description = value; PopulateRoutes(); }
        }

        private string _description;

        /// <summary>
        /// MVC controller action. Set this in the Description field in the Menu Editor UI as the 3nd parameter (comma delimited)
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

        /// <summary>
        /// Hack to get the Area/Controller/Action populated from the old menu system
        /// </summary>
        [Trace]
        public void PopulateRoutes()
        {
            try
            {
                if (Description != null && Description.Contains(","))
                {
                    string[] subSegments = Description.Split(',');
                    Area = subSegments[0];
                    Controller = subSegments[1];
                    Action = subSegments[2];    
                }
            }
            catch
            {
                throw new Exception("Unable to convert " + Description + " into route values.");
            }
        }

    }
}
