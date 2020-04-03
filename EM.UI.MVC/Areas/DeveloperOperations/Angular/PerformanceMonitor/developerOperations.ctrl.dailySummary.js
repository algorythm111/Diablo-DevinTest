"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsDailySummaryController", ctrlFn);
    ctrlFn.$inject = ["developeroperationsService", "$scope", "$q"];
    function ctrlFn(developeroperationsService, $scope, $q) {
        var me = this;
        var developerOperationsService = developeroperationsService;
        me.actionList = [];
        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'queueLength', displayName: 'QUEUE LENGTH', visible: true },
            { field: 'timeSegment', displayName: 'TIME SEGMENT', visible: true }
        ];
        me.dataPager = getDataPager();
        function getDataPager() {
            return function (pageSize, pageNum) {
                var deferredValue = $q.defer();
                var dataPromise = developerOperationsService.getDailySummary(pageNum);
                dataPromise.then(function (result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            };
        }
    }
})();
//# sourceMappingURL=developerOperations.ctrl.dailySummary.js.map