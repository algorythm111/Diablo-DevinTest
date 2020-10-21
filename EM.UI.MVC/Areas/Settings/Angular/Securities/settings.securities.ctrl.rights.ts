namespace settings.securities {

    class SettingsSecuritiesRightsController implements ng.IController {

        public YNValues = [
            { value: false, label: 'No' },
            { value: true, label: 'Yes' },
        ];

        public availableParticipationCapBasisOptions = [
            { value: ParticipationCapBasis.FixedPricePerShare },
            { value: ParticipationCapBasis.PercentageOfOriginalPrice },
        ];

        public availableDividendPayoutOptions = [
            { value: DividendPayout.InterestAccrues },
            { value: DividendPayout.InterestPaid },
        ];

        public availableDividendsAccrualFrequencyOptions = [
            { value: DividendsAccrualFrequencyType.Annually },
            { value: DividendsAccrualFrequencyType.Daily },
            { value: DividendsAccrualFrequencyType.Monthly },
            { value: DividendsAccrualFrequencyType.Quarterly },
            { value: DividendsAccrualFrequencyType.SemiAnnually },
        ];

        public availableDividendsPaidInOptions = [
            { value: DividendsPaidIn.Cash },
            { value: DividendsPaidIn.Stock },
        ];

        public availableAccuralDaysOptions = [
            { value: 360 },
            { value: 365 },
        ];

        public safeForReadOnly: boolean;

        public liquidationRightsSchedule: ISecurtiyRightsSchedule;
        public dividendRightsSchedule: ISecurtiyRightsSchedule;
        public redemptionRightsSchedule: ISecurtiyRightsSchedule;

        public liquidationRightsScheduleForm: IFormController
        public dividendRightsScheduleForm: IFormController
        public redemptionRightsScheduleForm: IFormController

        public get participationCapBasisAmountMax(): number {
            return this.securitySvc.securityDetail.participationCapBasis == ParticipationCapBasis.PercentageOfOriginalPrice
                ? 10
                : Number.MAX_SAFE_INTEGER;
        }

        public get isParticipationCapBasisAmountRequired(): boolean {
            return this.securitySvc.securityDetail.participation && this.securitySvc.securityDetail.participationCap;
        }

        public get isParticipationCapBasisDisabled(): boolean {
            return !this.securitySvc.securityDetail.participation || !this.securitySvc.securityDetail.participationCap;
        }

        public get isLiquidationRightsDetailsDisplayed(): boolean {
            return this.securitySvc.securityDetail.securityType === SecurityType.PreferredStockConvertible;
        }

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$localStorage",
            "$scope",
            "$state",
            "$stateParams",
            "$timeout",
            "$uibModal",
            "$window",
            "deleteService",
            "securitySvc",
            "uiAlertsService",
            "validationService",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private $stateParams: ng.ui.IStateService,
            private $timeout: ng.ITimeoutService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $window: ng.IWindowService,
            private deleteService: util.interfaces.IDeleteService,
            private securitySvc: any,
            private uiAlertsService: IUiAlertsService,
            private validationService: ValidationService,
        ) {
            this.securitySvc.validationContext.activeForm = "Rights";
            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;

            this.initNewSchedule(SecurtiyRightsScheduleType.Liquidation);
            this.initNewSchedule(SecurtiyRightsScheduleType.Dividend);
            this.initNewSchedule(SecurtiyRightsScheduleType.Redemption);
        }

        public onParticipationChange(): void {
            if (!this.securitySvc.securityDetail.participation) {
                this.securitySvc.securityDetail.participationCap = false;
            }

            if (!this.securitySvc.securityDetail.participationCap) {
                this.securitySvc.securityDetail.participationCapBasis = null;
            } else {
                this.securitySvc.securityDetail.participationCapBasis = ParticipationCapBasis.FixedPricePerShare;
            }
        }

        public onLiquidationPreferenceChange(): void {
            if (!this.securitySvc.securityDetail.liquidationPreference) {
                this.securitySvc.securityDetail.liquidationPrefMultiple = null;
                this.securitySvc.securityDetail.liquidationPrefBeginDate = null;
                this.securitySvc.securityDetail.liquidationPrefExpirationDate = null;
                this.securitySvc.securityDetail.liquidationPrefPricePerShare = null;
                this.securitySvc.securityDetail.liquidationPrefVariesOverTime = false;
            }
        }

        public onRedemptionRightsChange(): void {
            if (!this.securitySvc.securityDetail.redemptionRights) {
                this.securitySvc.securityDetail.redemptionMultiple = null;
                this.securitySvc.securityDetail.redemptionBeginDate = null;
                this.securitySvc.securityDetail.redemptionExpirationDate = null;
                this.securitySvc.securityDetail.redemptionVariesOverTime = false;
            }
        }

        public onDividendRightsChange(): void {
            if (!this.securitySvc.securityDetail.dividendRights) {
                this.securitySvc.securityDetail.dividendPayout = null;
                this.securitySvc.securityDetail.dividendCompounding = null;
                this.securitySvc.securityDetail.currentDividendRate = null;
                this.securitySvc.securityDetail.dividendsAccrualFrequency = null;
                this.securitySvc.securityDetail.accuralDays = null;
                this.securitySvc.securityDetail.dividendStartDate = null;
                this.securitySvc.securityDetail.dividendExpirationDate = null;
                this.securitySvc.securityDetail.dividendsPaidIn = null;
                this.securitySvc.securityDetail.dividendRateVariesOverTime = false;
                this.securitySvc.securityDetail.dividendPaidUponLiquidation = null;
                this.securitySvc.securityDetail.dividendPaidUponConversion = null;
                this.securitySvc.securityDetail.dividendPaidUponRedemption = null;
            }
        }

        public addNewLiquidationRightsSchedule(): void {
            this.addSchedule(this.liquidationRightsSchedule, this.liquidationRightsScheduleForm);
        }

        public addNewRedemptionRightsSchedule(): void {
            this.addSchedule(this.redemptionRightsSchedule, this.redemptionRightsScheduleForm);
        }

        public addNewDividendRightsSchedule(): void {
            this.addSchedule(this.dividendRightsSchedule, this.dividendRightsScheduleForm);
        }

        public deleteLiquidationRightsSchedule(index: number): void {
            this.deleteSchedule(SecurtiyRightsScheduleType.Liquidation, index);
        }

        public deleteDividendRightsSchedule(index: number): void {
            this.deleteSchedule(SecurtiyRightsScheduleType.Dividend, index);
        }

        public deleteRedemptionRightsSchedule(index: number): void {
            this.deleteSchedule(SecurtiyRightsScheduleType.Redemption, index);
        }

        private addSchedule(schedule: ISecurtiyRightsSchedule, form: IFormController): void {
            if (form.$invalid) {
                this.validationService.setFormDirty(form);
            }
            else {
                this.uiAlertsService.clearAlerts();

                var list = this.getSecurtiyRightsSchedule(schedule.scheduleType);
                list.push({ ...schedule });
                this.initNewSchedule(schedule.scheduleType);
                form.$setPristine();
            }
        }

        private deleteSchedule(scheduleType: SecurtiyRightsScheduleType, index: number): void {
            const message = 'Delete the selected schedule?';
            var list = this.getSecurtiyRightsSchedule(scheduleType);
            this.deleteService.spliceConfirmAndDelete(message, 'sm', list, index, 1);
        }

        private getSecurtiyRightsSchedule(scheduleType: SecurtiyRightsScheduleType): ISecurtiyRightsSchedule[] {
            var security = this.securitySvc.securityDetail as ISecurity;

            switch (scheduleType) {
                case SecurtiyRightsScheduleType.Liquidation:
                    if (!security.liquidationRightsSchedule)
                        security.liquidationRightsSchedule = [];
                    return security.liquidationRightsSchedule;
                case SecurtiyRightsScheduleType.Dividend:
                    if (!security.dividendRightsSchedule)
                        security.dividendRightsSchedule = [];
                    return security.dividendRightsSchedule;
                case SecurtiyRightsScheduleType.Redemption:
                    if (!security.redemptionRightsSchedule)
                        security.redemptionRightsSchedule = [];
                    return security.redemptionRightsSchedule;
            }
        }

        private initNewSchedule(scheduleType: SecurtiyRightsScheduleType): void {
            switch (scheduleType) {
                case SecurtiyRightsScheduleType.Liquidation:
                    this.liquidationRightsSchedule = { scheduleType: scheduleType } as ISecurtiyRightsSchedule;
                    break;
                case SecurtiyRightsScheduleType.Dividend:
                    this.dividendRightsSchedule = { scheduleType: scheduleType } as ISecurtiyRightsSchedule;
                    break;
                case SecurtiyRightsScheduleType.Redemption:
                    this.redemptionRightsSchedule = { scheduleType: scheduleType } as ISecurtiyRightsSchedule;
                    break;
            }
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("SettingsSecuritiesRightsController", SettingsSecuritiesRightsController);
    })();
}
