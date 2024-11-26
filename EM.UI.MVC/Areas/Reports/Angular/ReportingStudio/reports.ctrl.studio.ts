(function () {

    angular.module("reports").controller("reportingStudioController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "$scope", "uiAlertsService", "$sessionStorage"];
    function ctrlFn(reportSvc, reportGatewaySvc, $scope, uiAlertsService, $sessionStorage) {
        let ctrl = this;
        ctrl.reportService = reportSvc;
        ctrl.gateway = reportGatewaySvc;
        const LogiLogonSession = "LogiLogonSession";
        ctrl.changed = true;

        //For logi session alive
        ctrl.waitingTime = 15 * 60 * 1000;
        ctrl.lastTimeUpdate = new Date();

        const errorOccured = "Error occured. Please try again.";
        //Loading of Logi IFrame.
        reportSvc.isInitialized.initialized = false;
        //Calling api to get Logi session and setting it in session storage.
        let promiseLogiLogonSession = ctrl.reportService.getLogiLogonSession();
        promiseLogiLogonSession.then(function (response) {
            let promiseGetInfoForLogiReport = ctrl.reportService.getInfoForLogiReport();
            promiseGetInfoForLogiReport.then(function (response) {
                reportSvc.isInitialized.initialized = true;
                if (!ctrl.reportService.isNullOrEmptyOrUndefined(response.logiBaseUrl) &&
                    !ctrl.reportService.isNullOrEmptyOrUndefined($sessionStorage[LogiLogonSession].toString())) {
                    ctrl.listenLogiReport(response.logiBaseUrl);
                } else {
                    uiAlertsService.danger(errorOccured);
                }
            }).catch(function (error) {
                uiAlertsService.danger(error);
            });
        }).catch(function (error) {
            uiAlertsService.danger(error);
        });
        
        document.addEventListener("DOMContentLoaded", function (event) { });
        ctrl.listenLogiReport = function (logiBaseUrl) {
            let embedOptions = {
                dundasBIUrl: logiBaseUrl + "/managed",
                //controllerType: dundas.embed.ControllerType.DASHBOARD,
                //fileSystemId: logiReportId,
                sessionToken: $sessionStorage[LogiLogonSession],
                //viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
                //otherUrlParameterOptions: [new dundas.embed.UrlParameterOption("e", "false"), new dundas.embed.UrlParameterOption("vo", "viewonly")],
            };

            let dundasApp = dundas.embed.create(document.getElementById('ReportingStudioEmbed'), embedOptions);
            dundasApp.load();
        };

        //KeepAlive Logi Session
        ctrl.keepAliveLogiSession = setInterval(function () {
            let currTime = new Date();
            if (ctrl.getNextUpdateTime() <= currTime) {
                ctrl.gateway.keepAliveLogiSession()
                    .then(function () {
                        uiAlertsService.clearAlerts();
                        ctrl.lastTimeUpdate = currTime;
                    })
                    .catch(function () {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert('Session Timeout!!');
                    });
            }
        }, ctrl.waitingTime);

        ctrl.getNextUpdateTime = function () {
            return new Date(ctrl.lastTimeUpdate.getTime() + ctrl.waitingTime);
        };
    }
})();
