(function() {
    "use strict";

    var constants = {
        formName: "conversionDetailsForm",
        validationEventName: "manualValidation"
    };
   
    /**
     * Creates a new instance of the seed capital new conversion controller
     * @constructor
     */
    function NewConversionDetailsController(newConversionService, $scope, $state, $timeout, issuanceDetails, validationService, $localStorage: LocalStorageService) {
        this.$scope = $scope;
        this.service = newConversionService;
        this.service.validator.context.activeForm = constants.formName;
        this.validationService = validationService;
        const userLocalProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;
        this.isEquityHolderNameMasked = false;
        this.maskingRestrictions = userLocalProfile?.maskingRestrictions;
        if (this.maskingRestrictions.includes('f_OWNER NAME') || this.maskingRestrictions.includes('f_FIRST NAME') || this.maskingRestrictions.includes('f_MIDDLE NAME') || this.maskingRestrictions.includes('f_LAST NAME')) {
            this.isEquityHolderNameMasked = true;
        }

        var conversionDateChangeTimeout, vm = this;

        if (vm.service.model.selectedIssuances.length === 0) {
            $state.go("Convert.Issuance", null, { reload: false });
            return;
        }

        //#region public functions

        /**
         * Handles the change event for the conversion date date/time picker element.
         * @param {Object} issuance The selected issuance from the ui-grid.
         */
        vm.onConversionDateChange = function(issuance, index) {
            // ignore changes to conversion date if the issuance is a SAFE security type
            if (issuance.isSafeSecurityType) {
                return;
            }

            if (angular.isDefined(conversionDateChangeTimeout) && conversionDateChangeTimeout !== null) {
                $timeout.cancel(conversionDateChangeTimeout);
            }

            // since the associated model property is in a child/isolated scope, the changed value won't
            // bubble up to the IssuanceDetails object immediately... hence the $timeout call to check
            // validity of property value after a certain number of milliseconds
            conversionDateChangeTimeout = $timeout(function() {
                    var propertyName = "conversionDate-" + index,
                        model = vm.$scope[constants.formName][propertyName];

                    model.$setValidity("min", issuance.conversionDate >= issuance.interestStartDate);
                    model.$setValidity("max", issuance.conversionDate <= issuance.debtMaturityDate);

                    vm.$scope.$broadcast(constants.validationEventName, true);
                }, 20);
        };

        //#endregion

        //#region private functions

        /**
         * Transforms the selected issuance from the ui-grid to an IssuanceDetails model object.
         * @param {any} serviceModel The model property from the new conversion service.
         */
        function createIssuanceDetailsFromSelectedIssuances(serviceModel) {
            // remove any that may have been unselected
            var details = serviceModel.issuanceDetails.filter(function(issuance) {
                var isSelectedOnIssuancesPage = issuanceDetailsExist(issuance, serviceModel.selectedIssuances),
                    isSelectedOnDetailsPage = issuance.isSelected;
                return isSelectedOnIssuancesPage && isSelectedOnDetailsPage;
            });

            // add any that aren't in 
            serviceModel.selectedIssuances.forEach(function(issuance) {
                if (!issuanceDetailsExist(issuance, details)) {
                    issuance.conversionSecurityName = getConversionSecurityName(vm.service.options.conversionSecurities,
                        issuance.conversionSecurityId);
                    issuance.seedCapital = getSeedCapital(vm.service.options.seedCapitalSecurities, issuance.seedCapitalId);
                    details.push(new issuanceDetails(issuance));
                }
            });
            return details;
        }

        function manualValidationHandler(event) {
            if (typeof event === "undefined" || event === null ||
                typeof event.currentScope === "undefined" || event.currentScope === null) {
                return;
            }

            vm.validationService.setFormDirty(event.currentScope[constants.formName]);
        }

        function conversionDetailsFormValidation(newValue, oldValue, scope) {
            if (angular.isDefined(newValue)) {
                if (vm.service.validator.context.conversionDetailsFormIsValid === newValue) {
                    return;
                }

                vm.service.validator.context.conversionDetailsFormIsValid = newValue;

                if (vm.service.validator.context.persistTabErrors) {
                    vm.validationService.setFormDirty(scope[constants.formName]);
                }
            }
        }

        //#endregion

        vm.$scope.$watch(constants.formName + ".$valid", conversionDetailsFormValidation);
        vm.$scope.$on(constants.validationEventName, manualValidationHandler);

        angular.copy(createIssuanceDetailsFromSelectedIssuances(this.service.model), this.service.model.issuanceDetails);

    }

    //#region private utility functions

    function getConversionSecurityName(securities, id) {
        var securityName = "";
        securities.forEach(function(security) {
            if (security.id === id) {
                securityName = security.value;
            }
        });

        return securityName;
    }

    function getSeedCapital(securities, id) {
        var seedCapital = null;

        securities.forEach(function(kvp) {
            if (kvp.value.id === id) {
                seedCapital = kvp.value;
            }
        });

        return seedCapital;
    }

    function issuanceDetailsExist(issuance, details) {
        if (typeof details === "undefined" || details === null) {
            return false;
        }

        var result = details.filter(function(detail) {
            return detail.id === issuance.id;
        });

        return result.length > 0;
    }

    //#endregion

    NewConversionDetailsController.$inject = ["newConversionService", "$scope", "$state", "$timeout", "issuanceDetails", "validationService", "$localStorage"];
    angular.module("admin.transactions.seedcapital")
        .controller("newConversionDetailsController", NewConversionDetailsController);
})();
