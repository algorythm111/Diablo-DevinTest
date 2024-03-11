namespace settings.utilities {
    class RuleDetailController {
        qualificationSection = { open: true };
        derivationSection = { open: true };
        toggleAllText = "Collapse All";
        grantTypes: ICompanyRuleGrantTypeMappings;
        yearMonthDays: IYearMonthDay[] = this.getYearMonthDays("");
        rule: IRule;
        applyToFR: boolean = true;
        applyToTaxFica: boolean = true;
        selectedAgeRangeType: IYearMonthDay = this.getYearMonthDays("Y")[0];
        selectedGrantHoldingPeriodType: IYearMonthDay = this.getYearMonthDays("Y")[0];
        selectedYearsOfServiceType: IYearMonthDay = this.getYearMonthDays("Y")[0];
        selectedAgeRangeTypeDerivation: IYearMonthDay = this.getYearMonthDays("Y")[0];
        selectedGrantHoldingPeriodTypeDerivation: IYearMonthDay = this.getYearMonthDays("Y")[0];
        selectedYearsOfServiceTypeDerivation: IYearMonthDay = this.getYearMonthDays("Y")[0];
        selctedGrantTypes: ICompanyRuleGrantTypeMappings[] = [];
        ruleUId: string;
        isCreatingNew: boolean;
        attributes: IParticipantAttributes[];
        attributesText: string;
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]>;

        getYearMonthDays(key): IYearMonthDay[] {
            let yearMonthDays = [{ key: "Y", value: "YEARS", placeholder: "Years" }, { key: "M", value: "MONTHS", placeholder: "Months" },
            { key: "D", value: "DAYS", placeholder: "Days" }];
            if (key) {
                return yearMonthDays.filter(function (val) {
                    return val.key === key;
                });
            }
            return yearMonthDays;
        }
        get currentScope() {
            return this.$scope as any;
        }
        public static readonly $inject = [
            "$scope",
            "utilitiesMainSvc",
            "retirementEligibilitySvc",
            "validationService",
            "$stateParams",
            "uiAlertsService",
            "$uibModal",
            "$state",
            "$confirm"
        ];
        constructor(
            private $scope: ng.IScope,
            private utilitiesMainService: utilities.MainUtilitiesService,
            private retirementEligibilitySvc: utilities.RetirementEligibilityService,
            private validationService: ValidationService,
            private stateParams: IStateParams,
            private uiAlertsService: uic.UiAlertsService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $state: ng.ui.IStateService,
            private $confirm: IConfirmFactory
        ) {
            this.ruleUId = stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            this.isCreatingNew = this.isNewItem(this.ruleUId);
            this.attributes = this.retirementEligibilitySvc.participantAttributes;
            this.attributesText = this.convertAttributeToText(this.attributes);
            let grantTypePromise = this.retirementEligibilitySvc.getGrantTypes();
            grantTypePromise.then(result => {
                this.grantTypes = result.data;
            });

            if (!this.isNewItem(this.ruleUId)) {
                this.loadData(this.ruleUId);
            }
            this.setScopeWatchers();
            this.actionList = [
                {
                    displayName: "Save",
                    action: this.saveChanges,
                    safeForReadOnly: false
                },
                {
                    displayName: "Save & Exit",
                    action: this.saveChangesAndExit,
                    safeForReadOnly: false
                },
                {
                    displayName: "Exit Without Saving",
                    action: this.exitWithoutSaving
                },
                {
                    displayName: "Delete",
                    action: this.deleteRule,
                    safeForReadOnly: false
                }

            ];

            ///Removing the Delete action button from create flow.
            if (this.isCreatingNew) {
                this.actionList = this.actionList.filter(f => f.displayName !== "Delete");
            }
        }

        private setScopeWatchers() {
            this.currentScope.$watch('ruleDetailForm.$valid', value => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.ruleDetailForm = value;
                }
            });
            this.currentScope.$on("manualValidation", () => {
                this.validationService.setFormDirty(this.currentScope.ruleDetailForm);
            });

        }

        public toggleAll() {
            if (this.toggleAllText == "Collapse All") {
                this.qualificationSection.open = false;
                this.derivationSection.open = false;
                this.toggleAllText = "Expand All";
            } else {
                this.qualificationSection.open = true;
                this.derivationSection.open = true;
                this.toggleAllText = "Collapse All";
            }
        }

        private participantAttribute() {
            let modalInstance = this.$uibModal.open({
                templateUrl: "/EM/Areas/Settings/Angular/Utilities/RetirementEligibility/settings.util.retirementeligibility.tmpl.participantAttribute.html",
                controller: "settingsUtilParticpantAttributeController",
                controllerAs: 'ctrl',
                size: 'lg',
            });
            modalInstance.result.then(result => {
                if (result.updatedSuccessful) {
                    this.attributes = result.attributes;
                    this.attributesText = this.convertAttributeToText(this.attributes);
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                }
            });
        }
        private loadData(ruleUId) {
            this.utilitiesMainService.isInitialized.intialized = false;
            let getRetirementEligibilityPromise = this.retirementEligibilitySvc.getRuleDetails(ruleUId);

            getRetirementEligibilityPromise.then(result => {
                this.rule = result.data;
                this.selectedAgeRangeType = this.getYearMonthDays(this.rule.ageRangeType)[0];;
                this.selectedYearsOfServiceType = this.getYearMonthDays(this.rule.yearsOfServiceType)[0];
                this.selectedGrantHoldingPeriodType = this.getYearMonthDays(this.rule.grantHoldingPeriodType)[0];
                this.selectedAgeRangeTypeDerivation = this.getYearMonthDays(this.rule.ageRangeTypeDerivation)[0];;
                this.selectedYearsOfServiceTypeDerivation = this.getYearMonthDays(this.rule.yearsOfServiceTypeDerivation)[0];
                this.selectedGrantHoldingPeriodTypeDerivation = this.getYearMonthDays(this.rule.grantHoldingPeriodTypeDerivation)[0];
                this.applyToFR = this.rule.applyToFRRE;
                this.applyToTaxFica = this.rule.applyToTaxFicaRE;
                this.selctedGrantTypes = this.rule.companyRuleGrantTypeMappings;

            });
            getRetirementEligibilityPromise.finally(() => {
                this.utilitiesMainService.isInitialized.intialized = true;
            });
        }
        saveChanges = () => {
            this.persistRule(false);
        }

        saveChangesAndExit = () => {
            this.persistRule(true);
        }
        private isValid = () => {
            return this.validationContext.ruleDetailForm
        };
        private persistRule(exitAfterSaving) {
            let isValid = this.isValid();
            const alert = {} as IAlert;
            if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.ruleDetailForm.$setPristine();
                let savePromise;
                this.rule.companyRuleGrantTypeMappings = this.selctedGrantTypes;
                this.rule.ageRangeType = this.selectedAgeRangeType.key;
                this.rule.yearsOfServiceType = this.selectedYearsOfServiceType.key;
                this.rule.grantHoldingPeriodType = this.selectedGrantHoldingPeriodType.key;
                this.rule.ageRangeTypeDerivation = this.selectedAgeRangeTypeDerivation.key;
                this.rule.yearsOfServiceTypeDerivation = this.selectedYearsOfServiceTypeDerivation.key;
                this.rule.grantHoldingPeriodTypeDerivation = this.selectedGrantHoldingPeriodTypeDerivation.key;
                this.rule.applyToFRRE = this.applyToFR;
                this.rule.applyToTaxFicaRE = this.applyToTaxFica;
                if (this.isCreatingNew) {
                    savePromise = this.retirementEligibilitySvc.createRule(this.rule);
                } else {
                    savePromise = this.retirementEligibilitySvc.updateRule(this.rule);
                }
                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (this.isCreatingNew) {
                            this.ruleUId = result.createdIds[0];
                        }
                        this.loadData(this.ruleUId);
                    }
                });
                savePromise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(() => {
                    this.utilitiesMainService.isInitialized.intialized = true;
                    if (exitAfterSaving) {
                        this.$state.go("RetirementEligibility", {}, { reload: true });
                    }
                });
            } else {
                this.uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below."
                this.uiAlertsService.addNewAlert(alert);
                this.$scope.$broadcast("manualValidation", true);
            };
        }

        private delete() {
            const ruleId = this.rule.ruleId;

            this.$confirm({ text: `Delete rule : ${ruleId} ?`, ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                let deletePromise = this.retirementEligibilitySvc.deleteRule(this.ruleUId);
                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success(`RE rule deleted: ${ruleId}`);
                        this.$state.go("RetirementEligibility", {}, { reload: true });
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
            });
        }

        deleteRule = () => {
            this.delete();
        }


        public exitWithoutSaving = () => {
            this.$state.go("RetirementEligibility", {}, { reload: true });
        }

        private isNewItem(id) {
            this.utilitiesMainService.isInitialized.intialized = true;
            return !id;
        }
        private convertAttributeToText(attributes: any): string {
            let result = "";
            attributes.forEach(function (arrayItem) {

                result += arrayItem.category + " - " + arrayItem.values.toString() + '\r\n';
            });
            return result;
        }


    }
    interface IStateParams extends ng.ui.IStateService {
        id: string;
    }
    angular.module("settings.util")
        .controller("settingsUtilRuleDetailController", RuleDetailController);
}