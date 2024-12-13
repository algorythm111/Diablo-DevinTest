namespace admin.grants {
    (() => {

        interface IProfitInterestControllerScope extends ng.IScope {
            piuViewProcessEventForm: ng.IFormController;
            selectedRecords: any;
            $parent: any;
        }

        enum PiuEventType {
            PiuDistribution = 0,
            PiuBanking = 1,
            PiuPerformanceTrueup = 2,
            PiuPerformanceCash = 3,
            PiuPerformanceStock = 4,
            Piu83b = 5,
            PiuRepurchase = 6
        }

        interface IProcessEventsFilters {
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
            repurchaseDate: Date;
            piuEventDate: Date;
        }

        interface IProcessInterimSelectedAward {
            eventsFilters: IProcessEventsFilters;
            overrideEventDate: Date;
            overrideTaxCompensationFmv: number;
            overrideWhtcFmv: number;
            overrideAcctEffectiveDateType: string;
            overrideAcctEffectiveDate: Date;
            overrideRepurchasePrice: number;
            repurchaseDate: Date;
            awards: any[];
        }


        interface IGridOptions {
            data: any[];
            columnDefs: any[];
        }

        interface IGridOptionColumnDefs {
            columnDefs: any[];
            spinnerStatus: {
                active: boolean;
            };
        }

        interface IDateHash {
            [details: string]: boolean;
        }

        interface ISort {
            sortDescending: boolean;
            sortColumn: string;
        }

        interface IDictionary<T> {
            [key: string]: T;
        }

        class GrantsProcessPiuEventsController implements ng.IController {
            showRecords: boolean;
            noRecordsFound: boolean;
            isFilterDisabled: boolean;
            isViewClicked: boolean;
            processEventsFilters: IProcessEventsFilters;
            processInterimSelectedAward: IProcessInterimSelectedAward;
            gridOptions: IGridOptions;
            repurchaseOptions: IGridOptionColumnDefs;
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
            defer: angular.IDeferred<any>;
            defaultFilter: IDictionary<string[]>;
            defaultSort: ISort;
            serverFilters: angular.IPromise<any>;

            piuEventType = PiuEventType;

            constructor(private grantService: any,
                private $scope: IProfitInterestControllerScope,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: any,
                private $localStorage: Storage,
                private $uibModal: ng.ui.bootstrap.IModalService,
                private $q: ng.IQService) {

                const tempDate = new Date();
                this.todayDate = new Date(tempDate.getFullYear(), tempDate.getMonth(), tempDate.getDate());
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
                    grantTypes: ['PIU'],
                    repurchaseDate: this.todayDate,
                    piuEventDate: this.todayDate
                }

                this.processInterimSelectedAward = {
                    eventsFilters: this.processEventsFilters,
                    overrideEventDate: null,
                    overrideTaxCompensationFmv: null,
                    overrideWhtcFmv: null,
                    overrideAcctEffectiveDateType: "",
                    overrideAcctEffectiveDate: null,
                    overrideRepurchasePrice: null,
                    repurchaseDate: null,
                    awards: []
                };

                this.gridOptions = { data: [], columnDefs: [] };
                this.defaultSort = { sortColumn: "awardNumber", sortDescending: false };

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

                this.defer = $q.defer();
                this.serverFilters = this.defer.promise;

                window.currentContext.set('ADMINISTRATION.GRANTS.VIEWPROCESSEVENTS.PIU');
            }

            generateEventGrid = () => {
                let columns = [];

                if (this.grantService.selectedEventType === PiuEventType.Piu83b) {
                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'eventType', displayName: 'EVENT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'eventDate', displayName: 'EVENT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 150 }
                    ];
                } else if (PiuEventType.PiuDistribution === this.grantService.selectedEventType) { // PIU distribution
                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'eventType', displayName: 'EVENT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                        { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 150 },
                        { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150, maskColumns: 'f_RELATIONSHIP' },
                        { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200, maskColumns: 'f_STATUS' },
                        { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                        { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
                    ];

                } else if (this.grantService.selectedEventType === PiuEventType.PiuBanking) { // Perf Banking
                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'beginDate', displayName: 'BEGIN DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'endDate', displayName: 'END DATE', visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', minWidth: 150 },
                        { field: 'metricName', displayName: 'METRIC NAME', visible: true, enableColumnMenu: false, minWidth: 150 },
                        { field: 'eventTargetShares', displayName: 'EVENT TARGET SHARES', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'cancelledShares', displayName: 'SHARES TO CANCEL', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'incrementalShares', displayName: "INCREMENTAL SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'actualPerformanceFactor', displayName: "ACTUAL PERFORMANCE FACTOR", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 220, cellFilter: "number" },
                        { field: 'factoredShares', displayName: "FACTORED SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() }

                    ];
                } else if ([PiuEventType.PiuPerformanceCash, PiuEventType.PiuPerformanceStock].indexOf(this.grantService.selectedEventType) >= 0) { // PIU Cash distributon and PIU Share distribution

                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 180 },
                        { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150, maskColumns: 'f_RELATIONSHIP' },
                        { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200, maskColumns: 'f_STATUS' },
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                        { field: 'sharesGranted', displayName: 'TARGET SHARES AWARDED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'eventTargetShares', displayName: 'TARGET SHARES SCHEDULED TO VEST', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'performanceFactor', displayName: "PERFORMANCE FACTOR", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: "number" },
                        { field: 'cancelledShares', displayName: 'NO. OF SHARES TO CANCEL', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'incrementalShares', displayName: "NO. OF INCREMENTAL SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'sharesToEarn', displayName: "NO. OF SHARES TO BE EARNED AND VESTING", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                        { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
                    ];
                } else if (this.grantService.selectedEventType === PiuEventType.PiuRepurchase) {
                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 150 },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'eventType', displayName: 'EVENT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'eventDate', displayName: 'Event Date', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150, maskColumns: 'f_RELATIONSHIP' },
                        { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200, maskColumns: 'f_STATUS' }
                    ];
                } else if ([this.piuEventType.PiuPerformanceTrueup].indexOf(this.grantService.selectedEventType) >= 0) { // PIU Performance True Up

                    columns = [
                        { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
                        { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                        { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                        { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                        { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'relationship', displayName: 'RELATIONSHIP', visible: false, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150, maskColumns: 'f_RELATIONSHIP' },
                        { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: false, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200, maskColumns: 'f_STATUS' },
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: false, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                        { field: 'sharesGranted', displayName: 'TARGET SHARES AWARDED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'eventTargetShares', displayName: 'TARGET SHARES SCHEDULED TO VEST', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'performanceFactor', displayName: "PERFORMANCE FACTOR", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: "number" },
                        { field: 'cancelledShares', displayName: 'NO. OF SHARES TO CANCEL', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'incrementalShares', displayName: "NO. OF INCREMENTAL SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: this.grantService.formatShareNumber() },
                        { field: 'sharesToEarn', displayName: "NO. OF SHARES TO BE EARNED AND VESTING", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: this.grantService.formatShareNumber() },
                    ];
                }

                this.gridOptions.columnDefs = columns;
            };

            settingModelAndFactorFields = () => {

                const tempDate = new Date();
                this.todayDate = new Date(tempDate.getFullYear(), tempDate.getMonth(), tempDate.getDate());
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
                    grantTypes: ['PIU'],
                    repurchaseDate: this.processEventsFilters.repurchaseDate !== null ? this.processEventsFilters.repurchaseDate: this.todayDate,
                    piuEventDate: this.processEventsFilters.piuEventDate !== null ? this.processEventsFilters.piuEventDate: this.todayDate,
                }

                this.gridOptions = { data: [], columnDefs: [] }

                this.isUnsuspendedCheckboxDisabled = true;

                if ([PiuEventType.PiuDistribution, PiuEventType.PiuRepurchase].indexOf(this.grantService.selectedEventType) >= 0) {
                    const monthAgoDate = new Date(tempDate.getFullYear(), tempDate.getMonth(), tempDate.getDate());
                    monthAgoDate.setMonth(monthAgoDate.getMonth() - 1);
                    this.processEventsFilters.vestDateStart = monthAgoDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.processEventsFilters.vestBeginDate = monthAgoDate;
                    this.processEventsFilters.vestEndDate = this.todayDate;
                    if (this.grantService.selectedEventType === PiuEventType.PiuDistribution) {
                        this.isUnsuspendedCheckboxDisabled = false;
                    }
                } else if (this.grantService.selectedEventType === PiuEventType.PiuBanking) {
                    this.processEventsFilters.performanceModel = 2;
                    this.isPerfModelSelectDisabled = true;
                    this.isPerformanceFactorDisabled = this.grantService.selectedEventType !== PiuEventType.PiuBanking;
                    this.processEventsFilters.performanceFactor = null;

                } else if (this.grantService.selectedEventType === PiuEventType.PiuPerformanceTrueup) {
                    this.processEventsFilters.performanceModel = 2;
                } else {
                    this.processEventsFilters.performanceModel = null;
                    this.isPerfModelSelectDisabled = false;
                    this.isPerformanceFactorDisabled = false;
                    this.processEventsFilters.performanceFactor = null;
                    if (this.grantService.selectedEventType === PiuEventType.PiuDistribution) {
                        this.isUnsuspendedCheckboxDisabled = false;
                    }
                }

                if (this.grantService.processInterimSelectedAward) this.grantService.processInterimSelectedAward.overrideEventDate = null;
                if (this.grantService.processPerformanceAward) this.grantService.processPerformanceAward.overrideEventDate = null;

                this.useValidLabel = true;
                this.useValidEventTypeLabel = true;
                this.$scope.piuViewProcessEventForm.$setPristine();
            };


            resettingPerformanceFactorLabel = () => {

                if (this.processEventsFilters.performanceFactor) {
                    this.useValidLabel = true;
                } else {
                    this.useValidLabel = false;
                }
            }

            resettingRepurchaseDateLabel = () => {
                this.useValidLabel = true;
                if (this.processEventsFilters.repurchaseDate) {
                    this.$scope.piuViewProcessEventForm.repurchaseDate.$setValidity("invalidRepurchaseDateInPiuRepurchaseEvent", true);
                    this.$scope.piuViewProcessEventForm.repurchaseDate.$setPristine();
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

                if ([PiuEventType.PiuDistribution, PiuEventType.PiuPerformanceCash, PiuEventType.PiuPerformanceStock].indexOf(this.grantService.selectedEventType) >= 0) {
                    if (activeForm.piuEventDate.$invalid) {
                        this.useValidLabel = false;
                        alert = {
                            type: 'danger',
                            message: `Piu Event date is required. See the field indicated below.`
                        };
                        this.uiAlertsService.addNewAlert(alert);
                        this.$scope.$broadcast("manualValidation", true);
                        return;
                    }
                }

                if ([PiuEventType.PiuBanking, PiuEventType.PiuPerformanceCash, PiuEventType.PiuPerformanceStock].indexOf(this.grantService.selectedEventType) >= 0) {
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

                if (this.grantService.selectedEventType === PiuEventType.PiuRepurchase) {
                    if (activeForm.repurchaseDate.$invalid) {
                        this.useValidLabel = false;
                        alert = {
                            type: 'danger',
                            message: `Repurchase date is required. See the field indicated below.`
                        };
                        this.uiAlertsService.addNewAlert(alert);
                        this.$scope.$broadcast("manualValidation", true);
                        return;
                    }

                    const repurchaseDate = new Date(this.processEventsFilters.repurchaseDate.getFullYear(),
                        this.processEventsFilters.repurchaseDate.getMonth(),
                        this.processEventsFilters.repurchaseDate.getDate());

                    if (repurchaseDate > this.todayDate) {
                        activeForm.repurchaseDate.$setValidity("invalidRepurchaseDateInPiuRepurchaseEvent", false);
                        this.useValidLabel = false;
                        alert = {
                            type: 'danger',
                            message: `Repurchase date cannot be a future date. See the field indicated below.`
                        };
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

                if ([PiuEventType.PiuDistribution, PiuEventType.Piu83b].indexOf(this.grantService.selectedEventType) >= 0) {
                    this.processEventsFilters.isUnsuspended = this.isUnsuspended;
                    this.processEventsFilters.taxEventTypeCode = this.grantService.selectedEventType === PiuEventType.Piu83b ? 'PIU83b' : 'PIU';
                    this.processInterimSelectedAward.eventsFilters = this.processEventsFilters;
                    this.processInterimSelectedAward.eventsFilters.isUnsuspended = this.isUnsuspended;
                    this.processInterimSelectedAward.overrideEventDate = this.processEventsFilters.piuEventDate;
                    this.processInterimSelectedAward.overrideTaxCompensationFmv = null;
                    this.processInterimSelectedAward.overrideWhtcFmv = null;
                    this.processInterimSelectedAward.overrideAcctEffectiveDateType = "";
                    this.processInterimSelectedAward.overrideAcctEffectiveDate = null;
                    this.processInterimSelectedAward.overrideRepurchasePrice = null;
                    this.processInterimSelectedAward.repurchaseDate = null;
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
                                const col = _.findWhere<any>(this.gridOptions.columnDefs, { 'field': 'vestDate' });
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
                                const vestDate = new Date(award.vestDate);
                                award.isCheckboxRemoved = dateLookup[award.marketPriceDate] || this.processEventsFilters.piuEventDate < vestDate;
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
                }
                else if ([PiuEventType.PiuBanking, PiuEventType.PiuPerformanceCash, PiuEventType.PiuPerformanceStock].indexOf(this.grantService.selectedEventType) >= 0) {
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
                        this.isFilterDisabled = this.showRecords;

                        this.gridOptions.data = modifiedRecords;

                        this.grantService.processPerformanceAward.overrideEventDate =
                            [PiuEventType.PiuPerformanceCash, PiuEventType.PiuPerformanceStock].indexOf(this.grantService.selectedEventType) >= 0
                                ? this.processEventsFilters.piuEventDate
                                : null;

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
                else if ([PiuEventType.PiuPerformanceTrueup].indexOf(this.grantService.selectedEventType) >= 0) {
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
                        this.isFilterDisabled = this.showRecords;
                        this.gridOptions.data = modifiedRecords;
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
                else if (this.grantService.selectedEventType === PiuEventType.PiuRepurchase) {
                    this.processInterimSelectedAward.overrideRepurchasePrice = null;
                    this.processInterimSelectedAward.repurchaseDate = new Date(
                        this.processEventsFilters.repurchaseDate.getFullYear(),
                        this.processEventsFilters.repurchaseDate.getMonth(),
                        this.processEventsFilters.repurchaseDate.getDate());
                    this.grantService.processInterimSelectedAward = this.processInterimSelectedAward;

                    const eventFilters = JSON.stringify(this.processEventsFilters);
                    const repurchaseDate = new Date(this.processEventsFilters.repurchaseDate.getFullYear(),
                        this.processEventsFilters.repurchaseDate.getMonth(),
                        this.processEventsFilters.repurchaseDate.getDate());
                    const getPromise = this.grantService.getRecordsForPiuRepurchase(eventFilters);
                    getPromise.then(result => {
                        this.showRecords = result.awards.length > 0;
                        this.noRecordsFound = !this.showRecords;
                        this.isFilterDisabled = this.showRecords;
                        result.awards.forEach((item) => {
                            const dt = new Date(item.eventDate);
                            if (dt > repurchaseDate) {
                                item.isCheckboxRemoved = true;
                            }
                        });
                        this.gridOptions.data = result.awards;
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

                    const vestDate = new Date(record.vestDate);
                    if (this.processEventsFilters.piuEventDate < vestDate) {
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
                this.isViewClicked = false;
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
                this.grantService.selectedEventType = undefined;
                this.isUnsuspended = false;
                this.isUnsuspendedCheckboxDisabled = true;

                if (this.grantService.processInterimSelectedAward) this.grantService.processInterimSelectedAward.overrideEventDate = null;
                if (this.grantService.processPerformanceAward) this.grantService.processPerformanceAward.overrideEventDate = null;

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

                let now: any; // moment.Moment;
                let compare: any; // moment.Moment;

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
            .controller('adminGrantsProcessPiuEventsController', ["grantService", "$scope", "uiAlertsService", "validationService", "$localStorage", "$uibModal", "$q",
                (grantService, $scope, uiAlertsService, validationService, $localStorage, $uibModal, $q) => new GrantsProcessPiuEventsController(grantService, $scope, uiAlertsService, validationService, $localStorage, $uibModal, $q)]);
    })();
}
