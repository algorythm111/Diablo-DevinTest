namespace settings.securities {

    const deleteScheduleMessage = 'Delete the selected schedule?';
    const scheduleExistsMessage = 'The schedule for this day already exists.';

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
            { value: AccrualDaysType.ThreeSixty },
            { value: AccrualDaysType.ThreeSixtyFive },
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

            this.initSchedule(SecurtiyRightsScheduleType.Liquidation);
            this.initSchedule(SecurtiyRightsScheduleType.Dividend);
            this.initSchedule(SecurtiyRightsScheduleType.Redemption);
        }

        public onParticipationChange(): void {
            var security = this.securitySvc.securityDetail as ISecurity;

            if (!security.participation) {
                security.participationCap = undefined;
            } else if (security.participationCap === undefined) {
                security.participationCap = false;
            }

            if (!security.participationCap) {
                security.participationCapBasis = undefined;
                security.participationCapMultiple = undefined;
            } else {
                security.participationCapBasis = ParticipationCapBasis.FixedPricePerShare;
            }
        }

        public onLiquidationPreferenceChange(): void {
            var security = this.securitySvc.securityDetail as ISecurity;

            if (!security.liquidationPreference) {
                security.liquidationPrefMultiple = undefined;
                security.liquidationPrefBeginDate = undefined;
                security.liquidationPrefExpirationDate = undefined;
                security.liquidationPrefPricePerShare = undefined;
                security.liquidationPrefVariesOverTime = undefined;
            } else {
                security.liquidationPrefVariesOverTime = false;
            }
        }

        public onRedemptionRightsChange(): void {
            var security = this.securitySvc.securityDetail as ISecurity;

            if (!security.redemptionRights) {
                security.redemptionMultiple = undefined;
                security.redemptionBeginDate = undefined;
                security.redemptionExpirationDate = undefined;
                security.redemptionVariesOverTime = undefined;
            } else {
                security.redemptionVariesOverTime = false;
            }
        }

        public onDividendRightsChange(): void {
            var security = this.securitySvc.securityDetail as ISecurity;

            if (!this.securitySvc.securityDetail.dividendRights) {
                security.dividendPayout = undefined;
                security.dividendCompounding = undefined;
                // security.currentDividendRate = undefined;
                security.dividendsAccrualFrequency = undefined;
                security.dividendAccuralDays = undefined;
                security.dividendStartDate = undefined;
                security.dividendExpirationDate = undefined;
                security.dividendsPaidIn = undefined;
                security.dividendPaidUponLiquidation = undefined;
                security.dividendPaidUponConversion = undefined;
                security.dividendPaidUponRedemption = undefined;
                security.dividendRateVariesOverTime = undefined;
            } else {
                security.dividendPayout = DividendPayout.InterestAccrues;
                security.dividendCompounding = false;
                security.dividendsAccrualFrequency = DividendsAccrualFrequencyType.Annually;
                security.dividendPaidUponRedemption = false;
                security.dividendPaidUponLiquidation = false;
                security.dividendPaidUponConversion = false;
                security.dividendRateVariesOverTime = false;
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
                return;
            }

            var list = this.getSchedule(schedule.scheduleType);
            if (list.some(x => x.startDate.getTime() === schedule.startDate.getTime())) {
                this.uiAlertsService.clearAndError(null, scheduleExistsMessage);
                return;
            }

            this.uiAlertsService.clearAlerts();
            list.push({ ...schedule });
            list.sort((a, b) => a.startDate.getTime() - b.startDate.getTime());
            this.initSchedule(schedule.scheduleType);
            form.$setPristine();
        }

        private deleteSchedule(scheduleType: SecurtiyRightsScheduleType, index: number): void {
            var list = this.getSchedule(scheduleType);
            this.deleteService.spliceConfirmAndDelete(deleteScheduleMessage, 'sm', list, index, 1);
        }

        private getSchedule(scheduleType: SecurtiyRightsScheduleType): ISecurtiyRightsSchedule[] {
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

        private initSchedule(scheduleType: SecurtiyRightsScheduleType): void {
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
