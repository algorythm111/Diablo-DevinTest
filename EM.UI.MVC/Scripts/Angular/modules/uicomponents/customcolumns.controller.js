(function() {
    angular.module('uic').controller('customColumnController', customColControllerFn);

    customColControllerFn.$inject = ["$uibModalInstance", "$scope", "$sessionStorage", "$location", "selectedCols", "columnDefs", "defaultCols", "$rootScope"];
    function customColControllerFn($uibModalInstance, $scope, $sessionStorage, $location, selectedCols, columnDefs, defaultCols, $rootScope) {
        var me = this;
        var storagePrefix = "ui-grid-" + $location.absUrl();
        me.selectedColumns = selectedCols;
        me.columnDefs = columnDefs;
        me.defaultColumns = defaultCols;
        me.storage = $sessionStorage[storagePrefix];
        me.selectButtonDisable = true;
        me.unselectButtonDisable = true;
        me.availableColumns = getAvailableColumns(columnDefs, selectedCols);
        me.previouslySelectedIndex = -1;
        function getAvailableColumns(columnDefs, selectedCols) {
            var cols = [];
            for (var i=0; i < columnDefs.length; i++) {
                var col1 = columnDefs[i].displayName;
                if (columnDefs[i].removeFromAvailable)
                    continue;
                var flag = true;
                for (var j=0; j < selectedCols.length; j++) {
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
        me.currentSelectedColumns = [];
        me.currentAvailableColumns = [];
        me.clickAvailableColumn = function (column, $event) {
            var columnsToAdd = [];
            if ($event.shiftKey && me.previouslySelectedIndex != -1) {
                var firstIndex = me.previouslySelectedIndex;
                var secondIndex = me.availableColumns.indexOf(column);
                if (me.availableColumns.indexOf(column) < me.previouslySelectedIndex) {
                    var temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                columnsToAdd = me.availableColumns.slice(firstIndex, secondIndex +1);
            } else {
                if (!$event.ctrlKey) {
                    me.currentAvailableColumns = [];
                }
                columnsToAdd.push(column);
            }
            me.previouslySelectedIndex = me.availableColumns.indexOf(column);
            columnsToAdd.forEach(function(column) {
                if (me.currentAvailableColumns.indexOf(column) > -1) {
                    var index = me.currentAvailableColumns.indexOf(column);
                    if (!$event.shiftKey) {
                        me.currentAvailableColumns.splice(index, 1);
                    }
                } else {
                    me.currentAvailableColumns.push(column);
                }
            });
        }

        me.clickSelectedColumn = function (column, $event) {
            var columnsToAdd = [];
            if ($event.shiftKey && me.previouslySelectedIndex != -1) {
                var firstIndex = me.previouslySelectedIndex;
                var secondIndex = me.selectedColumns.indexOf(column);
                if (me.selectedColumns.indexOf(column) < me.previouslySelectedIndex) {
                    var temp = firstIndex;
                    firstIndex = secondIndex;
                    secondIndex = temp;
                }
                columnsToAdd = me.selectedColumns.slice(firstIndex, secondIndex +1);
            } else {
                if (!$event.ctrlKey) {
                    me.currentSelectedColumns = [];
                }
                columnsToAdd.push(column);
            }
            me.previouslySelectedIndex = me.selectedColumns.indexOf(column);
            columnsToAdd.forEach(function(column) {
                if (me.currentSelectedColumns.indexOf(column) > -1) {
                    var index = me.currentSelectedColumns.indexOf(column);
                    if (!$event.shiftKey) {
                        me.currentSelectedColumns.splice(index, 1);
                    }
                } else {
                    me.currentSelectedColumns.push(column);
                }
            });
        }

        me.selectAvailableColumn = function() {
            if (me.currentAvailableColumns.length > 0) {
                me.currentAvailableColumns.forEach(function(column) {
                    me.selectedColumns.push(column);
                    var removalIndex = me.availableColumns.indexOf(column);
                    me.availableColumns.splice(removalIndex, 1);
                });
                me.selectButtonDisable = true;
                me.unselectButtonDisable = false;
                me.currentSelectedColumns = me.currentAvailableColumns;
                me.currentAvailableColumns = [];
            }
            me.previouslySelectedIndex = -1;
        }

        me.unselectSelectedColumn = function() {
            if (me.currentSelectedColumns.length > 0) {
                me.currentSelectedColumns.forEach(function(column) {
                    me.availableColumns.push(column);
                    var removalIndex = me.selectedColumns.indexOf(column);
                    me.selectedColumns.splice(removalIndex, 1);

                });
                me.selectButtonDisable = false;
                me.unselectButtonDisable = true;
                me.currentAvailableColumns = me.currentSelectedColumns;
                me.currentSelectedColumns = [];
            }
            me.previouslySelectedIndex = -1;
        }

        me.ok = function () {
            var result = {};
            result.selectedColumns = me.selectedColumns;
            result.availableColumns = me.availableColumns;
            $uibModalInstance.close(result);
        }

        me.reset = function() {
            var result = {};
            result.selectedColumns = me.defaultColumns;
            result.availableColumns = getAvailableColumns(me.columnDefs, me.defaultColumns);
            $uibModalInstance.close(result);
        }

        me.cancel = function() {
            $uibModalInstance.dismiss('cancel');
        }
    }
})();
