(function () {
    angular.module("settings.securities").controller("settingsSecurityHeaderController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["securitySvc", "$scope", "uiAlertsService", "$localStorage", "$state", "$window", "roleEnum"];
    
    function ctrlFn(securitySvc, $scope, uiAlertsService, $localStorage, $state, $window, roleEnum) {
        var vm = this;

        var accessibleMenus = getAccessibleMenusFromLocalStorage($localStorage),
            securityId = $window.location.pathname.split("/").pop(),
            enableSeedCapitalView = shouldEnableSeedCapitalView(securityId, $localStorage, roleEnum);

        vm.actionList = [
            {
                action: saveSecurity,
                displayName: "Save",
                safeForReadOnly: false
            },
            {
                action: saveSecurityAndExit,
                displayName: "Save & Exit",
                safeForReadOnly: false
            },
            {
                action: exit,
                displayName: "Exit without Saving"
            }
        ];

        vm.currentState = $state;
        vm.disabledBtnClass = "";
        vm.hasId = true;
        vm.securityService = securitySvc;
        vm.shouldExitAfterOperation = false;
        vm.uiAlertsService = uiAlertsService;

        setValidationContextActiveForm();

        // tabVisibility property contains functions that control what tabs are visible in certain situations
        vm.tabVisibility = {
            authorizedShares: function() {
                return (!enableSeedCapitalView || !isSeedCapitalTypeSelected()) &&
                    isAuthorizedSharesTabAllowed();
            },
            blackoutPeriods: function() {
                return (!enableSeedCapitalView || !isSeedCapitalTypeSelected()) &&
                    isBlackoutPeriodsTabAllowed();
            },
            general: function() {
                return (!enableSeedCapitalView || !isSeedCapitalTypeSelected()) &&
                    isGeneralTabAllowed();
            },
            prices: function() {
                return (!enableSeedCapitalView || !isSeedCapitalTypeSelected()) &&
                    isPricesTabAllowed();
            },
            seedCapitalGeneral: function() {
                return enableSeedCapitalView && isSeedCapitalTypeSelected() &&
                    isSeedCapitalGeneralTabAllowed();
            },
            splits: function() {
                return (!enableSeedCapitalView || !isSeedCapitalTypeSelected()) &&
                    isSplitsTabAllowed();
            },
            rights: function() {
                return (!enableSeedCapitalView || !isSeedCapitalTypeSelected()) &&
                    isPreferredStockTypeSelected() && isRightsTabAllowed();
            }
        };

        //#region misc. initialization

        if (vm.securityService.securityDetail.securityId > 0) {
            securityId = vm.securityService.securityDetail.securityId;
            vm.securityService.securityId = securityId;
        }

        vm.securityService.isCreatingNewSecurity = isNewSecurity(securityId);

        if (securityId === "Detail") {
            vm.securityService.loadDefaults();
            vm.hasId = false;
        } else if (vm.securityService.securityId !== securityId) {
            vm.securityService.initializeData(securityId);
        }

        if (vm.securityService.isCreatingNewSecurity) {
            vm.securityService.validationContext.generalForm = false;
        }

        //#endregion

        //#region public/exposed functions

        vm.createSecurity = function () {
            var combinedSecurity = vm.securityService.securityDetail;
            vm.securityService.isInitialized.initialized = false;

            vm.securityService.createSecurity(combinedSecurity)
                .then(function(response) {
                    if (vm.shouldExitAfterOperation) {
                        exit();
                    }
                    vm.securityService.isCreatingNewSecurity = false;
                    vm.securityService.securityDetail.id = vm.securityService.securityId = response.createdIds[0];
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    $window.location.href = "/em/Settings/Securities/Detail/" +
                        vm.securityService.securityDetail.id +
                        "#/General";
                }).catch(function(error) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                }).finally(function() {
                    vm.securityService.isInitialized.initialized = true;
                });
        };

        vm.getTabCssClass = function(formName) {
            if (vm.securityService.validationContext.hasOwnProperty(formName)) {
                return vm.securityService.validationContext[formName] || !vm.securityService.validationContext.persistTabErrors
                    ? ""
                    : "tab-title-error";
            }
            return "";
        };

        vm.isInitializing = function() {
            return !vm.securityService.isInitialized.initialized;
        };

        vm.persistSecurity = function(shouldExit) {
            // clear errors
            uiAlertsService.clearAlerts();
            // check validation
            var isValid = vm.securityService.validationContext.isValid();

            var alert = {};
            if (isValid) {
                vm.securityService.validationContext.persistTabErrors = false;
                vm.shouldExitAfterOperation = shouldExit;
                uiAlertsService.createSavingAlert();

                if (vm.securityService.isCreatingNewSecurity) {
                    vm.createSecurity();
                } else {
                    vm.updateSecurity();
                }
            } else {
                vm.securityService.validationContext.persistTabErrors = true;
                alert.type = "danger";
                if (!vm.securityService.securityDetail.securityName && !vm.securityService.securityDetail.tickerSymbol) {
                    alert.message = "A Ticker Symbol is required when Security Name is not present.";
                } else {
                    alert.message = "There are missing or invalid fields required for save. See the tabs and fields indicated below.";
                }
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        vm.updateSecurity = function() {
            vm.securityService.isInitialized.initialized = false;
            var combinedSecurity = vm.securityService.securityDetail;
            console.log(combinedSecurity);

            var promise = vm.securityService.updateSecurity(combinedSecurity);
            promise.then(function() {
                if (vm.shouldExitAfterOperation) {
                    exit();
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
            promise.catch(function(err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function() {
                vm.securityService.initializeData(combinedSecurity.id);
            });
        };

        //#endregion

        //#region private/local functions
        
        function createConvertibleSecurity() {
            var security = angular.extend(vm.securityService.seedCapital,
                { securityType: vm.securityService.securityDetail.securityType });
            vm.securityService.isInitialized.initialized = false;

            vm.securityService.createConvertibleSecurity(security)
                .then(function(response) {
                    if (vm.shouldExitAfterOperation) {
                        exit();
                    }

                    vm.securityService.isCreatingNewSecurity = false;

                    if (angular.isDefined(response.createdIds) && response.createdIds.length > 0) {
                        vm.securityService.seedCapital.id = response.createdIds[0];
                        vm.securityService.securityId = response.createdIds[0];
                    }

                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }).catch(function(error) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                }).finally(function() {
                    vm.securityService.isInitialized.initialized = true;
                });
        }

        function exit() {
            $window.location.href = vm.hasId ? "../Index" : "Index";
        }

        function getCurrentSecurityType() {
            try {
                return vm.securityService.securityDetail.securityType;
            } catch (error) {
                return "";
            }
        }

        function getCurrentStateName() {
            return vm.currentState.current.name;
        }

        function isAuthorizedSharesTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES") > 0;
        }

        function isBlackoutPeriodsTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS") > 0;
        }

        function isSeedCapitalTypeSelected() {
            try {
                return getCurrentSecurityType().toLowerCase().trim() === "convertible debt" ||
                    getCurrentSecurityType().toLowerCase().trim() === "safe";
            } catch (error) {
                return false;
            }
        }

        function isPreferredStockTypeSelected() {
            try {
                return getCurrentSecurityType().toLowerCase().trim() === "preferred stock - nonconvertible" ||
                    getCurrentSecurityType().toLowerCase().trim() === "preferred stock - convertible";
            } catch (error) {
                return false;
            }
        }

        function isGeneralTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL") > 0;
        }

        function isPricesTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.PRICES") > 0;
        }

        function isSeedCapitalGeneralTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL") > 0;
        }

        function isSplitsTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS") > 0;
        }

        function isRightsTabAllowed() {
            return accessibleMenus.indexOf("SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS") > 0;
        }

        function onCurrentStateNameChange(newValue, oldValue) {
            if (oldValue === newValue) { return; }
            var newState = typeof newValue === "undefined" || newValue === null
                               ? ""
                               : newValue.trim().toLowerCase();

            switch (newState) {
                case "blackoutperiods": {
                    vm.disabledBtnClass = "disabled-btn";
                    break;
                }
                case "prices":{
                    vm.disabledBtnClass = (userProfile.roleId === 23) ? "disabled-btn" : "";
                    break;
                }
                case "splits": {
                    vm.disabledBtnClass = vm.securityService.isCreatingNewSecurity ? "" : "disabled-btn";
                    break;
                }                
                default: {
                    vm.disabledBtnClass = "";
                    break;
                }
            }
        }

        /**
         * Listens for changes to the vm.securityService.securityDetail.securityType
         * @param {any} newValue The current value of the security type
         * @param {any} oldValue The previous value of the security type
         */
        function onSecurityTypeChanged(newValue, oldValue) {
            // if handler is triggered by initialization new and old will be equal. if that's the case simply return
            if (newValue === oldValue) { return; }

            // if convertible security / seed capital view isn't enabled, simply return
            if (!enableSeedCapitalView) { return; }

            if (typeof newValue === "string" && (newValue.toLowerCase().trim() === "convertible debt" || newValue.toLowerCase().trim() === "safe")) {
                vm.currentState.go("SeedCapital", null, { reload: false });
            } else if (typeof oldValue === "string" && (oldValue.toLowerCase().trim() === "convertible debt" || oldValue.toLowerCase().trim() === "safe")) {
                vm.currentState.go("General", null, { reload: false });
            }
        }

        function persistConvertibleSecurity(shouldExit) {
            // clear errors
            vm.uiAlertsService.clearAlerts();
            // check validation
            var gapsInInterestRatePeriods = vm.securityService.seedCapital.interestRateVariesOverTime &&
                    vm.securityService.VariableInterestRate.containGaps(vm.securityService.seedCapital.interestRates),
                isValid = vm.securityService.validationContext.isValid() && !gapsInInterestRatePeriods;

            // reset fields not related to safe if they were set while convertible debt selected
            if (vm.securityService.securityDetail.securityType.toLowerCase().trim() === "safe") {
                resetNonSafeFields();
            }
            
            if (isValid) {
                vm.uiAlertsService.createSavingAlert();
                vm.securityService.validationContext.persistTabErrors = false;
                vm.shouldExitAfterOperation = shouldExit;
                createConvertibleSecurity();
            } else {
                vm.securityService.validationContext.persistTabErrors = true;
                if (gapsInInterestRatePeriods) {
                    vm.securityService.validationContext.newVariableInterestRateForm = false;
                    vm.uiAlertsService.addNewAlert({
                        message: "There are gaps present between variable interest rate to/from dates.",
                        type: "danger"
                    });
                } else {
                    vm.securityService.validationContext.seedCapitalForm = false;
                    vm.uiAlertsService.addNewAlert({
                        message: "There are missing or invalid fields required to save. See fields indicated below.",
                        type: "danger"
                    });
                }
                $scope.$broadcast("manualValidation", true);
            }
        }

        function saveSecurity() {
            if (vm.securityService.validationContext.activeForm === "SeedCapital") {
                persistConvertibleSecurity(false);
            } else {
                vm.persistSecurity(false);
            }
        }

        function saveSecurityAndExit() {
            if (vm.securityService.validationContext.activeForm === "SeedCapital") {
                persistConvertibleSecurity(true);
            } else {
                vm.persistSecurity(true);
            }
        }

        function resetNonSafeFields() {
            vm.securityService.seedCapital.interestRate = null;
            vm.securityService.seedCapital.interestPaymentMethod = null;
            vm.securityService.seedCapital.debtMaturityDate = null;
            vm.securityService.seedCapital.interestCalculationFrequency = null;
            vm.securityService.seedCapital.accrualDays = null;
            vm.securityService.seedCapital.interestCompounding = false;
            vm.securityService.seedCapital.interestRateVariesOverTime = false;
            vm.securityService.seedCapital.convertAccruedInterest = false;
        }

        function setValidationContextActiveForm() {
            var activeForm, stateName = $window.location.href.split("/").pop().trim().toLowerCase();

            switch (stateName) {
                case "authorizedshares": {
                    activeForm = "AuthorizedShares";
                    break;
                }
                case "blackoutperiods": {
                    activeForm = "BlackoutPeriods";
                    break;
                }
                case "general": {
                    activeForm = "General";
                    break;
                }
                case "prices": {
                    activeForm = "Prices";
                    break;
                }
                case "seedcapital": {
                    activeForm = "SeedCapital";
                    break;
                }
                case "splits": {
                    activeForm = "Splits";
                    break;
                }
                default: {
                    activeForm = "General";
                    break;
                }
            }

            vm.securityService.validationContext.activeForm = activeForm;
        }

        //#endregion

        $scope.$watch(getCurrentStateName, onCurrentStateNameChange);
        $scope.$watch(getCurrentSecurityType, onSecurityTypeChanged);
    }

    /**
     * Retrieves the list of accessible menus/views from local storage.
     * @param {any} $localStorage The angular local storage service where the list of accessible
     * menus/views is stored.
     * @return {Array<string>} An array of strings representing the names of menus/views that
     * are accessible for the current user.
     */
    function getAccessibleMenusFromLocalStorage($localStorage) {
        var accessibleMenus = (angular.isDefined($localStorage.userProfileLocal) && 
                               angular.isDefined($localStorage.userProfileLocal.accessibleMenus))
                ? $localStorage.userProfileLocal.accessibleMenus
                : [];

        return accessibleMenus;
    }

    function isNewSecurity(securityId) {
        if (isNaN(securityId)) {
            return true;
        } else if (securityId > 0) {
            return false;
        }
        return true;
    }

    /**
     * Determines whether or not the Seed Capital view should be enabled given specified security ID.
     * @param {number | string} securityId The unique ID of the current security if applicable.
     * @returns {boolean} true if the Seed Capital view should be allowed; otherwise, false.
     */
    function shouldEnableSeedCapitalView(securityId, $localStorage, roleEnum) {
        if (angular.isUndefined($localStorage.userProfileLocal) ||
            angular.isUndefined($localStorage.userProfileLocal.enableSeedCapital) ||
            !$localStorage.userProfileLocal.enableSeedCapital) {
            return false;
        }

        // if current role is ESPP Plan Admin or ESPP accounting admin, disable the Seed Capital view
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            return false;
        }

        if (angular.isUndefined(securityId) || securityId === null) {
            return true;
        }

        // These are unique identifiers for securities defined in the BS__EMS_SECURITIES table with
        // the "Convertible Debt" type prior to there being a separate Convertible Debt/Seed Capital
        // feature. Any prior existing security should be treated as regular securities; i.e. don't
        // open this security in the new convertible debt/security/SAFE controller and view
        // TODO Move this to a more suitable location and/or logic (localStorage, session, etc.)
        var existingConvertibleDebtSecurityIds = [27255, 27357, 49940, 67100],
            securityIdValue = Number(securityId);

        return existingConvertibleDebtSecurityIds.filter(function(id) {
                return securityIdValue === id;
            }).length === 0;
    }
})();
