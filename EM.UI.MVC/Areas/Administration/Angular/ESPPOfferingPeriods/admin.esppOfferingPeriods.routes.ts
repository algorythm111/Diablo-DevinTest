module admin.espp {
    const clientListUrl = "/Administration/ESPPOfferingPeriods/Index";    
    const clientDetailUrl = "/Administration/ESPPOfferingPeriods/Detail/";
    
    const routeMapping = [
        { url: 'Profile', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PROFILE'},
        { url: 'ElectionSettings', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELECTIONSETTINGS'},
        { url: 'EnrollmentPeriods', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENTPERIODS'},
        { url: 'Eligibility', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELIGIBILITY'},
        { url: 'Enrollment', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT'},
        { url: 'PurchasePeriods', route: 'ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS'}
    ];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void {
        // default route        
        if(window.location.href.indexOf(clientListUrl) > -1)
        {
            $urlRouterProvider.when("", "periods");
        }
        if(window.location.href.indexOf(clientDetailUrl) > -1)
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


        $stateProvider.state("periods", {
            url: "/periods",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.list.html",
            controller: "adminEsppOfferingPeriodsListController as ctrl"
        });

        // offering period detail routes
        $stateProvider.state("Profile", {
            url: "/Profile",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.profile.html",
            controller: "adminEsppOfferingPeriodsProfileController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PROFILE");
            }
        });

        $stateProvider.state("ElectionSettings", {
            url: "/ElectionSettings",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.electionSettings.html",
            controller: "adminEsppOfferingPeriodsElectionSettingsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELECTIONSETTINGS");
            }
        });

        $stateProvider.state("PurchasePeriods", {
            url: "/PurchasePeriods",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.list.html",
            controller: "adminEOPPurchasePeriodsListController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS");
            }
        });

        $stateProvider.state("PurchasePeriodsProfile", {
            url: "/PurchasePeriods/:id/Profile",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.profile.html",
            controller: "adminEOPPurchasePeriodsProfileController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS.PROFILE");
            }
        });

        $stateProvider.state("PurchasePeriodsContributions", {
            url: "/PurchasePeriods/:id/Contributions",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.contributions.html",
            controller: "adminEOPPurchasePeriodsContributionsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS.CONTRIBUTIONS");
            }
        });

        $stateProvider.state("PurchasePeriodsPurchases", {
            url: "/PurchasePeriods/:id/Purchases",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.purchases.html",
            controller: "adminEOPPurchasePeriodsPurchasesController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS.PURCHASES");
            }
        });

        $stateProvider.state("EnrollmentPeriods", {
            url: "/EnrollmentPeriods",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentPeriodsList.html",
            controller: "adminEOPEnrollmentPeriodsListController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENTPERIODS");
            }
        });

        $stateProvider.state("Eligibility", {
            url: "/Eligibility",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.eligibilityList.html",
            controller: "adminEOPEligibilityListController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELIGIBILITY");
            }
        });

        $stateProvider.state("Enrollment", {
            url: "/Enrollment",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentList.html",
            controller: "adminEOPEnrollmentListController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT");
            }
        });

        $stateProvider.state("EnrollmentDetails", {
            url: "/Enrollment/:id/Details",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentDetails.html",
            controller: "adminEOPEnrollmentDetailsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT.ENROLLMENTDETAILS");
            }
        });
        $stateProvider.state("EnrollmentHistory", {
            url: "/Enrollment/:id/History",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentHistory.html",
            controller: "adminEOPEnrollmentHistoryController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT.ENROLLMENTHISTORY");
            }
        });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    esppOfferingPeriodsModule.config(routeConfig);
}
