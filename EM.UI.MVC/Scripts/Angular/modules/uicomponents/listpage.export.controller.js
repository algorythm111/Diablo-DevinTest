(function () {
    angular.module('uic').controller('exportController', controllerFn);

    controllerFn.$inject = ["$uibModalInstance", "$scope", "$q", "$filter", "downloadFileSvc"];

    function controllerFn($uibModalInstance, $scope, $q, $filter, downloadFileSvc) {
        var me = this;
        var vm = $scope.$parent.vm;

        me.value = 1;
        me.title = "Export " + vm.pagename;
        me.class = "progress-striped active";
        me.status = "Initializing...";

        var promise = null;

        exportAll(function (p) {
            me.value = p;
            if (p > 0) {
                me.class = '';
                me.status = $filter('number')(p * 100, 0) + '% complete';
            }
        });

        me.cancel = function () {
            if (promise) {
                promise.$$state.status = 1;
            }
            $uibModalInstance.dismiss('cancel');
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
                var pageSize = getPageSize(vm.totalRecords);
                for (var page = 1; page <= Math.ceil(vm.totalRecords / pageSize); page++) {
                    promises.push(vm.dataPager()(pageSize, page));
                }
            }

            promise = allWithProgress(promises, progress);

            promise.then(function (results) {
                var data = _.reduce(results, function (memo, result) {
                    var r = angular.isArray(result) ? result :
                        result.data && angular.isArray(result.data) ?
                            result.data : [];
                    return memo.concat(r);
                }, []);

                // build csv headers row
                var csvHeaders = _.pluck(vm.columndefs, 'displayName');

                // build csv data rows
                var csvData = _.map(data, function (x) {
                    return _.map(vm.columndefs, function (c) {
                        return _.reduce(c.field.split('.'), function (memo, obj) {
                            return memo && memo[obj];
                        }, x);
                    });
                });

                // join headers and data
                var csvContent = [csvHeaders].concat(csvData);

                // convert two-dimensional array to the CSV string
                var fileContent = _.map(csvContent, function (x) {
                    return _.map(x, function (a) {
                        // return angular.isDefined(a) ? '"' + a + '"' : '""'
                        return '"' + $filter('yesNo')(a, a) + '"';
                    }).join();
                }).join("\n");

                // download CSV file
                var fileName = (vm.pagename || 'export') + '.csv';
                downloadFileSvc.downloadFile(fileContent, fileName, 'text/csv');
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
