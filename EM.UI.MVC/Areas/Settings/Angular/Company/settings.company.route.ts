module Settings {
    export module Company {

        interface INamedRoute {
            config: ng.ui.IState;
            name: string;
        }

        const templateBaseUrl = "/EM/Areas/Settings/Angular/Company";

        const createRouteDefinitions = (): INamedRoute[] => {
            return [
                {
                    config: {
                        controller: "settingsCompanyGeneral as ctrl",
                        onEnter: () => {
                            var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);
                            if (window.location.pathname.indexOf("CompanyContactDetails") > 0) {
                                currentContext.set("SETTINGS.COMPANY.COMPANYCONTACTDETAILS.GENERAL");
                            } else if (localStorageProfile &&
                                localStorageProfile.accessibleMenus.indexOf("SETTINGS.COMPANY.GENERAL") >= 0) {
                                currentContext.set("SETTINGS.COMPANY.GENERAL");
                            }
                        },
                        templateUrl: `${templateBaseUrl}/settings.company.tmpl.general.html`,
                        url: "/General"
                    },
                    name: "General"
                },
                {
                    config: {
                        controller: "settingsCompanyBrokerListController as ctrl",
                        onEnter: () => { 
                            currentContext.set("SETTINGS.COMPANY.BROKER"); 
                        },
                        templateUrl: `${templateBaseUrl}/settings.company.tmpl.brokerlist.html`,
                        url: "/BrokerList"
                    },
                    name: "BrokerList"
                },
                {
                    config: {
                        controller: "settingsCompanyConfigPPTPortalController as ctrl",
                        onEnter: () => { 
                            currentContext.set("SETTINGS.COMPANY.CONFIGUREPARTICIPANTPORTAL");
                        },
                        templateUrl: `${templateBaseUrl}/settings.company.tmpl.configpptportal.html`,
                        url: "/ConfigureParticipantPortal"
                    },
                    name: "ConfigureParticipantPortal"
                },
                {
                    config: {
                        onEnter: () => { 
                            currentContext.set("SETTINGS.COMPANY.CONTACTS");
                        },
                        templateUrl: `${templateBaseUrl}/settings.company.tmpl.contacts.html`,
                        url: "/Contacts"
                    },
                    name: "Contacts"
                },
                {
                    config: {
                        onEnter: () => {
                            currentContext.set("SETTINGS.COMPANY.CONTACTS.CONTACTLIST");
                        },
                        views: {
                            "comapanyContactsView@Contacts": {
                                controller: "settings.company.contactListController as ctrl",
                                templateUrl: `${templateBaseUrl}/settings.company.tmpl.contactlist.html`
                            }
                        }
                    },
                    name: "Contacts.ContactList"
                },
                {
                    config: {
                        controller: "settingsCompanyGeneralesppGeneral as ctrl",
                        onEnter: () => { 
                            currentContext.set("SETTINGS.COMPANY.ESPPGENERAL"); 
                        },
                        templateUrl: `${templateBaseUrl}/settings.company.tmpl.esppGeneral.html`,
                        url: "/ESPPGeneral"
                    },
                    name: "ESPPGeneral"
                }
            ];
        };

        export const routeConfig = ($stateProvider: ng.ui.IStateProvider, 
            $urlRouterProvider: ng.ui.IUrlRouterProvider): void => {
            createRouteDefinitions().forEach((route: INamedRoute) => {
                $stateProvider.state(route.name, route.config);
            });

            //$urlRouterProvider.when("", "General");
            $urlRouterProvider.otherwise('General');
        };

        routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    }
}

(() => {
    Settings.settingsModule.config(Settings.Company.routeConfig);
})();
