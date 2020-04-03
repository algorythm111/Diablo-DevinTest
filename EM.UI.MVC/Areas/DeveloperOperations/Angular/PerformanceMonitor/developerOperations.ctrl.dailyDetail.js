"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsDailyDetailController", ctrlFn);
    ctrlFn.$inject = ["developeroperationsService", "$scope", "$q"];
    function ctrlFn(developeroperationsService, $scope, $q) {
        var me = this;
        var developerOperationsService = developeroperationsService;
        me.actionList = [];
        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'transferTypeCode', displayName: 'TRANSFER TYPE CODE', visible: true },
            { field: 'connectorName', displayName: 'BROKER NAME', visible: true },
            { field: 'companyName', displayName: 'COMPANY NAME', visible: true },
            { field: 'connectorTypeCode', displayName: 'CONNECTOR TYPE CODE', visible: true },
            { field: 'timeSegment', displayName: 'TIME SEGMENT', visible: true },
            { field: 'processingTime', displayName: 'PROCESSING TIME', visible: true },
            { field: 'startTime', displayName: 'START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center' },
            { field: 'endTime', displayName: 'END TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center' }
        ];
        me.dataPager = getDataPager();
        function getDataPager() {
            return function (pageSize, pageNum) {
                var deferredValue = $q.defer();
                var dataPromise = developerOperationsService.getDailyDetail(pageNum);
                dataPromise.then(function (result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            };
        }
    }
})();
//# sourceMappingURL=developerOperations.ctrl.dailyDetail.js.map