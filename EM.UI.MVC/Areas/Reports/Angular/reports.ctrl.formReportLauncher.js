(function () {
    //"use strict";

    angular.module("reports").controller("formReportLauncherController", ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "$scope", "$uibModal", "uiGridConstants", "uiAlertsService", "downloadFileSvc", "validationService", "profileState"];
    function ctrlFn(reportSvc, reportGatewaySvc, $scope, $uibModal, uiGridConstants, uiAlertsService, downloadFileSvc, validationService, profileState) {

        uiAlertsService.clearAlerts();

        var vm = this;

        var pathArray = window.location.pathname.split("/");
        var reportCode = pathArray.pop();
        if (reportCode === "") {
            reportCode = pathArray.pop();
        }
        vm.reportService = reportSvc;
        reportSvc.initializeFormReportData(reportCode);
        vm.roleId = profileState.storage.roleId;
        if (vm.reportService.reportCode !== reportCode) {
            vm.reportService.initializeData(reportCode);
        };
        vm.quickLook = function () {
            var cshid = vm.reportService.getCSHID(vm.reportService.reportCode);
            if (vm.roleId !== 23 && vm.roleId !== 30741) {
                MadCap.OpenHelp(cshid, null, null, null, "../../help");
            } else {
                MadCap.OpenHelp(cshid, null, null, null, "../../help_espp");
            }
        };
        

        }


    

})();;
