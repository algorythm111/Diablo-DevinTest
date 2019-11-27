(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["auditSvc", "$scope", "$uibModal", "$state", "$location", "$sessionStorage"];
    function dirFn(auditSvc, $scope, $uibModal, $state, $location, $sessionStorage) {
        var vm = this;
        vm.service = auditSvc;
        vm.actionList = [];
        vm.columnDefs = [];
        vm.filters = {};
        $scope.selectedRows = { rows: [] };


        //vm.updateSelectedTable = function () {
        //    $state.reload();
        //}
        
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

        vm.dataPager = function(pageSize, pageNum, asOfDate, filters, sort) { 
            if (!filters) {
                filters = vm.filters;
            }
            var promise = vm.service.loadAuditRecords(pageSize, pageNum, filters, sort);
            return promise;
        };

        vm.init = function() {
            // Remove cached data
            var storagePrefix = "ui-grid-" + $location.absUrl();
            $sessionStorage[storagePrefix] = {
                availableCols: [],
                columnDefs: [],
                selectedCols: []
            };

            Object.entries(vm.service.filterValues).forEach(function(keyVal) {
                if (keyVal[0] && keyVal[1] && (vm.service.nodeSelected.nodeDataItem.data.keys.includes(keyVal[0]) || ['transdate', 'ahloginid', 'firstname', 'lastname'].includes(keyVal[0]))) {
                    if (keyVal[0] === "transdate") {
                        vm.filters[keyVal[0]] = keyVal[1];
                    } else {
                        vm.filters[keyVal[0]] = [keyVal[1]];
                    }
                } 
            });

            vm.service.loadColumnDef().then(function (results) {
                results.data.forEach(function (item) {
                    var column;
                    if (item.columN_NAME.toLowerCase() === 'transdate') {
                        column = {
                            field: item.columN_NAME.toLowerCase(),
                            displayName: item.columN_NAME,
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: "date: MM/dd/yyyy",
                            type: "date",
                            cellClass: 'grid-align-center',
                            headerCellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150,
                            width: "*"
                        };
                    } else {
                        column = {
                            field: item.columN_NAME.toLowerCase(),
                            displayName: item.columN_NAME,
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150,
                            width: "*"
                        };
                    }
                    vm.columnDefs.push(column);
               });
            }).catch(function(){}
            ).finally(function(){
                vm.service.isInitialized = true;
            }); 
        };

        if(!vm.service.nodeSelected) {
            $state.go('Filters');
        } else {
            vm.init();
        }
    }
})();