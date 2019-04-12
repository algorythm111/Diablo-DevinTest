(function () {

    angular.module('reports').controller('reportFavoriteController', ctrlFn);

    ctrlFn.$inject = ["reportSvc", "reportGatewaySvc"];
    function ctrlFn(reportSvc, reportGatewaySvc) {
        var me = this;
        me.reportService = reportSvc;
        me.gateway = reportGatewaySvc;
        me.pageName = "Favorite Reports";
        me.actionList = [];
        me.detailRelativeUrl = '';

        me.columnDefs = me.reportService.columnDefs;

        // things to pass into the directive local scope
        me.gridScopeObjects = {
            favoriteClick: function (item) {
                item.isFavorite = !item.isFavorite;
                var promise = me.gateway.updateFavorite(item);
            },
            showQuickLook: function (item) {
                me.reportService.showQuickLook(item);
            }
        }

        // Data load
        var dataPromise = me.gateway.getFavoriteReports();
        me.datasourcePromise = dataPromise;

    }

})();