(function () {
    'use strict';

    angular.module("admin.status").controller("statusHRPCIntegrationsController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "$location", "statusGateway", "$uibModal", "$q"];
    function headerControlFunction($scope, $location, statusGateway, $uibModal, $q) {
        var me = this;
        me.gateway = statusGateway;

        me.spinner = {
            active: true
        };

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "HRPC Integration (Import)";

        me.uploadStatus = function () {
            window.location.href = "/em/Administration/Status/Index#/UploadStatus";
        }

        me.actionList = [
            {
                displayName: "Upload Status",
                action: me.uploadStatus
            }
        ];

        var defer = $q.defer();
        var filterOptionsPromise = me.gateway.getHRPCimportOptions();

        filterOptionsPromise.then(function (result) {
            var filterOptionsObj = [];
            filterOptionsObj.push({ id: 'providerName', value: result.provider });
            filterOptionsObj.push({ id: 'integrationStatus', value: result.status });
            defer.resolve(filterOptionsObj);
        });
        me.serverFilters = defer.promise;

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'timestamp', width: 200, displayName: 'TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy HH:mm:ss"', type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true },
            { field: 'providerName', width: 250, displayName: 'PROVIDER', visible: true, filter: { type: 'select' } },
            { field: 'datasetName', width: 250, displayName: 'DATASET NAME', visible: true },
            { field: 'integrationStatus', width: 250, displayName: 'STATUS', visible: true, filter: { type: 'select' } },
            { field: 'message', displayName: 'MESSAGE', visible: true, minWidth: 500, cellTemplate: '<div class="ui-grid-cell-contents" title="{{row.entity.message}}">{{row.entity.message}}</div>' },
            { field: 'errorCount', width: 150, displayName: 'FILE ERRORS', visible: true, type: 'number', cellTemplate: '<div class="ui-grid-cell-contents"><a href="" ng-if="row.entity.errorCount > 0">{{row.entity.errorCount}}</a><span ng-if="row.entity.errorCount == 0">{{row.entity.errorCount}}</span></div>' }
        ];

        me.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            if (angular.isUndefined(theDate)) {
                theDate = new Date();
            }

            var promise = me.gateway.getHRPCevents(pageSize, pageNum, filters, sort);
            return promise;
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.integrationerrordetail.html";

        // the grid will use this function to fire on-click
        me.onclickfunc = function (row) {
            if (row.errorCount === 0) {
                return;
            }
            var modalInstance = $uibModal.open({
                templateUrl: detailTemplate,
                controller: 'statusIntgErrorModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    intg: function () { return row.runId; }
                }
            });
            modalInstance.result.then(function (result) {
                return;
            });
        }
    }

})();