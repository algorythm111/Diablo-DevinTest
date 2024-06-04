(function () {
    angular.module("admin.participants")
    .controller("adminParticipantCompensationController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "uiAlertsService", "$localStorage"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, uiAlertsService, $localStorage) {
        var vm = this;
        vm.valSvc = validationService;
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.participantService.validationContext.activeForm = 'Compensation';
        vm.compEntry = {};
        vm.compEntry.taxYear = new Date().getFullYear();
        vm.compEntry.amount = 0;
        vm.compEntry.supplementalAmount = 0;
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.compEntry.compensationCurrency = vm.participantService.compensationCurrency || $localStorage.userProfileLocal.companyCurrencySettings?.companyCurrency;
        $scope.$on('compensationCurrency', (event, compensationCurrency) => {
            vm.compEntry.compensationCurrency = compensationCurrency || $localStorage.userProfileLocal.companyCurrencySettings?.companyCurrency;
        });
        vm.compensationDropDownDataSource = $localStorage.userProfileLocal.companyCurrencySettings?.currencies;
        vm.compensationCurrencyGridDataSource =  vm.compensationDropDownDataSource?.map(x => ({ id: x.isoSymbol, value: (x.isoSymbol + ' (' + x.symbol + ') - ' + x.englishName) }));
        vm.isMultiCurrencyEnabled = participantSvc.getIsMulticurrencyEnabled();
        // validation
        $scope.$watch('compensationForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.participantService.validationContext.compensationForm = value;

                //Force the field validation
                if (vm.participantService.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.compensationForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.compensationForm);
        });

        vm.setCompensation = function () {
            uiAlertsService.clearAlerts();
            // check for dupes, and if none add to the grid
            for (var i = 0; i < vm.gridOptions.data.length; i++) {
                if (vm.gridOptions.data[i].taxYear === vm.compEntry.taxYear) {
                    uiAlertsService.danger(`${vm.compEntry.taxYear} Tax year already exists.`);
                    return;
                }
            }
            vm.participantService.equityHolder.compensationHistory.push(vm.compEntry);
            vm.gridOptions.data = vm.participantService.equityHolder.compensationHistory;
            vm.compEntry = {};
            vm.compEntry.taxYear = new Date().getFullYear();
            vm.compEntry.amount = 0;
            vm.compEntry.supplementalAmount = 0;
            vm.compEntry.compensationCurrency = vm.participantService.compensationCurrency || $localStorage.userProfileLocal.companyCurrencySettings?.companyCurrency;
        }

        vm.changeCompensationCurrency = function (isoSymbol) {
            vm.compEntry.compensationCurrency = isoSymbol;
        }

        vm.gridOptions = {
            columnDefs: [
                { field: 'taxYear', displayName: 'Tax Year', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly },
                { field: 'amount', displayName: 'YTD Amount', enableColumnMenu: false, cellFilter: 'customCurrency', type: 'number', cellClass: 'part-grid-align-number-right', enableCellEdit: vm.safeForReadOnly },
                { field: 'supplementalAmount', displayName: 'YTD Supplemental Amount', enableColumnMenu: false, cellFilter: 'customCurrency', type: 'number', cellClass: 'part-grid-align-number-right', headerCellClass: 'grid-align-left', enableCellEdit: vm.safeForReadOnly },
                //{ field: 'amount', displayName: 'YTD Amount', headerCellClass: vm.isMultiCurrencyEnabled ? 'part-grid-header-right-align' : '', enableColumnMenu: false, cellFilter: 'customCurrency', enableCellEdit: vm.safeForReadOnly, cellClass: vm.isMultiCurrencyEnabled ? 'text-right' : '' },
                //{ field: 'compensationCurrency', displayName: '', visible: vm.isMultiCurrencyEnabled, enableColumnMenu: false, editableCellTemplate: 'ui-grid/dropdownEditor', editDropdownOptionsArray: vm.compensationCurrencyGridDataSource, enableCellEdit: vm.safeForReadOnly, filter: { type: 'select' }, minWidth: 10 },
                //{ field: 'supplementalAmount', displayName: 'YTD Supplemental Amount', enableColumnMenu: false, cellFilter: 'customCurrency | suffix: row.entity.compensationCurrency', type: 'number', enableCellEdit: vm.safeForReadOnly },
            ]
        }


        // Save changes to a withholding
        vm.saveChangesFn = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();
            var savingItem = rowEntity;
            delete savingItem.$$hashKey;
            var savePromise = vm.participantService.saveCompensationEntry(savingItem);
            savePromise.then(function(result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function(err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }
        

        // Get Data
        if (angular.isDefined(vm.participantService.equityHolder.compensationHistory) && vm.participantService.equityHolder.compensationHistory.length > 0) {
            vm.gridOptions.data = vm.participantService.equityHolder.compensationHistory;
        } else {
            var dataPromise = vm.participantService.getCompensationHistory(vm.participantService.equityHolderId);
            dataPromise.then(function (data) {
                vm.gridOptions.data = data.data;
            });
        }

    };
})();