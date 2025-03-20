module Settings.Accounting {

    const routeMapping = [
        { url: 'AccountingSetup', route: 'SETTINGS.ACCOUNTING.ACCOUNTINGSETUP'},
        { url: 'FiscalPeriodSetup', route: 'SETTINGS.ACCOUNTING.FISCALPERIODSETUP'},
        { url: 'CorporateTaxEntities', route: 'SETTINGS.ACCOUNTING.CORPORATETAXENTITIES'},
        { url: 'ValuationAssumptions', route: 'SETTINGS.ACCOUNTING.VALUATIONASSUMPTIONS'},
        { url: 'PerformanceSettings', route: 'SETTINGS.ACCOUNTING.PERFORMANCESETTINGS'},
        { url: 'ExpectedForfeitures', route: 'SETTINGS.ACCOUNTING.ESTIMATEDFORFEITURES'},
        { url: 'Modeling', route: 'SETTINGS.ACCOUNTING.MODELING'},
        { url: 'RechargeDetails', route: 'SETTINGS.ACCOUNTING.RECHARGEDETAILS'},
        { url: 'EsppForfeiturePercentage', route: 'SETTINGS.ACCOUNTING.ESPPFORFEITUREPERCENTAGE'},
        { url: 'PeriodEndClose', route: 'SETTINGS.ACCOUNTING.PERIODENDCLOSE'},
        { url: 'Lockdown', route: 'SETTINGS.ACCOUNTING.LOCKDOWN'}
    ];

    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void {
        var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);
                
        // default route
        let defaultRoute: string = '';
        if (userProfile.roleId === 250) {
            if(localStorageProfile && localStorageProfile.accessibleMenus.indexOf('SETTINGS.ACCOUNTING.MODELING') > -1)
            {
                window.location.href = "/em/error/unauthorized";
            }
            $urlRouterProvider.when("", "Modeling");
        } else {
            for (let x of routeMapping) {
                if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf(x.route) > -1) {
                    defaultRoute = x.url;
                    break;  // This will exit the loop once defaultRoute is set
                }
            }

            if(defaultRoute === '') {
                window.location.href = "/em/error/unauthorized";
            }
            else {
                $urlRouterProvider.when("", defaultRoute);
            }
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
            controller: "settingsPerfSettings as ctrl",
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
