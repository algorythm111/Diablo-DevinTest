(function () {

    angular.module('reports').controller('reportAllController', ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc", "$window", "profileState"];
    function ctrlFn(reportSvc, reportGatewaySvc, $window, profileState) {
        var me = this;

        currentContext.set("REPORTS");

        me.reportService = reportSvc;
        me.gateway = reportGatewaySvc;
        me.pageName = "All Reports";
        me.actionList = [];
        me.detailRelativeUrl = '';
        me.roleId = profileState.storage.roleId;

        me.columnDefs = me.reportService.columnDefs;

        me.onclickfunc = function (rowEntity) {
            if (rowEntity.reportCode === "FORM3921" || rowEntity.reportCode === "FORM3922") {
                $window.location = "/em/Reports/LaunchFormReport/" + rowEntity.reportCode;
            } else {
                $window.location = "/em/Reports/LaunchReport/" + rowEntity.reportCode;
            }
        };

        // things to pass into the directive local scope
        me.gridScopeObjects = {
            detailClick: function(row) {
                me.onclickfunc(row.entity);
            },
            favoriteClick: function (item) {
                item.isFavorite = !item.isFavorite;
                var promise = me.gateway.updateFavorite(item);
            },
            showQuickLook: function (item) {
                var cshid = me.reportService.getCSHID(item.reportCode);
                if (me.roleId !== 23 && me.roleId !== 30741) {
                    MadCap.OpenHelp(cshid, null, null, null, "../help");
                } else {
                    MadCap.OpenHelp(cshid, null, null, null, "../help_espp");
                }
            }
        }

        // Data load
        var dataPromise = reportGatewaySvc.getAllAvailableReports();
        me.datasourcePromise = dataPromise;

    }

})();