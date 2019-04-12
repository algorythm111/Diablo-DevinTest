using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.UI.MVC.Helpers
{
    public static class NgRouteHelper
    {
        public static string AddNgLanding(string controller, int roleId = 0, string roleName = null)
        {
            if ((roleId == 23 || roleName == "ESPP Plan Admin AS") && controller.ToLower() == "status" )
            {
                return "#/UploadStatus";
            }
            if ((roleId == 23 || roleName == "ESPP Plan Admin AS") && controller.ToLower() == "utilities")
            {
                return "#/ImporterTemplates";
            }
            if ((roleId == 23 || roleName == "ESPP Plan Admin AS") && controller.ToLower() == "securities")
            {
                return "#/Prices";
            }
            switch (controller.ToLower())
            {
                case "company":
                case "securities":
                    return "#/General";
                case "plan":
                case "participants":
                case "grants":
                    return "#/Profile";
                case "accounting":
                    return "#/AccountingSetup";
                case "utilities":
                    return "#/UserAccounts";
                case "transactions":
                    return "#/Transactions";
                case "status":
                    return "#/ExerciseApprovals";
                case "communication":
                    return "#/DocumentLibrary";
                default:
                    return "";
            }
        }
    }
}