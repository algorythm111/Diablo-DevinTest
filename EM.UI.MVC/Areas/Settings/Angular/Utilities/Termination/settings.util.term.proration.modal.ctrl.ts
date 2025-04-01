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
            tranchesToProrate: null,
            useEstimatedPerformanceRule: false,
            useHistoricalPeriods: false,
            useMinimumRequiredServicePeriod: false,
            usePerformancePeriodFlag: false,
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
            "$uibModalInstance",
            "$scope",
            "uiAlertsService",
            "settingsUtilTermService",
            "termRuleId",
        ];

        private readonly trancheMapping: Record<TranchesToProrateType, string> = {
            Current: 'C',
            FutureUnvested: 'F',
            GrantLevelAll: 'A'
        };

        constructor(
            private readonly validationService: ValidationService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $scope: ng.IScope,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly settingsUtilTermService: SettingsUtilTermService,
            private readonly termRuleId: number
        ) {}

        get accelerateVestingToTermDateNotSelected(): boolean {
            return this.prorationSettings.vestingOnProratedShares !== 'B';
        }

        get enableMonthsContantSelection(): boolean {
            return (['D', 'E', 'F'].includes(this.prorationSettings.numerator.rounding));
        }

        get isMonthsConstantSelected(): boolean {
            return this.prorationSettings.denominator.rounding === 'H'
        }

        get minimumRequiredServicePeriodEnabled(): boolean {
            return Boolean(this.prorationSettings.useMinimumRequiredServicePeriod);
        }

        $onInit = () => {
            if (this.termRuleId) {
                this.settingsUtilTermService.getProrationSettings(this.termRuleId)
                    .then(data => {
                        if (data) {
                            this.prorationSettings = this.mapProrationSettingsFromApi(data);
                        }
                    })
                    .catch(error => {
                        this.uiAlertsService.createErrorAlert(error);
                    });
            }

            this.$scope.$watchCollection(() => this.prorationSettings,
                this.onProrationSettingsChange.bind(this)
            );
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
            if (this.prorationForm.$invalid) {
                this.validationService.setFormDirty(this.prorationForm);
                return;
            }

            this.uiAlertsService.createSavingAlert();

            const payload = this.mapProrationSettingsForSave(this.prorationSettings);

            this.settingsUtilTermService.persistProrationSettings(payload)
                .then(response => {
                    if (!response.successful) {
                        throw response;
                    }

                    this.uiAlertsService.createSavedAlert();
                    this.$uibModalInstance.close(response);
                })
                .catch(error => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(error);
                });
        };

        /**
         * Method resets certain inputs when certain properties of the proration settings object change.
         * 
         * The watcher that calls this method performs a shallow watch.
         */
        private onProrationSettingsChange(newValue: ProrationSettings, oldValue: ProrationSettings): void {
            if (newValue.ratio === 'Linear' && oldValue.ratio === 'Constant') {
                this.prorationSettings.constantProrationOf = null;
            }

            if (newValue.ratio === 'Constant' && oldValue.ratio === 'Linear') {
                const defaultSettings: ProrationNumerator = {
                    endDateType: null,
                    rounding: null,
                    startDate: null,
                    startDateType: null
                };

                this.prorationSettings.denominator = { ...defaultSettings, endDate: null };
                this.prorationSettings.numerator = defaultSettings;
            }

            if (!newValue.creditForPartialMonths && oldValue.creditForPartialMonths) {
                this.prorationSettings.creditForMonthOfServiceDay = null;
            }

            if (!newValue.useMinimumRequiredServicePeriod && oldValue.useMinimumRequiredServicePeriod) {
                this.prorationSettings.minimumRequiredServicePeriod = null;
                this.prorationSettings.minimumRequiredServicePeriodType = null;
            }

            if (newValue.vestingOnProratedShares !== 'B' && oldValue.vestingOnProratedShares === 'B') {
                this.prorationSettings.terminationDatePlusMonths = null;
            }
        }

        /**
         * Method updates the denominator settings based on certain proration options selected.
         */
        private syncDenominatorWithNumerator(newValue: ProrationNumerator): void {
            if (this.isMonthsConstantSelected) { 
                this.prorationSettings.denominator.endDate = null;
                this.prorationSettings.denominator.endDateType = null;
                this.prorationSettings.denominator.startDate = null;
                this.prorationSettings.denominator.startDateType = null;
            } else {
                this.prorationSettings.monthsConstant = null;
                this.prorationSettings.denominator.startDate = newValue.startDate;
                this.prorationSettings.denominator.startDateType = newValue.startDateType;
            }
        }

        private mapProrationSettingsForSave(settings: ProrationSettings): any {
            console.log(settings.minimumRequiredServicePeriodType);
            const mapped = {
                ...settings,
                tranchesToProrate: this.trancheMapping[settings.tranchesToProrate],
                minimumRequiredServicePeriodType: this.unitMapping[settings.minimumRequiredServicePeriodType],
                termRuleId: this.termRuleId,
                numerator: {
                    rounding: settings.numerator.rounding ?? null,
                    startDate: this.eventMapping[settings.numerator.startDate],
                    startDateType: this.dateTypeMapping[settings.numerator.startDateType],
                    endDateType: this.dateTypeMapping[settings.numerator.endDateType]
                },
                denominator: {
                    rounding: settings.denominator.rounding ?? null,
                    startDate: this.eventMapping[settings.denominator.startDate],
                    startDateType: this.dateTypeMapping[settings.denominator.startDateType],
                    endDate: this.eventMapping[settings.denominator.endDate],
                    endDateType: this.dateTypeMapping[settings.denominator.endDateType]
                }
            };
            return mapped;
        }

        private mapProrationSettingsFromApi(apiData: ProrationSettings): ProrationSettings {
            const reverseTrancheMapping: Record<string, TranchesToProrateType> = {
                'C': 'Current',
                'F': 'FutureUnvested',
                'A': 'GrantLevelAll'
            };

            return {
                ...apiData,
                tranchesToProrate: reverseTrancheMapping[apiData.tranchesToProrate] || null,
                minimumRequiredServicePeriodType: this.reverseUnitMapping[apiData.minimumRequiredServicePeriodType] || null,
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

        private unitMapping: Record<'Days' | 'Months' | 'Years', string> = {
            Days: 'D',
            Months: 'M',
            Years: 'Y'
        };

        private reverseUnitMapping: Record<string, 'Days' | 'Months' | 'Years'> = {
            D: 'Days',
            M: 'Months',
            Y: 'Years'
        };

        private eventMapping: Record<DateBeginWithType | DateEndWithType, string> = {
            JanFirstOfGrantYear: 'J',
            GrantDate: 'G',
            LastVestDate: 'L',
            VestStartDate: 'V',
            IndividualVest: 'I',
            LastDayOfYearPrior: 'D'
        };

        private dateTypeMapping: Record<ProrationFractionDateType, string> = {
            Exact: 'E',
            FirstDate: 'F',
            LastDate: 'L'
        };

        private reverseBeginEventMapping: Record<string, DateBeginWithType> = {
            J: 'JanFirstOfGrantYear',
            G: 'GrantDate',
            L: 'LastVestDate',
            V: 'VestStartDate'
        };

        private reverseEndEventMapping: Record<string, DateEndWithType> = {
            I: 'IndividualVest',
            L: 'LastVestDate',
            D: 'LastDayOfYearPrior'
        };

        private reverseDateTypeMapping: Record<string, ProrationFractionDateType> = {
            E: 'Exact',
            F: 'FirstDate',
            L: 'LastDate'
        };

    }

    angular.module("settings.util").controller("settingsUtilTermProrationController", SettingsUtilTermProrationController);

})();
