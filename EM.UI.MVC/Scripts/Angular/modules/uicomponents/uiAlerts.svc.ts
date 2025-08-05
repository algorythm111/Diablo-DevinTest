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
            const alert = {} as IAlert;
            switch (event) {
                case "info":
                case "saving":
                    alert.type = "info";
                    alert.message = errorMessage === undefined ? "Saving..." : errorMessage;
                    break;
                case "saved":
                case "success":
                    alert.type = "success";
                    alert.message = errorMessage === undefined ? eventItem + " saved successfully." : errorMessage;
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
                errorMsgs.forEach(errorMsg => {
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
            this.addInfo("Saving changes\u2026");
        }

        public createSavedAlert() {
            this.addSuccess("Saved Successfully.");
        }

        createErrorAlert = (response?: string | ng.IHttpResponse<ISaveResult>) => {
            if (typeof response === 'string') {
                this.addDanger(response);
            } else if (response?.status === 504) {
                this.addDanger("Our servers are busy. Please try again shortly!"); // might happen in Azure
            } else if (response?.status === 503) {
                this.addDanger("The service is unavailable at this moment. We expect to be back online soon. Please try again in a while.");
            } else if (response?.status === 403 && this.isAzureResponse(response)) {
                this.addDanger("Our security system detected an unusual request and blocked it. If you believe this is an error, please contact customer service.");
            } else if (response?.status === 403) {
                this.addDanger("Your session has timed out. Please log in again to continue.");
            } else if (typeof response?.data === 'string' && response.data) {
                this.addDanger(response.data);
            } else if (Array.isArray(response?.data?.errors)) {
                for (let msg of response.data.errors) {
                    if (typeof msg === 'string') this.addDanger(msg);
                }
            } else {
                this.addDanger("Something went wrong. Please try again. If the problem persists, contact customer service for assistance.");
            }
        }

        public createWarningAlerts(warningList: string[]) {
            warningList.forEach(x => this.addWarning(x));
        }

        private isAzureResponse(response: ng.IHttpResponse<any>) {
            const serverHeader = angular.isFunction(response?.headers) && response.headers('Server');
            return typeof serverHeader === 'string' && serverHeader.includes('Azure');
        }
    }

    angular.module('uic').service('uiAlertsService', UiAlertsService);
}