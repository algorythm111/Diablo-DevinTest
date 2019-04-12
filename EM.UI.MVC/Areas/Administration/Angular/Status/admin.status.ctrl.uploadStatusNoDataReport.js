(function () {
    'use strict';

    angular.module("admin.status").controller("statusUploadStatusNoDataReportController", headerControlFunction);

    headerControlFunction.$inject = ["$uibModalInstance"];
    function headerControlFunction($uibModalInstance) {
        var me = this;

        me.close = function () {
            $uibModalInstance.dismiss();
        }
        

    }

})();