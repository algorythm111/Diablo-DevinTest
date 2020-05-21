namespace admin.grants {
    (function() {
        angular.module("admin.grants")
            .controller('adminGrantsProcessPiuEventsController', ["grantService", "$scope", "uiAlertsService", "validationService", "$localStorage", "$uibModal",
                (grantService, $scope, uiAlertsService, validationService, $localStorage, $uibModal) => new GrantsProcessPiuEventsController(grantService, $scope, uiAlertsService, validationService, $localStorage, $uibModal)]);

        interface IProfitInterestControllerScope extends ng.IScope {
            piuViewProcessEventForm: ng.IFormController;
            selectedRecords: any;
            $parent: any;
        }

        interface ProcessEventsFilters {
            grantNumber: number,
            vestDateStart: Date,
            vestDateEnd: Date,
            vestBeginDate: Date,
            vestEndDate: Date,
            grantDateStart: Date,
            grantDateEnd: Date,
            deferredReleaseDateStart: Date,
            deferredReleaseDateEnd: Date,
            retirementEligibilityDateStart: Date,
            retirementEligibilityDateEnd: Date,
            perfGrantNumber: number,
            performanceEventType: string,
            performanceModel: number,
            performanceFactor: number,
            beginDate: Date,
            endDate: Date,
            isUnsuspended: boolean,
            taxEventTypeCode: string,
            grantTypes: string[]
        }

        interface GridOptions {
            data: any[];
            columnDefs: any;
        }
        
        class GrantsProcessPiuEventsController implements ng.IController {
            columnDefsRS: any;
            columnDefsPerf: any;
            showRecords: boolean;
            noRecordsFound: boolean;
            isFilterDisabled: boolean;
            isViewClicked: boolean;
            processEventsFilters: ProcessEventsFilters;
            gridOptions: GridOptions;
            isUnsuspendedCheckboxDisabled: boolean;
            isUnsuspended: boolean; 
            precision: number;
            todayDate: Date;
            beginDate: Date;
            isPerfModelSelectDisabled: boolean;
            noMarketPriceErrorList: string[];
            bankingNotFullyProcessedErrorList: string[];
            noMarketPriceError: string;
            bankingNotFullyProcessedError: string;
            totalRecords: number;
            marketPriceDates: Date[];

            constructor(private grantService: any, private $scope: IProfitInterestControllerScope, private uiAlertsService: IUiAlertsService, private validationService: any, private $localStorage: Storage, private $uibModal: ng.ui.bootstrap.IModalService) {
                this.todayDate = new Date();
                this.beginDate = new Date("1/1/1990");
                this.totalRecords = 0;
                this.isViewClicked = false;
                this.processEventsFilters = {
                    grantNumber: null,
                    vestDateStart: this.beginDate,
                    vestDateEnd: this.todayDate,
                    vestBeginDate: this.beginDate,
                    vestEndDate: this.todayDate,
                    grantDateStart: null,
                    grantDateEnd: null,
                    deferredReleaseDateStart: null,
                    deferredReleaseDateEnd: null,
                    retirementEligibilityDateStart: null,
                    retirementEligibilityDateEnd: null,
                    perfGrantNumber: null,
                    performanceEventType: null,
                    performanceModel: null,
                    performanceFactor: null,
                    beginDate: null,
                    endDate: null,
                    isUnsuspended: false,
                    taxEventTypeCode: null,
                    grantTypes: ['PIU']
                }

                this.gridOptions = {
                    data: null,
                    columnDefs: null
                }

                this.columnDefsRS = [
                    { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 150 },
                    { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                    { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                    { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
                ];

                this.columnDefsPerf = [
                    { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 }, // participant name
                    { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 180 },
                    { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 }
                ];
                
                this.$scope.$watch('selectedRecords.rows', (newVal: string, oldVal: string) => {
                    if (newVal !== oldVal) {
                        this.$scope.$parent.headerCtrl.actionList.forEach(function(actionItem) {
                            if (actionItem.displayName === "PROCESS SELECTED") {
                                actionItem.disabled = newVal.length === 0;
                            }
                        });
                    }
                })

                window.currentContext.set('ADMINISTRATION.GRANTS.VIEWPROCESSEVENTS.PIU');
            }

            generateEventGrid = () => {
                this.showRecords = false;
                this.noRecordsFound = false;
                this.isFilterDisabled = false;
                this.processEventsFilters.vestDateStart = null;
                this.processEventsFilters.vestDateEnd = null;
                let columns = [];

                let columnDefSetRS = [
                    { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 }, // participant name
                    { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'eventType', displayName: 'EVENT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'eventDate', displayName: 'EVENT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 }
                ];

                 let columnDefSetVisibleFalsePerf = [
                    //hidden
                    { field: 'sharesGranted', displayName: 'TARGET SHARES AWARDED', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                    { field: 'deuEventShares', displayName: 'TARGET DEUs AWARDED', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.formatNumber() },
                    { field: 'eventTargetShares', displayName: 'TARGET SHARES SCHEDULED TO VEST', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                    { field: 'deuScheduledToVested', displayName: "TARGET DEUs SCHEDULED TO VEST", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", minWidth: 280, cellFilter: this.formatNumber() },
                    { field: 'performanceFactor', displayName: "PERFORMANCE FACTOR", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: "number" },
                    { field: 'cancelledShares', displayName: 'NO. OF SHARES TO CANCEL', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                    { field: 'deuCancelledShares', displayName: 'NO. OF DEUs TO CANCEL', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.formatNumber() },
                    { field: 'incrementalShares', displayName: "NO. OF INCREMENTAL SHARES", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: this.grantService.formatShareNumber() },
                    { field: 'deuIncrementalShares', displayName: "NO. OF INCREMENTAL DEUs", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.formatNumber() },
                    { field: 'sharesToEarn', displayName: "NO. OF SHARES TO BE EARNED AND VESTING", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                    { field: 'deusToEarn', displayName: "NO. OF DEUs TO BE EARNED AND VESTING", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 250, cellFilter: this.formatNumber() }
                ];

                let columnDefSetlastPerf = [
                    { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                    { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
                ];

                if (this.grantService.selectedEventType === '0') { // RS Vest with Release
                    this.isUnsuspendedCheckboxDisabled = false;
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.isPerfModelSelectDisabled = false;
                    this.processEventsFilters.performanceModel = null;
                    columnDefSetRS.pop();
                    columns = [
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150, filters: [{}, { term: new Date() }] },
                        { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'deuSharesAwarded', displayName: 'DEU SHARES', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: this.formatNumber() },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                } else if (this.grantService.selectedEventType === '1') { // Perf Banking
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.processEventsFilters.performanceModel = 2;
                    this.isPerfModelSelectDisabled = true;
                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false, minWidth: 150 }, // participant name
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true,  minWidth: 150 },
                        { field: 'beginDate', displayName: 'BEGIN DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center'  ,filterCellFiltered: true,  minWidth: 150 },
                        { field: 'endDate', displayName: 'END DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center',  minWidth: 150 },
                        { field: 'metricName', displayName: 'METRIC NAME', visible: true, enableColumnMenu: false, minWidth: 150 },
                        { field: 'eventTargetShares', displayName: 'EVENT TARGET SHARES', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'cancelledShares', displayName: 'SHARES TO CANCEL', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'incrementalShares', displayName: "INCREMENTAL SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'actualPerformanceFactor', displayName: "ACTUAL PERFORMANCE FACTOR", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 220, cellFilter: "number" },
                        { field: 'factoredShares', displayName: "FACTORED SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() }
            
                    ];
                } else if (this.grantService.selectedEventType === '2') { // Perf Vest with Release
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.isPerfModelSelectDisabled = false;
                    this.processEventsFilters.performanceModel = null;
                    columnDefSetVisibleFalsePerf.forEach(function (column) {
                        column.visible = true;
                    });
                    columns = [
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                } else if (this.grantService.selectedEventType === '3') { // Perf CPSU Payout with Release
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.isPerfModelSelectDisabled = false;
                    this.processEventsFilters.performanceModel = null;
                    columns = [
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                }

                if (this.grantService.selectedEventType === '0') {
                    this.gridOptions.columnDefs = this.columnDefsRS.concat(columns, columnDefSetRS);
                } else if (['1', '2', '3'].indexOf(this.grantService.selectedEventType) > -1) {
                    this.gridOptions.columnDefs = this.columnDefsPerf.concat(columns, columnDefSetVisibleFalsePerf, columnDefSetlastPerf);
                }
            };

            viewRecords = () => {
                let alert = {} as IAlert;
                const activeForm = this.$scope.piuViewProcessEventForm;
                this.noMarketPriceError = "";
                this.bankingNotFullyProcessedError = "";
                this.noMarketPriceErrorList = [];
                this.bankingNotFullyProcessedErrorList = [];
                this.grantService.processPerformanceAward.awardsOutsideRange = [];
                this.uiAlertsService.clearAlerts();
                this.grantService.processEventsFilters = this.processEventsFilters;
                this.grantService.processPerformanceAward.awardsOutsideRangeFlag = false;
                this.isViewClicked = true;
                this.gridOptions.data = [];
                this.$scope.selectedRecords.rows = [];

                if (activeForm.$invalid) {
                    alert = {
                        type: 'danger',
                        message: 'There are missing fields required to View Records. See the fields indicated below....'
                    }
                    this.uiAlertsService.addNewAlert(alert);
                    this.validationService.setFormDirty(activeForm);
                } else {
                    this.grantService.isInitialized.intialized = false;

                    if (this.grantService.selectedEventType === '0') {
                        this.processEventsFilters.isUnsuspended = this.isUnsuspended;
                        this.processEventsFilters.taxEventTypeCode = 'nv';

                        const eventFilters = JSON.stringify(this.processEventsFilters);
                        const getPromise = this.grantService.getRecordsForPiuEvents(eventFilters);
                        getPromise.then(rsAwards => {
                            this.marketPriceDates = [];
                            this.gridOptions.data = [];
                            let dateLookup = {};
                            let marketPriceDates = [];
                            this.uiAlertsService.clearAlerts();
                            if (rsAwards.isPlansWithoutFmvRecords) {
                                this.uiAlertsService.createErrorAlert(rsAwards.plansWithoutFmvRecordsMessage);
                            } else {
                                this.uiAlertsService.clearAlerts();
                                this.grantService.processAward = rsAwards;
                                this.showRecords = rsAwards.awards.length > 0;
                                this.noRecordsFound = !this.showRecords;
                                this.isFilterDisabled = this.showRecords;

                                if (this.grantService.processAward.isWithoutMarketPrice) {
                                    if (['nv', 'dv', 'crsuPayout'].indexOf(this.grantService.selectedEventType) >= 0) {
                                        const col = _.findWhere<any, any>(this.gridOptions.columnDefs, { 'field': 'vestDate' });
                                        if (col && col.filters) {
                                            if (col.filters.length === 2 && this.grantService.processAward.isWithoutMarketPrice) {
                                                const array = _.reject(this.grantService.processAward.marketPriceZeros, item => this.filterMarketPriceDates(item, col.filters[0].term, col.filters[1].term));
                                                if (array.length > 0) {
                                                    marketPriceDates = this.getDatesFromArray(array);
                                                }
                                            }
                                        } else {
                                            marketPriceDates = this.getDatesFromArray(this.grantService.processAward.marketPriceZeros);
                                        }
                                    } else {
                                        marketPriceDates = this.getDatesFromArray(this.grantService.processAward.marketPriceZeros);
                                    }

                                    if (this.grantService.processAward.isWithoutMarketPrice && marketPriceDates.length === 0) {
                                        marketPriceDates = this.getDatesFromArray(this.grantService.processAward.marketPriceZeros);
                                    }
                                }

                                // set the prices to the look up hash table for the purpose of fast lookup and the removal of duplicates
                                marketPriceDates.forEach(date => {
                                    if (date) {
                                        dateLookup[date.formatMMDDYYYY()] = true;
                                    }
                                });

                                // remove duplicates
                                marketPriceDates.forEach(date => {
                                    if (date && dateLookup[date.formatMMDDYYYY()]) {
                                        this.marketPriceDates.push(date);
                                    }
                                });

                                // remove checkbox
                                this.grantService.processAward.awards.forEach(award => {
                                    award.isCheckboxRemoved = dateLookup[award.marketPriceDate];
                                });

                                this.gridOptions.data = this.grantService.processAward.awards;
                            }
                        });
                        getPromise.catch(error => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(error);
                        });
                        getPromise.finally(() => {
                            this.grantService.isInitialized.intialized = true;
                        });
                    } else if (['1', '2', '3'].indexOf(this.grantService.selectedEventType) > -1) {
                        this.processEventsFilters.vestBeginDate = this.processEventsFilters.vestDateStart;
                        this.processEventsFilters.vestEndDate = this.processEventsFilters.vestDateEnd;
                        this.processEventsFilters.perfGrantNumber = this.processEventsFilters.grantNumber;
                        this.processEventsFilters.performanceEventType = this.grantService.selectedEventType;
                        const processPerfAwardFilters = JSON.stringify(this.processEventsFilters);
                        const getPromise = this.grantService.getRecordsForPerfPiuEvents(processPerfAwardFilters);
                        getPromise.then(result => {
                            this.marketPriceDates = [];
                            const modifiedRecords = this.constructErrorMessages(result.awards);
                            this.grantService.processPerformanceAward = result;
                            this.totalRecords = result.awards.length;
                            this.noRecordsFound = result.awards.length === 0;
                            this.showRecords = result.awards.length > 0;

                            this.gridOptions.data = modifiedRecords;
            
                            if (this.grantService.processPerformanceAward.awardsOutsideRangeFlag) {
                                this.grantService.processPerformanceAward.awardsOutsideRange = result.awardsOutsideRange;
                            }
            
                            this.uiAlertsService.clearAlerts();
                        });
                        getPromise.catch(error => {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(error);
                        });
                        getPromise.finally(() => {
                            this.grantService.isInitialized.intialized = true;
                        });
                    }
                }
            }

            constructErrorMessages = (records: any) : any[] => {
                var modifiedRecords = angular.copy(records);
                var marketPriceDates = [];

                modifiedRecords.forEach(function (record) {

                    if (angular.isDefined(record.marketPriceAtVest) && record.marketPriceAtVest <= 0) { // it could be -1, if entity not found
                        marketPriceDates.push(record.marketPriceDate);
                        record.isCheckboxRemoved = true;
                    }

                    if (angular.isDefined(record.bankingFullyProcessed) && record.bankingFullyProcessed === 'N') {
                        this.bankingNotFullyProcessedErrorList.push(record.awardNumber);
                        record.isCheckboxRemoved = true;
                    }
                });

                // remove duplicates
                marketPriceDates.forEach(function (dateStr) {
                    if (this.noMarketPriceErrorList.indexOf(dateStr) === -1) {
                        this.noMarketPriceErrorList.push(dateStr);
                    }
                });
                
                if (this.noMarketPriceErrorList.length > 0) {
                    this.noMarketPriceError = "No Market Price exists for the following date(s). Processing cannot occur until a Market Price has been entered for the following date(s):";
                }

                if (this.bankingNotFullyProcessedErrorList.length > 0) {
                    this.bankingNotFullyProcessedError =
                        "The selected grants cannot be processed: Please process all banking events.";
                }

                return modifiedRecords;
            }

            resetRecords = () => {
                this.showRecords = false;
                this.isFilterDisabled = false;
                this.noRecordsFound = false;
                for (var key in this.processEventsFilters) {
                    if (this.processEventsFilters.hasOwnProperty(key)) {
                        this.processEventsFilters[key] = null;
                    };
                }
                this.processEventsFilters.vestDateStart = this.beginDate;
                this.processEventsFilters.vestDateEnd = this.todayDate;
                this.gridOptions.data = [];
                this.$scope.selectedRecords.rows = [];
                this.grantService.grantService.selectedEventType = null;
                this.isUnsuspended = false;
                this.isUnsuspendedCheckboxDisabled = true;
                this.validationService.setFormPristine(this.$scope.piuViewProcessEventForm);
            }

            viewAwardsOutsideRange = () => {
                this.$uibModal.open({
                    templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.awardsOutOfRange.details.html',
                    controller: 'adminGrantsAwardsOutOfRangeDetailsController',
                    controllerAs: 'ctrl',
                    size: 'new-grant-confirm',
                    resolve: {
                        param: () => {
                            return { data: this.grantService.processPerformanceAward.awardsOutsideRange, performanceFactor: this.processEventsFilters.performanceFactor };
                        }
                    }
                });
            };

            formatNumber = () : string => {
                return 'this.formatNumberLocale:' + this.precision;
            }

            filterMarketPriceDates = (term, from, to) : boolean => {
                term = term.replace(/\\/g, "");

                if (from == undefined) from = '';
                if (to == undefined) to = '';

                if (from.length === 0 && to.length === 0) {
                    return false;
                }

                var now;
                var compare;
                if (from.length === 0 && to.length > 0) {
                    now = moment(to);
                    if (term) {
                        compare = moment(term);
                        if (compare.isSameOrBefore(now, 'day')) return false;
                    }
                } else if (from.length > 0 && to.length === 0) {
                    now = moment(from);
                    if (term) {
                        compare = moment(term);
                        if (compare.isSameOrAfter(now, 'day')) return false;
                    }
                } else {
                    var now1 = moment(from);
                    var now2 = moment(to);

                    if (now1.isAfter(now2)) return true;

                    if (term) {
                        compare = moment(term);

                        if (compare.isSameOrAfter(now1, 'day') && compare.isSameOrBefore(now2, 'day')) return false;

                    }
                }
                return true;
            }

            getDatesFromArray = (array) : Date[] => {
                return _.map(array, function (item: string) { return new Date(item) });
            }
        }
    })();
}