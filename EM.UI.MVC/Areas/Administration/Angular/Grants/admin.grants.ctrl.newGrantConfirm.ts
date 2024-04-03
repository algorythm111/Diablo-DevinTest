(() => {
    class AdminGrantsNewGrantConfirmController {

        public awardLabels = "";
        public isLoading = false;

        static readonly $inject = [
            "$scope",
            "grantService",
            "uiAlertsService",
            "$timeout",
            "$state",
            "$stateParams",
            '$confirm'
        ];

        constructor(
            private readonly $scope,
            private readonly grantService: GrantService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $timeout: ng.ITimeoutService,
            private readonly $state,
            private readonly $stateParams: ng.ui.IStateParamsService,
            private readonly $confirm: IConfirmFactory,
        ) {
            this.uiAlertsService.clearAlerts();
            if (!this.$stateParams.grantType) {
                this.$state.go("Grantees");
            }

            this.grantService.selectedPlan = this.$stateParams.selectedPlan;
            this.grantService.selectedTemplate = this.$stateParams.selectedTemplate;
            this.grantService.grantType = this.$stateParams.grantType;
            this.grantService.newGrants = this.$stateParams.newGrants;
            this.grantService.awardLabels = this.$stateParams.awardLabels;
            this.grantService.planId = this.$stateParams.planId;
            this.grantService.isValidNewGrants = false;
            this.grantService.securityName = "";

            this.createLabelsString();
            this.getSecurityName();

            this.grantService.validateAndCreate = (isValidateOnly, isCancelReplace, alsoValidateIRC422) => {
                this.isLoading = true;
                const newGrants = [];
                this.grantService.newGrants.forEach((newGrant) => {
                    if (newGrant.isSelectedToCreate) {
                        newGrants.push(newGrant);
                    }
                });

                //validation
                var activeForm = this.$scope.confirmBodyForm.grantConfirmDetailForm;

                if (activeForm.$invalid) {
                    this.uiAlertsService.addDanger("There are missing fields or fields that should be entered in a correct format before taking an action.");
                    return;
                }

                if (this.grantService.grantType === "PIU" && !isValidateOnly && newGrants.some((newGrant) => {
                    return newGrant.marketPriceAtAward === 0;
                })) {
                    this.$confirm({ text: "If the market price = 0 at grant, then the expense reports could be incorrect. A Fair Value Override setting should be used.", title: "Warning" }, { size: "sm" }).then(() => {
                        this.processValidateOrCreate(isValidateOnly, alsoValidateIRC422, newGrants);
                    }).catch(() => {
                        this.isLoading = false;
                    });
                }
                else {
                    this.processValidateOrCreate(isValidateOnly, alsoValidateIRC422, newGrants);
                }
            }
        }

        private processValidateOrCreate(isValidateOnly, alsoValidateIRC422, newGrants) {
            var promise;
            const alert: IAlert = {} as IAlert;

            this.uiAlertsService.clearAlerts();
            if (isValidateOnly) {
                alert.type = 'info';
                alert.message = 'Validating new grant(s)...';

                this.uiAlertsService.addNewAlert(alert);
                promise = this.createMethodCaller(this.grantService.grantType, newGrants, true, false, alsoValidateIRC422);

            } else {

                this.uiAlertsService.createSavingAlert();
                promise = this.createMethodCaller(this.grantService.grantType, newGrants, false, false, alsoValidateIRC422);
                debugger;
            }

            promise.then((result) => {
                debugger;
                this.uiAlertsService.clearAlerts();
                let ids = result.createdIds;
                this.grantService.newGrants.forEach((newGrant) => {
                    debugger;
                    newGrant.validationMessage = null;
                });

                if (isValidateOnly) {
                    this.grantService.isValidNewGrants = true;
                }

                else {
                    var selectedGranteesNum = newGrants.length;
                    alert.type = 'success';
                    alert.message = selectedGranteesNum + ' grant(s) have been created in Pending Status. ';
                    this.uiAlertsService.addNewAlert(alert);

                    //Set RE for Grants
                    this.setREForGrants(ids, alert);

                    // totango tracking
                    if (useTotango) {
                        totango.track("Add Grant", totangoModules.grant);
                    }

                    window.location.href = './Index';
                }


            });
            promise.catch((err) => {

                this.grantService.isValidNewGrants = false;
                var errResponse = err.data.errors;
                var granteeIds = err.data.createdIds;
                this.uiAlertsService.clearAlerts();

                if (isValidateOnly) {

                    alert.type = 'warning';
                    alert.message = "No grants can be created due to warnings/errors. Please make the correct changes; if making edits on this page, please press validate to enable the 'Create' button.";
                } else {
                    alert.type = 'danger';
                    alert.message =
                        "No grants can be created due to errors. Please correct all errors; if making edits on this page, please press validate to enable the 'Create' button.";
                }
                this.uiAlertsService.addNewAlert(alert);

                var lookupTable = {};
                for (var i = 0, j = granteeIds.length; i < j; i++) {
                    lookupTable[granteeIds[i]] = errResponse[i];
                }
                this.grantService.newGrants.forEach((newGrant) => {
                    newGrant.validationMessage = null;
                    if (newGrant.isSelectedToCreate) {
                        var message = lookupTable[newGrant.equityHolder.id];
                        if (message) {
                            newGrant.validationMessage = message;
                        }
                    }
                });

            });
            promise.finally(() => {
                debugger;
                this.isLoading = false;
            });
        }
        private setREForGrants(ids, parentAlert) {
            const alert: IAlert = {} as IAlert;
            let setREForGrantsPromise = this.grantService.setREForGrants(ids, this.grantService.planId, this.grantService.grantType);
            debugger;
            alert.type = 'info';
            alert.message = 'Applying Retirement eligibilty on ' + ids.length + ' grant(s)... ';
            this.uiAlertsService.addNewAlert(alert);
            setREForGrantsPromise.then((result) => {
                debugger;
                this.uiAlertsService.clearAlerts();
                alert.type = 'success';
                alert.message = 'Retirement eligibilty applied on ' + ids.length + ' grant(s). ';
                this.uiAlertsService.addNewAlert(alert);
                this.uiAlertsService.addNewAlert(parentAlert);
            });
            setREForGrantsPromise.catch((err) => {
                this.uiAlertsService.clearAlerts();
                alert.type = 'warning';
                alert.message = 'Retirement eligibilty is not applied on ' + ids.length + ' grant(s).';
                this.uiAlertsService.addNewAlert(alert);
            });
        }

        private createMethodCaller(grantType, newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422) {

            if (grantType === "ISO") return this.grantService.createISO(newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422);
            if (grantType === 'NQSO') return this.grantService.createNQSO(newGrants, isValidateOnly);
            if (grantType === 'SSAR') return this.grantService.createSSAR(newGrants, isValidateOnly);
            if (grantType === 'CSAR') return this.grantService.createCSAR(newGrants, isValidateOnly);
            if (grantType === 'RSU') return this.grantService.createRSU(newGrants, isValidateOnly);
            if (grantType === 'RSA') return this.grantService.createRSA(newGrants, isValidateOnly);
            if (grantType === 'RSP') return this.grantService.createRSP(newGrants, isValidateOnly);
            if (grantType === 'CRSU') return this.grantService.createCRSU(newGrants, isValidateOnly);

            if (grantType === 'CPSU') {
                if (this.grantService.grant.performanceAwardType === "Multiplier") {
                    return this.grantService.createCPSUM(newGrants, isValidateOnly);
                } else if (this.grantService.grant.performanceAwardType === "Banking") {

                    return this.grantService.createCPSUB(newGrants, isValidateOnly);
                }
            }

            if (grantType === 'PSS') {
                if (this.grantService.grant.performanceAwardType === "Multiplier") {
                    return this.grantService.createPSSM(newGrants, isValidateOnly);
                } else if (this.grantService.grant.performanceAwardType === "Banking") {
                    return this.grantService.createPSSB(newGrants, isValidateOnly);
                }
            }

            if (grantType === 'PSU') {
                if (this.grantService.grant.performanceAwardType === "Multiplier") {
                    return this.grantService.createPSUM(newGrants, isValidateOnly);
                } else if (this.grantService.grant.performanceAwardType === "Banking") {
                    return this.grantService.createPSUB(newGrants, isValidateOnly);
                }
            }

            if (grantType === 'PNQ') {
                newGrants.forEach((newGrant) => {
                    newGrant.performanceAwardType = "Banking";
                });

                return this.grantService.createPNQ(newGrants, isValidateOnly);
            }

            if (grantType === 'PIU') {
                if (this.grantService.grant.piuVestingType === "Time Based") {
                    return this.grantService.createPIU(newGrants, isValidateOnly);
                } else if (this.grantService.grant.piuVestingType === "Performance Based") {
                    return this.grantService.createPPIU(newGrants, isValidateOnly);
                }
            }

            return "";
        }

        private getSecurityName() {
            this.isLoading = true;
            var getPlanPromise = this.grantService.getPlan(this.grantService.planId);
            getPlanPromise.then((result) => {
                this.grantService.securityName = result.security.displaySecurityName;
            });
            getPlanPromise.catch((err) => {

            });
            getPlanPromise.finally(() => {
                // 1st param: isValidateOnly
                // 2nd param: isCancelReplace
                // 3rd param: alsoValidateIRC422, special case for new ISO
                this.grantService.validateAndCreate(true, false, true);
            });
        }

        private createLabelsString() {
            var labelString = "";
            for (var i = 0, j = this.grantService.grant.awardLabels.length; i < j; i++) {
                if (i !== (j - 1)) {
                    labelString += this.grantService.grant.awardLabels[i] + ", ";
                } else {
                    labelString += this.grantService.grant.awardLabels[i];
                }
            }
            this.awardLabels = labelString;
        }

        /** On grant price input currency change */
        public changeGrantPriceInputCurrency(grant: any, isoSymbol: string, index: number) {
            grant.grantPriceInput.currency = isoSymbol;
            this.updateGrantPrice(grant, index);
        }

        /** On grant date change */
        public grantDateChange(grant: any, index: number) {
            this.$timeout(() => {
                if (this.grantService.useMulticurrencyLayout) {
                    this.updateGrantPrice(grant, index);
                }
            }, 0);
        }

        /** On grant price change */
        public updateGrantPrice(grant: any, index: number) {
            this.grantService.changeGrantPriceInput(grant)
                .then(() => this.setNoExchangeRateValidity(true, index))
                .catch((response: ng.IHttpResponse<never>) => {
                    if (response.status === 400) this.setNoExchangeRateValidity(false, index);
                });
        }

        private setNoExchangeRateValidity(isValid: boolean, index: number) {

            if (!this.grantService.useMulticurrencyLayout) return;

            const validationErrorKey = "noExchangeRate";
            var grantDateControl = this.$scope.confirmBodyForm.grantConfirmDetailForm['grantDate-' + index] as ng.INgModelController;
            var exchangeRate = this.$scope.confirmBodyForm.grantConfirmDetailForm['exchangeRate-' + index] as ng.INgModelController;
            grantDateControl.$setDirty();
            exchangeRate.$setDirty();
            grantDateControl.$setValidity(validationErrorKey, isValid);
            exchangeRate.$setValidity(validationErrorKey, isValid);
        }

        public calculateGrantPrice(grant: any, index: any) {
            this.setNoExchangeRateValidity(true, index);
            this.grantService.calculateGrantPrice(grant);
        }

        public calculateExchangeRate(grant: any, index: any) {
            this.setNoExchangeRateValidity(true, index);
            this.grantService.calculateExchangeRate(grant);
        }
    }

    angular.module('admin.grants').controller('adminGrantsNewGrantConfirmController', AdminGrantsNewGrantConfirmController);
})();
