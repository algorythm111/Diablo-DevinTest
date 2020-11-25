namespace settings.securities {

    const deleteScheduleMessage = 'Delete the selected schedule?';
    const scheduleExistsMessage = 'The schedule for this day already exists.';
    const scheduleExpirationDateViolationMessage = 'Schedule Expiration Date cannot be earlier than Start Date.';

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

        public liquidationRightsSchedule: ISecurtiySchedule;
        public dividendRightsSchedule: ISecurtiySchedule;
        public redemptionRightsSchedule: ISecurtiySchedule;

        public liquidationRightsScheduleForm: IFormController
        public dividendRightsScheduleForm: IFormController
        public redemptionRightsScheduleForm: IFormController

        public securityDetailsForm: IFormController
        public participationRightsForm: IFormController
        public liquidationRightsDetailsForm: IFormController
        public liquidationRightsSchedulesForm: IFormController
        public redemptionRightsDetailsForm: IFormController
        public redemptionRightsSchedulesForm: IFormController
        public dividendRightsDetailsForm: IFormController
        public dividendRightsSchedulesForm: IFormController

        public get maxSafeInteger(): number {
            return Number.MAX_SAFE_INTEGER;
        }

        public get participationCapBasisAmountMax(): number {
            return this.securitySvc.securityDetail.participationCapBasis == ParticipationCapBasis.PercentageOfOriginalPrice
                ? 10000
                : Number.MAX_SAFE_INTEGER;
        }

        public get isParticipationCapBasisAmountRequired(): boolean {
            return this.securitySvc.securityDetail.participation && this.securitySvc.securityDetail.participationCap;
        }

        public get isParticipationCapBasisDisabled(): boolean {
            return !this.securitySvc.securityDetail.participation || !this.securitySvc.securityDetail.participationCap;
        }

        public get isParticipationRightsDetailsDisplayed(): boolean {
            return this.securitySvc.securityDetail.securityType === SecurityType.PreferredStockConvertible;
        }

        public get isLiquidationRightsDetailsDisplayed(): boolean {
            return this.securitySvc.securityDetail.securityType === SecurityType.PreferredStockConvertible;
        }

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$localStorage",
            "$scope",
            "deleteService",
            "securitySvc",
            "uiAlertsService",
            "validationService",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private deleteService: util.interfaces.IDeleteService,
            private securitySvc: SecuritySvc,
            private uiAlertsService: IUiAlertsService,
            private validationService: ValidationService,
        ) {
            this.securitySvc.validationContext.activeForm = "Rights";
            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;

            this.initSchedule(SecurtiyScheduleType.Liquidation);
            this.initSchedule(SecurtiyScheduleType.Dividend);
            this.initSchedule(SecurtiyScheduleType.Redemption);

            this.initValidation();
        }

        public onParticipationChange(): void {
            var security = this.securitySvc.securityDetail as ISecurity;

            if (!security.participation) {
                security.participationCap = undefined;
                security.participationIncludeDividendsInCap = undefined;
            } else if (security.participationCap === undefined) {
                security.participationCap = false;
            }

            if (!security.participationCap) {
                security.participationCapBasis = undefined;
                security.participationCapMultiple = undefined;
                security.participationIncludeDividendsInCap = undefined;
            } else {
                security.participationCapBasis = ParticipationCapBasis.FixedPricePerShare;
                security.participationIncludeDividendsInCap = false;
                this.onParticipationCapBasisChange();
            }
        }

        public onParticipationCapBasisChange(): void {
            var security = this.securitySvc.securityDetail as ISecurity;

            switch (security.participationCapBasis) {
                case ParticipationCapBasis.FixedPricePerShare:
                    security.participationCapMultiple = security.originalPrice;
                    break;
                case ParticipationCapBasis.PercentageOfOriginalPrice:
                    security.participationCapMultiple = 100;
                    break;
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
                security.dividendRate = undefined;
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
                security.dividendAccuralDays = AccrualDaysType.ThreeSixtyFive;
                security.dividendsPaidIn = DividendsPaidIn.Cash;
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
            this.deleteSchedule(SecurtiyScheduleType.Liquidation, index);
        }

        public deleteDividendRightsSchedule(index: number): void {
            this.deleteSchedule(SecurtiyScheduleType.Dividend, index);
        }

        public deleteRedemptionRightsSchedule(index: number): void {
            this.deleteSchedule(SecurtiyScheduleType.Redemption, index);
        }

        private addSchedule(schedule: ISecurtiySchedule, form: IFormController): void {
            if (form.$invalid) {
                this.validationService.setFormDirty(form);
                return;
            }

            if (schedule.startDate > schedule.expirationDate) {
                this.uiAlertsService.clearAndError(null, scheduleExpirationDateViolationMessage);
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

        private deleteSchedule(scheduleType: SecurtiyScheduleType, index: number): void {
            var list = this.getSchedule(scheduleType);
            this.deleteService.spliceConfirmAndDelete(deleteScheduleMessage, 'sm', list, index, 1);
        }

        private getSchedule(scheduleType: SecurtiyScheduleType): ISecurtiySchedule[] {
            var security = this.securitySvc.securityDetail as ISecurity;

            switch (scheduleType) {
                case SecurtiyScheduleType.Liquidation:
                    if (!security.liquidationRightsSchedules)
                        security.liquidationRightsSchedules = [];
                    return security.liquidationRightsSchedules;
                case SecurtiyScheduleType.Dividend:
                    if (!security.dividendRightsSchedules)
                        security.dividendRightsSchedules = [];
                    return security.dividendRightsSchedules;
                case SecurtiyScheduleType.Redemption:
                    if (!security.redemptionRightsSchedules)
                        security.redemptionRightsSchedules = [];
                    return security.redemptionRightsSchedules;
            }
        }

        private initSchedule(scheduleType: SecurtiyScheduleType): void {
            let schedule = { scheduleType: scheduleType } as ISecurtiySchedule;
            switch (scheduleType) {
                case SecurtiyScheduleType.Liquidation:
                    this.liquidationRightsSchedule = schedule;
                    break;
                case SecurtiyScheduleType.Dividend:
                    this.dividendRightsSchedule = schedule;
                    break;
                case SecurtiyScheduleType.Redemption:
                    this.redemptionRightsSchedule = schedule;
                    break;
            }
        }

        private initValidation(): void {
            this.$scope.$watchCollection(() => this.getValidatedForms().map(x => x.$valid), values => {
                this.securitySvc.validationContext.rightsForm = values.every(x => x);

                // Force the field validation
                if (this.securitySvc.validationContext.persistTabErrors) {
                    this.getValidatedForms().forEach(x => this.validationService.setFormDirty(x));
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.getValidatedForms().forEach(x => this.validationService.setFormDirty(x));
            });
        }

        private getValidatedForms(): IFormController[] {
            return [
                this.securityDetailsForm,
                this.participationRightsForm,
                this.liquidationRightsDetailsForm,
                this.liquidationRightsSchedulesForm,
                this.redemptionRightsDetailsForm,
                this.redemptionRightsSchedulesForm,
                this.dividendRightsDetailsForm,
                this.dividendRightsSchedulesForm,
            ].filter(x => !!x);
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("SettingsSecuritiesRightsController", SettingsSecuritiesRightsController);
    })();
}
