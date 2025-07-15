(function() {
    angular.module('settings.util').controller('settingsUtilTaxItemTransactionsController', ctrlFn);

    ctrlFn.$inject = ["$stateParams", "utilitiesMainSvc", "taxItemsSvc", "uiAlertsService", "$state", "$q", "$localStorage"];

    function ctrlFn($stateParams, utilitiesMainSvc, taxItemsSvc, uiAlertsService: uic.UiAlertsService, $state, $q, $localStorage) {
        const vm = this;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.utilitiesMainService.isInitialized.intialized = false;
        vm.transactions = [];
        vm.transactionItemsForCurrentTransaction = [];
        vm.currentMasterSelectedItemIndex = 0;
        uiAlertsService.clearAlerts();
        vm.allTaxItems = [];
        loadData();

        vm.updateSelectAll = function () {
                if (vm.allTaxItems.length == vm.transactionItemsForCurrentTransaction.length) {
                    vm.isSelectAll = true;
                } else {
                    vm.isSelectAll = false;
                }
        }
        vm.selectAll = function () {
            if (vm.isSelectAll == true) {
                vm.transactionItemsForCurrentTransaction = [];
                vm.allTaxItems.forEach(function (taxItem) {
                    vm.transactionItemsForCurrentTransaction.push(taxItem.id);
                });
            } else {
                vm.transactionItemsForCurrentTransaction = [];
            }
        }
        function loadData() {
            vm.utilitiesMainService.isInitialized.intialized = false;
            const getTransactionItems = taxItemsSvc.getTaxItemTransactions();
            const getTaxItemsList = taxItemsSvc.getTaxItems();
            $q.all([getTransactionItems, getTaxItemsList]).then(function (results) {
                if (!taxItemsSvc.enableRetirementEligibilityRule) {
                    const excludeTypes = ["RSAREDate", "RSAREVestWDef", "RSAREVestWRel"];
                    vm.transactions = results[0].data.filter(x => !excludeTypes.includes(x.transactionTypeCode));
                }   
                else {
                    vm.transactions = results[0].data;
                }
                vm.utilitiesMainService.isInitialized.intialized = true;
                
                vm.transactionItemsForCurrentTransaction = vm.updateCurrentCheckListModel(results[0].data[0].taxItems);
                vm.allTaxItems = results[1].data;
                vm.updateSelectAll();
            }, function () {
                vm.utilitiesMainService.isInitialized.intialized = true;
            });
        }
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.updateTransactionItems = function(taxItemsSelectedForCurrentTransaction, indexOfTheTransactionInTheMasterList) {
            // Loop Through all the tax items and any taxItem that is in taxItemsSelectedForCurrentTransaction add that to 
            // the taxItems for current transaction.
            vm.transactions[indexOfTheTransactionInTheMasterList].taxItems = [];
            taxItemsSelectedForCurrentTransaction.forEach(function (itemId) {
                vm.allTaxItems.forEach(function(taxItem) {
                    if (itemId === taxItem.id) {
                        vm.transactions[indexOfTheTransactionInTheMasterList].taxItems.push(taxItem);
                    }
                });
            });
        }

        vm.updateCurrentCheckListModel = function(transactionItemsForCurrentTransaction) {
            const listOfTaxItemIds = [];
            transactionItemsForCurrentTransaction.forEach(function(taxItem) {
                listOfTaxItemIds.push(taxItem.id);
            });
            return listOfTaxItemIds;
        }

        vm.loadTransactionItemsForCurrentTransaction = function (index) {
            vm.updateTransactionItems(vm.transactionItemsForCurrentTransaction, vm.currentMasterSelectedItemIndex);
            vm.currentMasterSelectedItemIndex = index;
            vm.transactionItemsForCurrentTransaction = vm.updateCurrentCheckListModel(vm.transactions[index].taxItems);
        }

        vm.saveTransactions = function () {
            vm.updateTransactionItems(vm.transactionItemsForCurrentTransaction, vm.currentMasterSelectedItemIndex);
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.utilitiesMainService.isInitialized.intialized = false;
            const saveTransactionsPromise = taxItemsSvc.saveTaxItemTransactions(vm.transactions);
            saveTransactionsPromise.then(function(result) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
            });
            saveTransactionsPromise.catch(function(resp) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(resp);
            });
            saveTransactionsPromise.finally(function() {
                vm.utilitiesMainService.isInitialized.intialized = true;
            });
        }
    }
})();