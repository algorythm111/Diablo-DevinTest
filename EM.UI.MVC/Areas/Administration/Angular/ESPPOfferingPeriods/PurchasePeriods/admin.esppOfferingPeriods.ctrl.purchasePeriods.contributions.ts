(function () {

    'use strict';

    angular.module("admin.esppOfferingPeriods").controller("adminEOPPurchasePeriodsContributionsController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$q", "$uibModal", "uiAlertsService", "$state", "$scope", "$confirm", "listpageSvc", "commonSvc"];

    function ctrlFn(adminEsppOfferingPeriodsService, $q, $uibModal, uiAlertsService, $state, $scope, $confirm, listpageSvc, commonSvc) {

        
        var vm = this;
        vm.offeringPeriodsSvc = adminEsppOfferingPeriodsService;
        vm.commonSvc = commonSvc;
        vm.listpageSvc = listpageSvc;
        vm.dataPager = getDataPager();
        vm.spinner = { active: false };
        vm.selectedRows = [];

        //check to see if we should show or hide participant id for espp roles
        vm.eqhCodeVisible = vm.listpageSvc.EqhCodeVisible();

        var defer = $q.defer();
        var filterOptionsObj = [];
        filterOptionsObj.push({ id: 'transactionType', value: ['Employee Contribution', 'Carry Forward', 'Share Fraction Residual', 'Share Limit Residual'] });
        vm.serverFilters = defer.promise;
        defer.resolve(filterOptionsObj);
        vm.currencyFilter = function (searchTerm, cellValue) {
            return vm.commonSvc.searchCurrency(searchTerm, cellValue);
        };
        vm.isMultiCurrencyEnabled = vm.offeringPeriodsSvc.getIsMulticurrencyEnabled();

        vm.columnDefs = [
            {
                field: "displayName", displayName: "PARTICIPANT NAME", visible: true, filterCellFiltered: true, maskColumns: "f_FIRST NAME|f_OWNER NAME|f_MIDDLE NAME|f_LAST NAME"
            },
            { field: "equityHolderCode", displayName: "PARTICIPANT ID", visible: true, maskColumns: "f_PARTICIPANT ID"},
            {
                field: "contributionDate", displayName: "CONTRIBUTION DATE", visible: true, cellFilter: 'datetimeformat', filterCellFiltered: true, type: "date",
                cellClass: "grid-align-center"
            },
            {
                field: "transactionType", displayName: "CONTRIBUTION TYPE", visible: true, filterCellFiltered: true, filter: { type: 'select' }
            },
            { field: 'contributionAmountInput', displayName: 'CONTRIBUTION AMOUNT INPUT', visible: vm.isMultiCurrencyEnabled, type: 'number', filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.contributionCurrency || entity.contributionCurrency)", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filter: { condition: vm.currencyFilter }, removeFromAvailable: !vm.isMultiCurrencyEnabled },
            { field: "contributionCurrency", displayName: 'CONTRIBUTION AMOUNT INPUT CURRENCY', visible: false, type: "string", filterCellFiltered: true },
            { field: 'amount', displayName: 'AMOUNT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', filterCellFiltered: true, cellFilter: "customCurrency | suffix:(row.entity.planSecurityCurrency || entity.planSecurityCurrency)", filter: { condition: vm.currencyFilter } },
            { field: "planSecurityCurrency", displayName: 'PURCHASE CURRENCY', visible: false, type: "string", filterCellFiltered: true },
            { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false },
            {
                field: "lastModifiedDate", displayName: "LAST MODIFIED DATE", visible: false, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'",
                filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'
            },

        ];
        if (!vm.isMultiCurrencyEnabled) {
            const columnDefs = vm.columnDefs as uiGrid.IColumnDef[];
            const planSecurityCurrencyDef = columnDefs.findIndex(x => x.field === 'planSecurityCurrency');
            const contributionCurrencyDef = columnDefs.findIndex(x => x.field === 'contributionCurrency');
            if (planSecurityCurrencyDef >= 0) columnDefs.splice(planSecurityCurrencyDef, 1);
            if (contributionCurrencyDef >= 0) columnDefs.splice(contributionCurrencyDef, 1);
        }
        vm.rowOnClick = function (rowEntity) {
            createNewContribution(rowEntity);
        }

        vm.showParticipantId = function () {
            vm.selectedRows.forEach(function (item) {
                item.equityHolderCode = item.equityHolderCodeActual;
            });
        }

        vm.actionList = [
            {
                displayName: "NEW CONTRIBUTION",
                action: createNewContribution,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE ALL",
                action: deleteAll,
                disabled: vm.totalRecords === 0,
                safeForReadOnly: false
            },
            {
                displayName: "DELETE SELECTED",
                action: deleteSelected,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "REVEAL PARTICIPANT ID",
                action: vm.showParticipantId,
                hide: vm.eqhCodeVisible,
                disabled: true
            }
        ];

        function getDataPager() {
            return function (pageSize, pageNum, asOfDate, filters, sort) {
                var deferredValue = $q.defer();
                if (angular.isUndefined(filters) || filters === null) {
                    filters = {}
                }

                var promise = vm.offeringPeriodsSvc.getContributions(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId, pageSize, pageNum, filters, sort);
                promise.then(function (result) {

                    // hide participant ID if flag is set
                    if (!vm.eqhCodeVisible) {
                        result.data.forEach(function(item) {
                            item.equityHolderCodeActual = item.equityHolderCode;
                            item.equityHolderCode = vm.listpageSvc.EqhBuffer;
                        });
                    }
                    if (vm.isMultiCurrencyEnabled) {
                        result.data.forEach(item => {
                            item.planSecurityCurrency = vm.offeringPeriodsSvc.planSecurityCurrency;
                        });
                    }
                    deferredValue.resolve(result);
                });
                return deferredValue.promise;
            }
        }

        function createNewContribution(rowEntity) {
            uiAlertsService.clearAlerts();
            var isCreatingNew = !angular.isDefined(rowEntity);

            var uibModalInsance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/ESPPOfferingPeriods/PurchasePeriods/admin.esppOfferingPeriods.modal.contributionDetails.html",
                controller: "adminEOPPurchasePeriodsContributionDetailsController",
                controllerAs: "ctrl",
                size: "contribution",
                backdrop: 'static',
                keyboard: false,
                resolve: {
                    contribution: function () {
                        return angular.copy(rowEntity);
                    },
                    isCreatingNew: function () {
                        return isCreatingNew;
                    }
                }
            });

            uibModalInsance.result.then(function (isSaved) {
                if (isSaved) {
                    uiAlertsService.createSavedAlert();
                }

                $state.reload();
            });
        }

        function deleteAll() {
            $confirm({ text: "All contributions will be deleted. This cannot be reversed." },
             { size: "sm" })
             .then(function () {
                 uiAlertsService.clearAlerts();
                 vm.spinner.active = true;
                 var promise = vm.offeringPeriodsSvc.deleteAllContributions(vm.offeringPeriodsSvc.selectedPurchasePeriodId);
                 promise.then(function (result) {
                     var alert = {} as IAlert;
                     alert.message = "All Contributions deleted successfully";
                     alert.type = "success";
                     uiAlertsService.addNewAlert(alert);
                     $state.reload();
                 });
                 promise.catch(function (errors) {
                     uiAlertsService.clearAlerts();
                     uiAlertsService.createErrorAlert(errors);
                 });
                 promise.finally(function () {
                     vm.spinner.active = false;
                 });
             });
        }

        function deleteSelected() {
            $confirm({ text: "Selected contributions will be deleted. This cannot be reversed." },
             { size: "sm" })
             .then(function () {
                 uiAlertsService.clearAlerts();
                 vm.spinner.active = true;

                 var alert = {
                     type: 'info',
                     message: 'Deleting ' + vm.selectedRows.length + ' contributions...'
                 }
                 uiAlertsService.addNewAlert(alert);
                 var promises = [];
                 vm.selectedRows.forEach(function (contribution) {
                     promises.push(adminEsppOfferingPeriodsService.deleteContribution(vm.offeringPeriodsSvc.selectedOfferingPeriodId, vm.offeringPeriodsSvc.selectedPurchasePeriodId, contribution.id));
                 });

                 $q.all(promises)
                     .then(function (results) {
                         var successfulCount = 0;

                         results.forEach(function (result) {
                             if (result.successful) successfulCount++;
                         });

                         if (successfulCount === vm.selectedRows.length) {
                             alert.type = 'success';
                             alert.message = 'Deleted ' + successfulCount + ' contributions.';
                         } else {
                             alert.type = 'success';
                             alert.message = 'Unable to delete all the selected contributions.';
                         }

                         uiAlertsService.clearAlerts();

                         uiAlertsService.addNewAlert(alert);

                         vm.spinner.active = false;

                         $state.reload();

                     }, function (err) {
                         uiAlertsService.clearAlerts(alert);
                         uiAlertsService.createErrorAlert(err);
                         vm.spinner.active = false;
                     });
             });
        }


        $scope.$watch(function () {
            return vm.selectedRows;
        },
        function (newVal, oldVal) {
            vm.actionList.forEach(function (action) {
                if (action.displayName === "DELETE SELECTED") {
                    action.disabled = newVal.length === 0;
                } else if (action.displayName === "REVEAL PARTICIPANT ID") {
                    action.disabled = vm.selectedRows.length === 0;
                }
            });
        });

    }
})();