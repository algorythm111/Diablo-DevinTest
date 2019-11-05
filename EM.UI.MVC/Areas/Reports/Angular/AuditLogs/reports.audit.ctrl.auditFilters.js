
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditFiltersController', dirFn);

    dirFn.$inject = ["$state", "auditSvc"];

    function dirFn($state, auditSvc) {
        var vm = this;
        vm.service = auditSvc;
        vm.service.currentState = $state;
        vm.service.isInitialized = false;
        if (!vm.service.currentNode) {
            $state.go("Trees");
        }
        vm.nodeItem = null;
        vm.filters = []; 
        vm.selectButtonDisable = true;
        vm.unselectButtonDisable = true;
        vm.previouslySelectedIndex = -1;
        vm.defaultCols = [];
        vm.availableColumns = [];
        vm.selectedColumns = [];
        vm.currentSelectedColumns = [];
        vm.currentAvailableColumns = [];

        if (vm.service.currentNode) {
            vm.nodeItem = vm.service.currentNode.nodeDataItem;
        }

        while (vm.nodeItem !== null) {
            vm.filters.push(vm.nodeItem.data);
            vm.filters.reverse();
            vm.nodeItem = vm.nodeItem.parent;
        }

        if (vm.service.previousNode === null || vm.service.currentNode.nodeDataItem.data.name !== vm.service.previousNode.nodeDataItem.data.name) {
            var loadPromise = vm.service.loadColmnDef();
            loadPromise.then(function (results) {
                var buildColumns = [];
                vm.service.selectedCols = [];
                results.data.forEach(function (item) {
                    buildColumns.push({
                        field: item.columN_NAME.toLowerCase(),
                        displayName: item.columN_NAME,
                        visible: true,
                    });
                    vm.service.dataTypes[item.columN_NAME] = item.datA_TYPE;
                    vm.service.selectedCols.push(item.columN_NAME);
                });
                vm.service.columnDefs = buildColumns;
                vm.defaultCols = vm.service.selectedCols.slice();
                vm.service.availableCols = getAvailableColumns(vm.service.columnDefs, vm.service.selectedCols);
                vm.service.isInitialized = true;
                vm.service.previousNode = vm.service.currentNode;
            });
        } else {
            vm.service.selectedCols = [];
            vm.service.columnDefs.forEach(function (item) {
                if (item.visible) {
                    vm.service.selectedCols.push(item.displayName);
                }
            });
            vm.service.availableCols = getAvailableColumns(vm.service.columnDefs, vm.service.selectedCols);
            vm.service.isInitialized = true;
        }

        function getAvailableColumns(columnDefs, selectedCols) {
            var cols = [];
            for (var i = 0; i < columnDefs.length; i++) {
                var col1 = columnDefs[i].displayName;
                var flag = true;
                for (var j = 0; j < selectedCols.length; j++) {
                    var col2 = selectedCols[j];
                    if (angular.equals(col1, col2)) {
                        flag = false;
                        break;
                    }
                }
                if (flag) {
                    cols.push(columnDefs[i].displayName);
                }
            }
            return cols;
        }

        vm.clickAvailableColumn = function(column, $event) {
            var columnsToAdd = [];
            if ($event.shiftKey && vm.previouslySelectedIndex !== -1) {
                var firstIndex = vm.previouslySelectedIndex;
                var secondIndex = vm.service.availableCols.indexOf(column);
                if (vm.service.availableCols.indexOf(column) < vm.previouslySelectedIndex) {
                    var temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                columnsToAdd = vm.service.availableCols.slice(firstIndex, secondIndex + 1);
            } else {
                if (!$event.ctrlKey) {
                    vm.currentAvailableColumns = [];
                }
                columnsToAdd.push(column);
            }
            vm.previouslySelectedIndex = vm.service.availableCols.indexOf(column);
            columnsToAdd.forEach(function(column) {
                if (vm.currentAvailableColumns.indexOf(column) > -1) {
                    var index = vm.currentAvailableColumns.indexOf(column);
                    if (!$event.shiftKey) {
                        vm.currentAvailableColumns.splice(index, 1);
                    }
                } else {
                    vm.currentAvailableColumns.push(column);
                }
            });
        };

        vm.clickSelectedColumn = function(column, $event) {
            var columnsToAdd = [];
            if ($event.shiftKey && vm.previouslySelectedIndex !== -1) {
                var firstIndex = vm.previouslySelectedIndex;
                var secondIndex = vm.service.selectedCols.indexOf(column);
                if (vm.service.selectedCols.indexOf(column) < vm.previouslySelectedIndex) {
                    var temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                columnsToAdd = vm.service.selectedCols.slice(firstIndex, secondIndex + 1);
            } else {
                if (!$event.ctrlKey) {
                    vm.currentSelectedColumns = [];
                }
                columnsToAdd.push(column);
            }
            vm.previouslySelectedIndex = vm.service.selectedCols.indexOf(column);
            columnsToAdd.forEach(function(column) {
                if (vm.currentSelectedColumns.indexOf(column) > -1) {
                    var index = vm.currentSelectedColumns.indexOf(column);
                    if (!$event.shiftKey) {
                        vm.currentSelectedColumns.splice(index, 1);
                    }
                } else {
                    vm.currentSelectedColumns.push(column);
                }
            });
        };

        vm.selectAvailableColumn = function() {
            if (vm.currentAvailableColumns.length > 0) {
                vm.currentAvailableColumns.forEach(function(column) {
                    vm.service.selectedCols.push(column);
                    var removalIndex = vm.service.availableCols.indexOf(column);
                    vm.service.availableCols.splice(removalIndex, 1);
                });
                vm.selectButtonDisable = true;
                vm.unselectButtonDisable = false;
                vm.currentSelectedColumns = vm.currentAvailableColumns;
                vm.currentAvailableColumns = [];
            }
            vm.previouslySelectedIndex = -1;
        };

        vm.unselectSelectedColumn = function() {
            if (vm.currentSelectedColumns.length > 0) {
                vm.currentSelectedColumns.forEach(function(column) {
                    vm.service.availableCols.push(column);
                    var removalIndex = vm.service.selectedCols.indexOf(column);
                    vm.service.selectedCols.splice(removalIndex, 1);

                });
                vm.selectButtonDisable = false;
                vm.unselectButtonDisable = true;
                vm.currentAvailableColumns = vm.currentSelectedColumns;
                vm.currentSelectedColumns = [];
            }
            vm.previouslySelectedIndex = -1;
        };

        vm.reset = function() {
            vm.service.selectedCols = vm.defaultCols;
            vm.service.availableCols = [];
        };

    }
})();