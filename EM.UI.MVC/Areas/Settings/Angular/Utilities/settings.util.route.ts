(function () {

    angular
        .module('settings.util')
        .config(routeConfig);
        
    const clientBaseUrl = "/Settings/Utilities/Index";
    
    const routeMapping = [
        { url: 'UserAccounts', route: 'SETTINGS.UTILITIES.USERACCOUNTS'},
        { url: 'LookupTables', route: 'SETTINGS.UTILITIES.LOOKUPTABLES'},
        { url: 'TaxItems', route: 'SETTINGS.UTILITIES.TAXITEMS'},
        { url: 'VestingSchedules', route: 'SETTINGS.UTILITIES.VESTINGSCHEDULES'},
        { url: 'PerformanceCycles', route: 'SETTINGS.UTILITIES.PERFORMANCECYCLES'},
        { url: 'Dividends', route: 'SETTINGS.UTILITIES.DIVIDENDS'},
        { url: 'ForeignExchangeRates', route: 'SETTINGS.UTILITIES.FOREIGNEXCHANGERATES'},
        { url: 'RetirementEligibility', route: 'SETTINGS.UTILITIES.RETIREMENTELIGIBILITY'},
        { url: 'ParticipantAttribute', route: 'SETTINGS.UTILITIES.PARTICIPANTATTRIBUTE'},
        { url: 'GrantAttribute', route: 'SETTINGS.UTILITIES.GRANTATTRIBUTE'},
        { url: 'ImporterTemplates', route: 'SETTINGS.UTILITIES.IMPORTERTEMPLATES'},
        { url: 'CustomImport', route: 'SETTINGS.UTILITIES.CUSTOMIMPORT'},
        { url: 'UserGroups', route: 'SETTINGS.UTILITIES.USERGROUPS'},
        { url: 'Termination', route: 'SETTINGS.UTILITIES.TERMINATION' },
        { url: 'TransactionAttribute', route: 'SETTINGS.UTILITIES.TRANSACTIONATTRIBUTE' }
    ];

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {
        
        // default route
        if(window.location.href.indexOf(clientBaseUrl) > -1)
        {
            var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);

            let defaultRoute: string = '';
            for (let x of routeMapping) {
                if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf(x.route) > -1) {
                    defaultRoute = x.url;
                    break;  // This will exit the loop once defaultRoute is set
                }
            }

            if(defaultRoute !== '') {
                $urlRouterProvider.when("", defaultRoute);
            }
        }

        $urlRouterProvider.when('UserGroups', 'UserGroups.List');


        $stateProvider.state('UserAccounts', {
            url: '/UserAccounts',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/settings.util.tmpl.useraccounts.html',
            controller: 'settingsUserAccountDetailsListController as ctrl',
            onEnter: function () {
                var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);
                if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf("SETTINGS.UTILITIES.USERACCOUNTS") >= 0) {
                    currentContext.set('SETTINGS.UTILITIES.USERACCOUNTS');
                } /// we have to do this for em test drive role.
            }
        });

        $stateProvider.state('LookupTables', {
            url: '/LookupTables',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookuptables.html',
            controller: 'settingsLookupCategoryListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.LOOKUPTABLES');
            }
        });

        $stateProvider.state('LookupTables.Details',
            {
                url: '/Details/:id',
                params: { lookupCategoryId: null },
                views: {
                    "main@LookupTables": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookkupdetails.html',
                        controller: 'settingsLookupDetailsController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.LOOKUPTABLES.DETAILS');
                }
            });

        $stateProvider.state('LookupTables.ExchangeRates',
            {
                url: '/Rates',
                views: {
                    "main@LookupTables": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookup.exchange.rates.html',
                        controller: 'settingsLookupExchangeRatesController as ctrl'
                    }
                }
            });

        $stateProvider.state('LookupTables.ExchangeRates.Details',
            {
                url: '/Details',
                params: { state: 'new', date: null },
                views: {
                    "main@LookupTables": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/Lookups/settings.util.tmpl.lookup.exchange.ratesdetails.html',
                        controller: 'settingsLookupExchangeRatesDetailsController as ctrl'
                    }
                }
            });

        $stateProvider.state('TaxItems', {
            url: '/TaxItems',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/Taxitems/settings.util.taxitems.tmpl.taxitems.html',
            controller: 'utilTaxItemsListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.TAXITEMS');
            }
        });

        $stateProvider.state('TaxItems.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@TaxItems": {
                        templateUrl: '/EM/Areas/Settings/Angular/Utilities/Taxitems/settings.util.taxitems.tmpl.taxitemsdetail.html',
                        controller: 'settingsUtilTaxItemDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.TAXITEMS.DETAILS');
                }
            });

        $stateProvider.state('TaxItems.Transactions',
            {
                url: '/Transactions',
                views: {
                    "main@TaxItems": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/Taxitems/settings.util.taxitems.tmpl.taxitemtransactions.html',
                        controller: 'settingsUtilTaxItemTransactionsController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.TAXITEMS.TRANSACTIONS');
                }
            });

        $stateProvider.state('RetirementEligibility', {
            url: '/RetirementEligibility',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/RetirementEligibility/settings.util.retirementeligibility.tmpl.rules.html',
            controller: 'utilRuleListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.RETIREMENTELIGIBILITY');
            }
        });

        $stateProvider.state('RetirementEligibility.RuleDetails',
            {
                url: '/RuleDetails/:id',
                views: {
                    "main@RetirementEligibility": {
                        templateUrl: '/EM/Areas/Settings/Angular/Utilities/RetirementEligibility/settings.util.retirementeligibility.tmpl.ruledetail.html',
                        controller: 'settingsUtilRuleDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.RETIREMENTELIGIBILITY');
                }
            });

        $stateProvider.state('VestingTemplates', {
            url: '/VestingSchedules',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/VestingTemplates/settings.util.tmpl.vestingtemplates.html',
            controller: 'settingsVestingTemplateListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.VESTINGSCHEDULES');
            }
        });


        $stateProvider.state('VestingTemplates.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@VestingTemplates": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/VestingTemplates/settings.util.tmpl.vestingtemplatedetails.html',
                        controller: 'settingsVestingTemplateDetailsController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.VESTINGSCHEDULES.DETAILS');
                }
            });


        $stateProvider.state('PerformanceCycles', {
            url: '/PerformanceCycles',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/PerformanceCycles/settings.util.tmpl.perfcycles.html',
            controller: 'settingsPerformanceCycleController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.PERFORMANCECYCLES');
            }
        });

        $stateProvider.state('PerformanceCycles.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@PerformanceCycles": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/PerformanceCycles/settings.util.tmpl.perfcycleDetail.html',
                        controller: 'settingsPerfcycleDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.PERFORMANCECYCLES.DETAILS');
                }
            });

        $stateProvider.state('PerformanceCycles.newPerfcycle',
            {
                url: '/NewPerfcycle',
                views: {
                    "main@PerformanceCycles": {
                        templateUrl:
                            '/EM/Areas/Settings/Angular/Utilities/PerformanceCycles/settings.util.tmpl.newPerfcycle.html',
                        controller: 'settingsNewPerformanceCycleController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.PERFORMANCECYCLES.DETAILS');
                }
            });

        $stateProvider.state('Dividends', {
            url: '/Dividends',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/Dividends/settings.util.tmpl.dividends.html',
            controller: 'settingsUtilitiesDividendsListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.DIVIDENDS');
            }
        });

        $stateProvider.state("Dividends.NewDividend",
            {
                url: "/NewDividend",
                views: {
                    "main@Dividends": {
                        templateUrl:
                            "/EM/Areas/Settings/Angular/Utilities/Dividends/settings.util.tmpl.createDividend.html",
                        controller: "settingsUtilitiesCreateDividend as ctrl"
                    }
                }
            });

        $stateProvider.state("ForeignExchangeRates",
            {
                url: "/ForeignExchangeRates",
                templateUrl:
                    "/EM/Areas/Settings/Angular/Utilities/ForeignExchangeRates/settings.util.foreignExchangeRates.tmpl.list.html",
                controller: "settingsUtilitiesForeignExchangeRatesListController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.FOREIGNEXCHANGERATES');
                }
            });

        $stateProvider.state("ImporterTemplates",
            {
                url: "/ImporterTemplates",
                templateUrl:
                    "/EM/Areas/Settings/Angular/Utilities/ImporterTemplates/settings.util.importertemplates.tmpl.list.html",
                controller: "settingsUtilitiesImporterTemplatesListController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.IMPORTERTEMPLATES');
                }
            });

        $stateProvider.state("CustomImport",
            {
                url: "/CustomImport",
                templateUrl:
                    "/EM/Areas/Settings/Angular/Utilities/CustomImport/settings.util.customimport.tmpl.html",
                controller: "SettingsUtilitiesCustomImportController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.CUSTOMIMPORT');
                }
            });

        $stateProvider.state("CustomImport.Mapping", {
            url: "/Mapping",
            params: {
                fields: [],
                fileType: null,
                file: [],
                action: null,
                fileName: ""
            },
            views: {
                "main@CustomImport": {
                    templateUrl: "/EM/Areas/Settings/Angular/Utilities/CustomImport/Mapping/settings.util.customimport.tmpl.mapping.html",
                    controller: "settingsUtilitiesCustomImportMappingController as ctrl",
                },
            },
        });

        $stateProvider.state("UserGroups",
            {
                url: "/UserGroups",
                template: "<settings-utilities-user-groups></settings-utilities-user-groups>",
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.USERGROUPS');
                }
            });

        $stateProvider.state("UserGroups.List",
            {
                url: "/List",
                views: {
                    "list@UserGroups": {
                        template: "<settings-utilities-user-groups-list></settings-utilities-user-groups-list>"
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.USERGROUPS.LIST');
                }
            });

        $stateProvider.state("UserGroups.List.Detail",
            {
                url: "/Details/:id",
                views: {
                    "list@UserGroups": {
                        template: "<settings-utilities-user-groups-detail></settings-utilities-user-groups-detail>"
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.USERGROUPS.DETAILS');
                }
            });

        $stateProvider.state('ParticipantAttribute', {
            url: '/ParticipantAttribute',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/EquityHolderAttribute/settings.util.equityholderattribute.tmpl.list.html',
            controller: 'utilEquityHolderAttributeListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.PARTICIPANTATTRIBUTE');
            }
        });

        $stateProvider.state('ParticipantAttribute.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@ParticipantAttribute": {
                        templateUrl: '/EM/Areas/Settings/Angular/Utilities/EquityHolderAttribute/settings.util.equityholderattribute.tmpl.detail.html',
                        controller: 'settingsUtilEquityHolderAttributeDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.PARTICIPANTATTRIBUTE');
                }
            });

        $stateProvider.state('GrantAttribute', {
            url: '/GrantAttribute',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/GrantAttribute/settings.util.grantattribute.tmpl.list.html',
            controller: 'utilGrantAttributeListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.GRANTATTRIBUTE');
            }
        });

        $stateProvider.state('GrantAttribute.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@GrantAttribute": {
                        templateUrl: '/EM/Areas/Settings/Angular/Utilities/GrantAttribute/settings.util.grantattribute.tmpl.detail.html',
                        controller: 'settingsUtilGrantAttributeDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.GRANTATTRIBUTE');
                }
            });

        $stateProvider.state('Termination', {
            url: '/Termination',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/Termination/settings.util.term.list.tmpl.html',
            controller: 'settingsUtilTermListController as ctrl',
            onEnter: () => {
                currentContext.set('SETTINGS.UTILITIES.TERMINATION');
            }
        });

        $stateProvider.state('Termination.Details',
            {
                url: '/:id',
                params: { showSavedAlert: false },
                views: {
                    "main@Termination": {
                        templateUrl: '/EM/Areas/Settings/Angular/Utilities/Termination/settings.util.term.detail.tmpl.html',
                        controller: 'settingsUtilTermDetailController as ctrl'
                    }
                },
                onEnter: () => {
                    currentContext.set('SETTINGS.UTILITIES.TERMINATION.DETAILS');
                }
            });

        $stateProvider.state('TransactionAttribute', {
            url: '/TransactionAttribute',
            templateUrl: '/EM/Areas/Settings/Angular/Utilities/TransactionAttribute/settings.util.TransactionAttribute.tmpl.list.html',
            controller: 'utilTransactionAttributeListController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.UTILITIES.TRANSACTIONATTRIBUTE');
            }
        });

        $stateProvider.state('TransactionAttribute.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@TransactionAttribute": {
                        templateUrl: '/EM/Areas/Settings/Angular/Utilities/TransactionAttribute/settings.util.TransactionAttribute.tmpl.detail.html',
                        controller: 'settingsUtilTransactionAttributeDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('SETTINGS.UTILITIES.TRANSACTIONATTRIBUTE');
                }
            });
    }

})();