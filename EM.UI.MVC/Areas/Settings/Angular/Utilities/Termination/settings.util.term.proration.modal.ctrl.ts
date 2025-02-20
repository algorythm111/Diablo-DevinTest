// TODO Move to index.d.ts
type DateBeginWithType = 'JanFirstOfGrantYear' | 'GrantDate'  | 'LastVestDate' | 'VestStartDate'; 
type DateEndWithType = 'IndividualVest' | 'LastVestDate' | 'LastDayOfYearPrior';
type FractionRoundingType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F' | 'G' | 'H';
type MinimumRequiredServicePeriodUnit = 'Days' | 'Months' | 'Years';
type ProrationFractionDateType = 'Exact' | 'FirstDate' | 'LastDate';
type ProrationRatio = 'Constant' | 'Linear';
type ProrationRoundingMethod = 'Down' | 'Standard 5/4' | 'Up';
type TranchesToProrateType = 'CurrentUnvested' | 'Grant' | 'Unvested';
type VestingOnProratedSharesType = 'A' | 'B' | 'C' | 'D' | 'E' | 'F';

interface ProrationNumerator {
    endDateType: ProrationFractionDateType;
    rounding: FractionRoundingType;
    startDate: DateBeginWithType;
    startDateType: ProrationFractionDateType;
}

interface ProrationDenominator extends ProrationNumerator {
    endDate: DateEndWithType;
}

interface ProrationSettings {
    creditForPartialMonths: boolean;
    creditForMonthOfServiceDay?: number;
    denominator: ProrationDenominator;
    includeEndDateInProrationPeriod: boolean;
    minimumRequiredServicePeriod?: number;
    minimumRequiredServicePeriodType?: MinimumRequiredServicePeriodUnit;
    numerator: ProrationNumerator;
    ratio: ProrationRatio;
    roundingMethod: ProrationRoundingMethod;
    roundingPrecision: number;
    terminationDatePlusMonths?: number;
    tranchesToProrate: TranchesToProrateType;
    useEstimatedPerformanceRule: boolean;
    useHistoricalPeriods: boolean;
    useMinimumRequiredServicePeriod: boolean;
    usePerformancePeriod: boolean;
    vestingOnProratedShares: VestingOnProratedSharesType;
}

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
            roundingPrecision: 0,
            tranchesToProrate: null,
            useEstimatedPerformanceRule: false,
            useHistoricalPeriods: false,
            useMinimumRequiredServicePeriod: false,
            usePerformancePeriod: false,
            vestingOnProratedShares: null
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
            minPrecision: 0,
            maxPrecision: 6,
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
            ]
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

        get accerlateVestingToTermDateNotSelected(): boolean {
            const accerlateVestingToTermDate = this.options.vestingChoice.find(c => c.id === "B");
            return this.prorationSettings.vestingOnProratedShares !== accerlateVestingToTermDate.id;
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

            this.$uibModalInstance.dismiss();
        };

        onNumeratorStartDateChange = (): void => {
            this.prorationSettings.denominator.startDate = this.prorationSettings.numerator.startDate;
        };

        onNumeratorStartDateTypeChange = (): void => {
            this.prorationSettings.denominator.startDateType = this.prorationSettings.numerator.startDateType;
        };

        onTranchesToProrateChange = (): void => {
            const additionalVestingChoice = { id: "G", value: "Individual Vest" };
            if (this.prorationSettings.tranchesToProrate?.toLowerCase() === "grant") {
                this.options.vestingChoice.push(additionalVestingChoice);
            } else {
                this.options.vestingChoice.pop();
            }
        };
    }

    angular.module("settings.util").controller("settingsUtilTermProrationController", SettingsUtilTermProrationController);

})();
