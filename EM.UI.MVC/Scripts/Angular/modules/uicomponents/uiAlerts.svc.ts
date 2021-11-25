namespace uic {
    export class UiAlertsService {

        public alerts = [] as IAlert[];

        public static readonly $inject = [
        ];

        constructor(
        ) { }

        /**
         * Add a new info (blue) alert.
         * @param message
         */
        public addInfo(message: string) {
            this.addNewAlert({ type: 'info', message: message });
        }

        /**
         * Add a new success (green) alert.
         * @param message
         */
        public addSuccess(message: string) {
            this.addNewAlert({ type: 'success', message: message });
        }

        /**
         * Add a new danger (red) alert.
         * @param message
         */
        public addDanger(message: string) {
            this.addNewAlert({ type: 'danger', message: message });
        }

        /**
         * Add a new warning (yellow) alert.
         * @param message
         */
        public addWarning(message: string) {
            this.addNewAlert({ type: 'warning', message: message });
        }

        /**
         * Replace all visible alerts with a new info (blue) alert.
         * @param message
         */
        public info(message: string) {
            this.clearAlerts();
            this.addInfo(message);
        }

        /**
         * Replace all visible alerts with a new success (green) alert.
         * @param message
         */
        public success(message: string) {
            this.clearAlerts();
            this.addSuccess(message);
        }

        /**
         * Replace all visible alerts with a new danger (red) alert.
         * @param message
         */
        public danger(message: string) {
            this.clearAlerts();
            this.addDanger(message);
        }

        /**
         * Replace all visible alerts with a new warning (yellow) alert.
         * @param message
         */
        public warning(message: string) {
            this.clearAlerts();
            this.addWarning(message);
        }

        public addNew(event: 'info' | 'saving' | 'saved' | 'success' | 'validation' | 'error', eventItem?: string, errorMessage?: string) {
            var alert = {} as IAlert;
            switch (event) {
                case "info":
                case "saving":
                    alert.type = "info";
                    alert.message = errorMessage === undefined ? "Saving..." : errorMessage;
                    break;
                case "saved":
                case "success":
                    alert.type = "success";
                    alert.message = errorMessage === undefined ? eventItem + " saved successfully..." : errorMessage;
                    break;
                case "validation":
                    alert.type = "danger";
                    alert.message = errorMessage === null ? "Validation error " : errorMessage;
                    break;
                case "error":
                default:
                    alert.type = "danger";
                    alert.message = errorMessage === null ? "Error saving " + eventItem : errorMessage;
                    break;
            }
            this.alerts.push(alert);
        }

        public clearAndSaving() {
            this.clearAlerts();
            this.addNew("saving");
        }

        public clearAndError(eventItem: string, errorMsg: string) {
            this.clearAlerts();
            this.addNew("error", eventItem, errorMsg);
        }

        public clearAndErrors(eventItem: string, errorMsgs: string[]) {
            this.clearAlerts();
            if (errorMsgs.length > 0) {
                errorMsgs.forEach(function (errorMsg) {
                    this.addNew("error", eventItem, errorMsg);
                });
            }
        }

        public clearAndSuccess(eventItem: string) {
            this.clearAlerts();
            this.addNew("saved", eventItem);
        }

        public addNewAlert(alert: IAlert) {
            this.alerts.push(alert);
        }

        public closeAlert(index: number) {
            this.alerts.splice(index, 1);
        }

        public clearAlerts() {
            this.alerts.splice(0, this.alerts.length);
        }

        public createSavingAlert() {
            var alert = {
                type: "info",
                message: "Saving changes..."
            } as IAlert;
            this.addNewAlert(alert);
        }

        public createSavedAlert() {
            var alert = {
                type: "success",
                message: "Saved Successfully."
            } as IAlert;
            this.alerts.push(alert);
        }

        public createErrorAlert(response) {
            if (response.status === 500) {
                var alert = {} as IAlert;
                alert.type = "danger";
                alert.message = "Error while saving.";
                this.alerts.push(alert);
            } else {
                if (angular.isDefined(response.data)) {
                    response.data.errors.forEach(function (item) {
                        var alert = {} as IAlert;
                        alert.type = "danger";
                        alert.message = item;
                        this.alerts.push(alert);
                    });
                } else {
                    var singlealert = {} as IAlert;
                    singlealert.type = "danger";
                    singlealert.message = response;
                    this.alerts.push(singlealert);
                }
            }
        }

        public createWarningAlerts(warningList: string[]) {
            warningList.forEach(function (warning) {
                var alert = {} as IAlert;
                alert.type = "warning";
                alert.message = warning;
                this.alerts.push(alert);
            });
        }
    }

    angular.module('uic').service('uiAlertsService', UiAlertsService);
}