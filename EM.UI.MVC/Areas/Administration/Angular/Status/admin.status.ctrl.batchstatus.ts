class batchStatusController {
    public static readonly $inject = ["statusGateway", "$state", "downloadFileSvc", "uiAlertsService"];

    selectedBatchLogs = [];
    spinner = {
            active: true
        };

    // data to be passed into the list page directive
    datasource= { data: [] };

    // name of the page to be passed into the list page directive
    pageName = "Batch Status";

    constructor(
        private readonly statusGateway,
        private $state: ng.ui.IStateService,
        private downloadFileSvc,
        private uiAlertsService
    ) {
        this.downloadFileSvc = downloadFileSvc;
        this.uiAlertsService = uiAlertsService;
    }

    // Data load
    dataPager = (pageSize, pageNum) => {
        var promise = this.statusGateway.getBatchStatusLogs(pageSize, pageNum);
        return promise;
    }

    refresh = () => {
        this.$state.reload();

    }

    actionList = [
        {
            displayName: "Refresh",
            action: this.refresh
        }
    ];

    // column definitions to be passed into the list page directive
    columnDefs = [
        { field: 'batchNumber', displayName: 'BATCH NUMBER', visible: true, type: 'number' },
        { field: 'batchType', displayName: 'BATCH TYPE', visible: true },
        { field: 'triggeredBy', displayName: 'TRIGGERED BY', visible: true },
        { field: 'planDetails', displayName: 'PLAN NAME', visible: true },
        { field: 'startTime', displayName: 'START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
        { field: 'endTime', displayName: 'END TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
        { field: 'status', displayName: 'STATUS', visible: true },
        { field: 'statusRemarks', displayName: 'STATUS REMARKS', visible: true, minWidth: 250 },
        {
            field: "downloadFile", displayName: 'BATCH REPORT', visible: true, maxWidth: 100, cellTemplate:
                `<div style='display: flex; justify-content: center;'class='left-buffer-lg actions-column ui-grid-cell-contents'>
                            <i class='glyphicon glyphicon-download-alt' ng-disabled='row.entity.isDownloading' ng-hide='row.entity.status!="Completed"' ng-class='{ "ri-loader-4-line ri-spin": row.entity.isDownloading, "glyphicon glyphicon-download-alt": !row.entity.isDownloading}' aria-hidden='true' title='Download Batch Report' ng-click="!row.entity.isDownloading && grid.appScope.downloadFile(row.entity,row.entity.batchNumber)"/>
                            </div>`                                        
        }
    ];
        
        gridScopeObjects = {
            downloadFile : (entity,batchNo) => {
                let promise = this.statusGateway.getBatchReportData(batchNo);
                if (!entity.isDownloading) {
                    entity.isDownloading = true;
                    promise.then((data) => {
                        let fileName = "RE Batch Report " + batchNo;
                        let contentType = "text/csv";

                        this.downloadFileSvc.downloadFile(data.data, fileName, contentType);
                    })
                        .catch(e => {
                            console.error(e);
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createErrorAlert(e.message);
                        })
                        .finally(() => entity.isDownloading = false);
                }
            }
    };   
}

angular.module("admin.status").controller("statusBatchStatusController", batchStatusController);
