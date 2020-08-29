(function () {
    angular.module('uic').controller('listpageExportController', controllerFn);

    controllerFn.$inject = ['$uibModalInstance', '$scope', '$q', '$filter', '$timeout', 'uiGridExporterService', 'uiGridExporterConstants'];

    function controllerFn($uibModalInstance, $scope, $q, $filter, $timeout, uiGridExporterService, uiGridExporterConstants) {
        var me = this;
        var vm = $scope.$parent.vm;
        var grid = $scope.gridApi.grid;
        var promise = null;

        me.value = 1;
        me.title = 'Export All ' + vm.pagename;
        me.class = 'progress-striped active';
        me.status = 'Initializing...';

        $timeout(function () { exportAll(progressHandler); });

        me.cancel = function () {
            $uibModalInstance.dismiss('cancel');

            // TODO properly cancel underlying promises
            if (promise) {
                promise.$$state.status = 1;
            }
        }

        function progressHandler(progress) {
            me.value = progress;

            if (progress > 0) {
                me.class = '';
                me.status = $filter('number')(progress * 100, 0) + '% complete';
            }
        }

        function getPageSize(totalRecords) {
            var minPageSize = 100;
            var maxPageSize = 2000;
            var maxQ = 100;

            if (totalRecords <= minPageSize * maxQ) return minPageSize;
            if (totalRecords <= maxPageSize * maxQ) return Math.ceil(totalRecords / maxQ);
            return maxPageSize;
        }

        function exportAll(progress) {
            if (vm.dataPromise || vm.datasourcepromise) {
                uiGridExporterService.csvExport(grid, uiGridExporterConstants.ALL, uiGridExporterConstants.ALL);
                $uibModalInstance.close();
                return;
            }

            var promises = [];
            var dataPager = vm.dataPager();
            var pageSize = getPageSize(vm.totalUnfilteredRecords);
            var lastPage = Math.ceil(vm.totalUnfilteredRecords / pageSize) || 1;
            var loadAll = false;

            // grant list does not support classic pagination
            if (dataPager.length === 6 && vm.pagename === 'Grants') {
                loadAll = true;
                lastPage = 1;
            }

            for (var page = 1; page <= lastPage; page++) {
                promises.push(dataPager(pageSize, page, vm.currentSelectedDate, undefined, undefined, loadAll));
            }

            if (lastPage === 1) {
                me.status = 'Working...';
            }

            promise = allWithProgress(promises, progress);

            promise.then(function (results) {
                // join results into a single array
                var data = _.reduce(results, function (memo, result) {
                    var r = angular.isArray(result) ? result :
                        result.data && angular.isArray(result.data) ?
                            result.data : [];
                    return memo.concat(r);
                }, []);

                // transform data if needed
                if (angular.isDefined(vm.transformer)) {
                    data = vm.transformer()(data);
                }

                // build data rows
                var exportData = _.map(data, function (x) {
                    return _.map(grid.options.columnDefs, function (c) {
                        var value = _.reduce(c.field.split('.'), function (memo, obj) {
                            return memo && memo[obj];
                        }, x);
                        return { value: value };
                    });
                });

                var csvContent = uiGridExporterService.formatAsCsv(grid.options.columnDefs, exportData, grid.options.exporterCsvColumnSeparator);
                uiGridExporterService.downloadFile(grid.options.exporterCsvFilename, csvContent, grid.options.exporterCsvColumnSeparator, grid.options.exporterOlderExcelCompatibility, grid.options.exporterIsExcelCompatible);
            }).finally(function () {
                $uibModalInstance.close();
            });
        }

        function allWithProgress(promises, progress) {
            var total = promises.length;
            var now = 0;
            promises.forEach(function (p) {
                p.then(function () {
                    now++;
                    progress(now / total);
                });
            })
            return $q.all(promises);
        }
    }
})();
