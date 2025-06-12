using ComponentSpace.SAML2.Profiles.SSOBrowser;
using Datadog.Trace.Annotations;
using EM.DTO;
using EM.DTO.Menus;
using EM.DTO.Users;
using EM.LegacyBridge;
using EM.UI.MVC.Enums;
using EM.UI.MVC.Helpers;
using EM.UI.MVC.Models.Menus;
using EM.Utilities.Extensions;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Xml;

namespace EM.UI.MVC.Controllers
{
    public class HeaderController : BaseController
    {
        public HeaderController()
            : base(Log.Logger.ForContext<HeaderController>())
        { }

        [Trace]
        public ActionResult CompanyName()
        {
            return PartialView("_CompanyName", GetCompanyViewModel());
        }

        [Trace]
        public ActionResult CompanyID()
        {
            return PartialView("_CompanyID", GetCompanyViewModel());
        }

        [Trace]
        private CompanyViewModel GetCompanyViewModel()
        {
            CompanyViewModel cvm = new CompanyViewModel();
            cvm.CompanyID = (int)UserSession.Company.Id;
            cvm.CompanyName = UserSession.Company.CompanyName;
            return cvm;
        }

        [HttpGet]
        [Trace]
        public PartialViewResult Menu()
        {
            _logger.Debug("Loading menus");
            var model = new MenuWrapperViewModel();

            // match up the access token SUID vs SUID cookie
            var suid = LegacySession.ReadEncryptedSUIDCookie(HttpContext.Request);
            if (suid != UserSession.SUID) throw new Exception("Session invalid");

            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var requestUri = HttpContext.Request.Url;

            // task wire-up
            HttpStatusCode code;
            var menuTask = Task.Run(() => api.GetData<MetaData<List<MenuItemDTO>>>("menu", null, out code));

            // check for multiple company/roles to enable the appropriate links
            var roleTask = Task.Run(() => api.GetData<MetaData<List<RoleDTO>>>("account/role", null, out code));

            var parameters = new List<KeyValuePair<string, string>>();
            parameters.Add(new KeyValuePair<string, string>("roleId", UserSession.Role.Id.ToString(CultureInfo.InvariantCulture)));
            var companiesTask = Task.Run(() => api.GetData<MetaData<Dictionary<int, string>>>("account/company", parameters, out code));

            // hard coded community link
            _logger.Debug("Header checking for SOA status");
            if (UserSession.Role.Id == (int)RoleEnum.Stock_Option_Admin ||
                UserSession.ParentRole.Id == (int)RoleEnum.Stock_Option_Admin ||
                UserSession.Role.Id == (int)RoleEnum.ESPP_Plan_Admin ||
                UserSession.ParentRole.Id == (int)RoleEnum.ESPP_Plan_Admin ||
                UserSession.Role.Id == (int)RoleEnum.Accounting_Anonymous ||
                UserSession.Role.Id == (int)RoleEnum.Batch_Reporting_Only ||
                UserSession.Role.Id == (int)RoleEnum.FAS_123_Setup ||
                UserSession.Role.Id == (int)RoleEnum.HR_Admin ||
                UserSession.Role.Id == (int)RoleEnum.HR_with_Exercises ||
                UserSession.Role.Id == (int)RoleEnum.Implementation_Admin ||
                UserSession.Role.Id == (int)RoleEnum.Reports_Only) model.ShowCommunity = true;

            var menuItems = menuTask.Result;
            if (menuItems == null || menuItems.Data == null)
            {
                // we just don't display any menu if we can't get it as this gets called in the login sequence due to being in the main layout.
                return PartialView("_LegacyNavigation", model);
            }

            // manually wire in the "help" link as it is hard coded in sys and never dynamically generated
            _logger.Debug("Wiring up menu items from API response");
            if (menuItems.Data == null) return null;
            var existingHelpNode = menuItems.Data.FirstOrDefault(x => x.Caption.ToUpper() == "HELP");
            if (existingHelpNode != null)
            {
                var newLink = new MenuItemDTO();
                newLink.Caption = "System Help";
                newLink.MenuID = 0;
                newLink.SortOrder = 999;
                newLink.Route = "http://help.easiadmin.com/document.php?v=";

                existingHelpNode.SubMenuItems.Add(newLink);
            }

            _logger.Debug("Checking for multiple roles for Change Role menu item");
            var roles = roleTask.Result;
            if (roles.Data == null) return null;
            model.HasMultipleRoles = roles.Data.Count > 1;

            _logger.Debug("Checking for multiple companies for Change Company menu item");
            var companies = companiesTask.Result;
            if (companies.Data == null) return null;
            model.HasMultipleCompanies = companies.Data.Count > 1;

            // account for special situation where there is only report launching
            if (menuItems.Data.Count == 1 && menuItems.Data.First().SubMenuItems.Count == 1)
            {
                var menuItem = menuItems.Data.First();
                var newItem = new MenuViewModel();
                newItem.Caption = menuItem.Caption;
                newItem.SortOrder = menuItem.SortOrder.ToInt();
                newItem.UseOldSite = true;
                var newUri = new Uri(requestUri ?? new Uri(""), menuItem.Route);
                newItem.OldSiteURL = newUri + "?suid=" + suid;
                model.Menus.Add(newItem);
                return PartialView("_LegacyNavigation", model);
            }


            // standard menu creation
            foreach (var menuItem in menuItems.Data.OrderBy(x => x.SortOrder))
            {
                var newItem = new MenuViewModel();
                newItem.Caption = menuItem.Caption;
                newItem.SortOrder = menuItem.SortOrder.ToInt();
                if (menuItem.Route.ToLower().Contains(".aspx"))
                {
                    newItem.UseOldSite = true;
                    var newUri = new Uri(requestUri ?? new Uri(""), menuItem.Route);
                    newItem.OldSiteURL = newUri + "?suid=" + suid;
                }
                else
                {
                    newItem.Area = menuItem.Area;
                    newItem.Controller = menuItem.Controller;
                    newItem.Action = menuItem.Action;
                }


                foreach (var child in menuItem.SubMenuItems.OrderBy(x => x.SortOrder))
                {
                    var newChild = new MenuViewModel();
                    newChild.Caption = child.Caption;
                    newChild.SortOrder = child.SortOrder.ToInt();

                    if (child.Route.ToLower().Contains(".aspx") || child.Route.ToLower().Contains(".php"))
                    {
                        newChild.UseOldSite = true;
                        var newUri = new Uri(requestUri ?? new Uri(""), child.Route);
                        newChild.OldSiteURL = newUri + "?suid=" + suid;
                        if (child.Route.ToLower().Contains(".php")) newChild.OldSiteURL = newUri.ToString();
                    }
                    else if (!child.Caption.ToLower().Contains("customer support cases"))
                    {
                        newChild.Area = child.Area;
                        newChild.Controller = child.Controller;
                        newChild.Action = child.Action;
                    }
                    else
                    {
                        // Netsuite Help Link
                        newChild.UseExternalSite = true;
                        newChild.ExternalURL = child.Route;
                    }

                    newItem.Children.Add(newChild);
                }

                model.Menus.Add(newItem);
            }

            _logger.Debug("Menus are loaded");
            return PartialView("_LegacyNavigation", model);
        }

        [HttpGet]
        [Trace]
        public PartialViewResult Navigation()
        {
            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);

            // get whitelist  
            var whiteList = api.GetData<List<string>>("menu/whitelist", null, out HttpStatusCode _);

            //TODO - use proper API call. This is hard coded for testing! <-- BULLSHIT THIS IS GOING TO PROD
            var viewModel = CreateNavItems(whiteList);
            viewModel.RoleId = UserSession.Role.Id;
            viewModel.RoleName = UserSession.Role.Name;
            viewModel.BrokerPartnerId = (int?)UserSession.BrokerPartner?.CompanyId;
            viewModel.BrokerPartnerName = UserSession.BrokerPartner?.CompanyName;

            return PartialView("_MainHeader", viewModel);
        }

        [Trace]
        public ActionResult Redirector(string url)
        {
            if (url.ToLower().Contains("help.easiadmin.com"))
            {
                // get a fresh link with updated unix time
                var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
                HttpStatusCode code;
                var helpLink = api.CallMethod<string>("menu/help", HttpMethod.Get, out code);
                return Redirect(helpLink);
            }

            // the menu items will already have the SUID backed into the redirect since we are going to the old site
            return Redirect(url);
        }

        [Trace]
        public void OpenCase()
        {
            string DefaultLandingUrl = ConfigurationManager.AppSettings.Get("NetSuiteSSODefaultLandingUrl");
            string urlForPost = ConfigurationManager.AppSettings.Get("NetSuiteSSOUrlForPost");
            var xml = new XmlDocument();
            HttpStatusCode code;

            var api = new API(HttpContext.GetAPIPath(), HttpContext.GetBearerToken(), HttpContext.Request.Cookies);
            var _response = api.CallMethod<string>("menu/IsSalesforceSamlSSOEnabled", HttpMethod.Get, out code);
            if (_response.ToBool())
            {
                DefaultLandingUrl = ConfigurationManager.AppSettings.Get("Saleforce_SSO_Relay_State");
                urlForPost = ConfigurationManager.AppSettings.Get("Saleforce_SSO_Url_For_Post");
                _response = api.CallMethod<string>("menu/salesforceSAML", HttpMethod.Get, out code);
            }
            else
            {
                _response = api.CallMethod<string>("menu/netsuiteSAML", HttpMethod.Get, out code);
            }
            if (code == HttpStatusCode.Forbidden)
            {
                throw new Exception("Failed to Open a Case");
            }
            xml.LoadXml(_response);
            IdentityProvider.SendSAMLResponseByHTTPPost(Response, urlForPost, xml.DocumentElement, DefaultLandingUrl);
        }

        [Trace]
        private NavigationViewModel CreateNavItems(List<string> whiteList)
        {
            var model = new NavigationViewModel();

            // Dashboard
            var dashboard = new NavigationLinkViewModel
            {
                Caption = "Dashboard",
                SortOrder = 0,
                IsVisible = true,
                Action = "Index",
                Controller = "Dashboard",
                Area = "Dashboard",
                ElementId = "dashboardNavItem"
            };

            // Developer Operations
            var developerOperatons = new NavigationLinkViewModel
            {
                Caption = "Developer Operations",
                SortOrder = 1,
                IsVisible = whiteList.Contains("DEVELOPEROPERATIONS"),
                Action = "Index",
                Controller = "DeveloperOperations",
                Area = "DeveloperOperations",
                ElementId = "devOperationsNavItem"
            };
            var performanceMonitor = new NavigationLinkViewModel
            {
                Caption = "Performance Monitor",
                SortOrder = 0,
                IsVisible = true,
                Controller = "PerformanceMonitor",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "performanceMonitorNavItem"
            };
            var auditTables = new NavigationLinkViewModel
            {
                Caption = "Audit Tables",
                SortOrder = 1,
                IsVisible = true,
                Controller = "AuditTable",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "autidTableNavItem"
            };

            var tfsDashboard = new NavigationLinkViewModel
            {
                Caption = "TFS Dashboard",
                SortOrder = 5,
                IsVisible = true,
                Controller = "TFSDashboard",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "tfsDashboardNavItem"
            };

            var schemaProperties = new NavigationLinkViewModel
            {
                Caption = "Schema Properties",
                SortOrder = 2,
                IsVisible = true,
                Controller = "SchemaProperties",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "schemaPropertiesNavItem"
            };

            var companyInformation = new NavigationLinkViewModel
            {
                Caption = "Company Information",
                SortOrder = 3,
                IsVisible = true,
                Controller = "CompanyInformation",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "companyInfoNavItem"
            };

            var tools = new NavigationLinkViewModel
            {
                Caption = "Tools",
                SortOrder = 5,
                IsVisible = true,
                Controller = "Tools",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "devToolsNavItem"
            };

             var applicationLogs = new NavigationLinkViewModel
            {
                Caption = "Application Logs",
                SortOrder = 6,
                IsVisible = true,
                Controller = "ApplicationLogs",
                Action = "Index",
                Area = "DeveloperOperations",
                ElementId = "applicationLogsNavItem"
            };

            developerOperatons.SubLinks.Add(performanceMonitor);
            developerOperatons.SubLinks.Add(auditTables);
            developerOperatons.SubLinks.Add(schemaProperties);
            developerOperatons.SubLinks.Add(companyInformation);
            developerOperatons.SubLinks.Add(tfsDashboard);
            developerOperatons.SubLinks.Add(tools);
            developerOperatons.SubLinks.Add(applicationLogs);

            // Administration
            var administration = new NavigationLinkViewModel
            {
                Caption = "Administration",
                SortOrder = 1,
                IsVisible = whiteList.Contains("ADMINISTRATION"),
                ElementId = "adminNavLink"
            };

            var participants = new NavigationLinkViewModel
            {
                Caption = "PARTICIPANTS",
                SortOrder = 0,
                IsVisible = whiteList.Contains("ADMINISTRATION.PARTICIPANTS"),
                Area = "Administration",
                Controller = "Participants",
                Action = "Index",
                ElementId = "participantsNavLink"
            };

            var esppOfferingPeriods = new NavigationLinkViewModel
            {
                Caption = "OFFERING PERIODS",
                SortOrder = 1,
                IsVisible = whiteList.Contains("ADMINISTRATION.ESPPOFFERINGPERIODS"),
                Area = "Administration",
                Controller = "ESPPOfferingPeriods",
                Action = "Index",
                ElementId = "esppOfferingPeriodsNavLink"
            };

            var esppDispositions = new NavigationLinkViewModel
            {
                Caption = "DISPOSITIONS",
                SortOrder = 2,
                IsVisible = whiteList.Contains("ADMINISTRATION.DISPOSITIONS"),
                Area = "Administration",
                Controller = "EsppDispositions",
                Action = "Index",
                ElementId = "esppDispositionsNavLink"
            };

            var esppTransactions = new NavigationLinkViewModel
            {
                Caption = "PARTICIPANT TRANSACTIONS",
                SortOrder = 3,
                IsVisible = whiteList.Contains("ADMINISTRATION.ESPPTRANSACTIONS"),
                Area = "Administration",
                Controller = "EsppTransactions",
                Action = "Index",
                ElementId = "esppTransactionsNavLink"
            };
            var esppEnrollments = new NavigationLinkViewModel
            {
                Caption = "ENROLLMENT LIST",
                SortOrder = 4,
                IsVisible = whiteList.Contains("ADMINISTRATION.ESPPENROLLMENTS"),
                Area = "Administration",
                Controller = "EsppEnrollments",
                Action = "Index",
                ElementId = "esppEnrollmentsNavLink"
            };

            var grants = new NavigationLinkViewModel
            {
                Caption = "GRANTS",
                SortOrder = 1,
                IsVisible = whiteList.Contains("ADMINISTRATION.GRANTS"),
                Area = "Administration",
                Controller = "Grants",
                Action = "Index",
                ElementId = "grantsNavLink"
            };
            var transactions = new NavigationLinkViewModel
            {
                Caption = "TRANSACTIONS",
                SortOrder = 2,
                IsVisible = whiteList.Contains("ADMINISTRATION.TRANSACTIONS"),
                Area = "Administration",
                Controller = "Transactions",
                Action = "Index",
                ElementId = "transactionsNavLink"
            };
            var status = new NavigationLinkViewModel
            {
                Caption = "STATUS",
                SortOrder = 3,
                IsVisible = whiteList.Contains("ADMINISTRATION.STATUS"),
                Area = "Administration",
                Controller = "Status",
                Action = "Index",
                ElementId = "statusNavLink"
            };
            var communications = new NavigationLinkViewModel
            {
                Caption = "COMMUNICATIONS",
                SortOrder = 3,
                IsVisible = whiteList.Contains("ADMINISTRATION.COMMUNICATIONS"),
                Area = "Administration",
                Controller = "Communications",
                Action = "Index",
                ElementId = "communicationsNavLink"
            };
            var esppNotifications = new NavigationLinkViewModel
            {
                Caption = "NOTIFICATIONS",
                SortOrder = 4,
                IsVisible = whiteList.Contains("ADMINISTRATION.ESPPNOTIFICATIONS"),
                Area = "Administration",
                Controller = "ESPPNotifications",
                Action = "Index",
                ElementId = "esppNotificationsNavLink"
            };
            var providerList = new NavigationLinkViewModel
            {
                Caption = "ESPP PROVIDERS",
                SortOrder = 1,
                IsVisible = whiteList.Contains("ADMINISTRATION.ESPPPROVIDERS"),
                Area = "Administration",
                Controller = "ESPPProviders",
                Action = "Index",
                ElementId = "esppProvidersNavLink"
            };
            var documentManagement = new NavigationLinkViewModel
            {
                Caption = "DOCUMENT MANAGEMENT",
                SortOrder = 4,
                IsVisible = whiteList.Contains("ADMINISTRATION.DOCUMENTMANAGEMENT"),
                Area = "Administration",
                Controller = "DocumentManagement",
                Action = "Index",
                ElementId = "docManagementNavLink"
            };

            var analytics = new NavigationLinkViewModel
            {
                Caption = "ANALYTICS",
                SortOrder = 4,
                IsVisible = whiteList.Contains("ADMINISTRATION.ANALYTICS"),
                Area = "Administration",
                Controller = "Analytics",
                Action = "Index",
                ElementId = "analyticsNavLink"
            };

            var fileManager = new NavigationLinkViewModel
            {
                Caption = "FILE MANAGER",
                SortOrder = 5,
                IsVisible = whiteList.Contains("ADMINISTRATION.FILEMANAGER"),
                Area = "Administration",
                Controller = "FileManager",
                Action = "Index",
                ElementId = "fileManagerNavLink"
            };

            administration.SubLinks.Add(participants);
            administration.SubLinks.Add(esppOfferingPeriods);
            administration.SubLinks.Add(grants);
            administration.SubLinks.Add(transactions);
            administration.SubLinks.Add(status);
            administration.SubLinks.Add(communications);
            administration.SubLinks.Add(esppDispositions);
            administration.SubLinks.Add(esppTransactions);
            administration.SubLinks.Add(esppEnrollments);
            administration.SubLinks.Add(esppNotifications);
            administration.SubLinks.Add(providerList);
            administration.SubLinks.Add(documentManagement);
            administration.SubLinks.Add(analytics);
            administration.SubLinks.Add(fileManager);
            //administration.SubLinks.Add(transferStatus);

            // Reports
            var reports = new NavigationLinkViewModel
            {
                Caption = "Reports",
                SortOrder = 2,
                IsVisible = whiteList.Contains("REPORTS"),
                ElementId = "reportsNavLink"
            };
            var all = new NavigationLinkViewModel()
            {
                Caption = "RUN REPORTS",
                SortOrder = 0,
                IsVisible = whiteList.Contains("REPORTS.RUNREPORTS"),
                Area = "Reports",
                Controller = "Reports",
                Action = "Index",
                ElementId = "runReportsNavLink"
            };
            var batchReportList = new NavigationLinkViewModel()
            {
                Caption = "BATCH REPORTING",
                SortOrder = 2,
                IsVisible = whiteList.Contains("REPORTS.BATCHREPORTING"),
                Area = "Reports",
                Controller = "BatchReporting",
                Action = "Index",
                ElementId = "batchReportingNavLink"
            };

            var reportBuilder = new NavigationLinkViewModel()
            {
                Caption = "REPORT BUILDER",
                SortOrder = 3,
                IsVisible = whiteList.Contains("REPORTS.REPORTBUILDER"),
                Area = "Reports",
                Controller = "Reports",
                Action = "ReportsBuilder",
                ElementId = "reportBuilderNavLink"
            };

            var auditHistory = new NavigationLinkViewModel()
            {
                Caption = "AUDIT LOGS",
                SortOrder = 5,
                IsVisible = whiteList.Contains("REPORTS.AUDITLOGS"),
                Area = "Reports",
                Controller = "AuditLogs",
                Action = "Index",
                ElementId = "auditLogsNavLink"
            };
            var reportGenerate = new NavigationLinkViewModel()
            {
                Caption = "GENERATE REPORTS",
                SortOrder = 6,
                IsVisible = whiteList.Contains("REPORTS.GENERATEREPORT"),
                Area = "Reports",
                Controller = "Reports",
                Action = "GenerateReport",
                ElementId = "generateReportNavLink"
            };
            var reportCustom = new NavigationLinkViewModel()
            {
                Caption = "CUSTOM REPORT BUILDER",
                SortOrder = 7,
                IsVisible = whiteList.Contains("REPORTS.CUSTOMREPORT"),
                Area = "Reports",
                Controller = "Reports",
                Action = "CustomReportBuilder",
                ElementId = "customReportBuilderNavLink"
            };
            var reportReportingStudio = new NavigationLinkViewModel()
            {
                Caption = "REPORTING STUDIO",
                SortOrder = 8,
                IsVisible = whiteList.Contains("REPORTS.REPORTINGSTUDIO"),
                Area = "Reports",
                Controller = "Reports",
                Action = "ReportingStudio",
                ElementId = "reportingStudioNavLink"
            };
            var reportDataDiscovery = new NavigationLinkViewModel()
            {
                Caption = "DATA DISCOVERY",
                SortOrder = 9,
                IsVisible = whiteList.Contains("REPORTS.DATADISCOVERY"),
                Area = "Reports",
                Controller = "Reports",
                Action = "DataDiscovery",
                ElementId = "dataDiscoveryNavLink"
            };
            //var batchReportConsole = new NavigationLinkViewModel()
            //{
            //    Caption = "BATCH REPORTING CONSOLE",
            //    SortOrder = 2,
            //    IsVisible = true,
            //    Area = "Reports",
            //    Controller = "BatchReporting",
            //    Action = "Console",
            //    ElementId = "batchReportingConsoleNavItem"
            //};
            reports.SubLinks.Add(all);
            reports.SubLinks.Add(batchReportList);
            reports.SubLinks.Add(reportBuilder);
            reports.SubLinks.Add(auditHistory);
            //Logi Report Links
            reports.SubLinks.Add(reportGenerate);
            reports.SubLinks.Add(reportCustom);
            //Complete Logi Integration under Report Links
            reports.SubLinks.Add(reportReportingStudio);
            reports.SubLinks.Add(reportDataDiscovery);

            // Settings
            var settings = new NavigationLinkViewModel
            {
                Caption = "Settings",
                SortOrder = 3,
                IsVisible = whiteList.Contains("SETTINGS"),
                ElementId = "settingsNavLink"
            };

            var company = new NavigationLinkViewModel()
            {
                Caption = "COMPANY",
                SortOrder = 0,
                IsVisible = whiteList.Contains("SETTINGS.COMPANY"),
                Area = "Settings",
                Controller = "Company",
                Action = "Index",
                ElementId = "companySettingsNavLink"
            };

            var securities = new NavigationLinkViewModel()
            {
                Caption = "SECURITIES",
                SortOrder = 1,
                IsVisible = whiteList.Contains("SETTINGS.SECURITIES"),
                Area = "Settings",
                Controller = "Securities",
                Action = "Index",
                ElementId = "securitiesNavLink"
            };
            var plans = new NavigationLinkViewModel()
            {
                Caption = "PLANS",
                SortOrder = 2,
                IsVisible = whiteList.Contains("SETTINGS.PLANS"),
                Area = "Settings",
                Controller = "Plan",
                Action = "Index",
                ElementId = "planSettingsNavLink"
            };

            var esppPlans = new NavigationLinkViewModel()
            {
                Caption = "PLANS",
                SortOrder = 2,
                IsVisible = whiteList.Contains("SETTINGS.ESPPPLANS"),
                Area = "Settings",
                Controller = "ESPPPlan",
                Action = "Index",
                ElementId = "esppPlanSettingsNavLink"
            };

            var accounting = new NavigationLinkViewModel()
            {
                Caption = "ACCOUNTING",
                SortOrder = 3,
                IsVisible = whiteList.Contains("SETTINGS.ACCOUNTING"),
                Area = "Settings",
                Controller = "Accounting",
                Action = "Index",
                ElementId = "accountingNavLink"
            };
            var bulkAccountingUpdate = new NavigationLinkViewModel()
            {
                Caption = "BULK ACCOUNTING UPDATE",
                SortOrder = 5,
                IsVisible = whiteList.Contains("SETTINGS.BULKACCOUNTINGUPDATE"),
                Area = "Settings",
                Controller = "BulkAccountingUpdate",
                Action = "Index",
                ElementId = "bulkAccountingUpdateNavLink"
            };
            var utilities = new NavigationLinkViewModel()
            {
                Caption = "UTILITIES",
                SortOrder = 4,
                IsVisible = whiteList.Contains("SETTINGS.UTILITIES"),
                Area = "Settings",
                Controller = "Utilities",
                Action = "Index",
                ElementId = "utilitiesNavLink"
            };
            var esppparticipantportal = new NavigationLinkViewModel()
            {
                Caption = "PARTICIPANT PORTAL",
                SortOrder = 5,
                IsVisible = whiteList.Contains("SETTINGS.ESPPPARTICIPANTPORTAL"),
                Area = "Settings",
                Controller = "ESPPParticipantPortal",
                Action = "Index",
                ElementId = "esppParticipantPortalNavLink"
            };
            var esppsalaries = new NavigationLinkViewModel()
            {
                Caption = "SALARIES",
                SortOrder = 6,
                IsVisible = whiteList.Contains("SETTINGS.ESPPSALARIES"),
                Area = "Settings",
                Controller = "ESPPSalaries",
                Action = "Index",
                ElementId = "esppSalariesNavLink"
            };

            //var esppvolatilityrate = new NavigationLinkViewModel()
            //{
            //    Caption = "VOLATILITY RATES",
            //    SortOrder = 8,
            //    IsVisible = whiteList.Contains("SETTINGS.ESPPVOLATILITYRATE"),
            //    Area = "Settings",
            //    Controller = "ESPPVolatilityRate",
            //    Action = "Index",
            //    ElementId = "esppVolatilityRateNavLink"
            //};
            var espplookups = new NavigationLinkViewModel()
            {
                Caption = "LOOKUP TABLES",
                SortOrder = 9,
                IsVisible = whiteList.Contains("SETTINGS.ESPPLOOKUPS"),
                Area = "Settings",
                Controller = "ESPPLookups",
                Action = "Index",
                ElementId = "esppLookupsNavLink"
            };
            var dashboardEditor = new NavigationLinkViewModel()
            {
                Caption = "DASHBOARD EDITOR",
                SortOrder = 10,
                IsVisible = whiteList.Contains("SETTINGS.DASHBOARDEDITOR"),
                Area = "Settings",
                Controller = "DashboardEditor",
                Action = "Index",
                ElementId = "dashboardEditorNavLink"
            };
            var investorFirms = new NavigationLinkViewModel
            {
                Action = "Index",
                Area = "Settings",
                Caption = "INVESTOR FIRMS",
                Controller = "InvestorFirms",
                IsVisible = whiteList.Contains("SETTINGS.INVESTORFIRMS"),
                SortOrder = 11,
                ElementId = "investorFirmsNavLink"
            };
            var restrictions = new NavigationLinkViewModel()
            {
                Caption = "USER RESTRICTIONS",
                SortOrder = 12,
                IsVisible = whiteList.Contains("SETTINGS.RESTRICTIONS"),
                Area = "Settings",
                Controller = "Restrictions",
                Action = "Index",
                ElementId = "applyRestrictionsNavLink"
            };

            settings.SubLinks.Add(company);
            settings.SubLinks.Add(restrictions);
            settings.SubLinks.Add(esppPlans);
            settings.SubLinks.Add(esppparticipantportal);
            settings.SubLinks.Add(esppsalaries);
            //settings.SubLinks.Add(esppvolatilityrate);
            settings.SubLinks.Add(espplookups);
            settings.SubLinks.Add(securities);
            settings.SubLinks.Add(plans);
            settings.SubLinks.Add(accounting);
            settings.SubLinks.Add(bulkAccountingUpdate);
            settings.SubLinks.Add(utilities);
            settings.SubLinks.Add(dashboardEditor);
            settings.SubLinks.Add(investorFirms);

            model.NavigationLinks.Add(dashboard);
            model.NavigationLinks.Add(developerOperatons);
            model.NavigationLinks.Add(administration);
            model.NavigationLinks.Add(reports);
            model.NavigationLinks.Add(settings);

            return model;
        }
    }
}