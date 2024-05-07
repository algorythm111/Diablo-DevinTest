(function () {

    angular.module("reports").controller("modernizeReportBuilderController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope"];
    function ctrlFn(reportSvc, $scope) {
        var ctrl = this;

        ctrl.reportService = reportSvc;
        reportSvc.isInitialized.initialized = false;
        var promise = reportSvc.getCustomizeDundasReport(reportSvc.reportCode);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            listenDundasReport(response.logonToken, response.sessionId, response.companyId);
        });

        //Dundas script
        var dundasBIUrl = 'https://emdevfea1.certent.com/PocInstance/';
        document.addEventListener("DOMContentLoaded", function (event) { });
        function listenDundasReport(dundasLogonToken, sessionId, companyId) {
            let parmaters = [];
            if (isNullAndUndefined(sessionId) == "N") {
                parmaters.push(new dundas.embed.ParameterValue("SessionId", sessionId));
            }
            if (isNullAndUndefined(companyId) == "N") {
                parmaters.push(new dundas.embed.ParameterValue("CompanyId", companyId));
            }

            let embedOptions = {
                dundasBIUrl: dundasBIUrl,
                controllerType: dundas.embed.ControllerType.DASHBOARD,
                fileSystemId: null,
                logonTokenId: dundasLogonToken,
                viewOptions: dundas.embed.ViewOptions.NONE,
                parameterValues: [
                    new dundas.embed.ParameterValue("SessionId", sessionId),
                    new dundas.embed.ParameterValue("CompanyId", companyId),
                ],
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
