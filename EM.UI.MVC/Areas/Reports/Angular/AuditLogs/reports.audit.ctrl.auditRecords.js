(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["auditSvc", "$scope", "$uibModal", "$state", "$location", "$sessionStorage"];
    function dirFn(auditSvc, $scope, $uibModal, $state, $location, $sessionStorage) {
        var vm = this;
        vm.service = auditSvc;
        vm.actionList = [];
        vm.columnDefs = [{
                            field: 'audid', 
                            displayName: 'Audid',
            visible: true, enableColumnMenu: false 
        }];
        vm.filters = {};
        $scope.selectedRows = { rows: [] };

        if (!vm.service.currentNode) {
            $state.go("Filters");
        } else {
            vm.service.isInitialized = false;
        }

        vm.updateSelectedTable = function () {
            $state.reload();
        }
        
        vm.documentDetail = function (rowEntity) {
            /*var columns = [];
            Object.keys(rowEntity).forEach(function (val) {
                 columns.push(val);
            });*/

            $uibModal.open({
                templateUrl: "/em/Areas/Reports/Angular/AuditLogs/reports.audit.modal.auditRecordDetails.html",
                controller: "auditRecordDetailsController",
                controllerAs: "ctrl",
                keyboard: false,
                size: 'medium',
                resolve: {
                    record: function () {
                        return rowEntity;
                    },
                    columns: function () {
                        return Object.keys(rowEntity);
                    }
                }
            });
        };

        vm.dataPager =  function (pageSize, pageNum, asOfDate, filters, sort) {
            if (vm.filters) {
                // Add intial filters
            }
            var promise = vm.service.loadAuditRecords(pageSize, pageNum, filters);
            return promise;
        }

        vm.init = function () {
            // Testing login page after this, throws error if not done right
            var storagePrefix = "ui-grid-" + $location.absUrl();
            // $sessionStorage[storagePrefix] = null;
            Object.keys(storagePrefix)
                    .forEach(function(val) {
                        if (val.indexOf("_filter") > -1) {
                            uiGridStorage[val] = null;
                        }
                    });

            Object.values(vm.service.filterValues).forEach(function(entry) {
                Object.entries(entry).forEach(function (keyVal) {
                    if (keyVal[0] && keyVal[1]) {
                        vm.filters[keyVal[0]] = [keyVal[1]];
                    };
                });
            });

            vm.service.loadColumnDef().then(function (results) {
               results.data.forEach(function(item, index) {
                    vm.columnDefs.push(
                        { 
                            field: item.columN_NAME.toLowerCase(), 
                            displayName: item.columN_NAME,
                            visible: true
                        },
                    );
               });
            }).catch(function(err){}
            ).finally(function(){
                vm.service.isInitialized = true;
            });
        
        }

        vm.init();
    }
})();