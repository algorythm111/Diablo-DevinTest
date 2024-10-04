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
            if (!isNullOrEmptyOrUndefined(ctrl.logiReportId) && !isNullOrEmptyOrUndefined(response.logiBaseUrl) &&
                !isNullOrEmptyOrUndefined($sessionStorage["LogiLogonSession"].toString())) {
                listenLogiReport(ctrl.logiReportId, response.logiBaseUrl);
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
        function listenLogiReport(logiReportId, logiBaseUrl) {
            let embedOptions = {
                dundasBIUrl: logiBaseUrl + "/managed",
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: logiReportId,
                sessionToken: $sessionStorage["LogiLogonSession"],
                viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
                otherUrlParameterOptions: [new dundas.embed.UrlParameterOption("e", "false"),
                new dundas.embed.UrlParameterOption("vo", "viewonly")],
            };

            let dundasApp = dundas.embed.create(document.getElementById('GenerateBIReport'), embedOptions);
            dundasApp.load();
        };
        function isNullAndUndefined(value) {
            if (value == undefined || value == null || value == "undefined")
                return "Y";
            else
                return "N";
        };
        function isNullOrEmptyOrUndefined(value) {
            if (value == undefined || value == null || value == "undefined" || value.trim() == "")
                return true;
            else
                return false;
        };
    }
})();
