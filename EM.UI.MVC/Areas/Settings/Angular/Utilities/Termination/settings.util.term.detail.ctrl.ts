(() => {
    class SettingsUtilTermDetailController implements ng.IController {

        public termRuleDetailsForm: ng.IFormController;

        public termRule = {
            qualifications: [],
            action: {},
        } as TerminationRule;

        public actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveChanges(),
                safeForReadOnly: false,
                disabled: () => !this.utilitiesMainSvc.isInitialized.intialized,
            },
            {
                displayName: "Save & Exit",
                action: () => this.saveChanges(true),
                safeForReadOnly: false,
                disabled: () => !this.utilitiesMainSvc.isInitialized.intialized,
            },
            {
                displayName: "Exit Without Saving",
                action: () => this.exit(),
            },
            {
                displayName: "Delete",
                action: () => this.deleteTermRule(),
                safeForReadOnly: false,
                hide: () => !this.termRule?.id,
                disabled: () => !this.utilitiesMainSvc.isInitialized.intialized,
            },
        ];

        public options = this.settingsUtilTermService.getOptions() as ITerminationRuleOptions & IStaticTerminationRuleOptions;

        static readonly $inject = [
            "$timeout",
            "$confirm",
            "$state",
            "$stateParams",
            "$q",
            "$uibModal",
            "uiAlertsService",
            "utilitiesMainSvc",
            "validationService",
            "settingsUtilTermService",
            "dateFilter",
        ];

        constructor(
            private readonly $timeout: ng.ITimeoutService,
            private readonly $confirm: IConfirmFactory,
            private readonly $state: ng.ui.IStateService,
            private readonly $stateParams: ng.ui.IStateParamsService,
            private readonly $q: ng.IQService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
            private readonly validationService: ValidationService,
            private readonly settingsUtilTermService: SettingsUtilTermService,
            private readonly dateFilter: ng.IFilterDate,
        ) {
            this.$onInit();
        }

        $onInit = () => {
            this.uiAlertsService.clearAlerts();
            if (this.$stateParams.showSavedAlert) {
                this.uiAlertsService.createSavedAlert();
            }

            const id = +this.$stateParams.id;

            this.utilitiesMainSvc.isInitialized.intialized = false;
            const promises = [
                this.settingsUtilTermService.getTerminaionRuleOptions(),
                id ? this.settingsUtilTermService.getTerminationRule(id) : this.$q.resolve(null),
            ];

            this.$q.all(promises).then(x => {
                angular.extend(this.options, x[0]);

                // Remove 'Participant Attribute' criteria if no attributes created.
                if (!this.options.equityHolderAttributes?.length) {
                    const idx = this.options.criteriaMetadata.findIndex(c => c.dataType === 'participant');
                    if (idx !== -1) this.options.criteriaMetadata.splice(idx, 1);
                }

                // Remove 'Grant Attribute' criteria if no attributes created.
                if (!this.options.grantAttributes?.length) {
                    const idx = this.options.criteriaMetadata.findIndex(c => c.dataType === 'grant');
                    if (idx !== -1) this.options.criteriaMetadata.splice(idx, 1);
                }

                if (x[1]) {
                    // existing term rule
                    this.termRule = x[1];
                    this.termRule.action.$$useExpiryDate = !!this.termRule.action.optionExpiration;
                    this.termRule.qualifications.forEach(q => {
                        q.conditions.forEach(c => {
                            angular.isString(c.dateAValue) && (c.dateAValue = new Date(c.dateAValue));
                            angular.isString(c.dateBValue) && (c.dateBValue = new Date(c.dateBValue));
                            if (c.grantAttributeId) {
                                const attr = this.options.grantAttributes.find(a => a.id === c.grantAttributeId);
                                if (attr) {
                                    c.$$grantAttribute = attr
                                    if (attr.dataTypeId === 1 /* Date */) {
                                        c.dateAValue = this.parseMMddYYYY(c.textValue);
                                    }
                                    if (attr.listValue && c.textValue) {
                                        if (!attr.listOfValues.some(a => a.value === c.textValue)) {
                                            attr.listOfValues.push({ value: c.textValue });
                                        }
                                    }
                                }
                            }
                        });
                        q.action.$$useExpiryDate = !!q.action.optionExpiration;
                        q.action.flipTerminationReason ??= this.termRule.terminationReason;
                    });
                } else {
                    // new term rule
                    this.termRule.action.terminationAction = 'V'; // Do Nothing
                }
            }).catch(err => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        };

        public get isAddQualificationDisabled() {
            return this.termRule.qualifications?.length >= 3;
        }

        public showGracePeriodFields = (action: TerminationRuleAction) => {
            return ['A', 'F'].some((value: ComplexTerminationAction) => action?.terminationAction === value);
        };

        public isAwardTypeDisabled = (awardType: string) => {
            // Disable non-performance grant types if at least one action is '7' (Prorate) with usePerformancePeriodFlag enabled
            return this.termRule.awardTypes.indexOf(awardType) !== -1
                && !this.isPerformanceAward(awardType)
                && (this.termRule.action.terminationAction === '7' && this.termRule.action.prorationSettings?.usePerformancePeriodFlag ||
                    this.termRule.qualifications?.some(q => q.action.terminationAction === '7' && q.action.prorationSettings?.usePerformancePeriodFlag));
        };

        public isAddConditionDisabled(qualification: Qualification, index: number) {
            if (!this.isConditionFilled(qualification.conditions[index])) {
                return true;
            }

            const next = qualification.conditions[index + 1];

            return next && !this.isConditionFilled(next);
        };

        public updateFields = (condition: QualificationCondition) => {
            if (!condition?.criteria) return;

            ['operator', 'numberValue', 'textValue', 'numberValueUnit', 'dateAValue', 'dateBValue',
                'equityHolderAttributeId', 'grantAttributeId', 'funcArguments'].forEach(x => delete condition[x]);

            switch (condition.criteria.dataType) {
                case 'participant':
                case 'grant':
                case 'country':
                    condition.operator = '=';
                    break;
                case 'number':
                    condition.operator = '<';
                    break;
                case 'dateDiff':
                    condition.operator = '<';
                    condition.funcArguments = [{ criteriaKey: null }, { criteriaKey: null }];
                    break;
                case 'dateRange':
                    condition.operator = 'BETWEEN';
                    break;
            }
        };

        public addCondition = (qualification: Qualification, index: number) => {
            if (!this.isAddConditionDisabled(qualification, index)) {
                qualification.conditions?.splice(index + 1, 0, { logic: 'AND' });
            }
        };

        public removeCondition = (qualification: Qualification, index: number) => {
            if (index >= 0 && Array.isArray(qualification.conditions) && index < qualification.conditions.length) {
                qualification.conditions?.splice(index, 1);
                this.termRuleDetailsForm?.$setDirty();
            }
        };

        public addQualification = () => {
            if (!Array.isArray(this.termRule.qualifications)) {
                this.termRule.qualifications = [];
            }
            this.termRule.qualifications.push({
                action: {
                    terminationAction: 'V',
                    flipTerminationReason: this.termRule.terminationReason,
                },
                conditions: [{}],
            });
        };

        public deleteQualification = (index: number) => {
            if (index >= 0 && Array.isArray(this.termRule.qualifications) && index < this.termRule.qualifications.length) {
                this.termRule.qualifications.splice(index, 1);
                this.termRuleDetailsForm?.$setDirty();
            }
        };

        public validateDateRange = (condition: QualificationCondition, i: number, j: number) => {
            this.$timeout(() => {
                const isValid = !condition.dateAValue || !condition.dateBValue || condition.dateAValue <= condition.dateBValue;
                const field = this.termRuleDetailsForm[`toDate_${i}_${j}`] as ng.INgModelController;
                field?.$setValidity("invalidRangeDate", isValid);
            });
        };

        public validateDateDiff = (condition: QualificationCondition, i: number, j: number) => {
            this.$timeout(() => {
                const arg0 = condition.funcArguments && condition.funcArguments[0] ? condition.funcArguments[0].criteriaKey : undefined;
                const arg1 = condition.funcArguments && condition.funcArguments[1] ? condition.funcArguments[1].criteriaKey : undefined;
                const isValid = !arg0 || !arg1 || arg0 !== arg1;
                const fieldA = this.termRuleDetailsForm[`dateField0_${i}_${j}`] as ng.INgModelController;
                const fieldB = this.termRuleDetailsForm[`dateField1_${i}_${j}`] as ng.INgModelController;
                fieldA?.$setValidity("sameDatesNotAllowed", isValid);
                fieldB?.$setValidity("sameDatesNotAllowed", isValid);
            });
        };

        public openProrationSettings = (qualification?: Qualification) => {
            this.uiAlertsService.clearAlerts();
            this.utilitiesMainSvc.isInitialized.intialized = false;
            const instance = this.$uibModal.open({
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/prorationModal.html",
                controller: 'ProrationController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: true,
                size: 'proration',
                resolve: {
                    prorationSettings: () => qualification ? qualification.action.prorationSettings
                        : this.termRule.action.prorationSettings,
                    retirementElgibilityOptionDisabled: () => true,
                    usePerformancePeriodOptionDisabled: () => !!this.termRule.awardTypes?.some(a => !this.isPerformanceAward(a)),
                },
            });

            instance.opened.then(() => { this.utilitiesMainSvc.isInitialized.intialized = true; });

            instance.result.then((result: ProrationSettings) => {
                if (qualification) {
                    qualification.action.prorationSettings = result;
                    const idx = this.termRule.qualifications.indexOf(qualification);
                    const actionField = this.termRuleDetailsForm[`qualificationAction__${idx}`] as ng.INgModelController;
                    actionField?.$setValidity("prorationSettings", true);
                } else {
                    this.termRule.action.prorationSettings = result;
                    const elseActionField = this.termRuleDetailsForm['elseAction'] as ng.INgModelController;
                    elseActionField?.$setValidity("prorationSettings", true);
                }
                this.termRuleDetailsForm.$setDirty();
            });
        };

        public onTerminationActionChange = (qualification?: Qualification) => {
            if (!qualification && this.termRule.action.terminationAction !== '7') {
                this.validateProrationSettings();
            } else if (qualification && qualification.action.terminationAction !== '7') {
                this.validateProrationSettings(qualification);
            }
        };

        public onGracePeriodUnitChange = (action: TerminationRuleAction) => {
            if (!action?.gracePeriodUnit) {
                delete action.gracePeriod;
            }
        };

        public handleGrantAttributeChange = (condition: QualificationCondition) => {
            if (!condition) return;
            ['textValue', 'dateAValue', 'dateBValue'].forEach(x => delete condition[x]);
            condition.grantAttributeId = condition.$$grantAttribute?.id;
        };

        private isConditionFilled = (condition: QualificationCondition) => {
            if (!condition.criteria) {
                return false;
            }

            switch (condition.criteria.dataType) {
                case 'number':
                    return condition.operator && condition.numberValue;
                case 'dateRange':
                    return (condition.dateAValue && condition.dateBValue) && (condition.dateAValue <= condition.dateBValue);
                case 'participant':
                    return condition.operator && condition.equityHolderAttributeId && condition.textValue;
                case 'grant':
                    return condition.operator && condition.grantAttributeId && condition.textValue;
                case 'country':
                    return condition.operator && condition.textValue;
                case 'dateDiff':
                    const arg0 = condition.funcArguments && condition.funcArguments[0] ? condition.funcArguments[0].criteriaKey : undefined;
                    const arg1 = condition.funcArguments && condition.funcArguments[1] ? condition.funcArguments[1].criteriaKey : undefined;
                    return arg0 && arg1 && condition.operator && condition.numberValue && condition.numberValueUnit;
                default:
                    return false;
            }
        };

        private saveChanges = (exitAfterSave = false) => {
            this.uiAlertsService.clearAlerts();

            this.validateProrationSettings();
            this.termRule.qualifications.forEach(q => this.validateProrationSettings(q));

            if (this.termRuleDetailsForm.$invalid) {
                this.validationService.setFormDirty(this.termRuleDetailsForm);
                this.uiAlertsService.danger('There are invalid values or missing fields required for save. See the fields indicated below.');
                return;
            }

            // TODO the 'required' validation isn't working for multi-selects, thus using this workaround
            if (!Array.isArray(this.termRule.awardTypes) || !this.termRule.awardTypes.length || !Array.isArray(this.termRule.plans) || !this.termRule.plans.length) {
                this.uiAlertsService.danger("Please select at least one grant type and a plan.");
                return;
            }

            this.termRule.qualifications.forEach((q) => {
                this.cleanAction(q.action);

                q.conditions.forEach((c) => {
                    if (c.$$grantAttribute?.dataTypeId === 1 /* Date */) {
                        c.textValue = this.formatMMddYYYY(c.dateAValue);
                    }
                });
            });

            this.cleanAction(this.termRule.action);

            this.uiAlertsService.createSavingAlert();
            this.utilitiesMainSvc.isInitialized.intialized = false;
            this.settingsUtilTermService.persistTerminationRule(this.termRule).then(r => {
                this.uiAlertsService.clearAlerts();
                if (r.successful) {
                    this.termRuleDetailsForm.$setPristine();
                    this.uiAlertsService.createSavedAlert();
                    if (exitAfterSave) {
                        this.exit();
                    } else {
                        this.$state.go("Termination.Details", { id: r.createdIds[0], showSavedAlert: true });
                    }
                } else {
                    throw r;
                }
            }).catch(e => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(e);
            }).finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        };

        private deleteTermRule = () => {
            if (!this.termRule.id) return;

            this.$confirm({
                title: "Delete Termination Rule",
                text: "Are you sure you want to delete this termination rule?",
                ok: "Delete Termination Rule",
            }, { size: 'sm' }).then(() => {
                this.uiAlertsService.info("Deleting termination rule\u2026");
                this.utilitiesMainSvc.isInitialized.intialized = false;
                this.settingsUtilTermService.deleteTerminationRule(this.termRule.id)
                    .then(r => {
                        if (!r.successful) throw r;

                        this.termRuleDetailsForm.$setPristine();
                        this.uiAlertsService.success("Termination rule deleted successfully.");
                        this.exit();
                    })
                    .catch(e => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(e);
                    })
                    .finally(() => {
                        this.utilitiesMainSvc.isInitialized.intialized = true;
                    });
            });
        };

        private exit = () => {
            this.uiAlertsService.clearAlerts();
            this.$state.go("Termination", {}, { reload: true });
        };

        private validateProrationSettings = (qualification?: Qualification) => {
            if (qualification) {
                const i = this.termRule.qualifications.indexOf(qualification);
                this.termRuleDetailsForm[`qualificationAction__${i}`]?.$setValidity("prorationSettings",
                    !!qualification.action.prorationSettings || qualification.action.terminationAction !== '7');
            } else {
                this.termRuleDetailsForm['elseAction']?.$setValidity("prorationSettings",
                    !!this.termRule.action.prorationSettings || this.termRule.action.terminationAction !== '7');
            }
        };

        private cleanAction = (action: TerminationRuleAction) => {
            if (!action) return;

            // Clear out the proration settings if the termination action is not '7' (Prorate)
            if (action.terminationAction !== '7') {
                delete action.prorationSettings;
            }

            // Remove the GracePeriod for unsupported actions
            if (!this.showGracePeriodFields(action)) {
                delete action.gracePeriod;
            }

            // Remove the GracePeriodUnit value if GracePeriod is empty
            if (action.gracePeriod == null /* null or undefined */) {
                delete action.gracePeriodUnit;
            }

            // Remove optionExpiration if user deselected the useExpiryDate checkbox
            if (!action.$$useExpiryDate) {
                delete action.optionExpiration;
                delete action.optionExpirationUnit;
            }
        };

        private formatMMddYYYY = (date: Date) => {
            return this.dateFilter(date, 'MM/dd/yyyy');
        };

        private parseMMddYYYY = (dateString: string) => {
            if (!dateString) {
                return null;
            }

            const parts = dateString.split('/'); // Splits into ["06", "11", "2025"]
            if (parts.length === 3) {
                const month = parseInt(parts[0], 10) - 1; // Month is 0-indexed (0-11)
                const day = parseInt(parts[1], 10);
                const year = parseInt(parts[2], 10);

                // Create a new Date object. This will be in the local time zone.
                const parsedDate = new Date(year, month, day);

                // Validate the date to ensure it matches the input
                if (parsedDate.getFullYear() === year && parsedDate.getMonth() === month && parsedDate.getDate() === day) {
                    return parsedDate;
                }
            }
            return null; // Return null if the format doesn't match or is invalid
        };

        private isPerformanceAward = (awardType: string) => {
            const performanceAwardTypes = [
                "CPSU",
                "CPSUB",
                "CPSUM",
                "CPSUH",
                "PNQ",
                "PSA",
                "PSS",
                "PSSB",
                "PSSM",
                "PSSH",
                "PSU",
                "PSUB",
                "PSUM",
                "PSUH",
            ];

            return performanceAwardTypes.indexOf(awardType) !== -1;
        };
    }

    angular.module("settings.util").controller("settingsUtilTermDetailController", SettingsUtilTermDetailController)
        .run(['defaultErrorMessageResolver', defaultErrorMessageResolver => {
            defaultErrorMessageResolver.getErrorMessages().then(errorMessages => {
                errorMessages['prorationSettings'] = 'Proration settings required. Click the Proration Settings button to configure.';
                errorMessages['sameDatesNotAllowed'] = 'The selected dates can\'t be the same.';
            });
        }])
        .filter('attributeDisplayValue', () => {
            return (input: AttributeDefinitionBase) => {
                return input.disable ? `${input.name} (Disabled)` : input.name;
            };
        });

})();
