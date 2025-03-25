module admin.grants {
    const clientBaseUrl = "/Administration/Grants/Detail/";    
    const routeMapping = [
        { url: 'Profile', route: 'ADMINISTRATION.GRANTS.PROFILE'},
        { url: 'VestingSchedules', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.VESTINGSCHEDULES'},
        { url: 'PerformanceEarning', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.PERFORMANCE'},
        { url: 'Overrides', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.OVERRIDES'},
        { url: 'Transactions', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.TRANSACTIONS'},
        { url: 'Cancellations', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.CANCELLATIONS'},
        { url: 'Documents', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.DOCUMENTS'},
        { url: 'HybridPerformance', route: 'ADMINISTRATION.GRANTS.GRANTDETAILS.HYBRIDPERFORMANCE'}
    ];

    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void {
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
    
        $stateProvider.state("Profile",
            {
                url: "/Profile",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.profile.html",
                controller: "adminGrantsProfileController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.PROFILE");
                }
            });

        $stateProvider.state("Cancellations",
            {
                url: "/Cancellations",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.cancellations.html",
                controller: "adminGrantsCancellationsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.CANCELLATIONS");
                }
            });

        $stateProvider.state("Cancellations.NewCancellation",
            {
                url: "/NewCancellation",
                views: {
                    "mainCancellation@Cancellations": {
                        templateUrl:
                            "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.createCancellation.html",
                        controller: "adminGrantsCreateNewCancellationController as ctrl"
                    }
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.CANCELLATIONS.NEWCANCELLATION");
                }
            });

        $stateProvider.state("Overrides",
            {
                url: "/Overrides",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.overrides.html",
                controller: "adminGrantsOverridesController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.OVERRIDES");
                }
            });

        $stateProvider.state("HybridPerformance",
            {
                url: "/HybridPerformance",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.hybridPerformanceCycles.html",
                controller: "adminGrantsHybridPerformanceCyclesController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.HYBRIDPERFORMANCE");
                }

            });

        $stateProvider.state("PerformanceEarning",
            {
                url: "/PerformanceEarning",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.performance.html",
                controller: "adminGrantsPerformanceController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.PERFORMANCE");
                }

            });

        $stateProvider.state("Transactions",
            {
                url: "/Transactions",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.transactions.html",
                controller: "adminGrantsTransactionsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.TRANSACTIONS");
                }
            });

        $stateProvider.state("Grantees",
            {
                url: "/Grantees",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.grantees.html",
                controller: "adminGrantsGranteesController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.GRANTEES");
                }
            });

        $stateProvider.state("Details",
            {
                url: "/Details",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.details.html",
                controller: "adminGrantsDetailsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.DETAILS");
                }
            });

        $stateProvider.state("PerformanceCycles",
            {
                url: "/PerformanceCycles",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.PerformanceCycles.html",
                controller: "adminGrantsPerformanceCyclesController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.PERFORMANCECYCLES");
                }
            });

        $stateProvider.state("Confirm",
            {
                url: "/Confirm",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.newGrantConfirm.html",
                controller: "adminGrantsNewGrantConfirmController as ctrl",
                params: {
                    newGrants: null,
                    selectedPlan: null,
                    selectedTemplate: null,
                    awardLabels: null,
                    grantType: null,
                    planId: null
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.CONFIRM");
                }
            });

        $stateProvider.state("VestingSchedules",
            {
                url: "/VestingSchedules",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.vestingschedules.html",
                controller: "adminGrantsVestingSchedulesController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.VESTINGSCHEDULES");
                }
            });

        $stateProvider.state("RS",
            {
                url: "/RS",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processRSEvents.html",
                controller: "adminGrantsProcessRSEventsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.RSVIEWPROCESS");
                }
            });

        $stateProvider.state("Performance",
            {
                url: "/Performance",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processPerformanceEvents.html",
                controller: "adminGrantsProcessPerformanceEventsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.PROCESSPREFORMANCE");
                }
            });

        $stateProvider.state("ProfitInterest",
            {
                url: "/ProfitInterest",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.processPiuEvents.html",
                controller: "adminGrantsProcessPiuEventsController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.PROCESSPROFITINTEREST");
                }
            });

        $stateProvider.state("Documents",
            {
                url: "/Documents",
                templateUrl: "/EM/Areas/Administration/Angular/Grants/admin.grants.tmpl.documents.html",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.GRANTS.GRANTDETAILS.DOCUMENTS");
                }
            });


        $stateProvider
            .state("Transferees",
                {
                    url: "/Transferees",
                    templateUrl: "/EM/Areas/Administration/Angular/Grants/Transfer/admin.grants.tmpl.transferees.html",
                    controller: "adminGrantTransfereeController as ctrl",
                    onEnter: () => {
                        currentContext.set("ADMINISTRATION.GRANTS.TRANSFERDETAILS.TRANSFEREES");
                    }
                })
            .state("TransferDetails",
                {
                    url: "/TransferDetails",
                    templateUrl: "/EM/Areas/Administration/Angular/Grants/Transfer/admin.grants.tmpl.transferDetails.html",
                    controller: "adminGrantTransferDetailsController as ctrl",
                    onEnter: () => {
                        currentContext.set("ADMINISTRATION.GRANTS.TRANSFERDETAILS.TRANSFERDETAILS");
                    }
                })
            .state("ConfirmTransfer",
                {
                    url: "/ConfirmTransfer",
                    templateUrl: "/EM/Areas/Administration/Angular/Grants/Transfer/admin.grants.tmpl.confirmTransfer.html",
                    controller: "adminGrantConfirmTransferController as ctrl",
                    onEnter: () => {
                        currentContext.set("ADMINISTRATION.GRANTS.TRANSFERDETAILS.CONFIRMTRANSFER");
                    }
                });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    grantsModule.config(routeConfig);
}
