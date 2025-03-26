module admin.status {
    const clientBaseUrl = "/Administration/Status/Index";
    
    const routeMapping = [
        { url: 'ExerciseApprovals', route: 'ADMINISTRATION.STATUS.EXERCISEAPPROVALS'},
        { url: 'UploadStatus', route: 'ADMINISTRATION.STATUS.UPLOADSTATUS'},
        { url: 'Section16EventLog', route: 'ADMINISTRATION.STATUS.SECTION16EVENTLOG'},
        { url: 'BrokerInterface', route: 'ADMINISTRATION.STATUS.BROKERINTERFACE'},
        { url: 'ESPPIntegrations', route: 'ADMINISTRATION.STATUS.ESPPINTEGRATIONS'},
        { url: 'EsppNGIntegrations', route: 'ADMINISTRATION.STATUS.ESPPNGINTEGRATIONS'},
        { url: 'ESPPExportFilter', route: 'ADMINISTRATION.STATUS.ESPPEXPORTFILTER'},
        { url: 'Integrations', route: 'ADMINISTRATION.STATUS.INTEGRATIONS'},
        { url: 'HRPCIntegrations', route: 'ADMINISTRATION.STATUS.HRPCINTEGRATIONS'},
        { url: 'Orders', route: 'ADMINISTRATION.STATUS.ORDERS'},
        { url: 'PreclearanceRequests', route: 'ADMINISTRATION.STATUS.PRECLEARANCEREQUESTS'},
        { url: 'BatchStatus', route: 'ADMINISTRATION.STATUS.BATCHSTATUS'},
        { url: 'ImportStatus', route: 'ADMINISTRATION.STATUS.IMPORTSTATUS'}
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

        $stateProvider.state("ExerciseApprovals", {
            url: "/ExerciseApprovals",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.exerapprovals.html",
            controller: "statusExerApprovalsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.EXERCISEAPPROVALS");
            }
        });

        $stateProvider.state("UploadStatus", {
            url: "/UploadStatus",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.uploadstatus.html",
            controller: "statusUploadStatusController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.UPLOADSTATUS");
            }
        });

        $stateProvider.state("Section16EventLog", {
            url: "/Section16EventLog",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.s16eventlog.html",
            controller: "statusS16EventLogController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.SECTION16EVENTLOG");
            }
        });

        $stateProvider.state("BrokerInterface", {
            url: "/BrokerInterface",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.brokerinterface.html",
            controller: "statusBrokerInterfaceController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE");
            }
        });

        $stateProvider.state("ESPPIntegrations", {
            url: "/ESPPIntegrations",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.esppintegrations.html",
            controller: "esppIntegrationsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.ESPPINTEGRATIONS");
            }
        });

        $stateProvider.state("EsppNGIntegrations", {
            url: "/EsppNGIntegrations",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.esppngintegrations.html",
            controller: "esppNGIntegrationsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.ESPPNGINTEGRATIONS");
            }
        });

        $stateProvider.state("ESPPExportFilter", {
            url: "/ESPPExportFilter",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.esppexportfilter.html",
            controller: "esppExportFilterController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.ESPPEXPORTFILTER");
            }
        });

        $stateProvider.state("Integrations", {
            url: "/Integrations",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.integrations.html",
            controller: "statusIntegrationsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.INTEGRATIONS");
            }
        });

        $stateProvider.state("HRPCIntegrations", {
            url: "/HRPCIntegrations",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.hrpcintegrations.html",
            controller: "statusHRPCIntegrationsController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.HRPCINTEGRATIONS");
            }
        });

        $stateProvider.state("Orders", {
            url: "/Orders",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.orders.html",
            controller: "statusOrdersyController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.ORDERS");
            }
        });

        $stateProvider.state("PreclearanceRequests", {
            url: "/PreclearanceRequests",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.preclearancerequests.html",
            controller: "statusPreclearanceController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.PRECLEARANCEREQUESTS");
            }
        });

        $stateProvider.state("BatchStatus", {
            url: "/BatchStatus",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.batchstatus.html",
            controller: "statusBatchStatusController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.BATCHSTATUS");
            }
        });

        $stateProvider.state("ImportStatus", {
            url: "/ImportStatus",
            templateUrl: "/EM/Areas/Administration/Angular/Status/admin.status.tmpl.importstatus.html",
            controller: "ImportStatusController as ctrl",
            onEnter: () => {
                currentContext.set("ADMINISTRATION.STATUS.IMPORTSTATUS");
            }
        });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    statusModule.config(routeConfig);
}
