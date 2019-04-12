(function () {
    angular.module("admin.esppOfferingPeriods").controller("adminEsppOfferingPeriodsActivateOPController", ctrlFn);

    ctrlFn.$inject = ["adminEsppOfferingPeriodsService", "$scope", "$confirm", "validationService", "modalAlertService", "$q", "$uibModalInstance", "uiAlertsService", "$timeout"];

    function ctrlFn(adminEsppOfferingPeriodsService, $scope,  $confirm, validationService, modalAlertService, $q, $uibModalInstance, uiAlertsService, $timeout) {

        $scope.selected = 1;

        modalAlertService.clearAlerts();
        var vm = this;
        vm.opService = adminEsppOfferingPeriodsService;
        vm.alertsSvc = uiAlertsService;
        //vm.isLoadingModal = false;
        vm.selectedOfferingPeriodid = vm.opService.selectedOfferingPeriodId;
        vm.previousOfferingPeriods = vm.opService.options.previousOfferingPeriods;
        vm.selectedFromOP = vm.opService.offeringPeriod.carryForwardFromOP;
        vm.opService.offeringPeriod.carryForwardFromOP = "";
        vm.opService.offeringPeriod.activateOPProcessType = "";

        vm.spinner = { active: true };
        vm.spinner1 = { active: true };
        vm.hasActivationResults = false;
        vm.processNotSelected = true;
        vm.hasRefundResults = false;
        vm.showActivationGrid = true;
        vm.showActivationforOpenEnrollment = false;
        
        vm.setProcessSelected = function() {
            if (vm.opService.offeringPeriod.activateOPProcessType === '') {
                vm.processNotSelected = true;
            }
            else if ((vm.opService.offeringPeriod.activateOPProcessType !== 'FMV') && (vm.opService.offeringPeriod.carryForwardFromOP === "" || vm.opService.offeringPeriod.carryForwardFromOP === 0)) {
                vm.processNotSelected = true;
            } else {
                vm.processNotSelected = false;}
        }

        var refundColumnDefs = [
            { field: "name", displayName: "NAME", visible: true },
            { field: "equityholderCode", displayName: "EQUITYHOLDER CODE", visible: true },
            { field: 'residualAmt', displayName: 'RESIDUAL AMOUNT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' }
        ];


        vm.gridRefundResults = {
            columnDefs: refundColumnDefs,
            paginationPageSizes: [10, 25, 50, 75],
            paginationPageSize: 10,
            enableSelectAll: false,
            enableCellEditOnFocus: false,
            enableColumnMenus: false,
            onRegisterApi: function (gridApi) {
                vm.gridApi = gridApi;
            }
        };

        $scope.resultdata = [{}];

       vm.gridActivationResults = {
            columnDefs:  [
                { field: 'desc', displayName: "ACTIVATE ACTION DESCRIPTION", visible: true },
                { field: 'cnt', displayName: 'PARTICIPANT COUNT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header'}
            ],
            paginationPageSizes: [10, 25, 50, 75],
            paginationPageSize: 10,
            enableSelectAll: false,
            enableColumnMenus: false,
            enableCellEditOnFocus: false,
          onRegisterApi: function (gridApi) {
                $scope.gridApi = gridApi;
            }
         };


        $scope.tab1 = { selected: true };
        $scope.tab2 = { selected: false };

        vm.loadPreviewResults = function() {
            vm.spinner = true;
            vm.spinner1 = true;
            vm.gridActivationResults.data = [];
            vm.gridRefundResults.data = [];
            if (vm.opService.offeringPeriod.activateOPProcessType === 'FMV') {
                vm.opService.offeringPeriod.carryForwardFromOP = 0;
            }

            var previewResults = vm.opService.generatePreviewResults(vm.opService.offeringPeriod.carryForwardFromOP,
                vm.selectedOfferingPeriodid,
                vm.opService.offeringPeriod.activateOPProcessType);
            previewResults.then(function(result) {
                vm.gridActivationResults.data = result.data;
                if (result.data.length > 0) {
                    vm.hasActivationResults = true;
                    vm.showActivationGrid = true;
                    if (vm.opService.offeringPeriod.activateOPProcessType === 'RO') {
                        vm.loadPreviewRefundResults();
                    }
                } else {
                    if (result.totalResults >0)
                    {
                        vm.hasActivationResults = true;
                        vm.showActivationforOpenEnrollment = true;
                    }
                }
            });

            $scope.setActiveTab();
            previewResults.finally(function() {
                //if (vm.opService.offeringPeriod.activateOPProcessType !== 'RO') {
                    vm.spinner = false;
                //}
            });
        };
          


        vm.loadPreviewRefundResults = function () {
            
            var previewRefundResults = vm.opService.generateActivationRefundResults(vm.opService.offeringPeriod.carryForwardFromOP,
                vm.selectedOfferingPeriodid,
                vm.opService.offeringPeriod.activateOPProcessType);
            previewRefundResults.then(function (refundResult) {
                vm.gridRefundResults.data = refundResult.data;
                if (refundResult.data.length > 0) {
                    vm.hasRefundResults = true;
                }
            });
            previewRefundResults.finally(function () {
                vm.spinner = false;
                vm.spinner1 = false;
            });
        };
        
        $scope.model = {
            name: 'Tabs'
        };

        $scope.setActiveTab = function () {
            $scope.tab1.selected = !$scope.tab1.selected;
            $scope.tab2.selected = !$scope.tab2.selected;

        }

        vm.exit = function () {
            $uibModalInstance.close();
        }

        vm.saveActivationResults = function() {
            saveActivationResults();
        }

        function saveActivationResults() {
            var confirmText = '';
            if (vm.opService.offeringPeriod.activateOPProcessType === 'FMV') {
                confirmText = 'This action will set the grant date and grant date FMV for each enrollee in the activated OP.' 
                            + '\n The results will be very difficult to undo.  Do you wish to continue?';
            }
            else if (vm.opService.offeringPeriod.activateOPProcessType === 'RO') {
                confirmText = 'This action will carry forward balances to the offering period being activated. ' +
                              ' Also, the grant date and grant date FMV will be set for each enrollee in the activated OP.' +
                              ' The results will be very difficult to undo.  Do you wish to continue?';
            }
            else if (vm.opService.offeringPeriod.activateOPProcessType === 'ER') {
                confirmText = 'This action will roll forward employees into the offering period being activated.' +
                              ' It will also carry forward any balances they have to this offering period. ' +
                              ' Also, the grant date and grant date FMV will be set for each enrollee in the activated OP.' +
                              ' The results will be very difficult to undo.  Do you wish to continue?';
            }

            $confirm({ text: confirmText}, { size: 'sm' }).then(
                function() {
                    modalAlertService.clearAlerts();
                    vm.hasActivationResults = false;
                    vm.isLoadingModal = true;
                    var promise = vm.opService.saveActivationResults(vm.opService.offeringPeriod.carryForwardFromOP,
                        vm.selectedOfferingPeriodid,
                        vm.opService.offeringPeriod.activateOPProcessType);
                    modalAlertService.createSavingAlert();
                    promise.then(function(result) {
                        modalAlertService.clearAlerts();
                        $uibModalInstance.close(true);
                    });
                    promise.catch(function(errors) {
                        modalAlertService.clearAlerts();
                        modalAlertService.createErrorAlert(errors);
                    });
                    promise.finally(function() {
                        vm.isLoadingModal = false;
                        window.location.reload(true);
                    });
                });
        }
        
    }
})();