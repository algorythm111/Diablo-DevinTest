(function () {
    angular.module("admin.grants").controller("adminGrantsCancelReplaceModificationController", ctrlFn);

    ctrlFn.$inject = ["grantService", "$scope", "validationService", "modalAlertService", "$uibModalInstance", "uiAlertsService", "$timeout", "$confirm"];

    function ctrlFn(grantService: GrantService, $scope, validationService, modalAlertService, $uibModalInstance, uiAlertsService, $timeout, $confirm) {

        modalAlertService.clearAlerts();

        const vm = this;
        vm.aNewGrantCreated = false;
        vm.grantSvc = grantService;
        vm.loadingMarketPrice = false;
        vm.valSvc = validationService;
        vm.alertsService = modalAlertService;
        vm.validationContext = {};
        vm.newGrant = createDefaultGrant();
        vm.validationContext.createReplaceForm = true;
        vm.employeeAwardAccountingMethods = ["Fixed", "Variable"];



        vm.useMulticurrencyLayout = () => {
            // Per requirements, the multicurrency layout is applicable for ISO/NQSO/PNQ, 
            // that is StockOptions excluding SSAR and CSAR.
            return ["ISO", "NQSO", "PNQ"].indexOf(vm.newGrant.awardType) >= 0
                && vm.newGrant.stockExchangeCurrency // security currency
                && vm.grantSvc.isMultiCurrencyEnabled;
        }

        if (vm.useMulticurrencyLayout) {
            vm.grantPriceInput = {} as admin.grants.CurrencyInput;
            vm.grantPriceInput.currency = vm.grantSvc.$localStorage.userProfileLocal.companyCurrencySettings.currencies[0].isoSymbol;
            vm.newGrant.grantPriceInput = vm.grantPriceInput; 
            vm.newGrant.stockExchangeCurrency = vm.grantSvc.grant.stockExchangeCurrency;
        }

        vm.isPIULast = false;

        // IRC 422 validation flag for new ISO
        vm.isIRC422Validated = false;

        vm.validationContext.isValid = function () {
            return vm.validationContext.createReplaceForm;
        }

        vm.grantTypeUpdate = () => {
            if (vm.newGrant.awardType === 'PIU') {
                vm.grantSvc.awardOptions.crmPlans = vm.grantSvc.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                vm.isPIULast = true;
            }
            else if (vm.isPIULast) {
                vm.grantSvc.awardOptions.crmPlans = vm.grantSvc.awardOptions.basePlans;
                vm.isPIULast = false;
            }
            vm.newGrant.newGrantUseBankingModel = null;
            vm.newGrant.employeeAwardAccountingMethod = "Fixed";
            vm.updateGrantPrice();
        }

        vm.getPrice = () => {
            const planField = $scope.createReplaceForm.plan;
            const grantDateField = $scope.createReplaceForm.grantDate;
            if (planField.$valid && grantDateField.$valid) {

                vm.loadingMarketPrice = true;
                const marketPricePromise = grantService
                    .getMarketPrice(vm.newGrant.grantDate, vm.newGrant.planId, vm.newGrant.awardType);
                marketPricePromise.then(function (result) {
                    if (vm.newGrant.awardType === "PIU") {
                        vm.newGrant.marketPriceAtAward = result.value;
                    } else {
                        vm.newGrant.grantPrice = result.value;
                    }
                });
                marketPricePromise.finally(function () {
                    vm.loadingMarketPrice = false;
                    vm.calculateExchangeRate();
                });
            } else {
                validationService.setFieldDirty(planField);
                validationService.setFieldDirty(grantDateField);
            }
        }

        vm.persistAward = (shouldExitAfterSave) => {
            vm.alertsService.clearAlerts();
            let alert: IAlert;

            const isValid = vm.validationContext.isValid();
            if (isValid) {
                if (vm.grantSvc.grant.shareBalance == 0) {
                    alert = {
                        type: "danger",
                        message: "Shares outstanding must be more than 0."
                    }
                    vm.alertsService.addNewAlert(alert);
                    return;
                }
                if (vm.newGrant.awardType === "PIU" && !vm.enablePiu) {
                    alert = {
                        type: "danger",
                        message: "The selected plan prohibits PIUs. In order to select PIU as the grant type, select a plan that allows PIUs."
                    }
                    vm.alertsService.addNewAlert(alert);
                    return;
                }
                else if (vm.newGrant.awardType === "PIU" && !vm.piuPlanDistributionMethod) {
                    alert = {
                        type: "danger",
                        message: "PIU Settings must be completed for the selected Stock Incentive Plan (Plan Settings) before a PIU grant can be issued from the plan"
                    }
                    vm.alertsService.addNewAlert(alert);
                    return;
                }
                alert = {
                    type: "info",
                    message: "Saving changes..."
                }
                vm.alertsService.addNewAlert(alert);
                if (vm.newGrant.useOriginalVestingSchedule) {
                    vm.newGrant.vestingTemplateId = vm.grantSvc.grant.vestingTemplateId;
                }
                vm.newGrant.equityHolder = vm.grantSvc.grant.equityHolder;
                if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(vm.grantSvc.grant.awardType) >= 0) {
                    vm.newGrant.grantTypeModified = "O";
                } else {
                    vm.newGrant.grantTypeModified = "R";
                }

                if (vm.newGrant.awardType !== "PIU") {
                    vm.newGrant.marketPriceAtAward = vm.newGrant.grantPrice;
                }

                if (vm.newGrant.awardType === "PIU" && !vm.newGrant.grantPrice) {
                    vm.newGrant.grantPrice = 0;
                }

                vm.newGrant.id = vm.grantSvc.grant.id;
                vm.newGrant.grantPriceInput = vm.grantPriceInput;
                vm.grantsList = [vm.newGrant];

                let promise;
                if (vm.newGrant.awardType !== "ISO" || vm.isIRC422Validated) {
                    // if award type is not ISO or it was ISO but has been validated once, we do the normal cancel/replace.
                    // set isValidateOnly false, isCancelReplace true, alsoValidateIRC422 false
                    promise = createMethodCaller(vm.newGrant.awardType, vm.grantsList, false, true, false);
                    promise.then(function () {
                        vm.alertsService.clearAlerts();
                        vm.aNewGrantCreated = true;
                        if (shouldExitAfterSave) {
                            uiAlertsService.createSavedAlert();
                            $uibModalInstance.close(vm.aNewGrantCreated);
                        }

                        vm.alertsService.createSavedAlert();
                    });
                    promise.catch(function (response) {
                        vm.alertsService.clearAlerts();
                        vm.alertsService.createErrorAlert(response);
                    });

                } else { // award type is ISO
                    // set isValidateOnly true, isCancelReplace true, alsoValidateIRC422 true
                    promise = createMethodCaller(vm.newGrant.awardType, vm.grantsList, true, true, true);
                    promise.then(function () {

                        // if it is successful, auto create the ISO
                        // set isValidateOnly false, isCancelReplace true, alsoValidateIRC422 true
                        const isoCreatePromise =
                            createMethodCaller(vm.newGrant.awardType, vm.grantsList, false, true, false);

                        isoCreatePromise.then(function () {
                            vm.alertsService.clearAlerts();
                            vm.aNewGrantCreated = true;
                            if (shouldExitAfterSave) {
                                uiAlertsService.createSavedAlert();
                                $uibModalInstance.close(vm.aNewGrantCreated);
                            }

                            vm.alertsService.createSavedAlert();
                        });
                        isoCreatePromise.catch(function (err) {
                            vm.alertsService.clearAlerts();
                            vm.alertsService.createErrorAlert(err);
                        });
                    });
                    promise.catch(function (err) {

                        // if it fails, we need to know if the error is related to IRC 422. If so, set vm.isIRC422Validated to true
                        // for the other errors, just throw the error message as normal
                        if (err.data && err.data.errors) {
                            const errorMessage = err.data.errors[0];
                            if (errorMessage.indexOf("422(d)") > -1) {
                                vm.isIRC422Validated = true;
                                alert.type = "warning";
                                alert.message = errorMessage + " To continue, press SAVE or SAVE AND EXIT.";
                            } else {
                                alert.type = "danger";
                                alert.message = errorMessage;
                            }
                            vm.alertsService.clearAlerts();
                            vm.alertsService.addNewAlert(alert);
                        } else {

                            // other errors such as 500, 400, etc.
                            vm.alertsService.clearAlerts();
                            vm.alertsService.createErrorAlert(err);
                        }
                    });
                }


            } else {
                alert = {
                    type: "danger",
                    message: "There are missing fields required for save. See fields indicated below."
                }
                vm.alertsService.addNewAlert(alert);

                $scope.$broadcast("manualValidation", true);
            }
        }


        vm.changeGrantPriceInputCurrency = (isoSymbol: string) => {
            vm.grantPriceInput.currency = isoSymbol;
            vm.updateGrantPrice();
        }

        vm.calculateGrantPrice = () => {
            if (!vm.useMulticurrencyLayout) return;
            vm.newGrant.grantPrice = +(vm.grantPriceInput.value * vm.grantPriceInput.exchangeRate).toPrecision(16);
        }

        vm.calculateExchangeRate = () => {
            if (!vm.useMulticurrencyLayout) return;
            vm.grantPriceInput.exchangeRate = +(vm.newGrant.grantPrice / vm.grantPriceInput.value).toPrecision(16);
        }

        vm.updateGrantPrice = () => {
            vm.grantSvc.changeGrantPriceInput(vm.newGrant)
                .then(() => {
                    vm.calculateGrantPrice();
                });
        }


        vm.processModifiedAward = (shouldExitAfterSave) => {
            if (vm.newGrant.awardType === "PIU" && vm.newGrant.marketPriceAtAward === 0) {
                $confirm({ text: "If the market price = 0 at grant, then the expense reports could be incorrect. A Fair Value Override setting should be used.", title: "Warning" }, { size: "sm" }).then(function () {
                    vm.persistAward(shouldExitAfterSave);
                });
            }
            else {
                vm.persistAward(shouldExitAfterSave);
            }
        }

        vm.loadDefaultGrantAction = () => {
            let index = vm.grantSvc.awardOptions.grantTypes.findIndex(item => item === 'PIU');
            if (vm.newGrant.planId && vm.grantSvc.awardOptions.basePlans.filter(plan => plan.id == vm.newGrant.planId).at(0).enablePiu == 'N') {
                if (index >= 0)
                    vm.grantSvc.awardOptions.grantTypes.splice(index, 1);
            }
            else {
                if (index < 0)
                    vm.grantSvc.awardOptions.grantTypes.push('PIU');
            }
            if (vm.newGrant.planId !== 0) {
                vm.isIRC422Validated = false;
                const planPromise = vm.grantSvc.getPlan(vm.newGrant.planId);
                planPromise.then(function (result) {
                    const plan = result;


                    if (plan && vm.grantSvc.isMultiCurrencyEnabled) {
                        vm.newGrant.stockExchangeCurrency = plan.security?.stockExchangeCurrency;

                        if (vm.useMulticurrencyLayout) {
                            vm.newGrant.grantPriceInput.currency = plan.planCurrency
                                || vm.grantSvc.$localStorage.userProfileLocal.companyCurrencySettings.currencies[0].isoSymbol;
                            vm.updateGrantPrice();
                        }
                    }

                    vm.newGrant.grantActionSetup = plan.defaultGrantActionSetup;
                    vm.newGrant.planSharePrecision = plan.sharePrecision;
                    if (Number.isInteger(plan.sharePrecision)) {
                        vm.newGrant.planShareMin = Math.pow(10, plan.sharePrecision * -1);
                        vm.newGrant.planShareStep = vm.newGrant.planShareMin;
                    }
                    if (plan && plan.piuVestingType) {
                        vm.newGrant.piuVestingType = plan.piuVestingType;
                    }
                    if (plan && plan.enablePiu) {
                        vm.newGrant.enablePiu = plan.enablePiu;
                        vm.enablePiu = plan.enablePiu;
                    } else {
                        vm.newGrant.enablePiu = null;
                        vm.enablePiu = null;
                    }
                    if (plan && plan.piuDistributionMethod) {
                        vm.newGrant.piuDistributionMethod = plan.piuDistributionMethod;
                        vm.piuPlanDistributionMethod = plan.piuDistributionMethod;
                    } else {
                        vm.newGrant.piuDistributionMethod = null;
                        vm.piuPlanDistributionMethod = null;
                    }
                    if (plan && plan.piuReq100PctVesting) {
                        vm.newGrant.piuReq100PctVesting = plan.piuReq100PctVesting;
                    } else {
                        vm.newGrant.piuReq100PctVesting = false;
                    }
                    if (plan && vm.newGrant.awardType == "PIU") {
                        if (plan.piuDistributionMethod === "Cash" && plan.piuCashDistAccountingMethod) {
                            vm.newGrant.employeeAwardAccountingMethod = plan.piuCashDistAccountingMethod;
                        } else if (plan.piuDistributionMethod === "Stock" && plan.piuStockDistAccountingMethod) {
                            vm.newGrant.employeeAwardAccountingMethod = plan.piuStockDistAccountingMethod;
                        }
                    } else {
                        vm.newGrant.employeeAwardAccountingMethod = "Fixed";
                    }
                });
            }
        }

        vm.save = () => {
            vm.processModifiedAward(false);
        }

        vm.saveAndExit = () => {
            vm.processModifiedAward(true);
        }

        vm.exit = () => {
            $uibModalInstance.close(vm.aNewGrantCreated);
        }

        vm.updateVestingStartDate = () => {
            if (vm.newGrant.useOriginalVestingSchedule) {
                vm.newGrant.vestingStartDate = new Date(vm.grantSvc.grant.vestingStartDate);
                vm.newGrant.vestingTemplateId = null;
            } else {
                vm.newGrant.vestingStartDate = null;
            }
        }

        vm.newGrantDateChanged = () => {
            $timeout(function () {
                let sharesOutstandingPromise: any;
                vm.newGrant.accountingCreateDate = vm.newGrant.grantDate;
                if (vm.newGrant.grantDate) {
                    if (vm.grantSvc.isOptionGrant(vm.grantSvc.grant.awardType)) {
                        sharesOutstandingPromise = vm.grantSvc.getOptionsSharesOutstanding(vm.grantSvc.grantId, vm.newGrant.grantDate);
                        sharesOutstandingPromise.then(function (result) {
                            vm.grantSvc.grant.shareBalance = result.value;
                        });
                    } else {
                        sharesOutstandingPromise = vm.grantSvc.getAwardSharesOutstanding(vm.grantSvc.grantId, vm.newGrant.grantDate);
                        sharesOutstandingPromise.then(function (result) {
                            vm.grantSvc.grant.shareBalance = result.value;
                        });
                    }
                }
                vm.updateGrantPrice();
            }, 0);
        }

        // validation
        $scope.$watch('createReplaceForm.$valid', (value) => {
            if (angular.isDefined(value)) {
                vm.validationContext.createReplaceForm = value;
            }
        });

        $scope.$on("manualValidation", () => {
            vm.valSvc.setFormDirty($scope.createReplaceForm);
        });

        function createMethodCaller(grantType, newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422) {

            if (grantType === "ISO") return grantService.createISO(newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422);
            if (grantType === 'NQSO') return grantService.createNQSO(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'SSAR') return grantService.createSSAR(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'CSAR') return grantService.createCSAR(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'RSU') return grantService.createRSU(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'RSA') return grantService.createRSA(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'RSP') return grantService.createRSP(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'CRSU') return grantService.createCRSU(newGrants, isValidateOnly, isCancelReplace);

            if (grantType === 'CPSU') {
                if (!vm.newGrant.newGrantUseBankingModel) {
                    vm.newGrant.performanceAwardType = "Multiplier";
                    vm.newGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    return grantService.createCPSUM(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    vm.newGrant.performanceAwardType = "Banking";
                    return grantService.createCPSUB(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            if (grantType === 'PSS') {
                if (!vm.newGrant.newGrantUseBankingModel) {
                    vm.newGrant.performanceAwardType = "Multiplier";
                    vm.newGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    return grantService.createPSSM(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    vm.newGrant.performanceAwardType = "Banking";
                    return grantService.createPSSB(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            if (grantType === 'PSU') {
                if (!vm.newGrant.newGrantUseBankingModel) {
                    vm.newGrant.performanceAwardType = "Multiplier";
                    vm.newGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    return grantService.createPSUM(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    vm.newGrant.performanceAwardType = "Banking";
                    return grantService.createPSUB(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            if (grantType === 'PNQ') {
                vm.newGrant.performanceAwardType = "Banking";
                return grantService.createPNQ(newGrants, isValidateOnly, isCancelReplace);
            }

            if (grantType === 'PIU') {
                if (vm.newGrant.piuVestingType === "Performance Based") {
                    if (!vm.newGrant.newGrantUseBankingModel) {
                        vm.newGrant.performanceAwardType = "Multiplier";
                        vm.newGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    } else {
                        vm.newGrant.performanceAwardType = "Banking";
                    }
                    return grantService.createPPIU(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    return grantService.createPIU(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            return "";
        }


        function createDefaultGrant() {
            const grant: any = {};
            grant.accountingCreateDate = null;
            grant.awardComment = '';
            grant.awardLabels = [];
            grant.awardNumber = '';
            grant.awardProcessingDefaults = [];
            grant.awardStatus = "Pending";
            grant.awardSuspensionType = "None";
            grant.awardType = null;
            grant.cancelledShares = 0;
            grant.deferCertificateUntilPurchase = false;
            grant.dividendEquivalentType = '';
            //grant.companyId = x; // do we need this?
            grant.employeeAwardAccountingMethod = "Fixed";
            grant.equityHolder = {};
            grant.exerciseRequiresApproval = false;
            grant.exercisableSharesVested = 0;
            grant.expenseOverrides = [];
            grant.expenseStartType = "Grant Date";
            grant.fairValueOverrides = [];
            grant.filingDate83b = null;
            grant.fmVatGrant = 0;
            grant.forfeitureRateOverrides = [];
            grant.grantActionSetup = "None";
            grant.grantActionStatus = "None";
            grant.grantDate = null;
            grant.grantPackageCode = "";
            grant.grantPrice = 0;
            grant.grantStatus = "Pending";
            grant.id = 0;
            grant.grantIdModified = 0;
            grant.incrementalShares = 0;
            grant.linkedGAAPModifiedCancelledOptions = [];
            grant.linkedCancelledGrant = "";
            grant.linkedRegrant = "";
            grant.marketPrice = 0;
            grant.marketPriceAtAward = 0;
            grant.minimumPerformanceFactor = 0;
            grant.maximumPerformanceFactor = 150;
            grant.opted83bElection = false;
            grant.optionExpirationDate = null;
            grant.performanceMetricSegments = [];
            grant.performanceSchedule = null;
            grant.performanceTreatmentType = "";
            grant.planId = ""; // this needs to set empty to trigger select validation
            grant.planProvisionOverride = {
                allowEarlyExercise: false,
                requireExerciseApproval: false,
                terminationOverrides: []
            };
            grant.planSharePrecision = 0;
            grant.planShareMin = 1;
            grant.planShareStep = 1;
            grant.purchasePrice = 0;
            grant.releaseAtTermination = false;
            grant.releaseDateAfterDeferral = null;
            grant.retirementEligibilityDate = null;
            grant.servicePeriodOverrides = [];
            grant.shareBalance = 0;
            grant.sharesCancelled = 0;
            grant.sharesGranted = 0;
            grant.sharesCancelledDueToPerformance = 0;
            grant.sharesScheduledToVest = 0;
            grant.sharesWithheldForTaxes = 0;
            grant.specialInstructions = "None";
            grant.supportsEarlyExercise = false;
            grant.suspenseEffectiveDate = null;
            grant.suspenseReleaseDate = null;
            grant.systemEntryDate = new Date();
            grant.targetSharesGranted = 0;
            grant.treatmentOfUnvestedSharesOnTerm = {};
            grant.vestingScheduleId = 0;
            grant.vestingStartDate = null;
            grant.vestingTemplateId = ""; // this needs to set empty to trigger select validation
            grant.performanceAwardType = ""; // for new grant
            grant.validationMessage = "";
            grant.piuVestingType = "";
            grant.piuReq100PctVesting = false;
            grant.piuDistributionMethod = "";
            return grant;
        }

    }
})(); 