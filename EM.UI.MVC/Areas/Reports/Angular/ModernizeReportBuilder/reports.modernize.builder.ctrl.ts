(function () {

    angular.module("reports").controller("modernizeReportBuilderController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope", "uiAlertsService"];
    function ctrlFn(reportSvc, $scope, uiAlertsService) {
        let ctrl = this;

        ctrl.reportService = reportSvc;
        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getCustomizeDundasReport(reportSvc.reportCode);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            listenDundasReport(response.logonToken, response.companyId, response.symphonyManagedUrl);
        });
        promise.catch(function (error) {
            if (angular.isDefined(error.data)) {
                uiAlertsService.danger(error);
            }
        });
        
        document.addEventListener("DOMContentLoaded", function (event) { });
        function listenDundasReport(dundasLogonToken, companyId, symphonyManagedUrl) {
            let parmaters = [];
            if (isNullAndUndefined(companyId) == "N") {
                parmaters.push(new dundas.embed.ParameterValue("CompanyId", companyId));
            }

            let embedOptions = {
                dundasBIUrl: symphonyManagedUrl,
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: null,
                logonTokenId: dundasLogonToken,
                viewOptions: dundas.embed.ViewOptions.NONE,
                parameterValues: parmaters,
                otherUrlParameterOptions: [new dundas.embed.UrlParameterOption("e", "true")],
            };

            let dundasApp = dundas.embed.create(document.getElementById('CustomizeBIReport'), embedOptions);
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
