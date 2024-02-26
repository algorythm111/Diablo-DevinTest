namespace settings.utilities {
        class RuleDetailController {
            grantTypes: ICompanyRuleGrantTypeMappings;
            yearMonthDays: string[] = ["YEAR", "MONTH", "DAY"];
            rule: IRule;
            ruleYearMonthDay: IRuleYearMonthDay;
            selctedGrantTypes: ICompanyRuleGrantTypeMappings[] = [];
            years = [];
            months = [];
            days = [];
            ruleUId: string;
            isCreatingNew: boolean;
            attributes: IParticipantAttributes[];
            attributesText: string;
            validationContext: any = {
                persistTabErrors: false,
            };
            actionList: Readonly<uic.types.ICallbackAction[]>;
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
                "$state"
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
            ) {
                this.ruleUId = stateParams?.id;
                utilitiesMainService.isInitialized.intialized = false;
                uiAlertsService.clearAlerts();
                this.isCreatingNew = this.isNewItem(this.ruleUId);
                this.attributes = this.retirementEligibilitySvc.participantAttributes;
                this.attributesText = this.convertAttributeToText(this.attributes);
                this.validationContext.persistTabErrors = false;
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
                    }
                ];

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
                });
                getRetirementEligibilityPromise.finally(() => {
                    this.utilitiesMainService.isInitialized.intialized = true;
                });
            }
            saveChanges = () => {
               //  this.persistRule(false);
               // debugger;
                // let isValid = this.validationContext.isValid();
                const alert = {} as IAlert;
                //  if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.ruleDetailForm.$setPristine();

                let savePromise;
                this.rule.companyRuleGrantTypeMappings = this.selctedGrantTypes;
                if (this.isCreatingNew) {
                    savePromise = this.retirementEligibilitySvc.createRule(this.rule);
                } else {
                    savePromise = this.retirementEligibilitySvc.updateRule(this.rule);
                }
                savePromise.then(function (result) {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (this.isNewItem(this.ruleUId)) {
                            this.ruleUId = result.createdIds[0];
                        }
                        this.loadData();
                    }
                });
                savePromise.catch(function (err) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    this.utilitiesMainService.isInitialized.intialized = true;
                });
                //} else {
                //  this.uiAlertsService.clearAlerts();
                //  alert.type = "danger";
                //  alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                //  this.uiAlertsService.addNewAlert(alert);
                //    this.$scope.$broadcast("manualValidation", true);
                // }
            }

            public saveChangesAndExit() {
                this.persistRule(true);
            }
            private isValid() {
                return this.validationContext.ruleDetailForm
            };
            private persistRule(exitAfterSaving) {
                debugger;
                let isValid = this.validationContext.isValid();
                const alert = {} as IAlert;
                if (isValid) {
                    this.utilitiesMainService.isInitialized.intialized = false;
                    this.uiAlertsService.createSavingAlert();
                    this.currentScope.ruleDetailForm.$setPristine();

                    let savePromise;
                    if (this.isNewItem(this.ruleUId)) {
                        savePromise = this.retirementEligibilitySvc.createRule(this.rule);
                    } else {
                        savePromise = this.retirementEligibilitySvc.updateRule(this.rule);
                    }
                    savePromise.then(function (result) {
                        if (result.successful) {
                            this.uiAlertsService.clearAlerts();
                            this.uiAlertsService.createSavedAlert();
                            if (this.isNewItem(this.ruleUId)) {
                                this.ruleUId = result.createdIds[0];
                            }
                            this.loadData();
                        }
                    });
                    savePromise.catch(function (err) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
                    savePromise.finally(function () {
                        this.utilitiesMainService.isInitialized.intialized = true;
                        if (exitAfterSaving) {
                            this.$state.go("RetirementEligibility", {}, { reload: true });
                        }
                    });
                } else {
                    this.uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                    this.uiAlertsService.addNewAlert(alert);
                    this.$scope.$broadcast("manualValidation", true);
                }
            }

            public exitWithoutSaving() {
                this.$state.go("RetirementEligibility", {}, { reload: true });
            }
        public deleteRule() {
            let deletePromise = this.retirementEligibilitySvc.deleteRule(this.ruleId);
            deletePromise.then(function (result) {
                if (result.successful) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                }
            });
            deletePromise.catch(function (err) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            });
            deletePromise.finally(function () {
                this.utilitiesMainService.isInitialized.intialized = true;
                this.loadData();
            });
        }

        public saveChangesAndExit() {
            this.persistRule(true);
        }
        public exitWithoutSaving() {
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