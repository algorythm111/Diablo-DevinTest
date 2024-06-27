(function () {
    'use strict';

    angular.module("admin.status").controller("statusBatchStatusController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$q", "$state", "$location", "$uibModal", "$confirm"];
    function headerControlFunction($scope, statusGateway, $q, $state, $location, $uibModal, $confirm) {
        var me = this;
        me.gateway = statusGateway;

        me.spinner = {
            active: true
        };

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Batch Status";

        me.$onInit = () => {
            me.dataPager();
        }

        // Data load
        me.dataPager = function (pageSize, pageNum) {
            var promise = me.gateway.getBatchStatusLogs(pageSize, pageNum);
            return promise;
        }

        me.delete = function () {
            var deletionIds = [];
            $scope.selectedBatchLogs.forEach(function (item) {
                deletionIds.push(item.batchNumber);
            });
            if (deletionIds.length === 0) {
                return;
            }
            me.spinner.active = true;
            var promises = [];
            deletionIds.forEach(function (item) {
                var delPromise = me.gateway.deleteBatchStatusLogs(item);
                promises.push(delPromise);
            });
            $q.all(promises)
                .then(function () {
                    me.spinner.active = false;
                    $state.reload();
                });
        }

        me.refresh = function () {
            $state.reload();
        }

        me.actionList = [
            {
                displayName: 'Delete Selected',
                action: me.delete,
                safeForReadOnly: false
            },
            {
                displayName: "Refresh",
                action: me.refresh,
                //safeForReadOnly: false
            }];

        $scope.selectedBatchLogs = [];

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'batchNumber', displayName: 'BATCH NUMBER', visible: true, type: 'number' },
            { field: 'batchType', displayName: 'BATCH TYPE', visible: true },
            { field: 'triggeredBy', displayName: 'TRIGGERED BY', visible: true },
            { field: 'planName', displayName: 'PLAN NAME', visible: true },
            { field: 'planId', displayName: 'PLAN ID', visible: true, type: 'number' },
            { field: 'startTime', displayName: 'START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'endTime', displayName: 'END TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'status', displayName: 'STATUS', visible: true },
            { field: 'statusRemarks', displayName: 'STATUS REMARKS', visible: true, minWidth: 250 },
            {
                field: "downloadFile", displayName: 'DOWNLOAD REPORT ', visible: true, cellTemplate:
                    "<div>" +
                    "<i class=\"glyphicon glyphicon-download-alt\" title=\"Download Report\">&nbsp;</i>" +
                    "</div>"
            }
        ];

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            return origData;
        }
    }

})();