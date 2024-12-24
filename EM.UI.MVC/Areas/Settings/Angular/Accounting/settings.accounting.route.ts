module Settings.Accounting {
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void {
        // default route
        if (userProfile.roleId === 250) {
            $urlRouterProvider.when("", "Modeling");
        } else {
            $urlRouterProvider.when("", "AccountingSetup");
        }

        $stateProvider.state("AccountingSetup", {
            url: "/AccountingSetup",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.setup.html",
            controller: "settingsAcctSetupController as ctrl",
            onEnter: () => {
                var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);
                if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf("SETTINGS.ACCOUNTING.ACCOUNTINGSETUP") >= 0) {
                    currentContext.set("SETTINGS.ACCOUNTING.ACCOUNTINGSETUP");
                } // we have to do this for MODELING role.
            }
        });

        $stateProvider.state("FiscalPeriodSetup", {
            url: "/FiscalPeriodSetup",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.fiscalperiodsetup.html",
            controller: "settingsAcctFiscalPeriodSetupController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.FISCALPERIODSETUP");
            }
        });

        $stateProvider.state("CorporateTaxEntities", {
            url: "/CorporateTaxEntities",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.taxentitysetup.html",
            controller: "settingsAcctTaxEntitySetupController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.CORPORATETAXENTITIES");
            }
        });

        $stateProvider.state("ValuationAssumptions", {
            url: "/ValuationAssumptions",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.valuationassumptions.html",
            controller: "settingsValAssumpController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.VALUATIONASSUMPTIONS");
            }
        });

        $stateProvider.state("PerformanceSettings", {
            url: "/PerformanceSettings",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.performancesettings.html",
            controller: "settingsPerfSettingsController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.PERFORMANCESETTINGS");
            }
        });

        $stateProvider.state("ExpectedForfeitures", {
            url: "/ExpectedForfeitures",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.forfeitrates.html",
            controller: "settingsAcctForfeitRatesController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.ESTIMATEDFORFEITURES");
            }
        });

        $stateProvider.state("Modeling", {
            url: "/Modeling",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.modeling.html",
            controller: "modelingController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.MODELING");
            }
        });

        $stateProvider.state("RechargeDetails", {
            url: "/RechargeDetails",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.rechargedetails.html",
            controller: "rechargeDetailsController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.RECHARGEDETAILS");
            }
        });

        $stateProvider.state("EsppForfeiturePercentage", {
            url: "/EsppForfeiturePercentage",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/ESPPForfeiturePercentage/settings.accounting.tmpl.esppforfeitPercentage.html",
            controller: "settingsEsppForfeiturePercentageController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.ESPPFORFEITUREPERCENTAGE");
            }
        });

        $stateProvider.state("PeriodEndClose", {
            url: "/PeriodEndClose",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/PeriodEndClose/settings.accounting.tmpl.periodendclose.html",
            controller: "periodEndCloseController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.PERIODENDCLOSE");
            }
        });

        $stateProvider.state("Lockdown", {
            url: "/Lockdown",
            templateUrl: "/EM/Areas/Settings/Angular/Accounting/Lockdown/settings.accounting.tmpl.lockdown.html",
            controller: "lockdownController as ctrl",
            onEnter: () => {
                currentContext.set("SETTINGS.ACCOUNTING.LOCKDOWN");
            }
        });



        //$stateProvider.state('ExpectedLife', {
        //    url: '/ExpectedLife',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.expectedlife.html',
        //    controller: 'settingsAcctExpectedLifeController as ctrl'
        //});

        //$stateProvider.state('DividendRates', {
        //    url: '/DividendRates',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.dividendrates.html',
        //    controller: 'settingsAcctDividendRatesController as ctrl'
        //});

        //$stateProvider.state('VolatilityRates', {
        //    url: '/VolatilityRates',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.volatilityrates.html',
        //    controller: 'settingsAcctVolatilityRatesController as ctrl'
        //});

        //$stateProvider.state('PeerGroupVolatility', {
        //    url: '/PeerGroupVolatility',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.peergroupvolatility.html',
        //    controller: 'settingsAcctPeerGroupVolatilityController as ctrl'
        //});

        //$stateProvider.state('ExpectedVestFactor', {
        //    url: '/ExpectedVestFactor',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.evf.html',
        //    controller: 'settingsAcctExpectedVestFactorController as ctrl'
        //});

        //$stateProvider.state('ExpectedPerformanceFactor', {
        //    url: '/ExpectedPerformanceFactor',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.epf.html',
        //    controller: 'settingsAcctExpectedPerformanceFactorController as ctrl'
        //});

        //$stateProvider.state('PerformanceFlags', {
        //    url: '/PerformanceFlags',
        //    templateUrl: '/EM/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.performanceflags.html',
        //    controller: 'settingsAcctPerformanceFlagsController as ctrl'
        //});
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    accountingModule.config(routeConfig);
}
