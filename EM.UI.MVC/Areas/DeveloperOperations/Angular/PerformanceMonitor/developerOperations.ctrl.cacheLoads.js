"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsCacheLoadsController", ctrlFn);
    ctrlFn.$inject = ["developeroperationsService", "$scope", "$q"];
    function ctrlFn(developeroperationsService, $scope, $q) {
        var me = this;
        var developerOperationsService = developeroperationsService;
        me.actionList = [];
        me.tableArray = [];
        me.endDate = new Date();
        me.startDate = new Date().setDate((new Date()).getDate() - 7);
        //column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'connectorName', displayName: 'BROKER NAME', visible: true },
            { field: 'companyName', displayName: 'COMPANY NAME', visible: true, filter: { type: 'select' } },
            { field: 'tableName', displayName: 'TABLE NAME', visible: true },
            { field: 'loadTime', displayName: 'LOAD TIME', visible: true },
            { field: 'loadStartTime', displayName: 'LOAD START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center' },
            { field: 'loadCompleteTime', displayName: 'LOAD COMPLETE TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center' }
        ];
        me.dataPager = getDataPager();
        function getDataPager() {
            return function (pageSize, pageNum) {
                var deferredValue = $q.defer();
                var dataPromise = developerOperationsService.getCacheLoads(pageNum, me.startDate, me.endDate);
                dataPromise.then(function (result) {
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            };
        }
        me.setCallingDataPagerFn = function (directiveFn) {
            me.callingDataPagerDirFn = directiveFn;
        };
        me.getData = function () {
            me.callingDataPagerDirFn();
        };
    }
})();
//# sourceMappingURL=developerOperations.ctrl.cacheLoads.js.map