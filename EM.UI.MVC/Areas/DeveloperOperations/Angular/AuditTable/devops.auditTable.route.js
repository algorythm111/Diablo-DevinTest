"use strict";
(function () {
    angular.module('devops.auditTable').config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        // default route
        //$urlRouterProvider.when("", "Profile");
        //$stateProvider.state('Profile', {
        //    url: '/Profile',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.profile.html',
        //    controller: 'adminGrantsProfileController as ctrl',
        //    onEnter: function () {
        //        currentContext.set('ADMINISTRATION.GRANTS.GRANTDETAILS.PROFILE');
        //    }
        //});
        //$stateProvider.state('Cancellations', {
        //    url: '/Cancellations',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.cancellations.html',
        //    controller: 'adminGrantsCancellationsController as ctrl',
        //    onEnter: function () {
        //        currentContext.set('ADMINISTRATION.GRANTS.GRANTDETAILS.CANCELLATIONS');
        //    }
        //});
        //$stateProvider.state('Overrides', {
        //    url: '/Overrides',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.overrides.html',
        //    controller: 'adminGrantsOverridesController as ctrl',
        //    onEnter: function () {
        //        currentContext.set('ADMINISTRATION.GRANTS.GRANTDETAILS.OVERRIDES');
        //    }
        //});
        //$stateProvider.state('PerformanceEarning', {
        //    url: '/PerformanceEarning',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.performance.html',
        //    controller: 'adminGrantsPerformanceController as ctrl',
        //    onEnter: function () {
        //        currentContext.set('ADMINISTRATION.GRANTS.GRANTDETAILS.PERFORMANCE');
        //    }
        //});
        //$stateProvider.state('Transactions', {
        //    url: '/Transactions',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.transactions.html',
        //    controller: 'adminGrantsTransactionsController as ctrl',
        //    onEnter: function () {
        //        currentContext.set('ADMINISTRATION.GRANTS.GRANTDETAILS.TRANSACTIONS');
        //    }
        //});
        //$stateProvider.state('Grantees', {
        //    url: '/Grantees',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.grantees.html',
        //    controller: 'adminGrantsGranteesController as ctrl'
        //});
        //$stateProvider.state('Details', {
        //    url: '/Details',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.details.html',
        //    controller: 'adminGrantsDetailsController as ctrl'
        //});
        //$stateProvider.state("Confirm",
        //{
        //    url: "/Confirm",
        //    templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.newGrantConfirm.html",
        //    controller: "adminGrantsNewGrantConfirmController as ctrl",
        //    params: {
        //        newGrants: null,
        //        selectedPlan: null,
        //        selectedTemplate: null,
        //        awardLabels: null,
        //        grantType: null,
        //        planId: null
        //    }
        //});
        //$stateProvider.state('VestingSchedules', {
        //    url: '/VestingSchedules',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.vestingschedules.html',
        //    controller: 'adminGrantsVestingSchedulesController as ctrl',
        //    onEnter: function () {
        //        currentContext.set('ADMINISTRATION.GRANTS.GRANTDETAILS.VESTINGSCHEDULES');
        //    }
        //});
        //$stateProvider.state('RS', {
        //    url: '/RS',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processRSEvents.html',
        //    controller: 'adminGrantsProcessRSEventsController as ctrl'
        //});
        //$stateProvider.state('Performance', {
        //    url: '/Performance',
        //    templateUrl: '/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processPerformanceEvents.html',
        //    controller: 'adminGrantsProcessPerformanceEventsController as ctrl'
        //});
    }
})();
//# sourceMappingURL=devops.auditTable.route.js.map