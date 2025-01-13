(function () {
    angular.module("admin.transactions").controller("adminTransactionsBankingCycleMainController", serviceFn);

    serviceFn.$inject = ["bankingCycleService", "$window", "$scope", "uiAlertsService", "$confirm", "$state", "$q", "$localStorage"];

    function serviceFn(bankingCycleService, $window, $scope, uiAlertsService, $confirm, $state, $q, $localStorage) {
        var vm = this;
        vm.bankingCycleService = bankingCycleService;
        vm.pageName = "Events";
        vm.localStorage = $localStorage;

        vm.datasourcepromise = getDataSourcePromise();

        vm.selectedRows = [];

        vm.spinnerStatus = { active: false };

        vm.viewDetail = function (rowEntity) {
            let type = rowEntity.awardType.replace('H', 'B');
            let url = "/em/Administration/Grants/Detail/" + type + "/" + rowEntity.awardId;     
            if (rowEntity.awardType === "PIU") {
                url = "/em/Administration/Grants/Detail/P" + rowEntity.awardType + "/" + rowEntity.awardId; 
            }
            $window.open(url, '_blank');
        }

        vm.maskingRestrictions = vm.localStorage.userProfileLocal.maskingRestrictions;

        vm.columnDefs = [
            ...(!(vm.maskingRestrictions.includes('f_FIRST NAME') || vm.maskingRestrictions.includes('f_LAST NAME')) ? [{ field: 'name', displayName: 'NAME', visible: true }] : []),
            ...(!vm.maskingRestrictions.includes('f_PARTICIPANT ID') ? [{ field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true }] : []),
            { field: 'grantNumberWithPrefixAndSuffix', displayName: 'GRANT NUMBER', visible: true },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' } },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'beginDate', displayName: 'BEGIN DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'endDate', displayName: 'END DATE', visible: true, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'metricName', displayName: 'METRIC NAME', visible: true },
            { field: 'eventTargetShares', displayName: 'EVENT TARGET SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.bankingCycleService.formatShareNumber() },
            { field: 'finalPerformanceFactor', displayName: 'FINAL PERF FACTOR', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header' },
            { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.bankingCycleService.formatShareNumber() },
            { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.bankingCycleService.formatShareNumber() },
            { field: 'totalShares', displayName: 'SHARES AFTER FACTOR APPLIED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.bankingCycleService.formatShareNumber() }
        ];

        vm.actionList = [
        {
            displayName: 'DELETE SELECTED',
            action: resetBankingEvents,
            disabled: true,
            safeForReadOnly: false
        }
        ];

        // add isCheckboxRemoved to the data resolved, this can also be done through transformer()
        function getDataSourcePromise() {
            var listPromise = $q.defer();
            var getPromise = bankingCycleService.getProcessedBankings();
            getPromise.then(function(result) {
                var dataList = result.data;
                dataList.forEach(function(item) {
                    item.isCheckboxRemoved = !item.deleteFlag;
                });
                listPromise.resolve(dataList);
            });
            getPromise.catch(function(err) {
                listPromise.reject(err);
            });

            return listPromise.promise;
        }

        function resetBankingEvents () {

            $confirm({ text: 'Deleting the selected event(s) cannot be reversed. Continue?' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + vm.selectedRows.length + ' event(s)...'
                }
                uiAlertsService.addNewAlert(alert);

                var promise = bankingCycleService.resetBankingevents(vm.selectedRows);
                promise.then(function (results) {

                    uiAlertsService.clearAlerts();
                    if (results.awardNumberProcessed.length > 0 && results.awardNumberProcessed.length === vm.selectedRows.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted the selected event(s) successfully.';
                        uiAlertsService.addNewAlert(alert);

                    } else {

                        // handling warning delete case
                        if (results.awardNumberProcessed.length > 0) {

                            alert.type = 'success';
                            alert.message = 'Deleted ' + results.awardNumberProcessed.length + ' selected event(s) successfully.';
                            uiAlertsService.addNewAlert(angular.copy(alert));

                            var failCount = vm.selectedRows.length - results.awardNumberProcessed.length;
                            alert.type = "warning";
                            alert.message = "Could not delete " + failCount + " grant(s) due to errors.";
                            uiAlertsService.addNewAlert(angular.copy(alert));
                        }

                        // handling failed delete cases
                        var newerBankingErrorBuffer = "";
                        var vestingErrorBuffer = "";

                        var bankingErrorMsg =
                            "Banking cycle newer than the current banking cycle is already processed. Can only delete the latest processed.";
                        var vestingErrorMsg =
                            "Vesting event for the banking cycle is already processed. Cannot delete the banking cycle in this case.";

                        var restrictedAwardErrorsObj = results.processingRestrictedAwardErrors;
                        var optionsErrorsObj = results.processingOptionsErrors;
                        var vestingErrorCount = 0;
                        var bankingErrorCount = 0;

                        // for rs award
                        for (var awardNumber in restrictedAwardErrorsObj) {
                            if (restrictedAwardErrorsObj.hasOwnProperty(awardNumber)) {
                                var rsErrorAry = restrictedAwardErrorsObj[awardNumber];

                                rsErrorAry.forEach(function (rsError) {
                                    if (rsError.charAt(0) === 'V') {
                                        vestingErrorCount++;
                                    } else {
                                        bankingErrorCount++;
                                    }
                                });

                                if (vestingErrorCount > 0) {
                                    vestingErrorBuffer += awardNumber + ", ";
                                }

                                if (bankingErrorCount > 0) {
                                    newerBankingErrorBuffer += awardNumber + ", ";
                                }
                            }

                        }

                        vestingErrorCount = 0;
                        bankingErrorCount = 0;

                        // for performance option - PNQ
                        for (var optionNumber in optionsErrorsObj) {
                            if (optionsErrorsObj.hasOwnProperty(optionNumber)) {
                                var optionErrorAry = optionsErrorsObj[optionNumber];

                                optionErrorAry.forEach(function(optionError) {
                                    if (optionError.charAt(0) === 'V') {
                                        vestingErrorCount++;
                                    } else {
                                        bankingErrorCount++;
                                    }
                                });
                            }
                            
                            if (vestingErrorCount > 0) {
                                vestingErrorBuffer += optionNumber + ", ";
                            }

                            if (bankingErrorCount > 0) {
                                newerBankingErrorBuffer += optionNumber + ", ";
                            }
                        }

                        // reconstruct the buffer, add a period, show messages
                        if (newerBankingErrorBuffer.length > 0) {
                            let bufferArray = newerBankingErrorBuffer.split('');
                            bufferArray.splice(-2, 2, '.', ' ');
                            newerBankingErrorBuffer = "For grant number(s): " + bufferArray.join('') + bankingErrorMsg;
                            alert.type = "danger";
                            alert.message = newerBankingErrorBuffer;
                            uiAlertsService.addNewAlert(angular.copy(alert));
                        }

                        if (vestingErrorBuffer.length > 0) {
                            let bufferArray = vestingErrorBuffer.split('');
                            bufferArray.splice(-2, 2, '.', ' ');
                            vestingErrorBuffer = "For grant number(s): " + bufferArray.join('') + vestingErrorMsg;
                            alert.type = "danger";
                            alert.message = vestingErrorBuffer;
                            uiAlertsService.addNewAlert(angular.copy(alert));
                        }

                    }


                });
                promise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    $state.reload();
                    vm.spinnerStatus.active = false;
                });
            });
        }


        $scope.$watch(function() {
            return vm.selectedRows;
        }, function () {

            vm.actionList[0].disabled = vm.selectedRows.length === 0;
        });



    }
})();