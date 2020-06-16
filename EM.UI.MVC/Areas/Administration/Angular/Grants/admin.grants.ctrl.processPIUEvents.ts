namespace admin.grants {
    (() => {

        interface IProfitInterestControllerScope extends ng.IScope {
            piuViewProcessEventForm: ng.IFormController;
            selectedRecords: any;
            $parent: any;
        }

        interface ProcessEventsFilters {
            grantNumber: number;
            vestDateStart: Date;
            vestDateEnd: Date;
            vestBeginDate: Date;
            vestEndDate: Date;
            grantDateStart: Date;
            grantDateEnd: Date;
            deferredReleaseDateStart: Date;
            deferredReleaseDateEnd: Date;
            retirementEligibilityDateStart: Date;
            retirementEligibilityDateEnd: Date;
            perfGrantNumber: number;
            performanceEventType: string;
            performanceModel: number;
            performanceFactor: number;
            beginDate: Date;
            endDate: Date;
            isUnsuspended: boolean;
            taxEventTypeCode: string;
            grantTypes: string[];
        }

        interface IProcessInterimSelectedAward {
            eventsFilters: ProcessEventsFilters;
            overrideEventDate: Date;
            overrideTaxCompensationFmv: number;
            overrideWhtcFmv: number;
            overrideAcctEffectiveDateType: string;
            overrideAcctEffectiveDate: Date;
            awards: any[];
        }

        interface GridOptions {
            data: any[];
            columnDefs: any[];
        }

        interface IDateHash {
            [details: string]: boolean;
        }

        class GrantsProcessPiuEventsController implements ng.IController {
            columnDefsRS: any;
            columnDefsPerf: any;
            showRecords: boolean;
            noRecordsFound: boolean;
            isFilterDisabled: boolean;
            isViewClicked: boolean;
            processEventsFilters: ProcessEventsFilters;
            processInterimSelectedAward: IProcessInterimSelectedAward;
            gridOptions: GridOptions;
            repurchaseOptions: GridOptions;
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
            useValidEventTypeLabel: boolean;
            useValidLabel: boolean;
            isPerformanceFactorDisabled: boolean;

            //private callingDataPagerDirFn: () => any;
            dataPagerForRepurchase: any;

            constructor(private grantService: any,
                private $scope: IProfitInterestControllerScope,
                private uiAlertsService: IUiAlertsService,
                private validationService: any,
                private $localStorage: Storage,
                private $uibModal: ng.ui.bootstrap.IModalService,
                private $timeout: ng.ITimeoutService) {
                this.todayDate = new Date();
                this.beginDate = new Date("1/1/1990");
                this.totalRecords = 0;
                this.isViewClicked = false;

                this.showRecords = false;
                this.noRecordsFound = false;
                this.isFilterDisabled = false;

                this.useValidEventTypeLabel = true;
                this.useValidLabel = true;
                this.isPerfModelSelectDisabled = true;
                this.isPerformanceFactorDisabled = true;
                this.isUnsuspendedCheckboxDisabled = true;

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

                this.processInterimSelectedAward = {
                    eventsFilters: this.processEventsFilters,
                    overrideEventDate: null,
                    overrideTaxCompensationFmv: null,
                    overrideWhtcFmv: null,
                    overrideAcctEffectiveDateType: "",
                    overrideAcctEffectiveDate: null,
                    awards: []
                };

                this.gridOptions = { data: [], columnDefs: [] }
                this.repurchaseOptions = { data: [], columnDefs: [] };

                this.$scope.$on('manualValidation',
                    value => {
                        if (angular.isDefined(value)) {
                            validationService.setFormDirty($scope.piuViewProcessEventForm);
                        };
                    });

                this.$scope.$watch('selectedRecords.rows',
                    (newVal: string, oldVal: string) => {
                        if (newVal !== oldVal) {
                            this.$scope.$parent.headerCtrl.actionList.forEach(actionItem => {
                                if (actionItem.displayName === "PROCESS SELECTED") {
                                    actionItem.disabled = newVal.length === 0;
                                }
                            });
                        }
                    });


                this.dataPagerForRepurchase = this.getDataPager();

                window.currentContext.set('ADMINISTRATION.GRANTS.VIEWPROCESSEVENTS.PIU');
            }

            setCallingDataPagerFn = (directiveFn): any => {
                this.callingDataPagerDirFn = directiveFn;
            }

            getDataPager = () => {
                return (pageSize, pageNum, asofDate, filters, sort) => {
                    filters = filters === typeof undefined || filters === null ? {} : filters;
                    asofDate = Date.now();
                    sort = sort === typeof undefined || filters === null
                        ? {
                            sortColumn: "grantDate",
                            sortDescending: true
                        }
                        : sort;
                    return this.grantService.getRecordsForPiuEvents(pageSize, pageNum, filters, sort);
                };
            }


            generateEventGrid = () => {
                let columns = [];

                if (this.grantService.selectedEventType === 0) { // PIU distribution
                    columns = [
                        {
                            field: 'name',
                            displayName: 'NAME',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        }, // participant name
                        {
                            field: 'equityholderCode',
                            displayName: 'PARTICIPANT ID',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardNumber',
                            displayName: 'GRANT NUMBER',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardType',
                            displayName: 'GRANT TYPE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'awardDate',
                            displayName: 'GRANT DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'sharesGranted',
                            displayName: 'SHARES GRANTED',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'number',
                            cellClass: 'grid-align-number-right',
                            minWidth: 150
                        },
                        {
                            field: 'eventType',
                            displayName: 'EVENT TYPE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'vestDate',
                            displayName: 'VESTING DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'numberOfEventShares',
                            displayName: 'SHARES FOR EVENT',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'number',
                            cellClass: 'grid-align-number-right',
                            minWidth: 150
                        },
                        {
                            field: 'sharesGranted',
                            displayName: 'SHARES GRANTED',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'number',
                            cellClass: 'grid-align-number-right',
                            minWidth: 150
                        },
                        {
                            field: 'grantAcceptanceReleaseDate',
                            displayName: 'GRANT ACCEPTANCE RELEASE DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 250
                        },
                        {
                            field: 'stockOptionPlanName',
                            displayName: 'PLAN',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'text',
                            minWidth: 150
                        },
                        {
                            field: 'relationship',
                            displayName: 'RELATIONSHIP',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'equityholderStatus',
                            displayName: 'PARTICIPANT STATUS',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 200
                        },
                        {
                            field: 'grantPackageCode',
                            displayName: 'GRANT PACKAGE CODE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 200
                        },
                        {
                            field: 'country',
                            displayName: 'COUNTRY',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'subsidiary',
                            displayName: 'SUBSIDIARY',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'branch',
                            displayName: 'BRANCH',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'labels',
                            displayName: 'AWARD LABELS',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150,
                            cellTemplate:
                                '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>'
                        }
                    ];

                } else if (this.grantService.selectedEventType === 1) { // Perf Banking
                    columns = [
                        {
                            field: 'name',
                            displayName: 'NAME',
                            visible: true,
                            enableColumnMenu: false,
                            minWidth: 150
                        }, // participant name
                        {
                            field: 'equityholderCode',
                            displayName: 'PARTICIPANT ID',
                            visible: true,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardNumber',
                            displayName: 'GRANT NUMBER',
                            visible: true,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardType',
                            displayName: 'GRANT TYPE',
                            visible: true,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'awardDate',
                            displayName: 'GRANT DATE',
                            visible: true,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'beginDate',
                            displayName: 'BEGIN DATE',
                            visible: true,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'endDate',
                            displayName: 'END DATE',
                            visible: true,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            minWidth: 150
                        },
                        {
                            field: 'metricName',
                            displayName: 'METRIC NAME',
                            visible: true,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'eventTargetShares',
                            displayName: 'EVENT TARGET SHARES',
                            visible: true,
                            enableColumnMenu: false,
                            cellClass: 'grid-align-number-right-18',
                            minWidth: 150,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'cancelledShares',
                            displayName: 'SHARES TO CANCEL',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 150,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'incrementalShares',
                            displayName: "INCREMENTAL SHARES",
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 200,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'actualPerformanceFactor',
                            displayName: "ACTUAL PERFORMANCE FACTOR",
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 220,
                            cellFilter: "number"
                        },
                        {
                            field: 'factoredShares',
                            displayName: "FACTORED SHARES",
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 150,
                            cellFilter: this.grantService.formatShareNumber()
                        }
                    ];
                } else if ([2, 3].indexOf(this.grantService.selectedEventType) >= 0
                ) { // PIU Cash distributon and PIU Share distribution

                    columns = [
                        {
                            field: 'name',
                            displayName: 'NAME',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        }, // participant name
                        {
                            field: 'equityholderCode',
                            displayName: 'PARTICIPANT ID',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardNumber',
                            displayName: 'GRANT NUMBER',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardType',
                            displayName: 'GRANT TYPE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'awardDate',
                            displayName: 'GRANT DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            headerCellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'stockOptionPlanName',
                            displayName: 'PLAN',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'text',
                            minWidth: 180
                        },
                        {
                            field: 'relationship',
                            displayName: 'RELATIONSHIP',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'equityholderStatus',
                            displayName: 'PARTICIPANT STATUS',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 200
                        },
                        {
                            field: 'vestDate',
                            displayName: 'VESTING DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'grantAcceptanceReleaseDate',
                            displayName: 'GRANT ACCEPTANCE RELEASE DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 250
                        },
                        {
                            field: 'sharesGranted',
                            displayName: 'TARGET SHARES AWARDED',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 280,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'eventTargetShares',
                            displayName: 'TARGET SHARES SCHEDULED TO VEST',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 280,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'performanceFactor',
                            displayName: "PERFORMANCE FACTOR",
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 150,
                            cellFilter: "number"
                        },
                        {
                            field: 'cancelledShares',
                            displayName: 'NO. OF SHARES TO CANCEL',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 150,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'incrementalShares',
                            displayName: "NO. OF INCREMENTAL SHARES",
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 200,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'sharesToEarn',
                            displayName: "NO. OF SHARES TO BE EARNED AND VESTING",
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: "number",
                            cellClass: "grid-align-number-right-18",
                            headerCellClass: "grid-align-right",
                            minWidth: 280,
                            cellFilter: this.grantService.formatShareNumber()
                        },
                        {
                            field: 'grantPackageCode',
                            displayName: 'GRANT PACKAGE CODE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 200
                        },
                        {
                            field: 'country',
                            displayName: 'COUNTRY',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'subsidiary',
                            displayName: 'SUBSIDIARY',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'branch',
                            displayName: 'BRANCH',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'labels',
                            displayName: 'AWARD LABELS',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150,
                            cellTemplate:
                                '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>'
                        }
                    ];
                } else if (this.grantService.selectedEventType === 4) {
                    columns = [
                        {
                            field: 'name',
                            displayName: 'NAME',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        }, // participant name
                        {
                            field: 'equityholderCode',
                            displayName: 'PARTICIPANT ID',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardNumber',
                            displayName: 'GRANT NUMBER',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'awardType',
                            displayName: 'GRANT TYPE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'awardDate',
                            displayName: 'GRANT DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'sharesGranted',
                            displayName: 'SHARES GRANTED',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'number',
                            cellClass: 'grid-align-number-right',
                            minWidth: 150
                        },
                        {
                            field: 'eventType',
                            displayName: 'EVENT TYPE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150
                        },
                        {
                            field: 'vestDate',
                            displayName: 'VESTING DATE',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: 'date:"MM/dd/yyyy"',
                            type: 'date',
                            cellClass: 'grid-align-center',
                            filterCellFiltered: true,
                            minWidth: 150
                        },
                        {
                            field: 'numberOfEventShares',
                            displayName: 'SHARES FOR EVENT',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'number',
                            cellClass: 'grid-align-number-right',
                            minWidth: 150
                        },
                        {
                            field: 'sharesGranted',
                            displayName: 'SHARES GRANTED',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'number',
                            cellClass: 'grid-align-number-right',
                            minWidth: 150
                        },
                        {
                            field: 'stockOptionPlanName',
                            displayName: 'PLAN',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            type: 'text',
                            minWidth: 150
                        },
                        {
                            field: 'relationship',
                            displayName: 'RELATIONSHIP',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 150
                        },
                        {
                            field: 'equityholderStatus',
                            displayName: 'PARTICIPANT STATUS',
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            filter: { type: 'select' },
                            minWidth: 200
                        }
                    ];
                }

                if (this.grantService.selectedEventType < 4) {
                    this.gridOptions.columnDefs = columns;
                } else {
                    this.repurchaseOptions.columnDefs = columns;
                }


            };

            settingModelAndFactorFields = () => {

                this.todayDate = new Date();
                this.beginDate = new Date("1/1/1990");
                this.totalRecords = 0;
                this.isViewClicked = false;

                this.showRecords = false;
                this.noRecordsFound = false;
                this.isFilterDisabled = false;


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

                this.gridOptions = { data: [], columnDefs: [] }
                this.repurchaseOptions = { data: [], columnDefs: [] };

                this.isUnsuspendedCheckboxDisabled = true;

                if (this.grantService.selectedEventType === 0) {
                    const monthAgoDate = new Date();
                    monthAgoDate.setMonth(monthAgoDate.getMonth() - 1);
                    this.processEventsFilters.vestDateStart = monthAgoDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.processEventsFilters.vestBeginDate = monthAgoDate;
                    this.processEventsFilters.vestEndDate = this.todayDate;
                    this.isUnsuspendedCheckboxDisabled = false;
                } else if (this.grantService.selectedEventType === 1) {
                    this.processEventsFilters.performanceModel = 2;
                    this.isPerfModelSelectDisabled = true;
                    this.isPerformanceFactorDisabled = this.grantService.selectedEventType !== 1;
                    this.processEventsFilters.performanceFactor = null;

                } else {
                    this.processEventsFilters.performanceModel = null;
                    this.isPerfModelSelectDisabled = false;
                    this.isPerformanceFactorDisabled = false;
                    this.processEventsFilters.performanceFactor = null;
                    if (this.grantService.selectedEventType === 0) {
                        this.isUnsuspendedCheckboxDisabled = false;
                    }
                }

                this.useValidLabel = true;
                this.useValidEventTypeLabel = true;
                this.$scope.piuViewProcessEventForm.$setPristine();
            };


            resettingLabel() {

                if (this.processEventsFilters.performanceFactor) {
                    this.useValidLabel = true;
                } else {
                    this.useValidLabel = false;
                }
            }

            resettingPerformanceFactor = () => {
                this.useValidLabel = true;
                if (this.processEventsFilters.performanceModel === 2) {
                    this.processEventsFilters.performanceFactor = null;
                }

                this.$scope.piuViewProcessEventForm.performanceFactor.$setPristine();
            }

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

                this.gridOptions = { data: [], columnDefs: [] }
                this.repurchaseOptions = { data: [], columnDefs: [] }

                this.$scope.selectedRecords.rows = [];

                if (activeForm.eventType.$invalid) {
                    this.useValidEventTypeLabel = false;
                    alert = {
                        type: 'danger',
                        message: 'Event Type is required. See the field indicated below.'
                    }
                    this.uiAlertsService.addNewAlert(alert);
                    this.$scope.$broadcast("manualValidation", true);
                    return;
                }

                if ([1, 2, 3].indexOf(this.grantService.selectedEventType) >= 0) {
                    if (activeForm.performanceModel.$invalid) {
                        this.useValidLabel = false;
                        alert = {
                            type: 'danger',
                            message: 'Performance Model is required. See the field indicated below.'
                        };
                        this.uiAlertsService.addNewAlert(alert);
                        this.$scope.$broadcast("manualValidation", true);
                        return;
                    }
                    if (activeForm.performanceFactor.$invalid) {
                        this.useValidLabel = false;
                        alert = {
                            type: 'danger',
                            message: 'Performance Factor is required. See the field indicated below.'
                        }
                        this.uiAlertsService.addNewAlert(alert);
                        this.$scope.$broadcast("manualValidation", true);
                        return;
                    }
                }

                if (activeForm.$invalid) {
                    alert = {
                        type: 'danger',
                        message: 'There are missing fields required to View Records. See the fields indicated below....'
                    }
                    this.uiAlertsService.addNewAlert(alert);
                    this.$scope.$broadcast("manualValidation", true);
                    return;
                }

                this.grantService.isInitialized.intialized = false;
                this.isViewClicked = true;

                this.uiAlertsService.clearAlerts();

                //set the column definitions
                this.generateEventGrid();

                alert = {
                    type: 'info',
                    message: 'Getting PIU event information...'
                };

                this.uiAlertsService.addNewAlert(alert);

                if (this.grantService.selectedEventType === 0) {
                    this.processEventsFilters.isUnsuspended = this.isUnsuspended;
                    this.processEventsFilters.taxEventTypeCode = 'PIU';
                    this.processInterimSelectedAward.eventsFilters = this.processEventsFilters;
                    this.processInterimSelectedAward.eventsFilters.isUnsuspended = this.isUnsuspended;
                    this.processInterimSelectedAward.overrideEventDate = null;
                    this.processInterimSelectedAward.overrideTaxCompensationFmv = null;
                    this.processInterimSelectedAward.overrideWhtcFmv = null;
                    this.processInterimSelectedAward.overrideAcctEffectiveDateType = "";
                    this.processInterimSelectedAward.overrideAcctEffectiveDate = null;
                    this.grantService.processInterimSelectedAward = this.processInterimSelectedAward;

                    const eventFilters = JSON.stringify(this.processEventsFilters);
                    const getPromise = this.grantService.getRecordsForPiuEvents(eventFilters);
                    getPromise.then(rsAwards => {
                        const dateLookup: IDateHash = {};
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
                                const col = _.findWhere<any, any>(this.gridOptions.columnDefs, { 'field': 'vestDate' });
                                if (col && col.filters) {
                                    if (col.filters.length === 2 &&
                                        this.grantService.processAward.isWithoutMarketPrice) {
                                        const array = _.reject(this.grantService.processAward.marketPriceZeros,
                                            item => this.filterMarketPriceDates(item,
                                                col.filters[0].term,
                                                col.filters[1].term));
                                        if (array.length > 0) {
                                            marketPriceDates = this.getDatesFromArray(array);
                                        }
                                    }
                                } else {
                                    marketPriceDates =
                                        this.getDatesFromArray(this.grantService.processAward.marketPriceZeros);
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
                                    this.noMarketPriceErrorList.push(date);
                                }
                            });

                            if (this.noMarketPriceErrorList.length > 0) {
                                this.noMarketPriceError =
                                    "No Market Price exists for the following date(s). Processing cannot occur until a Market Price has been entered for the following date(s):";
                            }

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
                } else if ([1, 2, 3].indexOf(this.grantService.selectedEventType) > -1) {
                    this.processEventsFilters.vestBeginDate = this.processEventsFilters.vestDateStart;
                    this.processEventsFilters.vestEndDate = this.processEventsFilters.vestDateEnd;
                    this.processEventsFilters.perfGrantNumber = this.processEventsFilters.grantNumber;
                    this.processEventsFilters.performanceEventType = this.grantService.selectedEventType;
                    const processPerfAwardFilters = JSON.stringify(this.processEventsFilters);
                    const getPromise = this.grantService.getRecordsForPerfPiuEvents(processPerfAwardFilters);
                    getPromise.then(result => {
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
                } else if (this.grantService.selectedEventType === 4) {
                    this.$timeout(() => {
                        this.dataPagerForRepurchase = this.getDataPager();
                        this.callingDataPagerDirFn();
                    });
                }

            } // it could be -1, if entity not found

            // remove duplicates
            constructErrorMessages(records: any): any[] {
                const modifiedRecords = angular.copy(records);
                const marketPriceDates = [];

                modifiedRecords.forEach(record => {

                    if (angular.isDefined(record.marketPriceAtVest) && record.marketPriceAtVest <= 0
                    ) { // it could be -1, if entity not found
                        marketPriceDates.push(record.marketPriceDate);
                        record.isCheckboxRemoved = true;
                    }

                    if (angular.isDefined(record.bankingFullyProcessed) && record.bankingFullyProcessed === 'N') {
                        this.bankingNotFullyProcessedErrorList.push(record.awardNumber);
                        record.isCheckboxRemoved = true;
                    }
                });

                // remove duplicates
                marketPriceDates.forEach(dateStr => {
                    if (this.noMarketPriceErrorList.indexOf(dateStr) === -1) {
                        this.noMarketPriceErrorList.push(dateStr);
                    }
                });

                if (this.noMarketPriceErrorList.length > 0) {
                    this.noMarketPriceError =
                        "No Market Price exists for the following date(s). Processing cannot occur until a Market Price has been entered for the following date(s):";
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
                for (let key in this.processEventsFilters) {
                    if (this.processEventsFilters.hasOwnProperty(key)) {
                        this.processEventsFilters[key] = null;
                    };
                }
                this.processEventsFilters.vestDateStart = this.beginDate;
                this.processEventsFilters.vestDateEnd = this.todayDate;
                this.processEventsFilters.performanceModel = null;
                this.gridOptions = {
                    data: [],
                    columnDefs: []
                }
                this.$scope.selectedRecords.rows = [];
                this.grantService.selectedEventType = null;
                this.isUnsuspended = false;
                this.isUnsuspendedCheckboxDisabled = true;
                this.validationService.setFormPristine(this.$scope.piuViewProcessEventForm);
            }

            viewAwardsOutsideRange = () => {
                this.$uibModal.open({
                    templateUrl:
                        '/em/Areas/Administration/Angular/Grants/admin.grants.modal.awardsOutOfRange.details.html',
                    controller: 'adminGrantsAwardsOutOfRangeDetailsController',
                    controllerAs: 'ctrl',
                    size: 'new-grant-confirm',
                    resolve: {
                        param: () => {
                            return {
                                data: this.grantService.processPerformanceAward.awardsOutsideRange,
                                performanceFactor: this.processEventsFilters.performanceFactor
                            };
                        }
                    }
                });
            };

            formatNumber = (): string => {
                return 'formatNumberLocale:' + this.precision;
            }

            filterMarketPriceDates = (term, from, to): boolean => {
                term = term.replace(/\\/g, "");

                if (from === undefined) from = '';
                if (to === undefined) to = '';

                if (from.length === 0 && to.length === 0) {
                    return false;
                }

                let now: moment.Moment;
                let compare: moment.Moment;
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
                    const now1 = moment(from);
                    const now2 = moment(to);

                    if (now1.isAfter(now2)) return true;

                    if (term) {
                        compare = moment(term);

                        if (compare.isSameOrAfter(now1, 'day') && compare.isSameOrBefore(now2, 'day')) return false;

                    }
                }
                return true;
            }

            getDatesFromArray = (array): Date[] => {
                return _.map(array, (item: string) => new Date(item));
            }

        }

        angular.module("admin.grants")
            .controller('adminGrantsProcessPiuEventsController', ["grantService", "$scope", "uiAlertsService", "validationService", "$localStorage", "$uibModal", "$timeout",
                (grantService, $scope, uiAlertsService, validationService, $localStorage, $uibModal, $timeout) => new GrantsProcessPiuEventsController(grantService, $scope, uiAlertsService, validationService, $localStorage, $uibModal, $timeout)]);
    })();
}