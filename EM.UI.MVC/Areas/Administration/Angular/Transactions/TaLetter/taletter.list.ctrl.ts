class AdminTransactionsTaLetterListController {
    public pageName = 'History';
    public selectedItems = [];
    public spinnerStatus = { active: false };

    public columnDefs = [
        {
            field: 'letterName',
            name: 'letterName',
            displayName: 'Letter Name',
            cellTooltip: true,
            visible: true,
        },
        {
            field: 'controlNumber',
            name: 'controlNumber',
            displayName: 'Control Number',
            visible: true,
        },
        {
            field: 'runType',
            name: 'runType',
            displayName: 'Manual/Scheduled Run',
            visible: true,
            filter: {
                type: this.uiGridConstants.filter.SELECT,
                selectOptions: [
                    { value: 'Manual', label: 'Manual' },
                    { value: 'Scheduled', label: 'Scheduled' }
                ]
            },
        },
        {
            field: 'statusCode',
            name: 'statusCode',
            displayName: 'Status Code',
            visible: true,
            filter: { type: this.uiGridConstants.filter.SELECT },
        },
        {
            field: 'sentDate',
            name: 'sentDate',
            displayName: 'Sent Date/Time',
            visible: true,
            type: 'date',
            cellFilter: 'companyDateTime:"America/New_York" | suffix:"EST"', // eastern time
            filterCellFiltered: true,
        },
        {
            field: 'view',
            name: 'view',
            displayName: 'View',
            visible: true,
            width: 95,
            cellTemplate: `
              <div class='ui-grid-cell-contents actions-column'>
                <i class='icon-btn ri-lg' ng-disabled='row.entity.isDownloading' ng-class='{"ri-loader-4-line ri-spin":row.entity.isDownloading, "ri-search-eye-line": !row.entity.isDownloading}' aria-hidden='true' ng-click='grid.appScope.viewHistoryFile(row.entity)'></i>
              </div>`,
            filteringDisabled: true,
            enableSorting: false,
        },
    ] as uiGrid.IColumnDef[];

    public actionList = [
        {
            displayName: 'Setup Templates',
            action: () => this.$state.go('Transactions.TaLetter.Setup'),
            safeForReadOnly: true,
            hide: userProfile?.accessibleMenus?.indexOf('ADMINISTRATION.TRANSACTIONS.TALETTERSETUP') === -1,
        },
    ] as uic.types.ICallbackAction[];

    static readonly $inject = [
        '$state',
        'uiGridConstants',
        'taLetterService',
    ];

    constructor(
        private readonly $state: ng.ui.IStateService,
        private readonly uiGridConstants: uiGrid.IUiGridConstants,
        private readonly taLetterService: TaLetterService,
    ) {

    }

    dataPager = (pageSize: number, pageNum: number, _: Date, filters: uic.types.IFilters, sort: uic.types.ISort) => {
        return this.taLetterService.getHistory(pageSize, pageNum, _, filters, sort);
    };

    download = (entity) => {
        entity.isDownloading = true;
        this.taLetterService.downloadHistoryFile(entity.id).finally(() => delete entity.isDownloading);
    }

    viewHistoryFile = (entity) => {
        entity.isDownloading = true;
        this.taLetterService.viewHistoryFile(entity.id).finally(() => delete entity.isDownloading);
    }
}

angular.module('admin.transactions')
    .controller('adminTransactionsTaLetterListController', AdminTransactionsTaLetterListController);