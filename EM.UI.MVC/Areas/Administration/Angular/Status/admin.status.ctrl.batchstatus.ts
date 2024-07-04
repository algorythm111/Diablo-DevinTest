class batchStatusController {
    public static readonly $inject = ["statusGateway", "$state", "downloadFileSvc", "uiAlertsService"];

    selectedBatchLogs = [];
    spinner = {
            active: true
        };

    // data to be passed into the list page directive
    datasource= { data: [] };

    // name of the page to be passed into the list page directive
    pageName= "Batch Status";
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
        }];


    // column definitions to be passed into the list page directive
    columnDefs = [
        { field: 'batchNumber', displayName: 'BATCH NUMBER', visible: true, type: 'number' },
        { field: 'batchType', displayName: 'BATCH TYPE', visible: true },
        { field: 'triggeredBy', displayName: 'TRIGGERED BY', visible: true },
        { field: 'planName', displayName: 'PLAN NAME', visible: true },
        { field: 'planId', displayName: 'PLAN ID', visible: true, type: 'number' },
        { field: 'startTime', displayName: 'START TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
        { field: 'endTime', displayName: 'END TIME', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
        { field: 'status', displayName: 'STATUS', visible: true },
        { field: 'statusRemarks', displayName: 'STATUS REMARKS', visible: true, minWidth: 250 },
        {
            field: "downloadFile", displayName: 'BATCH REPORT', visible: true, cellTemplate:
                "<div>" +
                "<i class=\"glyphicon glyphicon-download-alt\" ng-click=\"grid.appScope.downloadFile(row.entity.batchNumber);\" title=\"Download Batch Report\">&nbsp;</i>" +
                "</div>"
        }
        ];

        gridScopeObjects = {
            downloadFile : (batchNo) => {
                let promise = this.statusGateway.getBatchReportData(batchNo);
                promise.then((data) => {
                    let fileName = "RE Batch Report " + batchNo;
                    let contentType = "text/csv";

                    this.downloadFileSvc.downloadFile(data.data, fileName, contentType);
                })
                .catch(e => {
                    console.error(e);
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(e.message);
                });
            }
    };   
}
angular.module("admin.status").controller("statusBatchStatusController", batchStatusController);
