(function () {
    angular.module('uic').controller('exportController', controllerFn);

    controllerFn.$inject = ['$uibModalInstance', '$scope', '$q', '$filter', '$timeout', 'uiGridExporterService', '$http'];

    function controllerFn($uibModalInstance, $scope, $q, $filter, $timeout, uiGridExporterService, $http) {
        var me = this;
        var vm = $scope.$parent.vm;

        me.value = 1;
        me.title = 'Export ' + vm.pagename;
        me.class = 'progress-striped active';
        me.status = 'Initializing...';

        var csvFileName = (vm.pagename || 'export') + '.csv';
        var csvColumnSeparator = ',';
        var promise = null;

        $timeout(function () { exportAll(progressHandler); });

        me.cancel = function () {
            $uibModalInstance.dismiss('cancel');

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

            if (totalRecords <= minPageSize) return totalRecords;
            if (totalRecords <= minPageSize * maxQ) return minPageSize;
            if (totalRecords <= maxPageSize * maxQ) return Math.ceil(totalRecords / maxQ);
            return maxPageSize;
        }

        function exportAll(progress) {
            var promises = [];
            if (vm.dataPromise) {
                promises.push(vm.dataPromise);
            } else {
                var dataPager = vm.dataPager();

                if (dataPager.length === 6) {
                    // grant list does not support classic pagination
                    promises.push(dataPager(100, 1, undefined, undefined, undefined, true));
                } else {
                    var pageSize = getPageSize(vm.totalRecords);
                    var lastPage = Math.ceil(vm.totalRecords / pageSize);
                    for (var page = 1; page <= lastPage; page++) {
                        promises.push(dataPager(pageSize, page));
                    }
                }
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

                // build data rows
                var exportData = _.map(data, function (x) {
                    return _.map(vm.columndefs, function (c) {
                        var value = _.reduce(c.field.split('.'), function (memo, obj) {
                            return memo && memo[obj];
                        }, x);
                        return { value: value };
                    });
                });

                var csvFileContent = uiGridExporterService.formatAsCsv(vm.columndefs, exportData, csvColumnSeparator);
                uiGridExporterService.downloadFile(csvFileName, csvFileContent, csvColumnSeparator, true, true);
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
