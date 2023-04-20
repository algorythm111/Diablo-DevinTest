namespace admin.comms {

    class NotificationStatusController {

        public readonly actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Retry Selected",
                action: () => this.retryNotifications(),
                disabled: () => this.spinnerStatus.active
                    || !this.selectedItems?.length
                    || !this.selectedItems.every(x => x.status === 'Failed'),
                safeForReadOnly: false,
            }
        ];

        public readonly spinnerStatus = { active: false };
        public readonly columnDefs: uiGrid.IColumnDef[];
        public readonly dataPager;
        public readonly serverFilters;
        public selectedItems: NotificationStatus[];

        public static readonly $inject = [
            "$q",
            "$state",
            "notificationService",
            "uiAlertsService",
            "uiGridConstants",
        ];

        constructor(
            private readonly $q: ng.IQService,
            private readonly $state: ng.ui.IStateService,
            private readonly notificationService: NotificationService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
        ) {
            this.columnDefs = this.getColumnDefs();
            this.dataPager = this.getDataPager.bind(this);

            const defer = this.$q.defer();
            this.serverFilters = defer.promise;
            defer.resolve(this.getServerFilters());
        }

        private retryNotifications() {
            const ids = this.selectedItems.map(x => x.queueId);
            this.spinnerStatus.active = true;
            this.notificationService.retryNotifications(ids).then(r => {
                this.uiAlertsService.clearAndSuccess("Notifications");
                this.$state.reload();
            }, e => {
                this.spinnerStatus.active = false;
                this.uiAlertsService.danger("Error updating notifications.");
            });
        }

        private getColumnDefs() {
            return [
                { field: "equityHolderCode", displayName: "EQUITYHOLDERCODE", visible: false },
                { field: "firstName", displayName: "FIRST NAME", visible: true },
                { field: "lastName", displayName: "LAST NAME", visible: true },
                { field: "emailAddress", displayName: "EMAIL ADDRESS", visible: true },
                { field: "isManualEmail", displayName: "MANUAL EMAIL", visible: false },
                { field: "templateName", displayName: "TEMPLATE NAME", visible: true },
                { field: "status", displayName: "EMAIL STATUS", visible: true, filter: { type: this.uiGridConstants.filter.SELECT } },
                { field: "sendAfter", displayName: "SEND AFTER", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: "queueTimeStamp", displayName: "QUEUED AT", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: "lastModifiedDate", displayName: "STATUS UPDATED AT", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
            ] as uiGrid.IColumnDef[];
        }

        private getServerFilters() {
            return [
                {
                    id: "status",
                    value: [
                        "Queued",
                        "Delayed",
                        "Ready",
                        "Retry",
                        "Failed",
                        "Sent",
                        "Immediate",
                        "Processing",
                    ]
                }
            ];
        }

        private getDataPager(pageSize: number, pageNum: number, _: Date, filters: uic.types.IFilters, sort: uic.types.ISort) {
            const promise = this.notificationService.getNotificationLog(pageSize, pageNum, filters, sort)
                .then(response => {
                    response.data.forEach(item => {
                        if (item.sendAfter) {
                            item.sendAfter = new Date(item.sendAfter);
                        }
                        if (item.queueTimeStamp) {
                            item.queueTimeStamp = new Date(item.queueTimeStamp);
                        }
                        if (item.lastModifiedDate) {
                            item.lastModifiedDate = new Date(item.lastModifiedDate);
                        }
                    });
                    return response;
                });
            return promise;
        }
    }

    (() => {
        angular.module('admin.comms').controller('notificationStatusController', NotificationStatusController);
    })();
}
