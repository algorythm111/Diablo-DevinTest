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

            private errorMessage: string[] = [];

            // server side filtering models
            nextPage: number = 1;
            pageSize: number = 500;
            pagesLoaded: number;
            totalResults: number;
            filters: any = {};
            sort: ISortModel = <ISortModel>{};

            vm: {
                fxRateGridOptions: uiGrid.IGridOptionsOf<IFxRateForm>
            }


            companyCurrencies: string[];
            targetCurrencies: string[];
            fxRateFormModel: IFxRateForm;

            //gridApi;
            private fxRateGridApis: uiGrid.IGridApi;
            private fxRateColumnDefs: uiGrid.IColumnDef[] = [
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
                    cellFilter: "companyDate",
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
                    type: "number",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '6'",
                    cellClass: (grid, row, col, rowRenderIndex, colRenderIndex) => this.defaultRateClass(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    headerTooltip: (col) => this.defaultRateTooltip(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    cellEditableCondition: ($scope) => this.validateEdit($scope, this.canWrite),
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "lowRate",
                    displayName: "Low Rate",
                    type: "number",
                    enableColumnMenu: false,
                    cellFilter: "currency : '' : '6'",
                    cellClass: (grid, row, col, rowRenderIndex, colRenderIndex) => this.defaultRateClass(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    headerTooltip: (col) => this.defaultRateTooltip(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    cellEditableCondition: ($scope) => this.validateEdit($scope, this.canWrite),
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "averageRate",
                    displayName: "Average Rate",
                    type: "number",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '6'",
                    cellClass: (grid, row, col, rowRenderIndex, colRenderIndex) => this.defaultRateClass(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    headerTooltip: (col) => this.defaultRateTooltip(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    cellEditableCondition: ($scope) => this.validateEdit($scope, this.canWrite),
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "openRate",
                    displayName: "Opening Rate",
                    type: "number",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '6'",
                    cellClass: (grid, row, col, rowRenderIndex, colRenderIndex) => this.defaultRateClass(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    headerTooltip: (col) => this.defaultRateTooltip(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    cellEditableCondition: ($scope) => this.validateEdit($scope, this.canWrite),
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "closeRate",
                    displayName: "Closing Rate",
                    type: "number",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '6'",
                    cellClass: (grid, row, col, rowRenderIndex, colRenderIndex) => this.defaultRateClass(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    headerTooltip: (col) => this.defaultRateTooltip(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    cellEditableCondition: ($scope) => this.validateEdit($scope, this.canWrite),
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                },
                {
                    field: "specialRate",
                    displayName: "Special Rate",
                    type: "number",
                    enableColumnMenu: false,
                    cellFilter: "currency :'' : '6'",
                    cellClass: (grid, row, col, rowRenderIndex, colRenderIndex) => this.defaultRateClass(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    headerTooltip: (col) => this.defaultRateTooltip(col, ExchangeRateBasis[this.exchangeRateBasis]),
                    cellEditableCondition: ($scope) => this.validateEdit($scope, this.canWrite),
                    sortDirectionCycle: [null, this.uiGridConstant.DESC, this.uiGridConstant.ASC]
                }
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
                this.foreignExchangeRateEnabled = this.$scope.localStorage?.foreignExchangeRateEnabled;
                this.allowMultiCurrency = this.$scope.localStorage?.companyCurrencySettings?.allowMultiCurrency;
                this.currencies = this.$scope.localStorage?.companyCurrencySettings?.currencies;
                this.exchangeRateBasis = this.$scope.localStorage?.companyCurrencySettings?.exchangeRateBasis;

                this.vm = {
                    fxRateGridOptions: {
                        columnDefs: this.fxRateColumnDefs,
                        data: <Array<IFxRateForm>>[],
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
                    this.setCurrencyDropdown()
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
                if (isValid && this.validateRates(this.fxRateFormModel)) {
                    this.mainUtilityService.isInitialized.intialized = false;
                    let createPromise = this.fxRateService.createExchangeRate(this.fxRateFormModel);
                    createPromise.then((result) => {
                        if (result.successful) {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createSavedAlert();
                            this.fxRateFormModel = <IFxRateForm>{};
                        }
                    });
                    createPromise.catch((resp) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(resp);
                    });
                    createPromise.finally(() => {
                        this.getExchangeRate();

                        this.$scope.$broadcast("setFormPristine", true);
                    });
                } else {
                    if (this.errorMessage.length > 0) {
                        let message = this.errorMessage.join(' ');
                        this.uiAlertsService.danger(message);
                    }
                    else {
                        this.uiAlertsService.danger("There are missing fields required for save.");
                    }
                    this.$scope.$broadcast("fxRateModelValidation", true);
                }
            }

            deleteSelected() {
                this.$confirm({ text: 'Deleting exchange rate cannot be reversed. Continue?' }, { size: 'sm' }).then(() => {
                    this.mainUtilityService.isInitialized.intialized = false;
                    let rateIds = this.selectedRows.map(m => m.id);
                    let deletePromise = this.fxRateService.deleteExchangeRate(rateIds);
                    deletePromise.then((result) => {
                        if (result.successful) {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.success("Selected exchange rate(s) deleted.");
                        }
                    });
                    deletePromise.catch((err) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    deletePromise.finally(() => {
                        this.fxRateGridApis.selection.clearSelectedRows();
                        this.getExchangeRate();
                    });
                });
            }

            private validateRates(fxRate: IFxRateBase): boolean {
                let validRate: boolean = true;
                this.errorMessage = [];
                if (Math.sign(fxRate.highRate) < 0 || fxRate.highRate < fxRate.lowRate ||
                    fxRate.highRate < fxRate.openingRate || fxRate.highRate < fxRate.closingRate ||
                    fxRate.highRate < fxRate.averageRate) {
                    validRate = false;
                    this.errorMessage.push('Invalid high rate.')
                }
                if (Math.sign(fxRate.lowRate) < 0 || fxRate.lowRate > fxRate.highRate ||
                    fxRate.lowRate > fxRate.openingRate || fxRate.lowRate > fxRate.closingRate ||
                    fxRate.lowRate > fxRate.averageRate) {
                    validRate = false;
                    this.errorMessage.push('Invalid low rate.')
                }
                if (Math.sign(fxRate.openingRate) < 0) {
                    validRate = false;
                    this.errorMessage.push('Invalid opening rate.')
                }
                if (Math.sign(fxRate.closingRate) < 0) {
                    validRate = false;
                    this.errorMessage.push('Invalid closing rate.')
                }
                if (Math.sign(fxRate.averageRate) < 0) {
                    validRate = false;
                    this.errorMessage.push('Invalid average rate.')
                }
                if (fxRate.specialRate && (fxRate.specialRate > fxRate.highRate || fxRate.specialRate < fxRate.lowRate)) {
                    validRate = false;
                    this.errorMessage.push('Invalid special rate.')
                }
                return validRate;
            }

            private setCurrencyDropdown() {
                this.companyCurrencies = this.currencies.map(m => m.isoSymbol);
                this.targetCurrencies = this.currencies.map(m => m.isoSymbol);
            }

            private defaultRateClass(col: uiGrid.IGridColumnOf<any>, rateBasis: string) {
                return col.field === rateBasis ? 'grid-align-number-right-bold' : 'grid-align-number-right';
            }

            private validateEdit($scope, canWrite: boolean) {
                return this.canWrite;
            }

            private defaultRateTooltip(col: uiGrid.IGridColumnOf<any>, rateBasis: string) {
                if (col.field === rateBasis) {
                    if (!col.displayName.includes(' *')) {
                        col.displayName += ' *';
                    }
                    return 'Default Rate';
                }
                return col.displayName;
            }

            private GridEvent(gridApi: uiGrid.IGridApi) {
                gridApi.edit.on.afterCellEdit(this.$scope, (rowEntity, colDef, newValue: number, oldValue: number) => {
                    if (newValue == null) {
                        this.uiAlertsService.danger("Rate must be numeric.");
                        rowEntity[colDef.field] = oldValue;
                    }
                    else if (Math.sign(newValue) < 0) {
                        this.uiAlertsService.danger("Rate cannot be less than zero.");
                        rowEntity[colDef.field] = oldValue;
                    }
                    else if (oldValue !== newValue) {
                        let fxRate = this.getRowToUpdate(rowEntity);
                        if (this.validateRates(fxRate)) {
                            this.update(fxRate);
                        } else {
                            rowEntity[colDef.field] = oldValue;
                            let message = this.errorMessage.join(' ');
                            this.uiAlertsService.danger(message);
                        }
                    } else {
                        rowEntity[colDef.field] = oldValue;
                    }
                });
                gridApi.infiniteScroll.on.needLoadMoreData(this.$scope, () => {
                    this.mainUtilityService.isInitialized.intialized = false;
                    this.nextPage = this.pagesLoaded + 1;
                    this.loadServerData(null, null, this.nextPage !== 1);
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
                    this.mainUtilityService.isInitialized.intialized = false;
                    this.loadServerData(grid.columns, sort);
                });

                gridApi.core.on.filterChanged(this.$scope, () => {
                    this.mainUtilityService.isInitialized.intialized = false;
                    let grid = gridApi.grid;
                    let gridCols = grid.columns;
                    this.pagesLoaded = 0;
                    this.nextPage = 1;

                    this.fxRateGridApis.selection.clearSelectedRows();
                    this.fxRateGridApis.infiniteScroll.resetScroll(false, false);

                    this.$timeout(500).then(() => {
                        this.loadServerData(gridCols, null);
                    });
                });
            }

            private getRowToUpdate(rowEntity): IFxRateUpdateForm {
                let fxRate: IFxRateUpdateForm = {
                    id: rowEntity.id === -999 ? 0 : rowEntity.id,
                    asOfDate: rowEntity.asOfDate,
                    fromCurrency: rowEntity.currencyCode,
                    toCurrency: rowEntity.targetCurrencyCode,
                    highRate: rowEntity.highRate,
                    lowRate: rowEntity.lowRate,
                    averageRate: rowEntity.averageRate,
                    openingRate: rowEntity.openRate,
                    closingRate: rowEntity.closeRate,
                    specialRate: rowEntity.specialRate,
                };
                return fxRate;
            }

            private update(fxRate: IFxRateUpdateForm) {
                this.$timeout(0).then(() => {
                    this.$confirm({ text: "Any change in exchange rate will not apply historic converted amount, updated rates will be considered for future computation.  Continue?" }, { size: "sm" })
                        .then(() => {
                            this.updateExchangeRate(fxRate);
                        });
                });
            }

            private updateExchangeRate(fxRate: IFxRateUpdateForm) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                this.mainUtilityService.isInitialized.intialized = false;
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

            private loadGridData(lazyLoading: boolean = false) {
                this.fxRateData.data.forEach((fxRate) => {
                    fxRate.asOfDate = new Date(fxRate.asOfDate);
                });
                if (lazyLoading) {
                    this.vm.fxRateGridOptions.data = [...<Array<IFxRateForm>>this.vm.fxRateGridOptions.data, ...this.fxRateData.data];
                } else {
                    this.vm.fxRateGridOptions.data = this.fxRateData.data;
                }
                this.totalResults = this.fxRateData.totalResults;
                this.pagesLoaded = Math.ceil(this.vm.fxRateGridOptions.data.length / this.pageSize);

                let keepLoading = this.totalResults - (this.pagesLoaded * this.pageSize) > 0;

                this.fxRateGridApis.infiniteScroll.dataLoaded(false, keepLoading);
            }

            private getExchangeRate() {
                this.mainUtilityService.isInitialized.intialized = false;
                let dataPromise = this.fxRateService.getExchangeRate(this.nextPage, this.pageSize, JSON.stringify(this.filters), JSON.stringify(this.sort));
                dataPromise.then(result => {
                    this.fxRateData = result;
                    this.loadGridData();
                    this.setCurrencyDropdown()
                });
                dataPromise.catch((resp) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(resp);
                });
                dataPromise.finally(() => {
                    this.mainUtilityService.isInitialized.intialized = true;
                });
            }

            private loadServerData(gridCols, sortCols, lazyLoading: boolean = false) {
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
                                this.filters[defName] = [startDate, endDate];
                            } else {
                                this.filters[defName] = [term];
                            }
                        }
                    });
                }

                // set sorts
                if (sortCols) {
                    this.sort = <ISortModel>{};
                    sortCols.forEach((col) => {
                        this.sort = {
                            sortColumn: col.field,
                            sortDescending: col.sort.direction !== 'asc'
                        }
                    });
                }

                let promise = this.fxRateService.getExchangeRate(this.nextPage, this.pageSize, this.filters, this.sort);

                promise.then((result) => {
                    this.fxRateData = result;
                    this.loadGridData(lazyLoading);

                });
                promise.finally(() => {
                    this.mainUtilityService.isInitialized.intialized = true;
                });
            }

            private validateDelete() {
                this.canDelete = this.canWrite && this.selectedRows.length > 0 &&
                    this.selectedRows.filter(f => !f.isOverrideRate).length === 0;
            }

            private validateExport() {
                this.canExport = this.selectedRows.length > 0;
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
            fxRateForm: IFxRateForm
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
            Special = 'specialeRate'
        }

        interface IFxRateForm extends IFormController, IFxRateBase {
        }

        interface IFxRateUpdateForm extends IFxRateBase {
            id: number
        }

        interface IFxRateBase {
            asOfDate: Date,
            fromCurrency: string,
            toCurrency: string,
            highRate: number,
            lowRate: number,
            averageRate: number,
            openingRate: number,
            closingRate: number,
            specialRate?: number
        }

        interface IFxRate {
            data: Array<IFxRateForm>,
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