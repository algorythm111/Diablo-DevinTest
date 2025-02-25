(() => {
    class SettingsUtilTermProrationController implements ng.IController {
        public prorationForm: ng.IFormController;
        public prorationSettings: ProrationSettings = {
            creditForPartialMonths: false,
            denominator: {
                endDate: null,
                endDateType: null,
                rounding: null,
                startDate: null,
                startDateType: null
            },
            includeEndDateInProrationPeriod: false,
            numerator: {
                endDateType: null,
                rounding: null,
                startDate: null,
                startDateType: null
            },
            ratio: "Constant",
            roundingMethod: "Standard 5/4",
            roundingPrecision: null,
            tranchesToProrate: null,
            useEstimatedPerformanceRule: false,
            useHistoricalPeriods: false,
            useMinimumRequiredServicePeriod: false,
            usePerformancePeriod: false,
            vestingOnProratedShares: null
        };

        public options = {
            maxPrecision: 6,
            minPrecision: 0,
            ratioChoice: [
                { id: "Constant", value: "Constant Calculation" },
                { id: "Linear", value: "Linear Calculation" },
            ],
            roundingChoice: ["Down", "Standard 5/4", "Up"],
            vestingChoice: [
                { id: "A", value: "Accelerate Vesting" },
                { id: "B", value: "Accelerate Vesting to termination date plus" },
                { id: "C", value: "Leave vest schedule unchanged (prorated shares continue to vest)" },
                { id: "D", value: "Accelerate Prorated shares; Cancelled keep original vest date" },
                { id: "E", value: "Cancellation vest date remains the same" },
                { id: "F", value: "Performance Factor / Metric" }
            ]
        };

        public static readonly $inject = [
            "validationService",
            "$uibModalInstance"
        ];

        constructor(
            private readonly validationService: ValidationService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService
        ) { }

        get accerlateVestingToTermDateNotSelected(): boolean {
            return this.prorationSettings.vestingOnProratedShares !== 'B';
        }

        get enableMonthsContantSelection(): boolean {
            return (['D', 'E', 'F'].includes(this.prorationSettings.numerator.rounding));
        }

        get minimumRequiredServicePeriodEnabled(): boolean {
            return Boolean(this.prorationSettings.useMinimumRequiredServicePeriod);
        }

        get showMonthsConstantInput(): boolean {
            return this.prorationSettings.denominator.rounding === 'I' && this.enableMonthsContantSelection;
        }

        $onInit = () => { };

        close = () => {
            this.$uibModalInstance.dismiss();
        };

        save = () => {
            if (this.prorationForm.$invalid) {
                this.validationService.setFormDirty(this.prorationForm);
                return;
            }

            this.$uibModalInstance.close(this.prorationSettings);
        };
    }

    angular.module("settings.util").controller("settingsUtilTermProrationController", SettingsUtilTermProrationController);

})();
