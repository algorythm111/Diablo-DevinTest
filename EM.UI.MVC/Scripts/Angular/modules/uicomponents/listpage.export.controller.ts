(() => {
    const concurrency = 8;
    const minPageSize = 500;
    const maxPageSize = 2000;
    const maxQ = 100;

    const getPageSize = (totalRecords: number) => {
        if (totalRecords <= minPageSize * maxQ) return minPageSize;
        if (totalRecords <= maxPageSize * maxQ) return Math.ceil(totalRecords / maxQ);
        return maxPageSize;
    }

    class ListpageExportController implements ng.IController {

        /** Progressbar value from 0 to 1.*/
        public value = 1;

        /** Modal title */
        public title = 'Export All';

        /** Progressbar CSS class */
        public class = 'progress-striped active';

        /** Status text */
        public status = 'Initializing...';

        private readonly vm: uic.IListPageDirectiveController;
        private readonly grid/*: uiGrid.IGridInstance*/;
        private readonly gridOptions: uiGrid.IGridOptions;
        private canceled = false;

        // Injection notation needed for proper minification
        static readonly $inject = [
            '$q',
            '$parse',
            '$scope',
            '$uibModalInstance',
            'numberFilter',
            'uiAlertsService',
            'uiGridExporterConstants',
            'uiGridExporterService',
        ];

        constructor(
            private readonly $q: ng.IQService,
            private readonly $parse: ng.IParseService,
            private readonly $scope: uic.IListPageScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly numberFilter: ng.IFilterNumber,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly uiGridExporterConstants: uiGrid.exporter.IUiGridExporterConstants,
            private readonly uiGridExporterService/*: uiGrid.exporter.IGridExporterApi*/,
        ) {
            this.vm = (this.$scope.$parent as any).vm;
            this.grid = this.$scope.gridApi.grid;
            this.gridOptions = this.grid.options;

            if (this.vm.pagename) this.title += ' ' + this.vm.pagename;
        }

        $onInit = () => {
            // clear existing alerts
            this.uiAlertsService.clearAlerts();

            // run export
            this.exportAll()
                .catch(e => {
                    this.uiAlertsService.createErrorAlert(e);
                })
                .finally(() => {
                    this.$uibModalInstance.close();
                });

            // cancel future HTTP requests on exit
            this.$scope.$on('$destroy', _ => {
                this.canceled = true;
            });
        };

        cancel = () => {
            this.canceled = true;
            this.$uibModalInstance.dismiss('cancel');
        };

        private progressHandler = (progress: number) => {
            this.value = progress;

            if (progress > 0) {
                this.class = '';
                this.status = this.numberFilter(progress * 100, 0) + '% complete';
            }
        }

        private exportAll = () => {
            if (this.vm.dataPromise || this.vm.datasourcepromise || !angular.isFunction(this.vm.dataPager)) {
                this.uiGridExporterService.csvExport(this.grid, this.uiGridExporterConstants.ALL, this.uiGridExporterConstants.ALL);
                return this.$q.resolve();
            }

            let dataPagerFunc = this.vm.dataPager();
            if (!angular.isFunction(dataPagerFunc)) {
                this.uiGridExporterService.csvExport(this.grid, this.uiGridExporterConstants.ALL, this.uiGridExporterConstants.ALL);
                return this.$q.resolve();
            }

            const pageSize = getPageSize(this.vm.totalUnfilteredRecords);
            let lastPage = Math.ceil(this.vm.totalUnfilteredRecords / pageSize) || 1;
            let loadAll = false;

            // grant list does not support classic pagination
            if (dataPagerFunc.length === 6 && this.vm.pagename === 'Grants') {
                loadAll = true;
                lastPage = 1;
            }

            if (lastPage === 1) {
                this.status = 'Working...';
            }

            let now = 0;
            // This is Bluebird's promise: http://bluebirdjs.com/docs/api/promise.map.html
            const promise = (Promise as any).map(Array.from({ length: lastPage }), (_, i: number) => {
                return this.canceled ? this.$q.reject(new Error('cancel'))
                    : dataPagerFunc(pageSize, i + 1, this.vm.currentSelectedDate, void 0, void 0, loadAll)
                        .then(x => {
                            if (this.canceled) return this.$q.reject(new Error('cancel'));

                            now++;
                            this.progressHandler(now / lastPage);
                            return x;
                        }).catch(e => {
                            this.canceled = true;
                            throw new Error('error');
                        });
            }, { concurrency: concurrency });

            // wait until all promises complete
            return promise.then((results: PaginatedDataResponse<any>[]) => {
                if (this.canceled) return this.$q.reject(new Error('cancel'));

                // join results into a single array
                let data = results.reduce((memo, result) => {
                    const r = angular.isArray(result) ? result :
                        result.data && angular.isArray(result.data) ?
                            result.data : [];
                    return memo.concat(r);
                }, []);

                // transform data if needed
                if (angular.isFunction(this.vm.transformer)) {
                    data = this.vm.transformer()(data);
                }

                // build data rows
                const exportData = data.map(x => {
                    return this.gridOptions.columnDefs.map((c: uiGrid.IColumnDef) => {
                        const expression = (c.cellFilter && this.$scope.exportDisplayValue)
                            ? c.field + ' | ' + c.cellFilter : c.field;
                        const value = this.$parse(expression)(x);
                        return { value: value };
                    });
                });

                // build CSV content
                const csvContent = this.uiGridExporterService.formatAsCsv(
                    this.gridOptions.columnDefs, exportData, this.gridOptions.exporterCsvColumnSeparator);

                // download CSV file
                this.uiGridExporterService.downloadFile(
                    this.gridOptions.exporterCsvFilename, csvContent, this.gridOptions.exporterCsvColumnSeparator,
                    this.gridOptions.exporterOlderExcelCompatibility, this.grid.options.exporterIsExcelCompatible);
            }) as IPromise<void>;
        };
    }

    angular.module('uic').controller('listpageExportController', ListpageExportController);

})();
