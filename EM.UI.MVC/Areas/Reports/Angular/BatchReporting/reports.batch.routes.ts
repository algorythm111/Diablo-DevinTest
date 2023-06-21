module reports {
    const routeConfig = ($stateProvider, $urlRouterProvider): void => {
        //$urlRouterProvider.when('', 'Admin');
        $urlRouterProvider.otherwise("Admin");

        $stateProvider.state("Admin",
            {
                url: "/Admin",
                templateUrl: "/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchAdmin.html",
                controller: "batchAdminCtrl as ctrl",
                onEnter: () => {
                    currentContext.set("REPORTS.BATCHREPORTING.BATCHADMINISTRATION");
                }
            });

        $stateProvider.state("Admin.Details",
            {
                url: "/Details/:id",
                //templateUrl: '/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchDetail.html',
                //controller: 'batchReportDetailsCtrl as ctrl'
                views: {
                    "main@Admin": {
                        templateUrl: "/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchDetail.html",
                        controller: "batchReportDetailsCtrl as ctrl",
                        resolve: {
                            batchReportId: [
                                "$stateParams", ($stateParams: ng.ui.IStateParamsService): void => {
                                    return $stateParams.id;
                                }
                            ]
                        }
                    }
                },
                onEnter: () => {
                    currentContext.set("REPORTS.BATCHREPORTING.BATCHADMINISTRATION.DETAILS");
                }
            });

        $stateProvider.state("Queue",
            {
                url: "/Queue",
                templateUrl: "/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchQueue.html",
                controller: "batchQueueCtrl as ctrl",
                onEnter: () => {
                    currentContext.set("REPORTS.BATCHREPORTING.BATCHQUEUE");
                }
            });
    };

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    batchReportsModule.config(routeConfig);
}
