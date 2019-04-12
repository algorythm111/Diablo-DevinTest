(function() {
    angular.module("admin.esppOfferingPeriods").config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    function routeConfig($stateProvider, $urlRouterProvider) {
        $urlRouterProvider.when("", "periods");

        $stateProvider.state("periods",
        {
            url: "/periods",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.list.html",
            controller: "adminEsppOfferingPeriodsListController as ctrl"
        });

        // offering period detail routes
        $stateProvider.state("Profile",
        {
            url: "/Profile",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.profile.html",
            controller: "adminEsppOfferingPeriodsProfileController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PROFILE');
            }
        });

        $stateProvider.state("ElectionSettings",
        {
            url: "/ElectionSettings",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.electionSettings.html",
            controller: "adminEsppOfferingPeriodsElectionSettingsController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELECTIONSETTINGS');
            }
        });

        $stateProvider.state("PurchasePeriods",
        {
            url: "/PurchasePeriods",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.list.html",
            controller: "adminEOPPurchasePeriodsListController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS');
            }
        });

        $stateProvider.state("PurchasePeriodsProfile", {
            url: "/PurchasePeriods/:id/Profile",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.profile.html",
            controller: "adminEOPPurchasePeriodsProfileController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS.PROFILE');
            }
        });

        $stateProvider.state("PurchasePeriodsContributions", {
            url: "/PurchasePeriods/:id/Contributions",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.contributions.html",
            controller: "adminEOPPurchasePeriodsContributionsController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS.CONTRIBUTIONS');
            }
        });

        $stateProvider.state("PurchasePeriodsPurchases", {
            url: "/PurchasePeriods/:id/Purchases",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.tmpl.purchasePeriods.purchases.html",
            controller: "adminEOPPurchasePeriodsPurchasesController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.PURCHASEPERIODS.PURCHASES');
            }
        });

        $stateProvider.state("EnrollmentPeriods",
        {
            url: "/EnrollmentPeriods",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentPeriodsList.html",
            controller: "adminEOPEnrollmentPeriodsListController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENTPERIODS');
            }
        });

        $stateProvider.state("Eligibility",
        {
            url: "/Eligibility",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.eligibilityList.html",
            controller: "adminEOPEligibilityListController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ELIGIBILITY');
            }
        });

        $stateProvider.state("Enrollment",
        {
            url: "/Enrollment",
            templateUrl:
                "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentList.html",
            controller: "adminEOPEnrollmentListController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT');
            }
        });

        $stateProvider.state("EnrollmentDetails", {
            url: "/Enrollment/:id/Details",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentDetails.html",
            controller: "adminEOPEnrollmentDetailsController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT.ENROLLMENTDETAILS');
            }
        });
        $stateProvider.state("EnrollmentHistory", {
            url: "/Enrollment/:id/History",
            templateUrl: "/EM/Areas/Administration/Angular/ESPPOfferingPeriods/admin.esppOfferingPeriods.tmpl.enrollmentHistory.html",
            controller: "adminEOPEnrollmentHistoryController as ctrl",
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPOFFERINGPERIODS.OFFERINGPERIODSDETAIL.ENROLLMENT.ENROLLMENTHISTORY');
            }
        });
    }
})();