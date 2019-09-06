(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctEsppVolatilityRatesController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "accountingGatewaySvc", "$q", "$uibModal", "$scope", "validationService", "$confirm", "deleteService", "$localStorage", "$timeout", "uiGridConstants", "roleEnum"];

    function controllerFn(accountingSvc, uiAlertsService, accountingGatewaySvc, $q, $uibModal, $scope, validationService, $confirm, deleteService, $localStorage, $timeout, uiGridConstants, roleEnum) {

        $scope.forms = {};

        var vm = this;
        vm.isInitialized = false;
        vm.isEsppRole = false;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        if ((userProfile.roleId === roleEnum.ESPP_Plan_Admin) ||
            (userProfile.roleId === roleEnum.ESPP_Plan_Admin_AS) ||
            (userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ANONYMOUS) ||
            (userProfile.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
            vm.isEsppRole = true;
        }
        vm.massageOptionsData = function (typeOfOption, str) {
            var optionValues = [];
            typeOfOption.forEach(function (option) {
                var key = Object.keys(option)[0];
                var value = option[key];
                if (str === "securityName") {
                    optionValues.push({ id: key, securityName: value });
                }
                else if (str === "securityName2") {
                    optionValues.push({ id: option.id, securityName: option.securityName });
                }
                else if (str === "planName") {
                    optionValues.push({ id: key, planName: value });
                }
                else if (str === "planName2") {
                    optionValues.push({ id: option.id, planName: option.planName });
                }
                else if (str === "offeringPeriodNumber") {
                    optionValues.push({ id: key, offeringPeriodNumber: value });
                }
                else if (str === "offeringPeriodNumber2") {
                    optionValues.push({ id: option.id, offeringPeriodNumber: option.offeringPeriodNumber });
                }
                else if (str === "purchasePeriodNum") {
                    optionValues.push({ id: key, purchasePeriodNum: value });
                }
                else if (str === "purchasePeriodNum2") {
                    optionValues.push({ id: option.id, purchasePeriodNum: option.purchasePeriodNum });
                }
            });
            typeOfOption = optionValues;
            return typeOfOption;
        }
        // data initialization
        vm.loadSecurityList = function () {
            vm.isInitialized = false;
            var promise = accountingSvc.getEsppSecurityList();
            promise.then(function (data) {
                var sortedResults = _.sortBy(data, 'securityName');
                console.log(sortedResults);
                var arr1 = vm.massageOptionsData(sortedResults, "securityName2");
                arr1 = _.sortBy(arr1, 'securityName');
                if (data.length > 0) {
                    vm.esppSecurityList = arr1;
                    vm.volatilityRate.securityId = vm.esppSecurityList[0].id;
                    vm.loadPlanList(vm.volatilityRate.securityId, true);
                } else {
                    arr1.unshift({ id: 0, securityName: "ALL" });
                    vm.volatilityRate.securityId = 0;
                    vm.esppPlanList = [{ id: 0, planName: "ALL" }];
                    vm.esppOfferingPeriodList = [{ id: 0, offeringPeriodNumber: "ALL" }];
                    vm.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
                }
                vm.volatilityRate.esppPlanId = 0;
                vm.volatilityRate.offeringPeriodId = 0;
                vm.volatilityRate.purchasePeriodId = 0;
                vm.isInitialized = true;
            });
            promise.finally(function () {
                vm.isInitialized = true;
            });
        }
        vm.loadPlanList = function (securityId, reset) {
            if (securityId != null) {
                vm.isInitialized = false;
                var promise = accountingSvc.getEsppPlanList(securityId);
                promise.then(function (data) {
                    var sortedResults = _.sortBy(data, 'planName');
                    var arr2 = vm.massageOptionsData(sortedResults, "planName2");
                    arr2 = _.sortBy(arr2, 'planName');
                    arr2.unshift({ id: 0, planName: "ALL" });
                    vm.esppPlanList = arr2;
                    vm.volatilityRate.esppPlanId = 0;
                    if (reset) {
                        vm.esppOfferingPeriodList = [{ id: 0, offeringPeriodNumber: "ALL" }];
                        vm.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
                        vm.volatilityRate.offeringPeriodId = 0;
                        vm.volatilityRate.purchasePeriodId = 0;
                    } else {
                        if (vm.volatilityRate.offeringPeriodId != 0) {
                            vm.loadOfferingPeriodList(vm.volatilityRate.esppPlanId, reset);
                        }
                    }
                    vm.isInitialized = true;
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                });
            }
        }
        vm.loadOfferingPeriodList = function (planId, reset) {
            if (planId != null) {
                vm.isInitialized = false;
                var promise = accountingSvc.getEsppOfferingPeriods(planId);
                promise.then(function (data) {
                    data.forEach(function (item) {
                        item.offeringPeriodNumber = item.offeringPeriodNumber + " (" + item.beginDate + "-" + item.endDate + ")";
                    });
                    var sortedResults = _.sortBy(data, 'offeringPeriodNumber');
                    var arr3 = vm.massageOptionsData(sortedResults, "offeringPeriodNumber2");
                    arr3 = _.sortBy(arr3, 'offeringPeriodNumber');
                    arr3.unshift({ id: 0, offeringPeriodNumber: "ALL" });
                    vm.esppOfferingPeriodList = arr3;
                    vm.volatilityRate.offeringPeriodId = 0;
                    if (reset) {
                        vm.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
                        vm.volatilityRate.purchasePeriodId = 0;
                    } else {
                        if (vm.volatilityRate.offeringPeriodId != 0) {
                            vm.loadPurchasePeriodList(vm.volatilityRate.offeringPeriodId, true);
                        }
                    }
                    vm.isInitialized = true;
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                });
            }
        }
        vm.loadPurchasePeriodList = function (opId, reset) {
            if (opId != null) {
                vm.isInitialized = false;
                var promise = accountingSvc.getEsppPurchasePeriods(opId);
                promise.then(function (data) {
                    data.forEach(function (item) {
                        item.purchasePeriodNum = item.purchasePeriodNum + " (" + item.beginDate + "-" + item.endDate + ")";
                    });
                    var sortedResults = _.sortBy(data, 'purchasePeriodNum');
                    var arr4 = vm.massageOptionsData(sortedResults, "purchasePeriodNum2");
                    arr4 = _.sortBy(arr4, 'purchasePeriodNum');
                    arr4.unshift({ id: 0, purchasePeriodNum: "ALL" });
                    vm.esppPurchasePeriodList = arr4;
                    vm.volatilityRate.purchasePeriodId = 0;
                    vm.isInitialized = true;
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                });
            }
        }
        vm.isInitialized = false;
        vm.gridScope = null;
        vm.gridOptions = {
            columnDefs: [
                { field: 'volatilityDate', displayName: 'Effective Date', enableColumnMenu: false, cellFilter: 'datetimeformat', filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', visible: true },
                { field: 'security.securityName', displayName: 'Security', enableColumnMenu: false, visible: true },
                { field: 'esppPlanName', displayName: 'Plan', enableColumnMenu: false, visible: true },
                { field: 'esppOfferingPeriodName', displayName: 'Offering Period', enableColumnMenu: false, visible: true },
                { field: 'esppPurchasePeriodName', displayName: 'Purchase Period', enableColumnMenu: false, visible: true },
                { field: 'volatilityRate', displayName: 'Volatility Rate', enableColumnMenu: false, visible: true }
            ]
        };

        vm.reloadData = function () {
            var reloadDataPromise = accountingSvc.getEsppVolatilityRateListPromise();
            reloadDataPromise.then(function (data) {
                vm.isInitialized = true;
                vm.gridOptions.data = data;
                if (vm.gridScope) {
                    vm.gridScope.gridApi.core.refresh();
                }
            });

        }
        // Get data
        if (vm.isEsppRole ){
        var dataPromise = accountingSvc.getEsppVolatilityRateListPromise();
        dataPromise.then(function (data) {
            vm.isInitialized = true;
            vm.gridOptions.data = data;
            if (vm.gridScope) {
                vm.gridScope.gridApi.core.refresh();
            }
        });

        dataPromise.finally(function () {
            vm.isInitialized = true;
        });
        }

        function loadDefaults() {
            vm.loadSecurityList();
            vm.volatilityRate = {};
            vm.esppSecurityList = { id: null, securityName: "ALL" };
            vm.esppPlanList = [{ id: 0, planName: "ALL" }];
            vm.esppOfferingPeriodList = [{ id: 0, offeringPeriodNumber: "ALL" }];
            vm.esppPurchasePeriodList = [{ id: 0, purchasePeriodNum: "ALL" }];
            vm.volatilityRate.securityId = null;
            vm.volatilityRate.esppPlanId = 0;
            vm.volatilityRate.offeringPeriodId = 0;
            vm.volatilityRate.purchasePeriodId = 0;
            vm.selectedEsppVolatilities = [];
            vm.isInitialized = false;
        };

        if (vm.isEsppRole) {
            loadDefaults();
        }
        // Delete
        vm.deleteSelected = function () {
            deleteService.confirmAndDelete(
                'Deleting the volatility rate cannot be reversed. Continue?',
                'sm',
                vm.selectedEsppVolatilities,
                'volatility rates',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deleteEsppVolatilityRatesPromise,
                null,
                function () {
                    vm.selectedVolatilities = [];
                }
            );
        }
        // Create 
        vm.createVolatilityRate = function () {

            vm.isInitialized = false;
            var activeForm = $scope.forms.volatilityRateForm;

            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {
                var vr = {};
                vr = vm.volatilityRate;
                vr.strCombine = "0";
                vr.id = 0;
                var createPromise = accountingSvc.createEsppVolatilityRatePromise(vr);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        loadDefaults();
                        vm.reloadData();
                    }
                });
                createPromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

                createPromise.finally(function () {
                    activeForm.$setPristine();
                    vm.isInitialized = true;
                });
            }
        }

        $scope.$on('refreshEsppVolatilityRates',
            function () {
                gettingAccountingOptions();
            });
    }
})();