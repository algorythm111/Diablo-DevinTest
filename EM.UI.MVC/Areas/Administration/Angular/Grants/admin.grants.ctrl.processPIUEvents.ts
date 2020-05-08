namespace admin.grants {
    (function() {
        angular.module("admin.grants")
            .controller('adminGrantsProcessPiuEventsController', ["grantService", "$scope", "uiAlertsService", "validationService", "$localStorage",
            (grantService, $scope, uiAlertsService, validationService, $localStorage) => new GrantsProcessPiuEventsController(grantService, $scope, uiAlertsService, validationService, $localStorage)]);

        interface ProfitInterestControllerScope extends ng.IScope {
            profitInterestForm: ng.IFormController;
            selectedRecords: any;
        }

        interface ProcessEventsFilters {
            grantNumber: number,
            vestDateStart: Date,
            vestDateEnd: Date,
            grantDateStart: Date,
            grantDateEnd: Date,
            deferredReleaseDateStart: Date,
            deferredReleaseDateEnd: Date,
            retirementEligibilityDateStart: Date,
            retirementEligibilityDateEnd: Date
        }

        interface GridOptions {
            data: any[];
            columnDefs: any;
        }
        
        class GrantsProcessPiuEventsController implements ng.IController {
            columnDefs: any;
            showRecords: boolean;
            noRecordsFound: boolean;
            isFilterDisabled: boolean;
            processEventsFilters: ProcessEventsFilters;
            gridOptions: GridOptions;
            selectedEventType: number;
            isUnsuspendedCheckboxDisabled: boolean;
            isUnsuspended: boolean; 
            precision: number;
            todayDate: Date;
            beginDate: Date;
            selectedModel: number;
            isPerfModelSelectDisabled: boolean;

            constructor(private grantService: any, private $scope: ProfitInterestControllerScope, private uiAlertsService: IUiAlertsService, private validationService: any, private $localStorage: Storage) {
                this.todayDate = new Date();
                this.beginDate = new Date("1/1/1990");

                this.processEventsFilters = {
                    grantNumber: null,
                    vestDateStart: this.beginDate,
                    vestDateEnd: this.todayDate,
                    grantDateStart: null,
                    grantDateEnd: null,
                    deferredReleaseDateStart: null,
                    deferredReleaseDateEnd: null,
                    retirementEligibilityDateStart: null,
                    retirementEligibilityDateEnd: null 
                }

                this.columnDefs = [
                    { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 150 },
                    { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                    { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
                    { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
                ];

                window.currentContext.set('ADMINISTRATION.GRANTS.VIEWPROCESSEVENTS.PIU');

            }

            generateEventGrid = () => {
                this.showRecords = false;
                this.noRecordsFound = false;
                this.isFilterDisabled = false;
                this.processEventsFilters.vestDateStart = null;
                this.processEventsFilters.vestDateEnd = null;
                var columns = [];

                var columnDefSet1 = [
                    { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 }, // participant name
                    { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                    { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'eventType', displayName: 'EVENT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                    { field: 'eventDate', displayName: 'EVENT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 }
                ];

                if (this.selectedEventType === 0) {
                    this.isUnsuspendedCheckboxDisabled = false;
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.isPerfModelSelectDisabled = false;
                    this.selectedModel = null;
                    columnDefSet1.pop();
                    columns = [
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150, filters: [{}, { term: new Date() }] },
                        { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'deuSharesAwarded', displayName: 'DEU SHARES', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: this.formatNumber() },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                } else if (this.selectedEventType === 1) {
                    this.isUnsuspendedCheckboxDisabled = false;
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.selectedModel = 0;
                    this.isPerfModelSelectDisabled = true;
                    columns = [
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'suspensionReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                        { field: 'grantAcceptanceReleaseDate ', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                        { field: 'releaseDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                } else if (this.selectedEventType === 2) {
                    this.isUnsuspendedCheckboxDisabled = true;
                    this.isUnsuspended = false;
                    this.isPerfModelSelectDisabled = false;
                    this.selectedModel = null;
                    columns = [
                        { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                        { field: 'suspensionReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 200 },
                        { field: 'releaseDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                } else if (this.selectedEventType === 3) {
                    this.isUnsuspendedCheckboxDisabled = false;
                    this.processEventsFilters.vestDateStart = this.beginDate;
                    this.processEventsFilters.vestDateEnd = this.todayDate;
                    this.isPerfModelSelectDisabled = false;
                    this.selectedModel = null;
                    columns = [
                        { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                        { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                    ];
                }

                this.gridOptions.columnDefs = columnDefSet1.concat(columns, this.columnDefs);
            };

            viewRecords = () => {
                var alert = {} as IAlert;
                var activeForm = this.$scope.profitInterestForm;
                this.uiAlertsService.clearAlerts();

                if (activeForm.$invalid) {
                    alert = {
                        type: 'danger',
                        message: 'There are missing fields required for view precess. See the fields indicated below....'
                    }
                    this.uiAlertsService.addNewAlert(alert);
                    this.validationService.setFormDirty(activeForm);
                } else {

                }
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

                this.selectedEventType = null;
                this.isUnsuspended = false;
                this.isUnsuspendedCheckboxDisabled = true;
                this.validationService.setFormPristine(this.$scope.profitInterestForm);
            }

            formatNumber = () : string => {
                return 'formatNumberLocale:' + this.precision;
            }
        }
    })();
}