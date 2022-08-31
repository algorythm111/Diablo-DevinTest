namespace admin.comms {

    class NotificationStatusController {

        public readonly actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Retry Selected",
                action: () => this.retryNotifications(),
                disabled: () => this.spinnerStatus.active
                    || !this.selectedItems?.length
                    || !this.selectedItems.every(x => x.status === 'Failed'),
            }
        ];

        public readonly spinnerStatus = { active: false };
        public readonly columnDefs: uiGrid.IColumnDef[];
        public datasourcePromise;
        public selectedItems: NotificationStatus[];

        public static readonly $inject = [
            "notificationService",
            "uiAlertsService",
            "$state"
        ];

        constructor(
            private readonly notificationService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $state: ng.ui.IStateService,
        ) {
            this.columnDefs = this.getColumnDefs();
            this.getNotificationLog();
        }

        private retryNotifications() {
            const handleError = () => {
                this.spinnerStatus.active = false;
                this.uiAlertsService.danger("Error updating notifications");
            };
            const ids = this.selectedItems.map(x => x.queueid);
            this.spinnerStatus.active = true;
            this.notificationService.retryNotifications(ids).then(r => {
                if (!r.successful) {
                    handleError();
                    return;
                }
                this.uiAlertsService.clearAndSuccess("Notifications");
                this.$state.reload();
            }, handleError);
        }

        private getColumnDefs() {
            return [
                { field: "equityholdercode", displayName: "EQUITYHOLDERCODE", visible: false },
                { field: "firstName", displayName: "FIRST NAME", visible: true },
                { field: "lastName", displayName: "LAST NAME", visible: true },
                { field: "emailaddress", displayName: "EMAIL ADDRESS", visible: true },
                { field: "isManualEmail", displayName: "MANUAL EMAIL", visible: false },
                { field: "templateName", displayName: "TEMPLATE NAME", visible: true, filter: { type: 'select' } },
                { field: "status", displayName: "EMAIL STATUS", visible: true, filter: { type: 'select' } },
                { field: "sendAfter", displayName: "SEND AFTER", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: "queueTimeStamp", displayName: "QUEUED AT", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: "lastModifiedDate", displayName: "STATUS UPDATED AT", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
            ] as uiGrid.IColumnDef[];
        }

        private getNotificationLog() {
            this.datasourcePromise = this.notificationService.getNotificationLog();
            this.datasourcePromise.then(response => {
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
                })
            });
        }
    }

    (function () {
        angular.module('admin.comms').controller('notificationStatusController', NotificationStatusController);
    })();
}
