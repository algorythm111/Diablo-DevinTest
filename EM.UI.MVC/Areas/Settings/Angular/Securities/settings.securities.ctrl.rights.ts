namespace settings.securities {

    const deleteScheduleMessage = 'Delete the selected schedule?';

    class SettingsSecuritiesRightsController implements ng.IController {

        public YNValues = [
            { value: false, label: 'No' },
            { value: true, label: 'Yes' },
        ];

        /**
         * Rights > Participation Rights Details > PARTICIPATION CAP BASIS
         */
        public availableParticipationCapBasisOptions = [
            { value: ParticipationCapBasis.FixedPricePerShare },
            { value: ParticipationCapBasis.PercentageOfOriginalPrice },
        ];

        /**
         * Rights > Liquidation Rights Details > PREFERENCE
         */
        public availableLiquidationRightsPreferenceOptions = [
            { value: LiquidationRightsPreference.FixedMultiple },
            { value: LiquidationRightsPreference.FixedPricePerShare },
            { value: LiquidationRightsPreference.PreferenceVariesOverTime },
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

        public availableAccrualDaysOptions = [
            { value: AccrualDaysType.ThreeSixty },
            { value: AccrualDaysType.ThreeSixtyFive },
        ];

        public availablePaymentPriceCalculationOptions = [
            { value: PaymentPriceCalculation.FixedValue },
            { value: PaymentPriceCalculation.FmvOfCommonAtPayout },
            { value: PaymentPriceCalculation.ConversionPrice },
        ];

        public maxSafeInteger: number;
        public safeForReadOnly: boolean;

        public securityDetailsForm: IFormController;
        public participationRightsForm: IFormController;
        public liquidationRightsDetailsForm: IFormController;
        public redemptionRightsDetailsForm: IFormController;
        public dividendRightsDetailsForm: IFormController;
        public dividendRightsSchedulesForm: IFormController;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$localStorage",
            "$scope",
            "$timeout",
            "deleteService",
            "securitySvc",
            "validationService",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private $timeout: ng.ITimeoutService,
            private deleteService: util.interfaces.IDeleteService,
            private securitySvc: SecuritySvc,
            private validationService: ValidationService,
        ) {
            this.securitySvc.validationContext.activeForm = "Rights";
            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
            this.maxSafeInteger = Number.MAX_SAFE_INTEGER;

            this.initValidation();
        }

        public get participationCapBasisAmountMax(): number {
            return this.securitySvc.securityDetail.participationCapBasis === ParticipationCapBasis.PercentageOfOriginalPrice
                ? 10000
                : this.maxSafeInteger;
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

        public get isLiquidationRightsPricePerShare(): boolean {
            return this.securitySvc.securityDetail.liquidationRightsPreference === LiquidationRightsPreference.FixedPricePerShare;
        }

        public get isLiquidationRightsScheduleDisplayed(): boolean {
            return this.isLiquidationRightsDetailsDisplayed
                && !this.isLiquidationRightsPricePerShare
                && this.securitySvc.securityDetail.liquidationPreference;
        }

        public get isPreferenceFixedPricePerShare(): boolean {
            return this.securitySvc.securityDetail.liquidationRightsPreference === LiquidationRightsPreference.FixedPricePerShare;
        }

        public get isAddNewLiquidationRightsScheduleDisplayed(): boolean {
            return this.securitySvc.securityDetail.liquidationRightsPreference === LiquidationRightsPreference.PreferenceVariesOverTime;
        }

        public get isAddNewLiquidationRightsScheduleDisabled(): boolean {
            return this.isAddScheduleDisabled(SecurtiyScheduleType.Liquidation);
        }

        public get isAddNewRedemptionRightsScheduleDisabled(): boolean {
            return this.isAddScheduleDisabled(SecurtiyScheduleType.Redemption);
        }

        public get isAddNewDividendRightsScheduleDisabled(): boolean {
            return this.isAddScheduleDisabled(SecurtiyScheduleType.Dividend);
        }

        public get isPaymentPriceCalculationDisplayed(): boolean {
            return this.securitySvc.securityDetail.dividendsPaidIn === DividendsPaidIn.Stock;
        }

        public get isDividendFixedValuePerShareDisplayed(): boolean {
            return this.isPaymentPriceCalculationDisplayed
                && this.securitySvc.securityDetail.dividendPaymentPriceCalc === PaymentPriceCalculation.FixedValue;
        }

        public get isIncludeDividendsInCapDisabled(): boolean {
            if (!this.isParticipationCapBasisDisabled && this.securitySvc.securityDetail.dividendPaidUponConversion == false)
                return true;
            else
                return this.isParticipationCapBasisDisabled;
        }

        public setDefaultVal(value, defaultValue) {
            return (value === undefined) ? defaultValue : value;
        }  

        public setSecurtiyScheduleStartDate(securtiySchedule) {
            if (securtiySchedule && securtiySchedule.length > 0) {
                securtiySchedule[0].startDate = this.setDefaultVal(securtiySchedule[0].startDate, this.securitySvc.securityDetail.dateCreated);
            }
        }

        public onParticipationChange(): void {
            const security = this.securitySvc.securityDetail as ISecurity;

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
            const security = this.securitySvc.securityDetail as ISecurity;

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
            const security = this.securitySvc.securityDetail as ISecurity;

            if (!security.liquidationPreference) {
                security.liquidationRightsPreference = undefined;
                security.liquidationPrefPricePerShare = undefined;
                security.liquidationRightsSchedules.length = 0;

            } else {
                security.liquidationRightsPreference = LiquidationRightsPreference.FixedMultiple;
                this.onLiquidationRightsPreferenceChange();
            }
            this.setSecurtiyScheduleStartDate(security.liquidationRightsSchedules);
        }

        public onLiquidationRightsPreferenceChange(): void {
            const security = this.securitySvc.securityDetail as ISecurity;

            if (security.liquidationRightsPreference === LiquidationRightsPreference.FixedPricePerShare) {
                security.liquidationRightsSchedules = security.liquidationRightsSchedules.slice(0, 1);
                security.liquidationRightsSchedules[0].value = 100;
            } else {
                security.liquidationPrefPricePerShare = undefined;
                if (!security.liquidationRightsSchedules || !security.liquidationRightsSchedules.length) {
                    security.liquidationRightsSchedules = this.createSchedule(SecurtiyScheduleType.Liquidation);
                }
            }

            if (LiquidationRightsPreference.FixedMultiple) {
                security.liquidationRightsSchedules = security.liquidationRightsSchedules.slice(0, 1);
            }
        }

        public onRedemptionRightsChange(): void {
            const security = this.securitySvc.securityDetail as ISecurity;

            if (!security.redemptionRights) {
                security.redemptionOriginalIssuePercent = undefined;
                security.redemptionRightsSchedules.length = 0;
            } else {
                security.redemptionOriginalIssuePercent = 100;
                security.redemptionRightsSchedules = this.createSchedule(SecurtiyScheduleType.Redemption);
            }
            this.setSecurtiyScheduleStartDate(security.redemptionRightsSchedules);
        }

        public onDividendRightsChange(): void {
            const security = this.securitySvc.securityDetail as ISecurity;

            if (!this.securitySvc.securityDetail.dividendRights) {
                security.dividendPayout = undefined;
                security.dividendCompounding = undefined;
                security.dividendRate = undefined;
                security.dividendsAccrualFrequency = undefined;
                security.dividendAccrualDays = undefined;
                security.dividendsPaidIn = undefined;
                security.dividendPaidUponLiquidation = undefined;
                security.dividendPaidUponConversion = undefined;
                security.dividendPaidUponRedemption = undefined;
                security.dividendPaymentPriceCalc = undefined;
                security.dividendFixedValuePerShare = undefined;
                security.dividendRightsSchedules.length = 0;
            } else {
                security.dividendPayout = DividendPayout.InterestAccrues;
                security.dividendCompounding = false;
                security.dividendsAccrualFrequency = DividendsAccrualFrequencyType.Annually;
                security.dividendAccrualDays = AccrualDaysType.ThreeSixtyFive;
                security.dividendsPaidIn = DividendsPaidIn.Cash;
                security.dividendPaidUponRedemption = false;
                security.dividendPaidUponLiquidation = false;
                security.dividendPaidUponConversion = false;
                security.dividendPaymentPriceCalc = PaymentPriceCalculation.FixedValue;
                security.dividendRightsSchedules = this.createSchedule(SecurtiyScheduleType.Dividend);
            }
            this.setSecurtiyScheduleStartDate(security.dividendRightsSchedules);
        }

        public onPaidUponConversionChange(): void {
            const security = this.securitySvc.securityDetail as ISecurity;

            if (!security.dividendPaidUponConversion && security.participation && security.participationCap) {
                security.participationIncludeDividendsInCap = false;
            }
        }

        public onLiquidationRightsScheduleStartDateChange(index: number) {
            this.onScheduleStartDateChange(SecurtiyScheduleType.Liquidation, index);
        }

        public onLiquidationRightsScheduleExpirationDateChange(index: number) {
            this.onScheduleExpirationDateChange(SecurtiyScheduleType.Liquidation, index);
        }

        public onRedemptionRightsScheduleStartDateChange(index: number) {
            this.onScheduleStartDateChange(SecurtiyScheduleType.Redemption, index);
        }

        public onRedemptionRightsScheduleExpirationDateChange(index: number) {
            this.onScheduleExpirationDateChange(SecurtiyScheduleType.Redemption, index);
        }

        public onDividendRightsScheduleStartDateChange(index: number) {
            this.onScheduleStartDateChange(SecurtiyScheduleType.Dividend, index);
        }

        public onDividendRightsScheduleExpirationDateChange(index: number) {
            this.onScheduleExpirationDateChange(SecurtiyScheduleType.Dividend, index);
        }

        public addNewLiquidationRightsSchedule(): void {
            this.addSchedule(SecurtiyScheduleType.Liquidation);
        }

        public addNewRedemptionRightsSchedule(): void {
            this.addSchedule(SecurtiyScheduleType.Redemption);
        }

        public addNewDividendRightsSchedule(): void {
            this.addSchedule(SecurtiyScheduleType.Dividend);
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

        private isAddScheduleDisabled(scheduleType: SecurtiyScheduleType): boolean {
            const schedule = this.getSchedule(scheduleType);
            return !schedule[schedule.length - 1].expirationDate;
        }

        private addSchedule(scheduleType: SecurtiyScheduleType): void {
            const schedules = this.getSchedule(scheduleType);
            const length = schedules.length;
            let nextStartDate: Date;

            if (length > 0) {
                nextStartDate = this.addDays(schedules[length - 1].expirationDate, 1);
            }

            const row = {
                scheduleType: scheduleType,
                startDate: nextStartDate,
            } as ISecurtiySchedule;

            schedules.push(row);
        }

        private deleteSchedule(scheduleType: SecurtiyScheduleType, index: number): void {
            const list = this.getSchedule(scheduleType);

            // if the item to delete is not the first and not the last,
            // adjust the startDate of the next item to fill the gap.
            if (index > 0 && index < list.length - 1) {
                list[index + 1].startDate = this.addDays(list[index - 1].expirationDate, 1);
            }

            this.deleteService.spliceConfirmAndDelete(deleteScheduleMessage, 'sm', list, index, 1);
        }

        private onScheduleStartDateChange(scheduleType: SecurtiyScheduleType, index: number) {
            const schedule = this.getSchedule(scheduleType);
            if (index > 0) {
                this.$timeout().then(() => {
                    const date = schedule[index].startDate;
                    if (date) {
                        schedule[index - 1].expirationDate = this.addDays(date, -1);
                    }
                });
            }
        }

        private onScheduleExpirationDateChange(scheduleType: SecurtiyScheduleType, index: number) {
            const schedule = this.getSchedule(scheduleType);
            if (schedule.length > 1 && index < schedule.length - 1) {
                this.$timeout().then(() => {
                    const date = schedule[index].expirationDate;
                    if (date) {
                        schedule[index + 1].startDate = this.addDays(date, 1);
                    }
                });
            }
        }

        private getSchedule(scheduleType: SecurtiyScheduleType): ISecurtiySchedule[] {
            const security = this.securitySvc.securityDetail as ISecurity;

            switch (scheduleType) {
                case SecurtiyScheduleType.Liquidation:
                    if (!security.liquidationRightsSchedules) security.liquidationRightsSchedules = [];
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

        private createSchedule(scheduleType: SecurtiyScheduleType) {
            return [{ scheduleType: scheduleType } as ISecurtiySchedule];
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
                this.redemptionRightsDetailsForm,
                this.dividendRightsDetailsForm,
                this.dividendRightsSchedulesForm,
            ].filter(x => !!x);
        }

        private addDays(date: Date, days: number) {
            const d = new Date(date.getFullYear(), date.getMonth(), date.getDate());
            d.setDate(d.getDate() + days);
            return d;
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("SettingsSecuritiesRightsController", SettingsSecuritiesRightsController);
    })();
}
