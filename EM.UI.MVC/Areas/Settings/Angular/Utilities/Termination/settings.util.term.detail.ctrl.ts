(() => {
    class SettingsUtilTermDetailController implements ng.IController {

        public termRuleDetailsForm: ng.IFormController;

        public termRule: ITerminationRule;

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
            }
        ];

        public options = {
            awardTypes: ["ISO", "NQSO", "CSAR", "SSAR", "RSA", "RSP", "RSU", "CRSU", "PSS", "PSU", "CPSU", "PNQ"/*, "PIU"*/],
            plans: [],
            terminationReasons: [],
            termRuleActions: [
                // TODO Move these server-side (i.e. as an enum) similar to term reasons?
                { id: 1, value: 'Accelerate Unvested within a Grace Period, Cancel Balance' },
                { id: 2, value: 'Cancel Outstanding (as of Effective Date)' },
                { id: 3, value: 'Cancel Unvested (as of Effective Date)' },
                { id: 4, value: 'Cancel Unvested with Grace Period' },
                { id: 5, value: 'Holding Period Date (as of Effective Date)' },
                { id: 6, value: 'ISO/CSOP Disqualification Date (as of Effective Date)' },
                { id: 7, value: 'Prorate Unvested and Cancel Balance' },
                { id: 8, value: 'Set Applied Status' },
                { id: 9, value: 'Set Grant Expiry Date (Offset from Status Event Date)' },
                { id: 10, value: 'Status Event Description' },
                { id: 11, value: 'Stock Options and Awards Vesting Acceleration (Effective Date)' },
                { id: 12, value: 'Do Nothing' }
            ]
        };

        public static readonly $inject = [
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

        private prorationSettings: ProrationSettings = null;

        constructor(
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
            this.$onInit();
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
                this.options.plans = x[0].plans;
                this.options.terminationReasons = x[0].terminationReasons;
                if (id) this.termRule = x[1];
            }).catch(err => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            }).finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        };

        saveChanges = (exitAfterSave = false) => {
            this.uiAlertsService.clearAlerts();

            if (this.termRuleDetailsForm.$invalid) {
                this.validationService.setFormDirty(this.termRuleDetailsForm);
                this.uiAlertsService.danger('There are invalid values or missing fields required for save. See the fields indicated below.');
                return;
            }

            // TODO the 'required' validation isn't working for multi-selects, thus using this workaround
            if (!Array.isArray(this.termRule.awardTypes) || !this.termRule.awardTypes.length
                || !Array.isArray(this.termRule.plans) || !this.termRule.plans.length
                || !Array.isArray(this.termRule.terminationReasons) || !this.termRule.terminationReasons.length) {
                this.uiAlertsService.danger("Please select at least one grant type, plan and termination reason.");
                return;
            }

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

        deleteTermRule = () => {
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

        openProrationSettings = () => {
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

        onTermRuleActionChange = (): void => {
            if (this.termRule.action?.id === 7) {
                this.openProrationSettings();
            }
        };

        private exit = () => {
            this.uiAlertsService.clearAlerts();
            this.$state.go("Termination", {}, { reload: true });
        };
    }

    angular.module("settings.util").controller("settingsUtilTermDetailController", SettingsUtilTermDetailController);

})();
