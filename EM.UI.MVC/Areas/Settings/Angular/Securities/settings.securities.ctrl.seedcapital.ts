(function () {
    "use strict";

    seedCapitalController.$inject = ["securitySvc", "validationService", "$scope", "uiAlertsService", "$window"];
    angular.module("settings.securities")
        .controller("settingsSecuritiesSeedCapitalController", seedCapitalController);

    var constants = {
        convertibleDebtSecurityType: "Convertible Debt",
        safeSecurityType: "SAFE"
    };

    /**
     * Controller for add new convertible debt/SAFE security type view
     * (settings.securities.tmpl.seedcapital.html)
     * @constructor
     */
    function seedCapitalController(securitySvc, validationService, $scope, uiAlertsService, $window) {
        var vm = this;
        vm.$scope = $scope;
        vm.securitiesService = securitySvc;
        vm.uiAlertsService = uiAlertsService;
        vm.validationService = validationService;

        // service property defaults
        vm.securitiesService.validationContext.activeForm = "SeedCapital";

        // properties
        vm.previousInterestRateValue = null;
        vm.previousVariableInterestRates = [];

        //#region public functions

        /**
         * Handles the click event for the "Add" button in the newVariableInterestRate form.
         * @returns {boolean} true if the add operation was successful; otherwise, false.
         */
        vm.addNewVariableInterestRate = function () {
            if (vm.securitiesService.validationContext.newVariableInterestRateForm) {
                var newRate = new vm.securitiesService.VariableInterestRate(vm.newVariableInterestRateFrom,
                    vm.newVariableInterestRateTo, vm.newVariableInterestRate,
                    vm.securitiesService.seedCapital.id);

                vm.uiAlertsService.clearAlerts();

                if (!vm.validateNewVariableInterestRate(newRate)) {
                    return false;
                }

                vm.securitiesService.seedCapital.interestRates.push(newRate);
                vm.securitiesService.seedCapital.interestRates.sort(vm.securitiesService.VariableInterestRate.sorter);
                vm.newVariableInterestRate = null;
                vm.newVariableInterestRateFrom = null;
                vm.newVariableInterestRateTo = null;
                vm.$scope.newVariableInterestRateForm.$setPristine();
                return true;
            } else {
                vm.uiAlertsService.clearAlerts();
                vm.securitiesService.validationContext.persistTabErrors = true;
                vm.uiAlertsService.addNewAlert({
                    message: "There are missing or invalid fields required for save.",
                    type: "danger"
                });
                vm.$scope.$broadcast("subManualValidation", true);
                return false;
            }
        };

        vm.addNewInterestRateSchedule = function () {
            var newInterestRateSchedule = {
                startDate: vm.startDate,
                expirationDate: vm.expirationDate,
                interestRate: vm.interestRate,
                securityId: -1
            }
            if (angular.isDefined(vm.securitiesService.seedCapital.id)) {
                newInterestRateSchedule.securityId = vm.securitiesService.seedCapital.id;
            }

            vm.uiAlertsService.clearAlerts();

            if (!vm.validateNewInterestRateSchedule(newInterestRateSchedule)) {
                return false;
            }

            vm.securitiesService.seedCapital.interestRateSchedules.push(newInterestRateSchedule);
            vm.startDate = null;
            vm.expirationDate = null;
            vm.interestRate = null;
            return true;
        };

        /**
         * Gets the current selected security type.
         * @param {boolean} toLowerCase Optional value that can be used to return the results using
         * the .toLowerCase function. Default value is true.
         * @returns {string} The value of the currently selected security type or an empty string if
         * a value isn't selected.
         */
        vm.getCurrentSecurityType = function (toLowerCase) {
            if (typeof toLowerCase !== "boolean") {
                toLowerCase = true;
            }

            try {
                return toLowerCase
                    ? vm.securitiesService.securityDetail.securityType.toLowerCase().trim()
                    : vm.securitiesService.securityDetail.securityType.trim();
            } catch (error) {
                return "";
            }
        }

        /**
         * Removes the specified variable interest rate from the model.
         * @param {VariableInterestRate} rate The variable interest rate object to remove.
         * @returns {boolean} true if the removal caused a change to the model; otherwise false;
         */
        vm.deleteVariableInterestRate = function (rate) {
            var newRates = vm.securitiesService.seedCapital.interestRates.filter(function (r) {
                return !rate.from.isSame(r.from) && !rate.to.isSame(r.to) && rate.rate !== r.rate;
            });

            if (newRates.length === vm.securitiesService.seedCapital.interestRates.length) {
                return false;
            }
            angular.copy(newRates, vm.securitiesService.seedCapital.interestRates);
            return true;
        };

        /**
         * Removes the specified variable interest rate from the model.
         * @param {InterestRateSchedule} rate The interest rate schedule object to remove.
         * @returns {boolean} true if the removal caused a change to the model; otherwise false;
         */
        vm.deleteInterestRateSchedule = function (rate) {
            var deleteInterestRateSchedule = vm.securitiesService.seedCapital.interestRateSchedules.filter(function (r) {
                return rate.startDate !== r.startDate &&
                    rate.expirationDate !== r.sxpirationDate &&
                    rate.interestRate !== r.interestRate;
            });

            if (deleteInterestRateSchedule.length === vm.securitiesService.seedCapital.interestRateSchedules.length) {
                return false;
            }
            angular.copy(deleteInterestRateSchedule, vm.securitiesService.seedCapital.interestRateSchedules);
            return true;
        };

        /**
         * Handles the change event for the "INTEREST RATE VARIES OVER TIME" checkbox.
         */
        vm.onInterestRateVariesOverTimeChange = function () {
            if (vm.securitiesService.seedCapital.interestRateVariesOverTime) {
                vm.previousInterestRateValue = vm.securitiesService.seedCapital.interestRate;
                vm.securitiesService.seedCapital.interestRate = null;
                vm.securitiesService.seedCapital.interestRates = angular.copy(vm.previousVariableInterestRates);
            } else {
                vm.securitiesService.seedCapital.interestRate = vm.previousInterestRateValue;
                vm.previousVariableInterestRates = angular.copy(vm.securitiesService.seedCapital.interestRates);
                vm.securitiesService.seedCapital.interestRates = [];
            }
        };

        /**
         * Handles the change event for the Interest Rate Schedule "Start Date" and "Expiration Date".
         */
        vm.onInterestRateScheduleDateChange = function (index) {

            vm.uiAlertsService.clearAlerts();
            let isFieldValid = true;
            this.$scope.newInterestRateScheduleForm.$valid = isFieldValid;

            let changedStartDateName = "convertibleDebt_InterestRateScheduleStartDate".concat('-', index.toString());
            let changedExpirationDateName = "convertibleDebt_InterestRateScheduleExpirationDate".concat('-', index.toString());
            vm.securitiesService.seedCapital.interestRateSchedules[index].startDate = this.$scope.newInterestRateScheduleForm[changedStartDateName].$$rawModelValue;
            vm.securitiesService.seedCapital.interestRateSchedules[index].expirationDate = this.$scope.newInterestRateScheduleForm[changedExpirationDateName].$$rawModelValue;

            for (let i = 0; i < vm.securitiesService.seedCapital.interestRateSchedules.length; i++) {
                let startDate = vm.securitiesService.seedCapital.interestRateSchedules[i].startDate;
                let expirationDate = vm.securitiesService.seedCapital.interestRateSchedules[i].expirationDate;
                if (!!expirationDate) {
                    if (startDate >= expirationDate) {
                        isFieldValid = false;
                    }

                    let expirationDateName = "convertibleDebt_InterestRateScheduleExpirationDate".concat('-', i.toString());
                    validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm[expirationDateName]);
                    this.$scope.newInterestRateScheduleForm[expirationDateName].$setValidity('min', expirationDate > startDate);
                }
            }
            if (!isFieldValid) {
                vm.uiAlertsService.addNewAlert({
                    message: "The interest rate schedule 'Expiration Date' must come after the 'Start Date'.",
                    type: "danger"
                });
                return isFieldValid;
            }

            if (vm.securitiesService.seedCapital.interestRateSchedules.length > 1) {
                var lastInterestRateSchedules = vm.securitiesService.seedCapital.interestRateSchedules[0];
                for (let i = 1; i < vm.securitiesService.seedCapital.interestRateSchedules.length; i++) {
                    let startDate = vm.securitiesService.seedCapital.interestRateSchedules[i].startDate;
                    if (!!lastInterestRateSchedules.expirationDate) {
                        if (lastInterestRateSchedules.expirationDate >= startDate) {
                            isFieldValid = false;
                        }
                        let startDateDateName = "convertibleDebt_InterestRateScheduleStartDate".concat('-', i.toString());
                        validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm[startDateDateName]);
                        this.$scope.newInterestRateScheduleForm[startDateDateName].$setValidity('min', startDate > lastInterestRateSchedules.expirationDate);
                        lastInterestRateSchedules = vm.securitiesService.seedCapital.interestRateSchedules[i];
                    }
                }
            }
            if (!isFieldValid) {
                vm.uiAlertsService.addNewAlert({
                    message: "The interest rate schedule 'Start Date' must come after the previous 'Expiration Date'.",
                    type: "danger"
                });
                return isFieldValid;
            }

            return isFieldValid;
        }

        /**
         * Handles the change event for the new Interest Rate Schedule data.
         */
        vm.onNewInterestRateScheduleChange = function () {
            var newInterestRateSchedule = {
                startDate: this.$scope.newInterestRateScheduleForm["capital.startDate"].$$rawModelValue,
                expirationDate: this.$scope.newInterestRateScheduleForm["capital.expirationDate"].$$rawModelValue,
                interestRate: this.$scope.newInterestRateScheduleForm["capital.interestRate"].$$rawModelValue,
                securityId: -1
            }
            if (angular.isDefined(vm.securitiesService.seedCapital.id)) {
                newInterestRateSchedule.securityId = vm.securitiesService.seedCapital.id;
            }

            vm.validateNewInterestRateSchedule(newInterestRateSchedule);
        }

        /**
         * Validates the specified new variable interest rate against the current collection
         * of variable interest rates checking for things such as duplicates and overlap.
         * @param {VariableInterestRate} newRate The vairable interest rate object to validate.
         * @returns {boolean} true if the specified variable interest rate is valid; otherwise, false.
         */
        vm.validateNewVariableInterestRate = function (newRate) {
            if (!newRate.isValidPeriod()) {
                vm.uiAlertsService.clearAlerts();
                vm.uiAlertsService.addNewAlert({
                    message: "The variable interest rate period 'from' date must come before the 'to' date.",
                    type: "danger"
                });

                return false;
            }

            if (containsDuplicates(vm.securitiesService.seedCapital.interestRates, newRate)) {
                vm.uiAlertsService.clearAlerts();
                vm.uiAlertsService.addNewAlert({
                    message: "A variable interest rate with the same from/to dates already exists.",
                    type: "danger"
                });

                return false;
            }

            if (containsAnyOverlap(vm.securitiesService.seedCapital.interestRates, newRate)) {
                vm.uiAlertsService.clearAlerts();
                vm.uiAlertsService.addNewAlert({
                    message: "The specified period overlaps an existing variable interest rate period.",
                    type: "danger"
                });

                return false;
            }

            return true;
        };

        /**
         * Validates the specified new variable interest rate against the current collection
         * of variable interest rates checking for things such as duplicates and overlap.
         * @param {InterestRateSchedule} newInterestRateSchedule The vairable interest rate object to validate.
         * @returns {boolean} true if the specified interest rate schedule is valid; otherwise, false.
         */
        vm.validateNewInterestRateSchedule = function (newInterestRateSchedule) {

            vm.uiAlertsService.clearAlerts();
            let isFieldValid = true;
            this.$scope.newInterestRateScheduleForm.$valid = isFieldValid;

            if (vm.securitiesService.seedCapital.interestRateSchedules && vm.securitiesService.seedCapital.interestRateSchedules.length > 0) {
                var interestRateSchedulesLength = vm.securitiesService.seedCapital.interestRateSchedules.length;
                var lastItem = vm.securitiesService.seedCapital.interestRateSchedules[interestRateSchedulesLength - 1];
                if (!lastItem.expirationDate) {
                    isFieldValid = false;
                    this.$scope.newInterestRateScheduleForm.$valid = isFieldValid;
                }

                let expirationDateName = "convertibleDebt_InterestRateScheduleExpirationDate".concat('-', (interestRateSchedulesLength - 1).toString());
                validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm[expirationDateName]);
                this.$scope.newInterestRateScheduleForm[expirationDateName].$setValidity('required', isFieldValid);

                if (!isFieldValid) {
                    vm.uiAlertsService.addNewAlert({
                        message: "The existing interest rate must have an 'Expiration Date' in order to save a new row.",
                        type: "danger"
                    });
                    return isFieldValid;
                }

                if (newInterestRateSchedule.startDate <= lastItem.expirationDate) {
                    isFieldValid = false;
                    this.$scope.newInterestRateScheduleForm.$valid = isFieldValid;
                }

                validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm["capital.startDate"]);
                this.$scope.newInterestRateScheduleForm["capital.startDate"].$setValidity('min', lastItem.expirationDate < newInterestRateSchedule.startDate);

                if (!isFieldValid) {
                    vm.uiAlertsService.addNewAlert({
                        message: "The new interest rate 'Start Date' must come after the existing 'Expiration Date' (" + moment(lastItem.expirationDate).format('MM/DD/YYYY') + ").",
                        type: "danger"
                    });
                    return isFieldValid;
                }
                if (!!newInterestRateSchedule.expirationDate) {
                    if (newInterestRateSchedule.startDate >= newInterestRateSchedule.expirationDate) {
                        isFieldValid = false;
                        this.$scope.newInterestRateScheduleForm.$valid = isFieldValid;
                    }

                    validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm["capital.expirationDate"]);
                    this.$scope.newInterestRateScheduleForm["capital.expirationDate"].$setValidity('min', newInterestRateSchedule.expirationDate > newInterestRateSchedule.startDate);

                    if (!isFieldValid) {
                        vm.uiAlertsService.addNewAlert({
                            message: "The new interest rate 'Expiration Date' must come after the new 'Start Date'(" + moment(newInterestRateSchedule.startDate).format('MM/DD/YYYY') + ").",
                            type: "danger"
                        });
                        return isFieldValid;
                    }
                }
            }

            if (!newInterestRateSchedule.startDate || !newInterestRateSchedule.interestRate) {
                isFieldValid = false;
                this.$scope.newInterestRateScheduleForm.$valid = isFieldValid;
            }

            validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm["capital.startDate"]);
            this.$scope.newInterestRateScheduleForm["capital.startDate"].$setValidity('required', isFieldValid);

            validationService.setFieldDirty(this.$scope.newInterestRateScheduleForm["capital.interestRate"]);
            this.$scope.newInterestRateScheduleForm["capital.interestRate"].$setValidity('required', isFieldValid);

            if (!isFieldValid) {
                vm.uiAlertsService.addNewAlert({
                    message: "The interest rate schedule 'Start Date' and 'Interest Rate %' are required fields.",
                    type: "danger"
                });
                return isFieldValid;
            }

            return isFieldValid;
        };

        //#endregion

        //#region misc. initialization
        // when on seedcapital for a new security not saved yet and you refresh browser
        // we want to go back to the general form with common stock
        var currentSecurityType = vm.getCurrentSecurityType(false);
        if ((currentSecurityType !== constants.convertibleDebtSecurityType &&
            currentSecurityType !== constants.safeSecurityType) &&
            currentSecurityType !== "") {
            $window.location.href = "/em/Settings/Securities/Detail";
        }

        vm.$scope.$watch("seedCapitalForm.$valid", seedCapitalFormValidListener.bind(vm));
        vm.$scope.$watch("newVariableInterestRateForm.$valid", newVariableInterestRateFormValidListener.bind(vm));
        vm.$scope.$watch("newInterestRateScheduleForm.$valid", newInterestRateScheduleFormValidListener.bind(vm));
        vm.$scope.$watch("generalForm.$valid", generalFormListener.bind(vm));
        vm.$scope.$on("manualValidation", manualValidationHandler.bind(vm));
        vm.$scope.$on("subManualValidation", subManualValidationHandler.bind(vm));

        //#endregion
    }

    // #region internal utility functions

    /**
     * Utilitiy function used to determine if the specified collection of variable interest rates
     * already contains the specified new variable interest rate.
     * @param {Array<VariableInterestRate>} rates The collection of variable interest rates to check
     * for duplicates in.
     * @param {VariableInterestRate} newRate The new variable interest rate object used to compare.
     * @returns {boolean} true if the new variable interest rate is a duplicate; otherwise, false.
     */
    function containsDuplicates(rates, newRate) {
        var duplicates = rates.filter(function (rate) {
            return rate.equals(newRate);
        });

        return duplicates.length > 0;
    }

    /**
     * Utility function used to determine if the specified new variable interest rate overlaps any
     * period in the specified collection of variable interest rates.
     * @param {Array<VariableInterestRate>} rates The collection of variable interest rates to check
     * for any overlap in.
     * @param {VariableInterestRate} newRate The new variable interest rate object used to compare.
     * @returns {boolean} true if the new variable interest rate period overlaps any existing variable
     * interest rate period; otherwise, false.
     */
    function containsAnyOverlap(rates, newRate) {
        var overlap = rates.filter(function (rate) {
            return rate.overlaps(newRate);
        });

        return overlap.length > 0;
    }

    /**
     * Listener utility function called when 'newVariableInterestRateForm.$valid' changes.
     * @param {any | boolean} newValue The current value of 'newVariableInterestRateForm.$valid'.
     */
    function newVariableInterestRateFormValidListener(newValue) {
        if (angular.isDefined(newValue)) {
            if (this.securitiesService.validationContext.newVariableInterestRateForm === newValue) {
                return;
            }
            this.securitiesService.validationContext.newVariableInterestRateForm = newValue;
        }
    }

    /**
 * Listener utility function called when 'newInterestRateScheduleForm.$valid' changes.
 * @param {any | boolean} newValue The current value of 'newInterestRateScheduleForm.$valid'.
 */
    function newInterestRateScheduleFormValidListener(newValue) {
        if (angular.isDefined(newValue)) {
            if (this.securitiesService.validationContext.newInterestRateScheduleForm === newValue) {
                return;
            }
            this.securitiesService.validationContext.newInterestRateScheduleForm = newValue;
        }
    }

    /**
     * Listener utility function handles the "manualValidation" scope event.
     * @param {IAngularEvent} event Contains data relevant to the raised event.
     */
    function manualValidationHandler(event) {
        if (typeof event === "undefined" || event === null ||
            typeof event.currentScope === "undefined" || event.currentScope === null) {
            return;
        }

        this.validationService.setFormDirty(event.currentScope.seedCapitalForm);
    }

    /**
     * Listener utility function called when 'seedCapitalForm.$valid' changes.
     * @param {any | boolean} newValue The current value of 'seedCapitalForm.$valid'.
     * @param {any | boolean} oldValue The previous value of 'seedCapitalForm.$valid'.
     * @param {any | IScope} scope The current scope.
     */
    function seedCapitalFormValidListener(newValue, oldValue, scope) {
        if (angular.isDefined(newValue)) {
            if (this.securitiesService.validationContext.seedCapitalForm === newValue) { return; }
            this.securitiesService.validationContext.seedCapitalForm = newValue;

            if (this.securitiesService.validationContext.persistTabErrors) {
                this.validationService.setFormDirty(scope.seedCapitalForm);
            }
        }
    }

    function generalFormListener(newValue, oldValue, scope) {
        if (angular.isDefined(newValue)) {
            if (this.securitiesService.validationContext.generalForm === newValue) { return; }
            this.securitiesService.validationContext.generalForm = newValue;

            if (this.securitiesService.validationContext.persistTabErrors) {
                this.validationService.setFormDirty(scope.generalForm);
            }
        }
    }

    /**
     * Listener utility function called when the 'subManualValidation' event occurrs.
     * @param {IAngularEvent} event Contains data relevant to the raised event.
     */
    function subManualValidationHandler(event) {
        if (typeof event === "undefined" || event === null ||
            typeof event.currentScope === "undefined" || event.currentScope === null) {
            return;
        }

        this.validationService.setFormDirty(event.currentScope.newVariableInterestRateForm);
        this.validationService.setFormDirty(event.currentScope.newInterestRateScheduleForm);
    }

    //#endregion
})();
