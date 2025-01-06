(() => {
    class AdminGrantsAwardsOutOfRangeDetailsController implements ng.IController {
        public awardsOutsideRangeOptions: any;
        public performanceFactorInput: any;
        public actionList: any[];

        static readonly $inject = ["$uibModalInstance", "$scope", "param"];
        
        constructor(
            private readonly $uibModalInstance: any, 
            private readonly $scope: any, 
            private readonly param: any
        ) {
            this.$scope.selectedRecords = [];
            this.awardsOutsideRangeOptions = {};
            this.awardsOutsideRangeOptions.data = angular.copy(param.data);
            this.performanceFactorInput = angular.copy(param.performanceFactor);

            this.awardsOutsideRangeOptions.columnDefs = [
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

            this.actionList = [];
        }

        //exit ui
        exit() {
            this.$uibModalInstance.dismiss();
        }
    }

    angular.module('admin.grants').controller('adminGrantsAwardsOutOfRangeDetailsController', AdminGrantsAwardsOutOfRangeDetailsController);
})();