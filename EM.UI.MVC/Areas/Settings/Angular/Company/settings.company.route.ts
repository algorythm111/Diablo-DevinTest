module Settings {
    export module Company {

        interface INamedRoute {
            config: ng.ui.IState;
            name: string;
        }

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
                            templateUrl: "/EM/Areas/Settings/Angular/Company/settings.company.tmpl.general.html",
                            url: "/General"
                        },
                        name: "General"
                    },
                    {
                        config: {
                            url: "/BrokerList",
                            templateUrl: "/EM/Areas/Settings/Angular/Company/settings.company.tmpl.brokerlist.html",
                            controller: "settingsCompanyBrokerListController as ctrl",
                            onEnter: () => {
                                currentContext.set("SETTINGS.COMPANY.BROKER");
                            },
                        },
                        name: "BrokerList"
                    },
                    {
                        config: {
                                                url: "/ConfigureParticipantPortal",
                    templateUrl: "/EM/Areas/Settings/Angular/Company/settings.company.tmpl.configpptportal.html",
                    controller: "settingsCompanyConfigPPTPortalController as ctrl",
                    onEnter: () => {
                        currentContext.set("SETTINGS.COMPANY.CONFIGUREPARTICIPANTPORTAL");
                    }
                        },
                        name: "ConfigureParticipantPortal"
                    },
                    {
                        config: {
                                                url: "/Contacts",
                    templateUrl: "/EM/Areas/Settings/Angular/Company/settings.company.tmpl.contacts.html",
                    onEnter: () => {
                        currentContext.set("SETTINGS.COMPANY.CONTACTS");
                    }
                        },
                        name: "Contacts"
                    },
                    {
                        config: {
                            //                    url: "/ContactList",
                    views: {
                        "comapanyContactsView@Contacts": {
                            templateUrl: "/EM/Areas/Settings/Angular/Company/settings.company.tmpl.contactlist.html",
                            controller: "settings.company.contactListController as ctrl"
                        }
                    },
                    onEnter: () => {
                        currentContext.set("SETTINGS.COMPANY.CONTACTS.CONTACTLIST");
                    }
                        },
                        name: "Contacts.ContactList"
                    },
                    {
                        config: {
                            url: "/ESPPGeneral",
                    templateUrl: "/EM/Areas/Settings/Angular/Company/settings.company.tmpl.esppGeneral.html",
                    controller: "settingsCompanyGeneralesppGeneral as ctrl",
                    onEnter: () => {
                        currentContext.set("SETTINGS.COMPANY.ESPPGENERAL");
                    }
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

            $urlRouterProvider.when("", "General");
        };

        routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    }
}

(() => {
    Settings.settingsModule.config(Settings.Company.routeConfig);
})();
