(function () {

    angular.module("reports").controller("launchLogiReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService", "$sessionStorage"];
    function ctrlFn(reportSvc, $scope, uiAlertsService, $sessionStorage) {
        let ctrl = this;
        ctrl.reportService = reportSvc;

        let pathArray = window.location.pathname.split("/");
        ctrl.logiReportId = pathArray.pop();

        //Loading of Logi IFrame.
        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getInfoForLogiReport();
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            if (!ctrl.reportService.isNullOrEmptyOrUndefined(ctrl.logiReportId) && !ctrl.reportService.isNullOrEmptyOrUndefined(response.logiBaseUrl) &&
                !ctrl.reportService.isNullOrEmptyOrUndefined($sessionStorage["LogiLogonSession"].toString())) {
                ctrl.listenLogiReport(ctrl.logiReportId, response.logiBaseUrl);
            } else {
                uiAlertsService.danger("Error occured. Please try again.");
            }
        });
        promise.catch(function (error) {
            if (angular.isDefined(error.data)) {
                uiAlertsService.danger(error);
            }
        });

        document.addEventListener("DOMContentLoaded", function (event) { });
        ctrl.listenLogiReport = function(logiReportId, logiBaseUrl) {
            let embedOptions = {
                dundasBIUrl: logiBaseUrl + "/managed",
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: logiReportId,
                sessionToken: $sessionStorage[ctrl.reportService.LogiLogonSession],
                viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
                otherUrlParameterOptions: [new dundas.embed.UrlParameterOption("e", "false"),
                new dundas.embed.UrlParameterOption("vo", "viewonly")],
            };

            let dundasApp = dundas.embed.create(document.getElementById('GenerateBIReport'), embedOptions);
            dundasApp.load();
        };
    }
})();
