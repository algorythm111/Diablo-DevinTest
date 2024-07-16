(function () {
    //"use strict";

    angular.module("reports").controller("reportDundasController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "$scope"];
    function ctrlFn(reportSvc, $scope) {
        var vm = this;
        vm.reportDundasId = "";

        var pathArray = window.location.pathname.split("/");
        var reportCode = pathArray.pop();
        if (reportCode === "") {
            reportCode = pathArray.pop();
        }
        vm.reportService = reportSvc;
        vm.reportDundasId = reportSvc.getDundasReport(reportCode);
    }
})();;
