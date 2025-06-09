(() => {
    class SettingsUtilTermDetailController implements ng.IController {

        public termRuleDetailsForm: ng.IFormController;

        public termRule = {
            qualifications: [],
            action: {},
        } as ITerminationRule;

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

        public options: ITerminationRuleOptions | IStaticTerminationRuleOptions
            = this.settingsUtilTermService.getOptions();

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

                if (x[1]) {
                    // existing term rule
                    this.termRule = x[1];
                    this.termRule.action.$$useExpiryDate = !!this.termRule.action.optionExpiration;
                    this.termRule.qualifications.forEach(q => {
                        q.conditions.forEach(c => {
                            angular.isString(c.dateAValue) && (c.dateAValue = new Date(c.dateAValue));
                            angular.isString(c.dateBValue) && (c.dateBValue = new Date(c.dateBValue));
                        });
                        q.action.$$useExpiryDate = !!q.action.optionExpiration;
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

        public showGracePeriodFields = (action: ITerminationRuleAction) => {
            return ['A', 'F'].some((value: ComplexTerminationAction) => action?.terminationAction === value);
        };

        public isAddCriteriaRowDisabled(qualification: Qualification) {
            return !this.isRowFilled(qualification.conditions[qualification.conditions.length - 1])
        };

        public updateFields = (row: QualificationCondition) => {
            ['operator', 'numberValue', 'textValue', 'numberValueUnit', 'dateAValue', 'dateBValue', 'equityHolderAttributeId', 'grantAttributeId', 'funcArguments']
                .forEach(x => delete row[x]);

            switch (row.criteria.dataType) {
                case 'participant':
                case 'grant':
                case 'country':
                    row.operator = '=';
                    break;
                case 'number':
                case 'dateDiff':
                    row.operator = '<';
                    row.funcArguments = [{ criteriaKey: null }, { criteriaKey: null }];
                    break;
                case 'dateRange':
                    row.operator = 'BETWEEN';
                    break;
            }

            if (row.criteria.dataType !== 'dateDiff') delete row.funcArguments;
        };

        public addCriteriaRow = (qualification: Qualification) => {
            if (!this.isAddCriteriaRowDisabled(qualification)) {
                qualification.conditions?.push({ logic: 'AND' });
            }
        };

        public removeCriteriaRow = (qualification: Qualification, index: number) => {
            qualification.conditions?.splice(index, 1);
            this.termRuleDetailsForm.$setDirty();
        };

        public addQualification = () => {
            if (!Array.isArray(this.termRule.qualifications)) {
                this.termRule.qualifications = [];
            }
            this.termRule.qualifications.push({ action: { terminationAction: 'V' }, conditions: [{}] });
        };

        public deleteQualification = (index: number) => {
            if (Array.isArray(this.termRule.qualifications)) {
                this.termRule.qualifications.splice(index, 1);
                this.termRuleDetailsForm.$setDirty();
            }
        };

        public validateDateRange = (row: QualificationCondition, i: number, j: number) => {
            this.$timeout(() => {
                const isValid = !row.dateAValue || !row.dateBValue || row.dateAValue <= row.dateBValue;
                const field = this.termRuleDetailsForm[`toDate_${i}_${j}`] as ng.INgModelController;
                field?.$setValidity("invalidRangeDate", isValid);
            });
        };

        public validateDateDiff = (row: QualificationCondition, i: number, j: number) => {
            this.$timeout(() => {
                const arg0 = row.funcArguments && row.funcArguments[0] ? row.funcArguments[0].criteriaKey : undefined;
                const arg1 = row.funcArguments && row.funcArguments[1] ? row.funcArguments[1].criteriaKey : undefined;
                const isValid = !arg0 || !arg1 || arg0 !== arg1;
                const fieldA = this.termRuleDetailsForm[`dateField0_${i}_${j}`] as ng.INgModelController;
                const fieldB = this.termRuleDetailsForm[`dateField1_${i}_${j}`] as ng.INgModelController;
                fieldA?.$setValidity("sameDatesNotAllowed", isValid);
                fieldB?.$setValidity("sameDatesNotAllowed", isValid);
            });
        };

        public openProrationSettings = (qualification?: Qualification) => {
            this.uiAlertsService.clearAlerts();
            const instance: ng.ui.bootstrap.IModalInstanceService = this.$uibModal.open({
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/prorationModal.html",
                controller: 'ProrationController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: true,
                size: 'proration', //'xl-auto',
                resolve: {
                    prorationSettings: () => qualification ? qualification.action.prorationSettings : this.termRule.action.prorationSettings,
                    retirementElgibilityOptionDisabled: () => true
                },
            });

            instance.result.then((result: ProrationSettings) => {
                if (qualification) {
                    qualification.action.prorationSettings = result;
                    const idx = this.termRule.qualifications.indexOf(qualification);
                    this.termRuleDetailsForm[`qualificationAction__${idx}`].$setValidity("prorationSettings", true);
                } else {
                    this.termRule.action.prorationSettings = result;
                    this.termRuleDetailsForm['elseAction'].$setValidity("prorationSettings", true);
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

        public onGracePeriodUnitChange = (action: ITerminationRuleAction) => {
            if (!action?.gracePeriodUnit) {
                delete action.gracePeriod;
            }
        };

        private isRowFilled = (row: QualificationCondition) => {
            if (!row.criteria) {
                return false;
            }

            switch (row.criteria.dataType) {
                case 'number':
                    return row.operator && row.numberValue;
                case 'dateRange':
                    return (row.dateAValue && row.dateBValue) && (row.dateAValue <= row.dateBValue);
                case 'participant':
                    return row.operator && row.equityHolderAttributeId && row.textValue;
                case 'grant':
                    return row.operator && row.grantAttributeId && row.textValue;
                case 'country':
                    return row.operator && row.textValue;
                case 'dateDiff':
                    const arg0 = row.funcArguments && row.funcArguments[0] ? row.funcArguments[0].criteriaKey : undefined;
                    const arg1 = row.funcArguments && row.funcArguments[1] ? row.funcArguments[1].criteriaKey : undefined;
                    return arg0 && arg1 && row.operator && row.numberValue && row.numberValueUnit;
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

            this.termRule.qualifications.forEach((q, i) => {
                this.cleanAction(q.action);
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
                this.termRuleDetailsForm[`qualificationAction__${i}`].$setValidity("prorationSettings",
                    !!qualification.action.prorationSettings || qualification.action.terminationAction !== '7');
            } else {
                this.termRuleDetailsForm['elseAction'].$setValidity("prorationSettings",
                    !!this.termRule.action.prorationSettings || this.termRule.action.terminationAction !== '7');
            }
        };

        private cleanAction = (action: ITerminationRuleAction) => {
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
    }

    angular.module("settings.util").controller("settingsUtilTermDetailController", SettingsUtilTermDetailController)
        .run(['defaultErrorMessageResolver', defaultErrorMessageResolver => {
            defaultErrorMessageResolver.getErrorMessages().then(errorMessages => {
                errorMessages['prorationSettings'] = 'Proration settings required. Click the Proration Settings button to configure.';
                errorMessages['sameDatesNotAllowed'] = 'The selected dates can\'t be the same.';
            });
        }]);

})();
