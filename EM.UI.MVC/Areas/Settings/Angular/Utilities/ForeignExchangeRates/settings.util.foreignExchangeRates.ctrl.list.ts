namespace settings.utils {
    (function () {
        class FxRateController implements ng.IController {

            static readonly $inject = [
                "$scope",
                "$localStorage",
                "uiGridConstants",
                "roleEnum",
                "$q",
                "$timeout",
                "$confirm",
                "fxRatesGateway",
                "utilitiesMainSvc",
                "uiAlertsService",
                "validationService"
            ];

            fxRateData: IFxRate;
            selectedRows: IFxRateForm[] = [];
            canWrite: boolean = false;
            canDelete: boolean = false;
            canExport: boolean = false;
            foreignExchangeRateEnabled: boolean = false;
            allowMultiCurrency: boolean = false;
            private currencies: CurrencyInfo[];
            private exchangeRateBasis: string;

            // server side filtering models
            nextPage: number = 1;
            pageSize: number = 10;
            pagesLoaded: number;
            totalResults: number;
            filters: any = {};
            sort: ISortModel = {
                sortColumn: "asOfDate",
                sortDescending: true
            };

            vm: {
                fxRateGridOptions: uiGrid.IGridOptionsOf<any>
            }


            companyCurrencies: string[];
            targetCurrencies: string[];
            fxRateFormModel: IFxRateForm;

            //gridApi;
            public fxRateGridApis: uiGrid.IGridApi;
            public fxRateColumnDefs: uiGrid.IColumnDef[] = [
                {
                    field: "id",
                    visible: false
                },
                {
                    field: "companyId",
                    visible: false
                },
                {
                    field: "isOverrideRate",
                    visible: false
                },
                {
                    field: "asOfDate",
                    displayName: "Date",
                    filterCellFiltered: true,
                    type: "date",
                    cellFilter: "date:'MM/dd/yyyy'",
                    cellClass: "grid-align-center-read-only",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterHeaderTemplate:
                        '<div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From" class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/> <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"  type="text" ng-model="col.filters[1].term"/></div>',
                    filters: [{ condition: this.checkStart }, { condition: this.checkEnd }],
                    sort: { direction: this.uiGridConstant.DESC },
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "currencyCode",
                    displayName: "From Currency",
                    enableCellEdit: false,
                    enableColumnMenu: false,
                    cellClass: "grid-align-center-read-only",
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "targetCurrencyCode",
                    displayName: "To Currency",
                    enableCellEdit: false,
                    enableColumnMenu: false,
                    cellClass: "grid-align-center-read-only",
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "highRate",
                    displayName: "High Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: this.canWrite,
                    cellEditableCondition: this.validateEdit,
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "lowRate",
                    displayName: "Low Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency : '' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: this.canWrite,
                    cellEditableCondition: this.validateEdit,
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "averageRate",
                    displayName: "Average Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: this.canWrite,
                    cellEditableCondition: this.validateEdit,
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "openRate",
                    displayName: "Opening Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: true,
                    cellEditableCondition: this.validateEdit,
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "closeRate",
                    displayName: "Closing Price",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: this.canWrite,
                    cellEditableCondition: this.validateEdit,
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "specialRate",
                    displayName: "Special Rate",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    cellClass: "grid-align-number-right",
                    enableCellEdit: this.canWrite,
                    cellEditableCondition: this.validateEdit,
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "defaultRate",
                    displayName: "Default Rate",
                    cellClass: "grid-align-number-right-read-only",
                    enableCellEdit: false,
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '5'",
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
            ];

            constructor(
                private $scope: IFxRateControllerScope,
                private $localStorage: any,
                private uiGridConstant: uiGrid.IUiGridConstants,
                private roleEnum: RoleEnum,
                private $q: ng.IQService,
                private $timeout: ng.ITimeoutService,
                private $confirm: IConfirmFactory,
                private fxRateService: FxRateGatewayService,
                private mainUtilityService: utilities.MainUtilitiesService,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: ValidationService
            ) {
                if ($localStorage["userProfileLocal"] == null) {
                    $localStorage["userProfileLocal"] = {};
                }

                this.$scope.localStorage = $localStorage["userProfileLocal"];
                this.$scope.accessibleMenus = this.$scope.localStorage["accessibleMenus"];
                this.canWrite = this.$scope.localStorage?.roleId === this.roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === this.roleEnum.Stock_Option_Admin;
                this.$scope.update = this.update.bind(this);

                this.foreignExchangeRateEnabled = this.$scope.localStorage?.foreignExchangeRateEnabled;
                this.allowMultiCurrency = this.$scope.localStorage?.companyCurrencySettings?.allowMultiCurrency;
                this.currencies = this.$scope.localStorage?.companyCurrencySettings?.currencies;
                this.exchangeRateBasis = this.$scope.localStorage?.companyCurrencySettings?.exchangeRateBasis;
                this.companyCurrencies = this.currencies.map(m => m.isoSymbol);
                this.targetCurrencies = this.currencies.map(m => m.isoSymbol);

                this.vm = {
                    fxRateGridOptions: {
                        columnDefs: this.fxRateColumnDefs,
                        data: null,
                        enableFiltering: true,
                        selectionRowHeaderWidth: 80,
                        rowHeight: 40,
                        enableRowHeaderSelection: true,
                        exporterCsvFilename: 'ForeignExchangeRate.csv',
                        infiniteScrollRowsFromEnd: 50,
                        infiniteScrollDown: true,
                        infiniteScrollUp: false,
                        onRegisterApi: (gridApi) => {
                            this.fxRateGridApis = gridApi;
                            this.GridEvent(gridApi);
                        }
                    }
                };

                this.$scope.$on("setFormPristine", (event, data) => {
                    this.validationService.setFormPristine(this.$scope.fxRateForm);
                });
                this.$scope.$on("fxRateModelValidation", (event, data) => {
                    this.validationService.setFormDirty(this.$scope.fxRateForm);
                });

                if (this.foreignExchangeRateEnabled && this.allowMultiCurrency) {
                    this.getExchangeRate();
                }
            }

            targetCurrencyChange(newCurrency: string, oldCurrency: string) {
                this.fxRateFormModel.toCurrency = newCurrency;
                this.companyCurrencies = this.currencies
                    .filter(f => f.isoSymbol !== newCurrency)
                    .map(s => s.isoSymbol);
            }

            sourceCurrencyChange(newCurrency: string, oldCurrency: string) {
                this.fxRateFormModel.fromCurrency = newCurrency;
                this.targetCurrencies = this.currencies
                    .filter(f => f.isoSymbol !== newCurrency)
                    .map(s => s.isoSymbol);
            }

            exportSelected() {
                this.fxRateGridApis.exporter.csvExport('selected', 'visible');
                this.$timeout(500).then(() => {
                    this.fxRateGridApis.selection.clearSelectedRows();
                });
            }

            addNewExchangeRate() {
                let isValid = this.$scope.fxRateForm.$valid;
                const alert = {} as IAlert;
                if (isValid) {
                    let createPromise = this.fxRateService.createExchangeRate(this.fxRateFormModel);
                    createPromise.then((result) => {
                        if (result.successful) {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createSavedAlert();
                        }
                    });
                    createPromise.catch((resp) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(resp);
                    });
                    createPromise.finally(() => {
                        this.getExchangeRate();
                        this.fxRateFormModel = <IFxRateForm>{};
                        this.$scope.$broadcast("setFormPristine", true);
                    });
                } else {
                    this.uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "There are missing fields required for save.";
                    this.uiAlertsService.addNewAlert(alert);
                    this.$scope.$broadcast("fxRateModelValidation", true);
                }
            }

            deleteSelected() {
                this.$confirm({ text: 'Deleting exchange rate cannot be reversed. Continue?' }, { size: 'sm' }).then(() => {
                    let rateIds = this.selectedRows.map(m => m.id);
                    let deletePromise = this.fxRateService.deleteExchangeRate(rateIds);
                    deletePromise.then((result) => {
                        if (result.successful) {
                            this.uiAlertsService.clearAlerts();
                            let alert: IAlert = {
                                type: "success",
                                message: "Selected exchange rate(s) deleted."
                            };
                            this.uiAlertsService.addNewAlert(alert);
                        }
                    });
                    deletePromise.catch((err) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    deletePromise.finally(() => {
                        //$scope.gridApi.selection.clearSelectedRows();
                        this.getExchangeRate();
                    });
                });
            }

            private GridEvent(gridApi: uiGrid.IGridApi) {
                gridApi.edit.on.afterCellEdit(this.$scope, (rowEntity, colDef, newValue, oldValue) => {
                    this.$scope.update(rowEntity, oldValue, colDef);
                });
                gridApi.infiniteScroll.on.needLoadMoreData(this.$scope, () => {
                    this.nextPage = this.pagesLoaded + 1;
                    this.loadServerData(null, null, this.nextPage == 1 ? true : false);
                });

                gridApi.selection.on.rowSelectionChanged(this.$scope, () => {
                    this.selectedRows = gridApi.selection.getSelectedRows();
                    this.validateDelete();
                    this.validateExport();
                });
                gridApi.selection.on.rowSelectionChangedBatch(this.$scope, () => {
                    this.selectedRows = gridApi.selection.getSelectedRows();
                    this.validateDelete();
                    this.validateExport();
                });

                gridApi.core.on.sortChanged(this.$scope, (grid, sort) => {
                    this.sortChanged(grid, sort);
                    gridApi.core.notifyDataChange(this.uiGridConstant.dataChange.COLUMN);
                });

                gridApi.core.on.filterChanged(this.$scope, () => {
                    let grid = gridApi.grid;
                    let gridCols = grid.columns;
                    this.pagesLoaded = 0;
                    this.nextPage = 1;

                    this.fxRateGridApis.selection.clearSelectedRows();
                    this.fxRateGridApis.infiniteScroll.resetScroll(false, false);

                    this.$timeout(500).then(() => {
                        this.loadServerData(gridCols, null, true);
                    });
                });
            }

            private update(rowEntity: IFxRateForm, oldValue: number, colDef: uiGrid.IColumnDef) {
                this.$timeout(0).then(() => {
                    this.$confirm({ text: "Any change in exchange rate will not apply historic converted amount, updated rates will be consider for future computation.  Continue?" }, { size: "sm" })
                        .then(() => {
                            let price: IFxRateUpdateForm = {
                                id: rowEntity.id,
                                highRate: rowEntity.highRate,
                                lowRate: rowEntity.lowRate,
                                averageRate: rowEntity.averageRate,
                                openingRate: rowEntity.openRate,
                                closingRate: rowEntity.closeRate,
                                specialRate: rowEntity.specialRate,
                            }
                            this.updateExchangeRate(price);
                        });
                });

            }

            private updateExchangeRate(fxRate: IFxRateUpdateForm) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();

                let updatePromise = this.fxRateService.updateExchangeRate(fxRate);
                updatePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                    }
                });
                updatePromise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                updatePromise.finally(() => {
                    this.getExchangeRate();
                });
            }

            private getDefaultRate(fxRate: IFxRateForm) {
                let key = ExchangeRateBasis[this.exchangeRateBasis]
                return fxRate[key]
            }

            private loadGridData() {
                this.fxRateData.data.forEach((fxRate) => {
                    fxRate.asOfDate = new Date(fxRate.asOfDate);
                    fxRate.defaultRate = this.getDefaultRate(fxRate);
                });
                this.vm.fxRateGridOptions.data = this.fxRateData.data;
                this.totalResults = this.fxRateData.totalResults;
                this.pagesLoaded = 1;

                let keepLoading = this.totalResults - (this.pagesLoaded * this.pageSize) > 0;

                this.mainUtilityService.isInitialized.intialized = true;

                this.fxRateGridApis.infiniteScroll.dataLoaded(false, keepLoading);
            }

            private getExchangeRate() {
                let dataPromise = this.fxRateService.getExchangeRate(this.nextPage, this.pageSize, JSON.stringify(this.filters), JSON.stringify(this.sort));
                dataPromise.then(result => {
                    this.fxRateData = result;
                    this.loadGridData();
                });
                dataPromise.catch((resp) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(resp);
                });
            }

            private sortChanged(grid, sortColumns) {
                this.loadServerData(grid.gridCols, sortColumns, true);
                this.fxRateColumnDefs.forEach((col) => {
                    //col.headerCellClass = this.applySortStyles;
                });
            }

            private loadServerData(gridCols, sortCols, initialMode) {
                if (gridCols) {
                    this.filters = {};
                    gridCols.forEach((col) => {
                        if (col.filters[0].term) {
                            let defName = col.field;
                            let term = col.filters[0].term;
                            // asOfDate filter
                            if (col.filters.length === 2) {
                                let startDate = col.filters[0].term;
                                let endDate = col.filters[1].term;
                                this.filters[defName.toLowerCase()] = [startDate, endDate];
                            } else if (col.field === ExchangeRateBasis.Default) {
                                this.filters[ExchangeRateBasis[this.exchangeRateBasis].toLowerCase()] = [term];
                            }
                            else {
                                this.filters[defName.toLowerCase()] = [term];
                            }
                        }
                    });
                }

                // set sorts
                if (sortCols) {
                    this.sort = <ISortModel>{};
                    sortCols.forEach((col) => {
                        //this.sort.push({ sortColumn: col.field });
                        this.sort = {
                            sortColumn: col.field === ExchangeRateBasis.Default ?
                                ExchangeRateBasis[this.exchangeRateBasis] :
                                col.field,
                            sortDescending: col.sort.direction !== 'asc'
                        }
                        //this.sort.push(sort);
                        //if (col.field === ExchangeRateBasis.Default) {
                        //    this.sort.push({
                        //        sortColumn: ExchangeRateBasis[this.exchangeRateBasis],
                        //        sortDescending: col.sort.direction !== 'asc'
                        //    });
                        //} else {
                        //    this.sort.push({
                        //        sortColumn: col.field,
                        //        sortDescending: col.sort.direction !== 'asc'
                        //    });
                        //}
                        //this.sort.sortDescending = col.sort.direction !== 'asc';
                    });
                }

                let promise = this.fxRateService.getExchangeRate(this.nextPage, this.pageSize, this.filters, this.sort);
                this.mainUtilityService.isInitialized.intialized = false;

                promise.then((result) => {
                    this.totalResults = result.totalResults;
                    this.pagesLoaded = Math.ceil(this.vm.fxRateGridOptions.data.length / this.pageSize);

                    if (initialMode) {
                        this.vm.fxRateGridOptions.data = result.data;
                    } else {
                        this.vm.fxRateGridOptions.data = this.vm.fxRateGridOptions.data.concat(result.data);
                    }

                    let keepLoading = this.totalResults - (this.pagesLoaded * this.pageSize) > 0;
                    this.fxRateGridApis.infiniteScroll.dataLoaded(false, keepLoading);

                });
                promise.finally(() => {
                    this.mainUtilityService.isInitialized.intialized = true;
                });
            }

            //private applySortStyles(grid, row, col, rowRenderIndex, colRenderIndex) {
            //    if (col.sort.direction === this.uiGridConstant.ASC || col.sort.direction === this.uiGridConstant.DESC) {
            //        return 'certent-underline';
            //    }
            //    return '';
            //}

            private validateEdit($scope) {
                return $scope.row.entity.isOverrideRate;
            }

            private validateDelete() {
                this.canDelete = this.canWrite && this.selectedRows.length > 0 &&
                    this.selectedRows.filter(f => !f.isOverrideRate).length === 0;
            }

            private validateExport() {
                this.canExport = this.canWrite && this.selectedRows.length > 0;
            }

            private checkStart(term, value, row, column) {
                term = term.replace(/\\/g, "");
                let now = moment(value);
                if (!value) {
                    return false;
                }
                if (term) {
                    if (moment(term).isAfter(now, "day")) return false;
                }
                return true;
            }

            private checkEnd(term, value, row, column) {
                term = term.replace(/\\/g, "");
                let now = moment(value);
                if (!value) {
                    return false;
                }
                if (term) {
                    if (moment(term).isBefore(now, "day")) return false;;
                }
                return true;
            }
        }

        interface IFxRateControllerScope extends ng.IScope {
            localStorage: any,
            accessibleMenus: any,
            fxRateForm: IFxRateForm,
            update
        }

        interface ISortModel {
            sortColumn: string,
            sortDescending: boolean
        }
        enum ExchangeRateBasis {
            Open = 'openRate',
            Close = 'closeRate',
            Average = 'averageRate',
            High = 'highRate',
            Low = 'lowRate',
            Special = 'specialeRate',
            Default = 'defaultRate'
        }

        interface IFxRateForm extends IFormController {
            asOfDate: Date,
            fromCurrency: string,
            toCurrency: string,
            highRate: number,
            lowRate: number,
            averageRate: number,
            openingRate: number,
            closingRate: number,
            specialRate: number,
            defaultRate: number
        }

        interface IFxRateUpdateForm {
            id: number,
            highRate: number,
            lowRate: number,
            averageRate: number,
            openingRate: number,
            closingRate: number,
            specialRate: number,
        }

        interface IFxRate {
            data: IFxRateForm[],
            page: number,
            pageSize: number,
            returnedResults: number,
            statusCode: number,
            timestamp: Date,
            totalResults: number,
        }

        angular.module("settings.util")
            .controller("settingsUtilitiesForeignExchangeRatesListController", FxRateController);

    })();
}