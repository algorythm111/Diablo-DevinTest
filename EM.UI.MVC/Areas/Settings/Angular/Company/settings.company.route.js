(function () {
    'use strict';

    angular
        .module('settings.company')
        .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'General');

        $stateProvider
            .state('General',
                {
                    url: '/General',
                    views: {
                        "contactView": {
                            templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.general.html',
                            controller: 'settingsCompanyGeneral as ctrl'
                        }
                    },
                    onEnter: function () {
                        var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);
                        if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf("SETTINGS.COMPANY.GENERAL") >= 0) {
                            currentContext.set('SETTINGS.COMPANY.GENERAL');
                        } /// we have to do this for ESPP roles.                        
                    }
                })
            .state('BrokerList',
                {
                    url: '/BrokerList',
                    views: {
                        "contactView": {
                            templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.brokerlist.html',
                            controller: 'settingsCompanyBrokerListController as ctrl'
                        }
                    },
                    onEnter: function () {
                        currentContext.set('SETTINGS.COMPANY.BROKER');
                    }
                })
            .state('ConfigureParticipantPortal',
                {
                    url: '/ConfigureParticipantPortal',
                    views: {
                        "contactView": {
                            templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.configpptportal.html',
                            controller: 'settingsCompanyConfigPPTPortalController as ctrl'
                        }
                    },
                    onEnter: function () {
                        currentContext.set('SETTINGS.COMPANY.CONFIGUREPARTICIPANTPORTAL');
                    }
                })
            .state('ContactList',
                {
                    url: '/ContactList',
                    views: {
                        "contactView": {
                            templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.contactlist.html',
                            controller: 'settingsCompanyContactsController as ctrl'
                        }
                    },
                    onEnter: function () {
                        currentContext.set('SETTINGS.COMPANY.CONTACTLIST');
                    }
                })
            .state('ContactList.ContactDetails',
                {
                    url: '/Details',
                    views: {
                        "contactView@ContactList": {
                            templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.contactdetails.html',
                            controller: 'settingsCompanyContactsController as ctrl'
                        }
                    },
                    onEnter: function () {
                        currentContext.set('SETTINGS.COMPANY.CONTACTLIST.CONTACTDETAILS');
                    }
                })
            .state('ESPPGeneral', {
                url: '/ESPPGeneral',
                views: {
                    "contactView": {
                        templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.esppGeneral.html',
                        controller: 'settingsCompanyGeneralesppGeneral as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.COMPANY.ESPPGENERAL');
                }
            });
    }

})();