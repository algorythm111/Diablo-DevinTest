(function () {

    angular.module("reports").controller("launchLogiReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService"];
    function ctrlFn(reportSvc, $scope, uiAlertsService) {
        let ctrl = this;
        ctrl.reportService = reportSvc;

        let pathArray = window.location.pathname.split("/");
        let logiReportId = pathArray.pop();

        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getGenerateLogiReport(logiReportId);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            listenLogiReport(response.logiLogonTokenId, response.companyId, logiReportId, response.logiBaseUrl);
        });
        promise.catch(function (error) {
            if (angular.isDefined(error.data)) {
                uiAlertsService.danger(error); 
            }
        });
        
        document.addEventListener("DOMContentLoaded", function (event) { });
        function listenLogiReport(logiLogonTokenId, companyId, logiReportId, logiBaseUrl) {
            let parmaters = [];
            if (isNullAndUndefined(companyId) == "N") {
                parmaters.push(new dundas.embed.ParameterValue("CompanyId", companyId));
            }

            let embedOptions = {
                dundasBIUrl: logiBaseUrl + "/managed",
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: logiReportId,
                logonTokenId: logiLogonTokenId,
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
