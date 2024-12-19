namespace admin.grants {
    class AdminGrantTransferHeaderController {
        currentState: any = null;
        isNextButtonEnabled: boolean = false; // Track if Next button should be enabled

        public static $inject = [
            "grantService", '$state', 'transferService', '$scope', 'uiAlertsService', 'validationService', '$confirm', "customModalTemplateProvider"
        ];

        constructor(
            private grantService: GrantService,
            private $state,
            private transferService: TransferService,
            private $scope,
            private uiAlertsService,
            private validationService,
            private $confirm: IConfirmFactory,
            private customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider
        ) {
            this.init();
        }

        private init() {
            this.uiAlertsService.clearAlerts();
            this.currentState = this.$state;
            this.transferService.resetTransferDetails();
            // Watch for changes in selected rows
            this.$scope.$watch(() => this.transferService.preselectedTransferees.rows, (newSelected) => {
                this.isNextButtonEnabled = newSelected.length > 0; // Enable Next button if there are selected rows
            }, true);
        }

        public nextStep = () => {
            if (this.currentState.includes('Transferees')) {
                this.$state.go('TransferDetails');
            } else if (this.currentState.includes('TransferDetails')) {
                let transferDetails = this.transferService.transferDetails;
                const isValidTransfer = this.validateTransferDetails();
                const transferDetailErrorMessage = "There are missing fields required for transfer. See the tabs and fields indicated below";
                const transferDetailWarningMessage = "All shares are being transferred, so Full Grant Transfer is marked";

                if (transferDetails && !transferDetails.transferDate || !transferDetails.transferReason) {
                    this.uiAlertsService.danger(transferDetailErrorMessage);
                    this.validationService.setFormDirty(this.currentState.$current.locals["@"].$scope.transferDetailsForm);
                    this.$scope.$broadcast("manualValidation", true);
                } else if (isValidTransfer != TransferDetailStatus.ValidTransfer && isValidTransfer != TransferDetailStatus.ValidFullGrantTransfer) {
                    const alertMessage = this.getAlertMessage(transferDetails.fullGrantTransfer, isValidTransfer);
                    this.uiAlertsService.danger(alertMessage);
                    this.validationService.setFormDirty(this.currentState.$current.locals["@"].$scope.transferDetailsForm);
                    this.$scope.$broadcast("manualValidation", true);
                } else {
                    if (isValidTransfer == TransferDetailStatus.ValidFullGrantTransfer) {
                        this.transferService.transferDetails.fullGrantTransfer = true;
                        this.uiAlertsService.warning(transferDetailWarningMessage);
                    }
                    this.$state.go('ConfirmTransfer');
                }
            }
        }

        public previousStep = () => {
            if (this.currentState.includes('ConfirmTransfer')) {
                this.$state.go('TransferDetails');
            } else if (this.currentState.includes('TransferDetails')) {
                this.$state.go('Transferees');
            }
        }

        public transferGrant = () => {
            const evn = this;
            var newGrants = {};
            const confirmText = "Do you want to proceed with Transfer ? <br /> Click OK to proceed or Cancel to return.";
            const confirmTextSize = "sm";
            const confirmTitleText = "Confirm Transfer";
            const confirm = this.$confirm(
                { text: confirmText, title: confirmTitleText },
                { size: confirmTextSize, template: this.customModalTemplateProvider.template }
            );
            confirm.then(() => {
                this.grantService.isInitialized.initialized = true;
                this.transferService.createNewGrants();
            });
        }

        // Returns Alert Message for Invalid Grant Transfer
        private getAlertMessage(isFullGrantTransfer, invalidReason): string {
            const fullGrantTransferSegmentErrorMessage = "Total segment shares must be equal to available segment shares";
            const fullGrantTransferDividendErrorMessage = "Total segment dividends must be equal to available segment dividends";
            const partialGrantTransferSegmentErrorMessage = "Total segment shares must not exceed available segment shares";
            const partialGrantTransferDividendErrorMessage = "Total segment dividend must not exceed available segment dividends";
            const zeroTransferErrorMessage = "Number of dividends or shares to be transferred must be more than zero";
            const negativeDividendsErrorMessage = "Number of dividends to be transferred must be more than zero";
            const negativeSharesErrorMessage = "Number of shares to be transferred must be more than zero";

            // Happens when segment shares is greater than outstanding shares
            const fullGrantTransferOutstandingErrorMessage = "The shares to be transfered are not equal to outstanding shares";
            const partialGrantTransferOutstandingErrorMessage = "The shares to be transfered are more than outstanding shares";

            if (invalidReason == TransferDetailStatus.NoSharesTransfer)
                return zeroTransferErrorMessage;

            if (invalidReason == TransferDetailStatus.NegativeShareTransfer)
                return negativeSharesErrorMessage;

            if (invalidReason == TransferDetailStatus.NegativeDividendTransfer)
                return negativeDividendsErrorMessage;

            if (invalidReason == TransferDetailStatus.InvalidDividendSegment)
                return isFullGrantTransfer ? fullGrantTransferDividendErrorMessage : partialGrantTransferDividendErrorMessage;

            if (isFullGrantTransfer)
                return invalidReason == TransferDetailStatus.InvalidSegment ? fullGrantTransferSegmentErrorMessage : fullGrantTransferOutstandingErrorMessage;
            else
                return invalidReason == TransferDetailStatus.InvalidSegment ? partialGrantTransferSegmentErrorMessage : partialGrantTransferOutstandingErrorMessage;
        }

        // Checking the validity of total shares to be transfered
        private validateTransferDetails(): string {
            let transferDetails = this.transferService.transferDetails;
            let validator = TransferDetailStatus.ValidTransfer;
            let isFullGrantTransfer = !transferDetails.fullGrantTransfer;
            let totalSharesTransferredAllGrants = 0;
            let totalDividendsTransferredAllGrants = 0;
            this.transferService.expandAllSegments();

            this.transferService.transferGrantDetails.forEach(grant => {
                grant.vestingSchedules.forEach(schedule => {
                    schedule.vestingSegments.forEach(segment => {
                        this.ConvertNullSharesAndDividends(segment);
                        if (validator != TransferDetailStatus.NegativeShareTransfer && !this.IsShareNegative(segment))
                            validator = TransferDetailStatus.NegativeShareTransfer;
                        if (validator != TransferDetailStatus.NegativeDividendTransfer && !this.IsDividendNegative(segment))
                            validator = TransferDetailStatus.NegativeDividendTransfer;
                        let sharesToTransfer = this.calculateTotalsTransferred(segment, "SHARE");
                        let dividendsToTransfer = this.calculateTotalsTransferred(segment, "DIVIDEND");
                        totalSharesTransferredAllGrants += sharesToTransfer;
                        totalDividendsTransferredAllGrants += dividendsToTransfer;

                        // Calculating Shares to transfer and comparing with total shares in segment
                        if ((transferDetails.fullGrantTransfer && sharesToTransfer != segment.availableShares) || (!transferDetails.fullGrantTransfer && sharesToTransfer > segment.availableShares)) {
                            if (validator == TransferDetailStatus.ValidTransfer)
                                validator = TransferDetailStatus.InvalidSegment;
                            for (let index = 0; index < segment.transferees.length; index++) {
                                const transferShares = this.currentState.$current.locals["@"].$scope.transferDetailsForm['ppt_sharesToTransfer_' + grant.grantNumber + '_' + segment.segmentNumber + '_' + index];
                                if (transferShares.$valid)
                                    transferShares.$setValidity(this.transferService.validationErrorKey, false);
                            }
                        }

                        // Calculating Dividends to transfer and comparing with total dividends in segment
                        if (segment.availableDividends != 0 && (transferDetails.fullGrantTransfer && dividendsToTransfer != segment.availableDividends) || (!transferDetails.fullGrantTransfer && dividendsToTransfer > segment.availableDividends)) {
                            if (validator == TransferDetailStatus.ValidTransfer)
                                validator = TransferDetailStatus.InvalidDividendSegment;
                            for (let index = 0; index < segment.transferees.length; index++) {
                                const transferDividends = this.currentState.$current.locals["@"].$scope.transferDetailsForm['ppt_dividendsToTransfer_' + grant.grantNumber + '_' + segment.segmentNumber + '_' + index];
                                if (transferDividends.$valid)
                                    transferDividends.$setValidity(this.transferService.validationErrorKey, false);
                            }
                        }
                    });

                    // Checking if total shares transfered of all vesting segments with outstanding shares of grant
                    if (validator == TransferDetailStatus.ValidTransfer && ((transferDetails.fullGrantTransfer && grant.sharesToTransfer != grant.shareBalance) || (!transferDetails.fullGrantTransfer && grant.sharesToTransfer > grant.shareBalance)))
                        validator = TransferDetailStatus.InvalidOutstanding;
                });

                // Value is true if user does not select Full Grant Transfer checkbox as true and transfers all shares available
                if (validator == TransferDetailStatus.ValidTransfer && isFullGrantTransfer && !transferDetails.fullGrantTransfer)
                    isFullGrantTransfer = this.IsFullGrantTransfer(grant);
            });

            // Validate if transfer is being done with 0 shares being transferred
            if (validator == TransferDetailStatus.ValidTransfer && totalSharesTransferredAllGrants == 0 && totalDividendsTransferredAllGrants == 0)
                validator = TransferDetailStatus.NoSharesTransfer;

            // Check to set flag to enable Full Grant Transfer if the checkbox value isnt true
            else if (validator == TransferDetailStatus.ValidTransfer && isFullGrantTransfer)
                validator = TransferDetailStatus.ValidFullGrantTransfer;
            return validator;
        }

        // Calculating sum of shares/dividends in a segment
        private calculateTotalsTransferred(segment, shareOrDividendflag: 'SHARE' | 'DIVIDEND'): number {
            return segment.transferees.reduce((total, transferee) => {
                return total + (shareOrDividendflag === 'DIVIDEND' ? transferee.dividendsToTransfer : transferee.sharesToTransfer);
            }, 0);
        }


        private ConvertNullSharesAndDividends(segment) {
            segment.transferees.forEach(transferee => {
                if (transferee.sharesToTransfer === null)
                    transferee.sharesToTransfer = 0;
            });
            segment.transferees.forEach(transferee => {
                if (transferee.dividendsToTransfer === null)
                    transferee.dividendsToTransfer = 0;
            });
        }

        // Check if shares to be transfered is negative
        private IsShareNegative(segment): boolean {
            let isValid = true;
            segment.transferees.forEach(transferee => {
                if (transferee.sharesToTransfer == undefined || transferee.sharesToTransfer < 0)
                    isValid = false;
            });
            return isValid;
        }

        // Check if dividends to be transfered is negative
        private IsDividendNegative(segment): boolean {
            let isValid = true;
            segment.transferees.forEach(transferee => {
                if (transferee.dividendsToTransfer == undefined || transferee.dividendsToTransfer < 0)
                    isValid = false;
            });
            return isValid;
        }

        private IsFullGrantTransfer(grant): boolean {
            grant.vestingSchedules.forEach(schedule => {
                schedule.vestingSegments.forEach(segment => {
                    if (segment.vsSharesToTransfer != segment.availableShares)
                        return false;
                    if (segment.vsDividendTotal != segment.availableDividends)
                        return false;
                });
            });
            return true;
        }
    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantTransferHeaderController', AdminGrantTransferHeaderController);
    })();
}
