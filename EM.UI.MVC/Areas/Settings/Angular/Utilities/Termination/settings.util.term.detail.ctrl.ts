(() => {
    class SettingsUtilTermDetailController implements ng.IController {

        public termRuleDetailsForm: ng.IFormController;

        public termRule = {
            qualifications: [],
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

        public options = {
            awardTypes: ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"/*, "PIU"*/],
            plans: [],
            terminationReasons: [],
            userCodes: [],
            grantCodes: [],
            countries: [],
            terminationActions: [
                // TODO Move these server-side (i.e. as an enum) similar to term reasons?
                { id: '1', value: 'Accelerate Unvested within a Grace Period, Cancel Balance' },
                { id: '2', value: 'Cancel Outstanding (as of Effective Date)' },
                { id: 'F', value: 'Cancel Unvested (as of Effective Date)' }, // F=Forfeit
                { id: '4', value: 'Cancel Unvested with Grace Period' },
                { id: '5', value: 'Holding Period Date (as of Effective Date)' },
                { id: '6', value: 'ISO/CSOP Disqualification Date (as of Effective Date)' },
                { id: '7', value: 'Prorate Unvested and Cancel Balance' },
                { id: '8', value: 'Set Applied Status' },
                { id: '9', value: 'Set Grant Expiry Date (Offset from Status Event Date)' },
                { id: '0', value: 'Status Event Description' },
                { id: 'A', value: 'Stock Options and Awards Vesting Acceleration (Effective Date)' }, // A=Accelerate
                { id: 'V', value: 'Do Nothing' }, // V=Continue Vest
            ],
            criterias: [
                { id: 1, value: 'Participant Age', type: 'qttRange', qttOptions: [{ id: 'years', value: 'Years' }] },
                { id: 2, value: 'Time of Service', type: 'qttRange', qttOptions: [{ id: 'years', value: 'Years' }, { id: 'months', value: 'Months' }, { id: 'days', value: 'Days' }] },
                { id: 3, value: 'Quantity Outstanding Vested', type: 'number' },
                { id: 4, value: 'Grant Date', type: 'dateRange' },
                { id: 5, value: 'Last Vest Date', type: 'dateRange' },
                { id: 6, value: 'Termination Date', type: 'dateRange' },
                { id: 7, value: 'Hire Date', type: 'dateRange' },
                { id: 8, value: 'Birth Date', type: 'dateRange' },
                { id: 11, value: 'Participant User Field', type: 'participant' },
                { id: 12, value: 'Grant User Field', type: 'grant' },
                { id: 13, value: 'Country of Residence', type: 'country' },
                { id: 15, value: 'Performance Start Date', type: 'dateRange' },
                { id: 16, value: 'Performance End Date', type: 'dateRange' },
                { id: 14, value: 'Awards Granted', type: 'awardsGranted' },
            ],
        };

        private prorationSettings: ProrationSettings = null; // TODO move to qualifications

        static readonly $inject = [
            "$timeout",
            "$scope",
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
            private readonly $timeout,
            private readonly $scope,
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
            this.$onInit(); // TODO should be automatically called by the router
        }

        $onInit = () => {
            this.uiAlertsService.clearAlerts();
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
                    this.termRule.qualifications.forEach(q => {
                        // TODO: Storing criteria in JSON format is a temporary solution.
                        // In the future, we will store criteria in a form of expression that can be
                        // evaluated by PL/SQL and can be parsed/serialized by JavaScript or C#.
                        q.criterias = angular.fromJson(q.expression);
                        q.criterias.forEach(c => {
                            angular.isString(c.fromDate) && (c.fromDate = new Date(c.fromDate.slice(0, -1)));
                            angular.isString(c.toDate) && (c.toDate = new Date(c.toDate.slice(0, -1)));
                        });
                    });
                } else {
                    // new term rule
                    this.termRule.terminationAction = 'V'; // Do Nothing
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

        public isAddCriteriaRowDisabled(qualification: Qualification, index: number) {
            return !this.isRowFilled(qualification.criterias[index])
                || (qualification.criterias[index + 1] && !this.isRowFilled(qualification.criterias[index + 1]));
        }

        public updateFields = (row) => {
            const clearFields = ['operator', 'valueNumber', 'valueText', 'typeRange', 'fromDate', 'toDate'];
            clearFields.forEach(field => row[field] = undefined);

            row.operator = '=';

            if (row.criteria.qttOptions?.length) {
                row.typeRange = row.criteria.qttOptions[0].id;
            }
        };

        public addCriteriaRow = (qualification: Qualification, index: number) => {
            if (!this.isAddCriteriaRowDisabled(qualification, index)) {
                qualification.criterias?.splice(index + 1, 0, { logic: 'AND' });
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
            this.termRule.qualifications.push({ criterias: [{}], terminationAction: 'V' });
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
                const field = this.$scope.ctrl.termRuleDetailsForm[`toDate_${i}_${j}`];
                field.$setValidity("invalidRangeDate", valid);
            });
        };

        public openProrationSettings = () => {
            const instance: ng.ui.bootstrap.IModalInstanceService = this.$uibModal.open({
                templateUrl: '/em/Areas/Settings/Angular/Utilities/Termination/settings.util.term.proration.modal.tmpl.html',
                controller: 'settingsUtilTermProrationController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'proration', //'xl-auto',
                resolve: {},
            });

            instance.result.then((result: ProrationSettings) => {
                this.prorationSettings = result;
            });
        };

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
                    return row.operator && row.selectedItem && row.valueText;
                case 'grant':
                    return row.operator && row.selectedItem && row.valueText;
                case 'country':
                    return row.operator && row.selectedItem;
                case 'awardsGranted':
                    return row.operator && row.valueText;
                default:
                    return false;
            }
        };

        private saveChanges = (exitAfterSave = false) => {
            this.uiAlertsService.clearAlerts();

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
            });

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
                        this.$state.go("Termination.Details", { id: r.createdIds[0] });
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
    }

    angular.module("settings.util").controller("settingsUtilTermDetailController", SettingsUtilTermDetailController);

})();
