namespace admin.status {
    class StatusIssuerRowErrModalController {
        initialized: boolean = false;
        transferId: number;
        connectorFileId: number;
        data: settings.utilities.ErrorRow[] = [];
        columns: settings.utilities.ColumnMeta[] = [];
        isVerifiedOrSubmitted: boolean = true;
        isDownloadImpRecBtnDisabled: boolean;
        private intervalPromise: ng.IPromise<any>;
        private readonly timeout: number = 5000;
        private hasChanges: boolean = false;
        private readonly issuerStagingUrl: string;
        canceler: ng.IDeferred<any>;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "statusGateway",
            "$uibModalInstance",
            "issuerlog",
            "$confirm",
            'modalAlertService',
            '$timeout',
            '$scope',
            "downloadFileSvc",
            "$q",
            "$http",
            "$location"
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly issuerlog,
            private readonly $confirm,
            private readonly modalAlertService: any,
            private readonly $timeout: ng.ITimeoutService,
            private readonly $scope: ng.IScope,
            private readonly downloadFileSvc,
            private readonly $q,
            private readonly $http: ng.IHttpService,
            private readonly $location: ng.ILocationService
        ) {
            this.transferId = this.issuerlog.id;
            this.connectorFileId = this.issuerlog.connectorFileId;
            this.init();
            this.issuerStagingUrl = this.$location.protocol() + "://" + this.$location.host();
            this.$scope.$on('$destroy', () => {
                this.stopTransferStatusCheck();
            });
        }

        //#region Methods: Public
        public close(): void {
            if (this.hasChanges) {
                this.$confirm({ text: 'Unsubmitted or unverified changes will be discarded.', title: 'Warning' }, { size: 'sm' }, {})
                    .then(() => {
                        this.$uibModalInstance.close(null);
                    }, () => {
                        return;
                    });
            } else {
                this.$uibModalInstance.close(null);
            }
        }

        public verify(): void {
            this.modalAlertService.clearAlerts();
            // Creating a new canceler every time else the current request will be cancelled immediately if the previous request was cancelled
            this.canceler = this.$q.defer();
            this.initialized = false;
            let requestBody = this.prepareEditRequest(settings.utilities.TransferRequestType.Validate);
            this.isVerifiedOrSubmitted = false;

            //Using $http instead of $resource because $resource does not support cancellation of token in server side
            this.$http.post(this.issuerStagingUrl + "/em/api/connector/issuer/transfers/" + this.transferId + "/stageitems", requestBody, {
                timeout: this.canceler.promise // Attach the cancellation token
            }).then((result: any) => {
                if (result.data.errors.length > 0) {
                    result.data.errors.forEach((error) => {
                        this.modalAlertService.ClearAlerts();
                        this.modalAlertService.createErrorAlert(error);
                    });
                }
                else {
                    this.modalAlertService.clearAlerts();
                    this.modalAlertService.addNewAlert({ type: "success", message: "Submitted edited data." });
                    this.isVerifiedOrSubmitted = false;
                    this.startTransferStatusCheck();
                }
            }).catch(function (error) {
                // Checking if the request was canceled
                if (error && error.status === -1) {
                    this.modalAlertService.createErrorAlert("Cancelling the validation request");
                } else {
                    this.modalAlertService.createErrorAlert("Unable to verify transfer data");
                }
            }).finally(() => {
                this.initialized = true;
            })
        }

        public cancel(): void {
            (this.canceler)
            {
                //Cancelling the staging request
                this.canceler.resolve();
                this.statusGateway.cancelActiveTransferEdit(this.transferId).then((result) => {
                    this.modalAlertService.createErrorAlert("Validation cancelled successfully");

                }).catch((err) => {
                    this.modalAlertService.createErrorAlert(err);

                });
                this.stopTransferStatusCheck();
                this.isVerifiedOrSubmitted = true;
            }
        }

        public submit(): void {
            this.initialized = false;
            let requestBody = this.prepareEditRequest(settings.utilities.TransferRequestType.Import);

            this.statusGateway.stageTransferEditItems(this.transferId, requestBody).then((result) => {
                if (result.data.errors.length > 0) {
                    result.data.errors.forEach((error) => {
                        this.modalAlertService.createErrorAlert(error);
                    });
                }
                else {
                    this.$uibModalInstance.close(true);
                }
            }).catch(() => {
                this.modalAlertService.createErrorAlert("Unable to submit transfer data.");
            }).finally(() => {
                this.initialized = true;
            });
        }

        public downloadFile(): void {
            this.isDownloadImpRecBtnDisabled = true;
            var promise = this.statusGateway.downloadFile(this.transferId);
            promise.then((data) => {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];

                this.downloadFileSvc.downloadFile(data.data, fileName, contentType);
            }).catch(() => {
                this.modalAlertService.clearAlerts();
                var alert = { type: "danger", message: "Unable to download the file." };
                this.modalAlertService.addNewAlert(alert);
            }).finally(() => {
                this.isDownloadImpRecBtnDisabled = false;
            });
        }
        //#endregion

        //#region Methods: Private
        private init(): void {
            this.modalAlertService.clearAlerts();
            this.initialized = false;
            var dataPromise = this.statusGateway.getIssuerTransferErrorRows(this.transferId);
            dataPromise.then((result) => {
                this.isVerifiedOrSubmitted = result.data.isVerifiedOrSubmitted;
                this.columns = result.data.columns;
                this.data = result.data.rows;
                this.initialized = true;
                this.hasChanges = false;
                this.watchForChanges();
            });
        }

        private startTransferStatusCheck(): void {
            const checkStatus = () => {
                this.statusGateway.checkActiveEditTransfer(this.transferId).then((result) => {
                    if (!result.data.value) {
                        this.stopTransferStatusCheck();
                        this.init();
                    } else {
                        this.intervalPromise = this.$timeout(checkStatus, this.timeout);
                    }
                }).catch((err) => {
                    this.modalAlertService.createErrorAlert(err);
                    this.stopTransferStatusCheck();
                });
            };

            this.intervalPromise = this.$timeout(checkStatus, this.timeout);
        }

        private stopTransferStatusCheck(): void {
            if (this.intervalPromise) {
                this.$timeout.cancel(this.intervalPromise);
                this.intervalPromise = null;
            }
        }

        private prepareEditRequest(requestType: settings.utilities.TransferRequestType): settings.utilities.TransferEditRequest {
            let stageItems: settings.utilities.RowBase[] = this.data.map<settings.utilities.RowBase>(x => ({
                recNum: x.recNum,
                row: x.row
            }));

            return {
                requestType: requestType,
                items: stageItems
            };
        }

        private watchForChanges(): void {
            const unbindWatch = this.$scope.$watch(
                () => this.data,
                (newValue, oldValue) => {
                    if (newValue !== oldValue) {
                        this.hasChanges = true;
                        unbindWatch();
                    }
                },
                true
            );
        }
        //#endregion
    }

    (function () {
        angular.module('admin.status')
            .controller('StatusIssuerRowErrModalController', StatusIssuerRowErrModalController);
    })();
}
