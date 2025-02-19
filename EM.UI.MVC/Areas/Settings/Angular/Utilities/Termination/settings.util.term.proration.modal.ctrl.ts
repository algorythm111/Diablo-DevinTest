(() => {
    class SettingsUtilTermProrationController implements ng.IController {

        public prorationForm: ng.IFormController;

        public prorationSettings = {
            ratio: "Constant",
            usePerformancePeriod: false,
            includeEndDateInProrationPeriod: false,
            proratedSharesRoundingMethod: "Standard 5/4",
            proratedSharesRoundingPrecision: 0,
        };

        public options = {
            ratioChoice: [
                { id: "Constant", value: "Constant Calculation" },
                { id: "Linear", value: "Linear Calculation" },
            ],
            trancheChoice: [
                { id: "CurrentUnvested", value: "Current Unvested" },
                { id: "Unvested", value: "All Unvested" },
                { id: "Grant", value: "Vested and Unvested Shares" },
            ],
            yesNo: [
                { id: false, value: "No" },
                { id: true, value: "Yes" },
            ],
            roundingChoice: ["Down", "Standard 5/4", "Up"],
            precisionChoice: [0, 1, 2, 3, 4, 5, 6],
            vestingChoice: [
                { id: "A", value: "Accelerate Vesting" },
                { id: "B", value: "Accelerate Vesting to termination date plus" },
                { id: "C", value: "Leave vest schedule unchanged (prorated shares continue to vest)" },
                { id: "D", value: "Accelerate Prorated shares; Cancelled keep original vest date" },
                { id: "E", value: "Cancellation vest date remains the same" },
                { id: "F", value: "Performance Factor / Metric" },
            ],
            fractionRoundingChoice: [
                { id: "A", value: "Days including Start Date" },
                { id: "B", value: "Days excluding Start and End Date" },
                { id: "C", value: "Days including Start Date and End Date" },
                { id: "D", value: "Months Rounding Down" },
                { id: "E", value: "Months Rounding Standard 5/4" },
                { id: "F", value: "Months Rounding Up" },
                { id: "G", value: "Years Rounding Down" },
            ],
        };

        public static readonly $inject = [
            "validationService",
            "$uibModalInstance",
        ];

        constructor(
            private readonly validationService: ValidationService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,

        ) {
            this.$onInit();
        }

        $onInit = () => {
        };

        close = () => {
            this.$uibModalInstance.dismiss();
        };

        save = () => {
            if (this.prorationForm.$invalid) {
                this.validationService.setFormDirty(this.prorationForm);
                return;
            }

            this.$uibModalInstance.dismiss();
        };
    }

    angular.module("settings.util").controller("settingsUtilTermProrationController", SettingsUtilTermProrationController);

})();
