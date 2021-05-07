namespace admin.comms {

    class NotificationStatusController {

        public actionList = [];
        public columnDefs: uiGrid.IColumnDef[];
        public datasourcePromise;

        public static readonly $inject = ["notificationService"];

        constructor(private notificationService) {
            this.columnDefs = this.getColumnDefs();
            this.getNotificationLog();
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
