(() => {
    class AdminGrantsDeuVestingScheduleController implements ng.IController {
        public alert: { type: string, message: string };
        public deuVestingScheduleDetails: any;
        public selectedAsOfDate: any;
        public totalShares: number;
        public totalCashDeu: number;
        public totalCashDeuInterest: number;
        public totalCashPlusInterest: number;
        public totalCashDeuEarned: number;
        public totalCashDeuUnEarned: number;
        public totalCancelledCashPlusInterest: number;
        public totalIncrementalCash: number;
        public precision: number;
        public cashPrecision: number;
        public isLoadingModal: boolean;
        public showCashColumn: boolean;
        public stockExchangeCurrency: any;
        public showResiduals: boolean;

        static readonly $inject = ["$uibModalInstance", "$scope", "grantService", "$q", "modalAlertService", "divEquivId", "$localStorage"];

        constructor(
            private readonly $uibModalInstance: any,
            private readonly $scope: any,
            private readonly grantService: GrantService,
            private readonly $q: any,
            private readonly modalAlertService: any,
            private readonly divEquivId: any,
            private readonly $localStorage: any
        ) {
            this.modalAlertService.clearAlerts();
    
            this.alert = { type: "", message: "" };
            this.deuVestingScheduleDetails = {};
            this.selectedAsOfDate = null;
            this.totalShares = 0;
            this.totalCashDeu = 0; //cash accrued type only
            this.totalCashDeuInterest = 0; //cash accrued type only
            this.totalCashPlusInterest = 0; //cash accrued type only
            this.totalCashDeuEarned = 0;
            this.totalCashDeuUnEarned = 0;
            this.totalCancelledCashPlusInterest = 0;
            this.totalIncrementalCash = 0;
    
            this.precision = this.$localStorage.userProfileLocal.deuPrecision;
            this.cashPrecision = 2;
    
            this.initVestingScheduleData();
        }
    
        initVestingScheduleData() {
            this.isLoadingModal = true;
            this.showCashColumn = false;
    
            this.stockExchangeCurrency = this.grantService.grant.stockExchangeCurrency;
            const getPromise = this.grantService.getDEUVestingScheduleDetails(this.divEquivId);
            getPromise.then((result: any) => {
                this.deuVestingScheduleDetails = result.data;
                if (this.deuVestingScheduleDetails.recordDate) {
                    this.deuVestingScheduleDetails.recordDate = new Date(this.deuVestingScheduleDetails.recordDate);
                }
                this.selectedAsOfDate = this.deuVestingScheduleDetails.vestingScheduleAsOfDates[0];
                this.deuVestingScheduleDetails.deVestingSegments.forEach((deVestingSegment: any) => {
                    deVestingSegment.vestDate = new Date(deVestingSegment.vestDate);
                    this.totalShares += deVestingSegment.shares;
                    this.totalCashDeu += deVestingSegment.cashDeu;
                    this.totalCashDeuInterest += deVestingSegment.cashDeuInterest;
                    this.totalCashPlusInterest += deVestingSegment.cashDeu + deVestingSegment.cashDeuInterest;
                });
    
                this.totalCashDeuEarned = this.deuVestingScheduleDetails.earnedCash;
                this.totalCashDeuUnEarned = this.deuVestingScheduleDetails.unearnedCash;
                this.totalCancelledCashPlusInterest = this.deuVestingScheduleDetails.cancelledCashPlusInterest.toFixed(2);
                this.totalIncrementalCash = this.deuVestingScheduleDetails.incrementalCash.toFixed(2);
    
                if (this.deuVestingScheduleDetails.divEquivType === "A") {
                    this.showCashColumn = true;
                    this.deuVestingScheduleDetails.isScheduleEditable = false;
                }
            });
            getPromise.catch((err: any) => {
                this.modalAlertService.clearAlerts();
                this.alert.type = "danger";
                this.alert.message = "Error while getting deu vesting schedule info.";
                this.modalAlertService.addNewAlert(this.alert);
            });
            getPromise.finally(() => {
                this.totalShares = +this.totalShares.toFixed(this.precision);
                this.showResiduals = this.grantService.enableDividendProcessingNextgen && this.grantService.enableResidualCarryForward
                    && this.grantService.showResidualsForDEU() && this.deuVestingScheduleDetails.divEquivType === "S";
                this.isLoadingModal = false;
            });
        }
    
        queryVestingSegment(asOfDate: any) {
            this.isLoadingModal = true;
    
            const convertedDate = angular.copy(new Date(asOfDate)); // parameter asOfDate is string. Convert to date to prevent timezone problem 
            const getPromise = this.grantService.getDEVestingSegments(this.divEquivId, convertedDate, this.deuVestingScheduleDetails.deVestingSegments);
            getPromise.then((result: any) => {
                const deVestingSegments = result.data;
                this.totalShares = 0;
                deVestingSegments.forEach((deVestingSegment: any) => {
                    deVestingSegment.vestDate = new Date(deVestingSegment.vestDate);
                    this.totalShares += deVestingSegment.shares;
                });
                this.deuVestingScheduleDetails.deVestingSegments = deVestingSegments;
            });
            getPromise.catch((err: any) => {
                this.modalAlertService.clearAlerts();
                this.alert.type = "danger";
                this.alert.message = "Error while getting deu vesting segment info.";
                this.modalAlertService.addNewAlert(this.alert);
            });
            getPromise.finally(() => {
                this.totalShares = +this.totalShares.toFixed(this.precision);
                this.isLoadingModal = false;
            });
        }
    
        saveVestingSchedule() {
            this.modalAlertService.clearAlerts();
            // validation
            this.alert = { type: "danger", message: "" };
    
            const activeForm = this.$scope.deuScheduleForm;
            if (activeForm.$invalid) {
                const errorFields = [];
                for (const error in activeForm.$error) {
                    if (activeForm.$error.hasOwnProperty(error)) {
                        activeForm.$error[error].forEach((err: any) => {
                            const field = { errType: error, segment: parseInt(err.$name.split('-')[1]) + 1 };
                            errorFields.push(field);
                        });
                    }
                }
                errorFields.sort((a, b) => a.segment - b.segment).forEach((errorField) => {
                    const alertError = { type: "danger", message: "" };
                    switch (errorField.errType) {
                        case 'inputNumberPrecisionValidationForbiddenValue':
                            alertError.message = 'The shares field with seg#' + errorField.segment + ' has the wrong precision. The maximum precision allowed here is ' + this.precision + '.';
                            break;
                        case 'required':
                            alertError.message = 'The shares field with seg#' + errorField.segment + ' is required.';
                            break;
                        default:
                    }
    
                    this.modalAlertService.addNewAlert(alertError);
                });
                return;
            }
            let segmentShareTotal = 0;
            this.deuVestingScheduleDetails.deVestingSegments.forEach((deVestingSegment: any) => {
                segmentShareTotal += deVestingSegment.shares;
            });
    
            segmentShareTotal = +segmentShareTotal.toFixed(this.precision);
    
            if (segmentShareTotal !== this.totalShares) {
                this.alert.message = "The shares in tranches do not add up to the total shares.";
                this.modalAlertService.addNewAlert(this.alert);
                return;
            }
    
            // we do not allow to save changes for cash accrued due to interest calculation
    
            this.isLoadingModal = true;
    
            this.modalAlertService.clearAlerts();
            this.modalAlertService.createSavingAlert();
            this.deuVestingScheduleDetails.selectedAsOfDate = angular.copy(new Date(this.selectedAsOfDate));
            this.deuVestingScheduleDetails.divEquivId = this.divEquivId;
            const putPromise = this.grantService.updateDEUVestingScheduleDetails(this.deuVestingScheduleDetails);
            putPromise.then((result: any) => {
                if (result.successful) {
                    this.$uibModalInstance.close();
                } else {
                    if (result.errors && result.errors.length > 0) {
                        result.errors.forEach((err: any) => {
                            this.alert = { type: 'danger', message: err };
                            this.modalAlertService.addNewAlert(this.alert);
                        });
                    }
                }
            });
            putPromise.catch((err: any) => {
                this.modalAlertService.clearAlerts();
                this.modalAlertService.createErrorAlert(err);
            });
            putPromise.finally(() => {
                this.isLoadingModal = false;
            });
        }
    
        exitModal() {
            this.$uibModalInstance.dismiss();
        }
    
        onVestingScheduleSharesChange(index: number) {
            this.deuVestingScheduleDetails.deVestingSegments[index].shares =
                +this.deuVestingScheduleDetails.deVestingSegments[index].shares.toFixed(this.precision);
        }
    }
    
    angular.module('admin.grants').controller('adminGrantsDeuVestingScheduleController', AdminGrantsDeuVestingScheduleController);

})();