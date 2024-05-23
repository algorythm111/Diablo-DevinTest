namespace settings.utilities {
    class RuleDetailController {
        grantTypes: ICompanyRuleGrantTypeMappings;
        yearMonthDays: IType[] = this.getYearMonthDays("");
        grantDateTypes: IType[] = [{ key: "B", value: "BEFORE", placeholder: "" }, { key: "A", value: "AFTER", placeholder: "" }];
        rule: IRule;
        applyToFR: boolean = true;
        applyToTaxation: boolean = true;
        selectedAgeRangeType: IType = this.getYearMonthDays("Y")[0];
        selectedGrantHoldingPeriodType: IType = this.getYearMonthDays("Y")[0];
        selectedServicePeriodType: IType = this.getYearMonthDays("Y")[0];
        selectedAgeRangeTypeDerivation: IType = this.getYearMonthDays("Y")[0];
        selectedGrantHoldingPeriodTypeDerivation: IType = this.getYearMonthDays("Y")[0];
        selectedServicePeriodTypeDerivation: IType = this.getYearMonthDays("Y")[0];
        selectedGrantTypes: ICompanyRuleGrantTypeMappings[];
        ruleUId: string;
        isCreatingNew: boolean;
        attributes: IParticipantAttributes[];
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]>;
        selectedGrantDateType: IType = this.grantDateTypes[0];
        grantDate: Date;
        getYearMonthDays(key): IType[] {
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
            this.retirementEligibilitySvc.isCreatingNew = this.isCreatingNew;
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
                this.attributes = [];
                this.retirementEligibilitySvc.participantAttributes = [];
                this.retirementEligibilitySvc.participantAttributesCopy = [];
                this.retirementEligibilitySvc.attributesText = this.retirementEligibilitySvc.formattAttributeToText(this.attributes);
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
       
        private participantAttribute(data) {
            this.retirementEligibilitySvc.setParticipantAttrPopUpMode(data);
            let modalInstance = this.$uibModal.open({
                templateUrl: "/EM/Areas/Settings/Angular/Utilities/RetirementEligibility/settings.util.retirementeligibility.tmpl.participantAttribute.html",
                controller: "settingsUtilParticpantAttributeController",
                controllerAs: 'ctrl',
                size: 'lg',
            });
            modalInstance.result.then(result => {
                if (result.updatedSuccessful) {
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
                this.selectedServicePeriodType = this.getYearMonthDays(this.rule.yearsOfServiceType)[0];
                this.selectedGrantHoldingPeriodType = this.getYearMonthDays(this.rule.grantHoldingPeriodType)[0];
                this.selectedAgeRangeTypeDerivation = this.getYearMonthDays(this.rule.ageRangeTypeDerivation)[0];;
                this.selectedServicePeriodTypeDerivation = this.getYearMonthDays(this.rule.yearsOfServiceTypeDerivation)[0];
                this.selectedGrantHoldingPeriodTypeDerivation = this.getYearMonthDays(this.rule.grantHoldingPeriodTypeDerivation)[0];
                this.applyToFR = this.rule.applyToFRRE;
                this.applyToTaxation = this.rule.applyToTaxationRE;
                this.selectedGrantTypes = this.rule.companyRuleGrantTypeMappings;
                this.attributes = this.rule.participantAttributes;

                if (this.attributes?.length === 0) {
                    this.retirementEligibilitySvc.attributesText = this.retirementEligibilitySvc.formattAttributeToText(this.attributes);
                    this.retirementEligibilitySvc.participantAttributes = this.attributes;
                    this.retirementEligibilitySvc.participantAttributesCopy = JSON.parse(JSON.stringify(this.attributes));
                    this.utilitiesMainService.isInitialized.intialized = true;
                } else {
                    let categoryNamesPromise = this.retirementEligibilitySvc.getCategoryNames();

                    categoryNamesPromise.then(result => {
                        this.retirementEligibilitySvc.categories = result.data;
                        let apiresponse = 0;
                        this.attributes?.forEach(
                            (each) => {
                                each.categoryDetails = this.retirementEligibilitySvc.categories?.filter(r =>
                                    !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                                );
                                let paDropdownValues = this.retirementEligibilitySvc.getSelectedCategoryValues(each.participantAttributeId);
                                paDropdownValues.then(result1 => {
                                    apiresponse++;
                                    let allDropdownValuesFromAPI = [];
                                    let unavailableSelectedValues = [];
                                    let selectedValuesfromAPI = [];
                                    result1.forEach(eachVal => {
                                        allDropdownValuesFromAPI.push({
                                            participantAttributeValue: eachVal.participantAttributeValue,
                                            disabled: false
                                        })
                                    });
                                    let unavailableValues = each.participantAttributeValues.filter(selectedValue =>
                                        !allDropdownValuesFromAPI.some(val =>
                                            val.participantAttributeValue === selectedValue));
                                    unavailableValues.forEach(eachDelVal => {
                                        unavailableSelectedValues.push({
                                            participantAttributeValue: eachDelVal,
                                            disabled: true
                                        })
                                    });
                                    each.participantAttributeDropdownValues = [...allDropdownValuesFromAPI, ...unavailableSelectedValues];

                                    each.participantAttributeValues.filter(selectedValue => {
                                        let valueAvailable = allDropdownValuesFromAPI.find(val => val.participantAttributeValue === selectedValue);
                                        if (valueAvailable) {
                                            selectedValuesfromAPI.push({
                                                participantAttributeValue: valueAvailable.participantAttributeValue,
                                                disabled: false
                                            });
                                        } else {
                                            selectedValuesfromAPI.push({
                                                participantAttributeValue: selectedValue,
                                                disabled: true
                                            });
                                        }
                                    });
                                    each.participantAttributeValues = selectedValuesfromAPI;
                                }).catch((err) => {
                                    apiresponse++;
                                    console.log(err);
                                });
                                paDropdownValues.finally(() => {
                                    if (apiresponse === this.attributes.length) {
                                        this.retirementEligibilitySvc.attributesText = this.retirementEligibilitySvc.formattAttributeToText(this.attributes);
                                        this.retirementEligibilitySvc.participantAttributes = this.attributes;
                                        this.retirementEligibilitySvc.participantAttributesCopy = JSON.parse(JSON.stringify(this.attributes));
                                        this.utilitiesMainService.isInitialized.intialized = true;
                                    }
                                });
                            });

                    }).catch((err) => {
                        this.utilitiesMainService.isInitialized.intialized = true;
                        console.log(err);
                    });
                }
                if (this.rule.grantDateSelectionType)
                    this.selectedGrantDateType = this.grantDateTypes.filter(i => i.key === this.rule.grantDateSelectionType)[0];
                if (this.rule.grantDate)
                    this.grantDate = new Date(this.rule.grantDate); 
            });
        }

        validateDisabled = (fromVal) => {
            let result = !(fromVal != null && fromVal >= 0);
            return result;
        }

        validateRequiredTo = (fromVal) => {
            let result = !!(fromVal != null && fromVal >= 0);
            return result;
        }

        validateRequiredFrom = () => {
            let rule = this.rule;
            if (rule) {
                if ((rule.ageRangeFrom != null && rule.ageRangeFrom >= 0
                    || rule.grantHoldingPeriodFrom != null && rule.grantHoldingPeriodFrom >= 0
                    || rule.yearsOfServiceFrom != null && rule.yearsOfServiceFrom >= 0)
                ) {
                    return this.validateRequired(rule);
                }
                else
                    return true;
            }
        }

        private validateRequired(rule) {
            if ((rule.ageRangeTo != undefined && rule.ageRangeTo > 0)
                && (rule.ageRangeFrom < 0 || rule.ageRangeFrom == undefined)) {
                return true;
            }

            if ((rule.yearsOfServiceTo != undefined && rule.yearsOfServiceTo > 0)
                && (rule.yearsOfServiceFrom < 0 || rule.yearsOfServiceFrom == undefined)) {
                return true;
            }
            if ((rule.grantHoldingPeriodTo != undefined && rule.grantHoldingPeriodTo > 0)
                && (rule.grantHoldingPeriodFrom < 0 || rule.grantHoldingPeriodFrom == undefined)) {
                return true;
            }
            return false;
        }
        saveChanges = () => {
            this.persistRule(false);
        }

        saveChangesAndExit = () => {
            this.persistRule(true);
        }
        private isValid = () => {
            //multiselect require case
            if (!this.selectedGrantTypes || this.selectedGrantTypes.length == 0) { this.selectedGrantTypes = []; return false; }
            return this.validationContext.ruleDetailForm
        };
        private limitTo = (event, maxLength) => {
            if (event.target.value.length == maxLength)
                event.preventDefault();
        };
        private persistRule(exitAfterSaving) {
            let isValid = this.isValid();
            const alert = {} as IAlert;
            if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.ruleDetailForm.$setPristine();
                let savePromise = this.savePromise();
                let anyError = false;
                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (this.isCreatingNew) {
                            this.ruleUId = result.createdIds[0];
                            this.rule.ruleUID = this.ruleUId;
                            this.isCreatingNew = false;
                            this.retirementEligibilitySvc.isCreatingNew = this.isCreatingNew;
                        }
                        this.loadData(this.ruleUId);
                    }
                });
                savePromise.catch((err) => {
                    this.utilitiesMainService.isInitialized.intialized = true;
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    anyError = true;
                });
                savePromise.finally(() => {
                    if (exitAfterSaving && !anyError) {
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
        savePromise = () => {
            let savePromise;
            this.rule.companyRuleGrantTypeMappings = this.selectedGrantTypes;
            this.handleFromAndTo();
            this.rule.applyToFRRE = this.applyToFR;
            this.rule.applyToTaxationRE = this.applyToTaxation;
            this.rule.participantAttributes = this.retirementEligibilitySvc.partAttrJSONPayload;
            if (this.grantDate)
                this.rule.grantDateSelectionType = this.selectedGrantDateType.key;
            else {
                this.rule.grantDateSelectionType = null;
                this.selectedGrantDateType = null;
            }
            this.rule.grantDate = this.grantDate;
            if (this.isCreatingNew)
                savePromise = this.retirementEligibilitySvc.createRule(this.rule);
            else
                savePromise = this.retirementEligibilitySvc.updateRule(this.rule);

            return savePromise;
        }

        //Handle From and To
        private handleFromAndTo = () => {
            if (this.rule.ageRangeTo) this.rule.ageRangeType = this.selectedAgeRangeType.key;
            if (this.rule.yearsOfServiceTo) this.rule.yearsOfServiceType = this.selectedServicePeriodType.key;
            if (this.rule.grantHoldingPeriodTo) this.rule.grantHoldingPeriodType = this.selectedGrantHoldingPeriodType.key;
            if (this.rule.ageRangeDerivation) this.rule.ageRangeTypeDerivation = this.selectedAgeRangeTypeDerivation.key;
            if (this.rule.yearsOfServiceDerivation) this.rule.yearsOfServiceTypeDerivation = this.selectedServicePeriodTypeDerivation.key;
            if (this.rule.grantHoldingPeriodDerivation) this.rule.grantHoldingPeriodTypeDerivation = this.selectedGrantHoldingPeriodTypeDerivation.key;
            if (this.rule.ageRangeTo == 0) this.rule.ageRangeTo = null;
            if (this.rule.yearsOfServiceFrom != 0 && this.rule.yearsOfServiceTo == 0) this.rule.yearsOfServiceTo = null;
            if (this.rule.grantHoldingPeriodFrom != 0 && this.rule.grantHoldingPeriodTo == 0) this.rule.grantHoldingPeriodTo = null;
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


    }
    interface IStateParams extends ng.ui.IStateService {
        id: string;
    }
    angular.module("settings.util")
        .controller("settingsUtilRuleDetailController", RuleDetailController);
}