(function () {

    angular.module("reports").controller("launchModernizeReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService"];
    function ctrlFn(reportSvc, $scope, uiAlertsService) {
        let ctrl = this;
        ctrl.reportService = reportSvc;

        let pathArray = window.location.pathname.split("/");
        let reportId = pathArray.pop();

        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getGenerateDundasReport(reportId);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            listenDundasReport(response.logonToken, response.companyId, reportId);
        });
        promise.catch(function (error) {
            uiAlertsService.clearAlerts();
            if (angular.isDefined(error.data)) {
                uiAlertsService.addDanger(error.data.message + ": " + error.data.exceptionMessage); 
            }
        });

        //Dundas script
        let dundasBIUrl = 'https://logidevng.certent.com/managed/';
        document.addEventListener("DOMContentLoaded", function (event) { });
        function listenDundasReport(dundasLogonToken, companyId, symphonyReportId) {
            let parmaters = [];
            if (isNullAndUndefined(companyId) == "N") {
                parmaters.push(new dundas.embed.ParameterValue("CompanyId", companyId));
            }

            let embedOptions = {
                dundasBIUrl: dundasBIUrl,
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: symphonyReportId,
                logonTokenId: dundasLogonToken,
                viewOptions: dundas.embed.ViewOptions.VIEW_ONLY,
                parameterValues: parmaters,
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
    }
})();
