(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsAwardsOutOfRangeDetailsController', ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "$scope", "param"];
    function ctrlFn($uibModalInstance, $scope, param) {

        var vm = this;

        $scope.selectedRecords = [];

        vm.awardsOutsideRangeOptions = {};
        vm.awardsOutsideRangeOptions.data = angular.copy(param.data);
        vm.performanceFactorInput = angular.copy(param.performanceFactor);

        vm.awardsOutsideRangeOptions.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false, minWidth: 150 }, // participant name
            { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 180 },
            { field: 'vestDate', displayName: 'VEST DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'minPerformanceFactor', displayName: 'MIN PERFORMANCE FACTOR', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18' },
            { field: 'maxPerformanceFactor', displayName: 'MAX PERFORMANCE FACTOR', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18' }
        ];

        vm.actionList = [];

        //exit ui
        vm.exit = function () {
            $uibModalInstance.dismiss();
        };

    };

})();