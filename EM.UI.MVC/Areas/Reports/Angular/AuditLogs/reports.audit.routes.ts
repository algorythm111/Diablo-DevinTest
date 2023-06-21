module Reports {
    const routeConfig = ($stateProvider: ng.ui.IStateProvider, $urlRouteProvider: ng.ui.IUrlRouterProvider): void => {
        //$urlRouteProvider.when("", "Filters");
        $urlRouteProvider.otherwise("Filters");

        $stateProvider.state("Filters",
            {
                url: "/Filters",
                templateUrl: "/EM/Areas/Reports/Angular/AuditLogs/reports.audit.tmpl.auditFilters.html",
                controller: "auditFiltersController as ctrl",
                onEnter: () => {
                    currentContext.set("REPORTS.AUDITLOGS.FILTER");
                }
            });

        $stateProvider.state("Records",
            {
                url: "/Records",
                templateUrl: "/EM/Areas/Reports/Angular/AuditLogs/reports.audit.tmpl.auditRecords.html",
                controller: "auditRecordsController as ctrl",
                onEnter: () => {
                    currentContext.set("REPORTS.AUDITLOGS.RECORD");
                }
            });
    };

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    auditModule.config(routeConfig);
}
