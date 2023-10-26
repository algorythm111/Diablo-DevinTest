(function () {
    //"use strict";

    angular.module("reports").controller("reportDundasController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope"];
    function ctrlFn(reportSvc, $scope) {
        var vm = this;
        vm.reportDundasId = "";

        //vm.ViewOnly = dundas.embed.ViewOptions.VIEW_ONLY;

        var pathArray = window.location.pathname.split("/");
        var reportCode = pathArray.pop();
        if (reportCode === "") {
            reportCode = pathArray.pop();
        }
        vm.reportService = reportSvc;
        vm.reportDundasId = reportSvc.getDundasReportId(reportCode);

        //vm.dundasIntegration = function () {
        //    var dundasBIUrl = 'https://engspl5.certent.com/PocInstance/';
        //    document.addEventListener("DOMContentLoaded", function (event) {
        //        var embedOptions = {
        //            dundasBIUrl: dundasBIUrl,
        //            controllerType: dundas.embed.ControllerType.REPORT,
        //            fileSystemId: { vm.reportDundasId },
        //            //'ccf2f1dd-110a-4c3a-aab5-00acc27e35d3',
        //            viewOptions: dundas.embed.ViewOptions.VIEW_ONLY
        //        };

        //        var dundasApp = dundas.embed.create(document.getElementById('DundasBIReport'), embedOptions);
        //        dundasApp.load();
        //    });
        //}
    }
})();;
