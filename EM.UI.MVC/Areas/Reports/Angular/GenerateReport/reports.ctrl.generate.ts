(function () {

    angular.module('reports').controller('reportGenerateController', ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "$window", "profileState", "roleEnum"];
    function ctrlFn(reportSvc, reportGatewaySvc, $window, profileState, roleEnum) {
        let vm = this;

        currentContext.set("REPORTS");

        vm.reportService = reportSvc;
        vm.gateway = reportGatewaySvc;
        vm.pageName = "All Reports";
        vm.actionList = [];
        vm.detailRelativeUrl = '';
        vm.roleId = profileState.storage.roleId;

        vm.columnDefs = vm.reportService.columnDefs;

        vm.onclickfunc = function (rowEntity) {
            if (rowEntity.reportCode === "FORM3921" || rowEntity.reportCode === "FORM3922") {
                $window.location = "/em/Reports/LaunchFormReport/" + rowEntity.reportCode;
            } else {
                $window.location = "/em/Reports/LaunchModernizeReport/" + rowEntity.reportCode;
            }
        };
        
        // things to pass into the directive local scope
        vm.gridScopeObjects = {
            detailClick: function(row) {
                vm.onclickfunc(row.entity);
            },
            favoriteClick: function (item) {
                item.isFavorite = !item.isFavorite;
                let promise = vm.gateway.updateFavorite(item);
            },
            showQuickLook: function (item) {
                let cshid = vm.reportService.getCSHID(item.reportCode);
                if (vm.roleId !== roleEnum.ESPP_Plan_Admin && vm.roleId !== roleEnum.ESPP_ACCOUNTING_ADMIN) {
                    MadCap.OpenHelp(cshid, null, null, null, "../help");
                } else {
                    MadCap.OpenHelp(cshid, null, null, null, "../help_espp");
                }
            }
        }

        // Data load
        let dataPromise = reportGatewaySvc.getAllModernizeReports();
        vm.datasourcePromise = dataPromise;

    }

})();