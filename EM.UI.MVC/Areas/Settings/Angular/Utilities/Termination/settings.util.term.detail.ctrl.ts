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

        public options: ITerminationRuleOptions;

        static readonly $inject = [
            "$timeout",
            "$confirm",
            "$localStorage",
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
            private readonly $localStorage: LocalStorageService,
            private readonly $state: ng.ui.IStateService,
            private readonly $stateParams: ng.ui.IStateParamsService,
            private readonly $q: ng.IQService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly utilitiesMainSvc: settings.utilities.MainUtilitiesService,
            private readonly validationService: ValidationService,
            private readonly settingsUtilTermService: SettingsUtilTermService,
        ) {
            this.initializeAsync();
        }

        private async initializeAsync() {
            this.options = await this.settingsUtilTermService.getOptions();
            this.$onInit();
        }

        $onInit = () => {
            this.uiAlertsService.clearAlerts();
            if (this.$stateParams.showSavedAlert) {
                this.uiAlertsService.createSavedAlert();
            }

            if (this.$localStorage.userProfileLocal.showPIU) {
                this.options.awardTypes.push("PIU");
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
                    this.termRule.action.useExpiryDate = this.termRule.action.optionExpirationUnit && this.termRule.action.optionExpiration ? true : false;
                    this.termRule.qualifications.forEach(q => {
                        // TODO: Storing criteria in JSON format is a temporary solution.
                        // In the future, we will store criteria in a form of expression that can be
                        // evaluated by PL/SQL and can be parsed/serialized by JavaScript or C#.
                        q.criterias = angular.fromJson(q.expression);
                        q.criterias.forEach(c => {
                            angular.isString(c.fromDate) && (c.fromDate = new Date(c.fromDate.slice(0, -1)));
                            angular.isString(c.toDate) && (c.toDate = new Date(c.toDate.slice(0, -1)));
                        });
                        q.action.useExpiryDate = q.action.optionExpirationUnit && q.action.optionExpiration ? true : false;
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
            return ['A', 'F'].some((value: TerminationActionCode) => action?.terminationAction === value);
        }

        public isAddCriteriaRowDisabled(qualification: Qualification) {
            return !this.isRowFilled(qualification.criterias[qualification.criterias.length - 1])
        }

        public updateFields = (row) => {
            const clearFields = ['operator', 'valueNumber', 'valueText', 'typeRange', 'fromDate', 'toDate', 'dateFieldA', 'dateFieldB'];
            clearFields.forEach(field => row[field] = undefined);

            if (['participant', 'grant', 'country'].includes(row.criteria.type)) {
                row.operator = '=';
            } else if (['number', 'dateDiff'].includes(row.criteria.type)) {
                row.operator = '<';
            }

            if (row.criteria.qttOptions?.length) {
                row.typeRange = row.criteria.qttOptions[0].id;
            }
        };

        public addCriteriaRow = (qualification: Qualification) => {
            if (!this.isAddCriteriaRowDisabled(qualification)) {
                qualification.criterias?.push({ logic: 'AND' });
            }
        };

        public removeCriteriaRow = (qualification: Qualification, index: number) => {
            qualification.criterias?.splice(index, 1);
            this.termRuleDetailsForm.$setDirty();
        };

        public addQualification = () => {
            if (!Array.isArray(this.termRule.qualifications)) {
                this.termRule.qualifications = [];
            }
            this.termRule.qualifications.push({ criterias: [{}], action: { terminationAction: 'V' } });
        };

        public deleteQualification = (index: number) => {
            if (Array.isArray(this.termRule.qualifications)) {
                this.termRule.qualifications.splice(index, 1);
                this.termRuleDetailsForm.$setDirty();
            }
        };

        public validateDateRange = (row: Criteria, i: number, j: number) => {
            this.$timeout(() => {
                if (!row.fromDate || !row.toDate) {
                    return;
                }

                const valid = row.fromDate <= row.toDate;
                const field = this.termRuleDetailsForm[`toDate_${i}_${j}`];
                field.$setValidity("invalidRangeDate", valid);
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
        }

        public onExpiryDateChange = (action: ITerminationRuleAction) => {
            if (!action?.useExpiryDate) {
                action.optionExpirationUnit = null;
                action.optionExpiration = null;
            }
        }

        private isRowFilled = (row) => {
            if (!row.criteria) {
                return false;
            }

            switch (row.criteria.type) {
                case 'qttRange':
                    return row.operator && row.valueNumber && row.typeRange;
                case 'number':
                    return row.operator && row.valueNumber;
                case 'years':
                    return row.operator && row.valueNumber;
                case 'dateRange':
                    return (row.fromDate && row.toDate) && (row.fromDate <= row.toDate);
                case 'participant':
                case 'grant':
                    return row.operator && row.selectedItem?.value && row.valueText;
                case 'country':
                    return row.operator && row.selectedItem?.id;
                case 'awardsGranted':
                    return row.operator && row.valueText;
                case 'dateDiff':
                    return row.dateFieldA && row.dateFieldB && row.operator && row.valueNumber && row.typeRange;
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
                // TODO storing criterias in JSON format is a temporary solution
                q.expression = angular.toJson(q.criterias);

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
            if (action.terminationAction !== '7') delete action.prorationSettings;

            // Remove the GracePeriod for unsupported actions
            if (!this.showGracePeriodFields(action)) {
                delete action.gracePeriod;
            }

            // Remove the GracePeriodUnit value if GracePeriod is empty
            if (action.gracePeriod == null /* null or undefined */) {
                delete action.gracePeriodUnit;
            }
        }
    }

    angular.module("settings.util").controller("settingsUtilTermDetailController", SettingsUtilTermDetailController)
        .run(['defaultErrorMessageResolver', defaultErrorMessageResolver => {
            defaultErrorMessageResolver.getErrorMessages().then(errorMessages => {
                errorMessages['prorationSettings'] = 'Proration settings required. Click the Proration Settings button to configure.';
            });
        }]);

})();
