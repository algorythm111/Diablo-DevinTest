(() => {
    class SettingsUtilTermProrationController implements ng.IController {
        public prorationForm: ng.IFormController;
        public prorationSettings = {
            ratio: "Constant",
        } as ProrationSettings;

        public options = {
            ratioChoice: [
                { id: "Constant", value: "Constant Calculation" },
                { id: "Linear", value: "Linear Calculation" },
            ],
            tranchesToProrateChoice: [
                { id: "Current", value: "Only prorate the current unvested tranche" },
                { id: "FutureUnvested", value: "Prorate all unvested tranches" },
                { id: "GrantLevelAll", value: "Grant Level Proration: Prorate vested and unvested shares" },
            ],
            vestingChoice: [
                { id: "A", value: "Accelerate Vesting" },
                { id: "V", value: "Continue to Vest" },
            ],
            numeratorRoundingChoice: [
                { id: "A", value: "Days including Start Date" },
                { id: "B", value: "Days excluding Start and End Date" },
                { id: "C", value: "Days including Start Date and End Date" },
                { id: "D", value: "Months Rounding Down" },
                { id: "E", value: "Months Rounding Standard 5/4" },
                { id: "F", value: "Months Rounding Up" },
                { id: "G", value: "Years Rounding Down" },
            ],
            denominatorRoundingChoice: [
                { id: "A", value: "Days including Start Date" },
                { id: "B", value: "Days excluding Start and End Date" },
                { id: "C", value: "Days including Start Date and End Date" },
                { id: "D", value: "Months Rounding Down" },
                { id: "E", value: "Months Rounding Standard 5/4" },
                { id: "F", value: "Months Rounding Up" },
                { id: "H", value: "Months Constant" },
                { id: "G", value: "Years Rounding Down" },
            ],
        };

        // Injection notation needed for proper minification
        static readonly $inject = [
            "validationService",
            "$uibModalInstance",
            "$scope",
            "prorationSettings",
        ];

        constructor(
            private readonly validationService: ValidationService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $scope: ng.IScope,
            prorationSettings: ProrationSettings
        ) {
            if (prorationSettings) {
                // TODO remove this: mapping should be done in Automapper, but not here.
                this.prorationSettings = this.mapProrationSettingsFromApi(prorationSettings);
            }
        }

        get isMonthsConstantSelected(): boolean {
            return this.prorationSettings.denominator?.rounding === 'H'; // H: Months Constant
        }

        get isMonthFractionType(): boolean {
            const monthTypes = ['D', 'E', 'F', 'H'];
            return monthTypes.indexOf(this.prorationSettings.numerator?.rounding) !== -1
                && monthTypes.indexOf(this.prorationSettings.denominator?.rounding) !== -1;
        }

        $onInit = () => {
            this.$scope.$watchCollection(() => this.prorationSettings.numerator,
                this.syncDenominatorWithNumerator.bind(this)
            );
            this.$scope.$watchCollection(() => this.prorationSettings.denominator,
                this.syncDenominatorWithNumerator.bind(this, this.prorationSettings.numerator)
            );
        };

        close = () => {
            this.$uibModalInstance.dismiss();
        };

        save = () => {
            // validate
            if (this.prorationForm.$invalid) {
                this.validationService.setFormDirty(this.prorationForm);
                return;
            }

            // massage data

            if (this.prorationSettings.ratio === "Constant") {
                delete this.prorationSettings.numerator;
                delete this.prorationSettings.denominator;
                delete this.prorationSettings.creditForPartialMonths;
                delete this.prorationSettings.creditForMonthOfServiceDay;
                delete this.prorationSettings.usePerformancePeriodFlag;
                delete this.prorationSettings.includeEndDateInProrationPeriod;
                delete this.prorationSettings.monthsConstant;
            } else if (this.prorationSettings.ratio === "Linear") {
                delete this.prorationSettings.constantProrationOf;
            }

            if (!this.isMonthFractionType) {
                delete this.prorationSettings.creditForMonthOfServiceDay;
                delete this.prorationSettings.creditForPartialMonths;
            }

            if (!this.prorationSettings.creditForPartialMonths) {
                delete this.prorationSettings.creditForMonthOfServiceDay;
            }

            if (!this.prorationSettings.terminationDatePlusMonthsFlag || this.prorationSettings.vestingOnProratedShares !== 'A') {
                delete this.prorationSettings.terminationDatePlusMonths;
            }

            if (this.isMonthsConstantSelected && this.prorationSettings.denominator) {
                delete this.prorationSettings.denominator.endDate;
                delete this.prorationSettings.denominator.endDateType;
                delete this.prorationSettings.denominator.startDate;
                delete this.prorationSettings.denominator.startDateType;
            }

            if (!this.isMonthsConstantSelected) {
                delete this.prorationSettings.monthsConstant;
            }

            //TODO remove this: mapping should be done in Automapper, but not here.
            const payload = this.mapProrationSettingsForSave(this.prorationSettings);

            this.$uibModalInstance.close(payload);
        };

        validateMatchingRoundingTypes = () => {
            const numeratorRounding = this.prorationSettings.numerator?.rounding;
            const denominatorRounding = this.prorationSettings.denominator?.rounding;

            if (!numeratorRounding || !denominatorRounding) return; // If either is null, skip validation

            const doTypesMatch = (typeList: FractionRoundingType[]) =>
                typeList.indexOf(numeratorRounding) !== -1 && typeList.indexOf(denominatorRounding) !== -1;

            const isValid = doTypesMatch(['A', 'B', 'C']) || doTypesMatch(['D', 'E', 'F', 'H']) || doTypesMatch(['G']);

            const numeratorRoundingCtrl = this.prorationForm['numeratorRounding'] as ng.INgModelController;
            const denominatorRoundingCtrl = this.prorationForm['denominatorRounding'] as ng.INgModelController;

            numeratorRoundingCtrl?.$setValidity("fractionType", isValid);
            denominatorRoundingCtrl?.$setValidity("fractionType", isValid);

            if (!isValid) {
                numeratorRoundingCtrl?.$setDirty();
                denominatorRoundingCtrl?.$setDirty();
            }
        };

        /**
         * Method updates the denominator settings based on certain proration options selected.
         */
        private syncDenominatorWithNumerator(newValue: ProrationNumerator): void {
            if (!this.isMonthsConstantSelected && this.prorationSettings.denominator && newValue) {
                this.prorationSettings.denominator.startDate = newValue.startDate;
                this.prorationSettings.denominator.startDateType = newValue.startDateType;
            }
        }

        /**
         * @deprecated Mapping should be done in Automapper, not here.
         */
        private mapProrationSettingsForSave(settings: ProrationSettings): any {
            const mapped = {
                ...settings,
                tranchesToProrate: this.trancheMapping[settings.tranchesToProrate],
            } as any;

            if (settings.monthsConstant != null) mapped.monthsConstant = settings.monthsConstant;
            if (settings.numerator != null) {
                mapped.numerator.rounding = settings.numerator.rounding;
                mapped.numerator.startDate = this.eventMapping[settings.numerator.startDate];
                mapped.numerator.startDateType = this.dateTypeMapping[settings.numerator.startDateType];
                mapped.numerator.endDateType = this.dateTypeMapping[settings.numerator.endDateType];
            }
            if (settings.denominator != null) {
                mapped.denominator.rounding = settings.denominator.rounding;
                mapped.denominator.startDate = this.eventMapping[settings.denominator.startDate];
                mapped.denominator.startDateType = this.dateTypeMapping[settings.denominator.startDateType];
                mapped.denominator.endDate = this.eventMapping[settings.denominator.endDate];
                mapped.denominator.endDateType = this.dateTypeMapping[settings.denominator.endDateType];
            }
            return mapped;
        }

        /**
         * @deprecated Mapping should be done in Automapper, not here.
         */
        private mapProrationSettingsFromApi(apiData: ProrationSettings): ProrationSettings {
            return {
                ...apiData,
                monthsConstant: apiData.monthsConstant ?? null,
                tranchesToProrate: this.reverseTrancheMapping[apiData.tranchesToProrate] || null,
                ratio: apiData.constantProrationOf != null ? 'Constant' : 'Linear',
                numerator: {
                    rounding: apiData.numerator?.rounding || null,
                    startDate: this.reverseBeginEventMapping[apiData.numerator?.startDate] || null,
                    startDateType: this.reverseDateTypeMapping[apiData.numerator?.startDateType] || null,
                    endDateType: this.reverseDateTypeMapping[apiData.numerator?.endDateType] || null
                },
                denominator: {
                    rounding: apiData.denominator?.rounding || null,
                    startDate: this.reverseBeginEventMapping[apiData.denominator?.startDate] || null,
                    startDateType: this.reverseDateTypeMapping[apiData.denominator?.startDateType] || null,
                    endDate: this.reverseEndEventMapping[apiData.denominator?.endDate] || null,
                    endDateType: this.reverseDateTypeMapping[apiData.denominator?.endDateType] || null
                }
            };
        }

        private readonly trancheMapping: Record<TranchesToProrateType, string> = {
            Current: 'C',
            FutureUnvested: 'F',
            GrantLevelAll: 'A'
        };

        private readonly eventMapping: Record<DateBeginWithType | DateEndWithType, string> = {
            JanFirstOfGrantYear: 'J',
            GrantDate: 'G',
            LastVestDate: 'L',
            VestStartDate: 'V',
            IndividualVest: 'I',
            LastDayOfYearPrior: 'D'
        };

        private readonly dateTypeMapping: Record<ProrationFractionDateType, string> = {
            Exact: 'E',
            FirstDate: 'F',
            LastDate: 'L'
        };

        private readonly reverseTrancheMapping: Record<string, TranchesToProrateType> = {
            'C': 'Current',
            'F': 'FutureUnvested',
            'A': 'GrantLevelAll'
        };

        private readonly reverseBeginEventMapping: Record<string, DateBeginWithType> = {
            J: 'JanFirstOfGrantYear',
            G: 'GrantDate',
            L: 'LastVestDate',
            V: 'VestStartDate'
        };

        private readonly reverseEndEventMapping: Record<string, DateEndWithType> = {
            I: 'IndividualVest',
            L: 'LastVestDate',
            D: 'LastDayOfYearPrior'
        };

        private readonly reverseDateTypeMapping: Record<string, ProrationFractionDateType> = {
            E: 'Exact',
            F: 'FirstDate',
            L: 'LastDate'
        };

    }

    angular.module("settings.util").controller("settingsUtilTermProrationController", SettingsUtilTermProrationController)
        .run(['defaultErrorMessageResolver', defaultErrorMessageResolver => {
            defaultErrorMessageResolver.getErrorMessages().then(errorMessages => {
                errorMessages['fractionType'] = 'Numerator and denominator must have the same type.';
            });
        }]);

})();
