using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using EM.UI.MVC.Enums;

namespace EM.UI.MVC.Helpers
{
    public static class NgRouteHelper
    {
        public static string AddNgLanding(string controller, int roleId = 0, string roleName = null)
        {
            if ((roleId == (int)RoleEnum.ESPP_Plan_Admin || roleId == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) && controller.ToLower() == "status" )
            {
                return "#/UploadStatus";
            }
            if ((roleId == (int)RoleEnum.ESPP_Plan_Admin || roleId == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) && controller.ToLower() == "utilities")
            {
                return "#/ImporterTemplates";
            }
            if ((roleId == (int)RoleEnum.ESPP_Plan_Admin || roleId == (int)RoleEnum.ESPP_ACCOUNTING_ADMIN) && controller.ToLower() == "securities")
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