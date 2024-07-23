(function () {

    angular.module("reports").controller("launchModernizeReportController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope"];
    function ctrlFn(reportSvc, $scope) {
        let ctrl = this;

        ctrl.reportService = reportSvc;
        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getGenerateDundasReport(reportSvc.reportCode);
        promise.then(function (response) {
            reportSvc.isInitialized.initialized = true;
            listenDundasReport(response.logonToken, response.companyId);
        });

        //Dundas script
        let dundasBIUrl = 'https://logidevng.certent.com/managed/';
        document.addEventListener("DOMContentLoaded", function (event) { });
        function listenDundasReport(dundasLogonToken, companyId) {
            let parmaters = [];
            if (isNullAndUndefined(companyId) == "N") {
                parmaters.push(new dundas.embed.ParameterValue("CompanyId", companyId));
            }

            let embedOptions = {
                dundasBIUrl: dundasBIUrl + "ViewsList",
                //controllerType: dundas.embed.ControllerType.DASHBOARD,
                //fileSystemId: null,
                logonTokenId: dundasLogonToken,
                //viewOptions: dundas.embed.ViewOptions.NONE,
                parameterValues: parmaters,
                //otherUrlParameterOptions: [new dundas.embed.UrlParameterOption("e", "true")],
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
