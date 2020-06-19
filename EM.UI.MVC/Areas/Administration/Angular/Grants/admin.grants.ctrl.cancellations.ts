namespace admin.grants {
    (function() {
        angular.module('admin.grants').controller('adminGrantsCancellationsController', ctrlFn);

        ctrlFn.$inject = ["grantService", "grantValidationService", "$uibModal", "uiAlertsService", "$scope", "$localStorage", "$state", "$q", "$confirm", 'grantConstants'];
        function ctrlFn(
            grantService,
            grantValidationService,
            $uibModal: ng.ui.bootstrap.IModalService,
            uiAlertsService: IUiAlertsService,
            $scope: ng.IScope,
            $localStorage,
            $state: ng.ui.IStateService,
            $q: ng.IQService,
            $confirm: IConfirmFactory,
            grantConstants: IGrantConstants) {

            var vm = this;
            vm.grantService = grantService;
            vm.constants = grantConstants;
            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

            vm.baseType = function() {
                let optionTypes = [
                    grantConstants.awardOrSecurityType.iso,
                    grantConstants.awardOrSecurityType.nqso,
                    grantConstants.awardOrSecurityType.ssar,
                    grantConstants.awardOrSecurityType.csar,
                    grantConstants.awardOrSecurityType.pnq
                ];

                let awardTypes = [
                    grantConstants.awardOrSecurityType.rsa,
                    grantConstants.awardOrSecurityType.rsp,
                    grantConstants.awardOrSecurityType.rsu,
                    grantConstants.awardOrSecurityType.crsu
                ];

                let perfAwardTypes = [
                    grantConstants.awardOrSecurityType.pssb,
                    grantConstants.awardOrSecurityType.psub,
                    grantConstants.awardOrSecurityType.cpsub,
                    grantConstants.awardOrSecurityType.pssm,
                    grantConstants.awardOrSecurityType.psum,
                    grantConstants.awardOrSecurityType.cpsum
                ];

                let isTimeBasedPIU = (grant: any): boolean => {
                    return grant.awardType === "PIU" && grant.piuVestingType === "Time Based";
                }

                let isPerformanceBasedPIU = (grant: any): boolean => {
                    return grant.awardType === "PIU" && grant.piuVestingType === "Performance Based";
                }

                if (optionTypes.indexOf(vm.grantService.grant.awardType) >= 0) {
                    return vm.constants.baseGrantType.option;
                } else if (awardTypes.indexOf(vm.grantService.grant.awardType) >= 0 || isTimeBasedPIU(vm.grantService.grant)) {
                    return vm.constants.baseGrantType.award;
                } else if (perfAwardTypes.indexOf(vm.grantService.grant.awardType) >= 0 || isPerformanceBasedPIU(vm.grantService.grant)) {
                    return vm.constants.baseGrantType.perfAward;
                } else {
                    return 'unknown';
                }
            };
            vm.selectedCancellations = [];

            vm.gridOptions = {
                columnDefs: [],
                allowCheckboxRemoval: true,
                allowRowClick: vm.safeForReadOnly
            };


            var optionsColDef: uiGrid.IColumnDef[] = [
                {
                    field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "transanctionNumber", displayName: "Transaction Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "clientSequenceNumber", displayName: "Client Seq. Number", enableColumnMenu: false, enableCellEdit: false, type: "text", cellClass: 'grid-align-number-right', width: '*'
                },
                {
                    field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: vm.grantService.formatShareNumber()
                },
                {
                    field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                }
            ];

            var awardsColDef: uiGrid.IColumnDef[] = [
                {
                    field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                },
                {
                    field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: vm.grantService.formatShareNumber()
                },
                {
                    field: "deUsCancelled", displayName: "DE Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: vm.grantService.formatShareNumber()
                },
                {
                    field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
                },
                {
                    field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
                }
            ];

            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
            vm.precision = $localStorage.userProfileLocal.deuPrecision;
            vm.deuCashPrecision = 2;

            // accordion contorls
            vm.infoSection = { open: true };
            vm.detailSection = { open: true };

            vm.toggleAllText = "Collapse All";

            vm.toggleAll = function() {
                if (vm.toggleAllText === "Collapse All") {
                    vm.infoSection.open = vm.detailSection.open = false;
                    vm.toggleAllText = "Expand All";
                } else {
                    vm.infoSection.open = vm.detailSection.open = true;
                    vm.toggleAllText = "Collapse All";
                }
            };

            vm.onClickOfCancellationRow = function(rowEntity) {
                uiAlertsService.clearAlerts();

                var cancellationDetail = window.angular.copy(rowEntity);
                cancellationDetail.vestDate = new Date(cancellationDetail.vestDateForCancelledShares);
                var modalPromise = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Grants/admin.grants.modal.edit.cancellation.detail.html",
                    controller: "adminGrantsUpdateCancellationDetailsController",
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        cancellationInfo: function() {
                            return {
                                id: vm.grantService.grant.id,
                                baseType: vm.baseType(),
                                cancellationDetail: cancellationDetail
                            };
                        }
                    }
                });

                modalPromise.result.then(function(cancellationInfo) {
                    vm.grantService.isInitialized.initialized = false;
                    var simpleCancellationDto = {
                        id: cancellationInfo.cancellationDetail.id,
                        cancellationDate: cancellationInfo.cancellationDetail.cancellationDate,
                        clientSequenceNumber: cancellationInfo.cancellationDetail.clientSequenceNumber,
                        effectiveDate: cancellationInfo.cancellationDetail.effectiveDate
                    };
                    vm.saveCancellationDetailChanges(simpleCancellationDto);
                });
            };

            // update peer group profile
            vm.saveCancellationDetailChanges = function(simpleCancellationDto) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();

                var savePromise;
                if (vm.constants.baseGrantType.award === vm.baseType()) {
                    savePromise = vm.grantService.updateAwardCancellationDetails(vm.grantService.grant.id, simpleCancellationDto);
                } else if (vm.constants.baseGrantType.perfAward === vm.baseType()) {
                    savePromise = vm.grantService.updatePerformanceRsCancellationDetails(vm.grantService.grant.id, simpleCancellationDto);
                } else {
                    savePromise = vm.grantService.updateOptionCancellationDetails(vm.grantService.grant.id, simpleCancellationDto);
                }

                savePromise.then(function(result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    }
                });
                savePromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    vm.grantService.isInitialized.initialized = true;
                });
            };

            vm.deleteCancellations = function() {
                $confirm({ text: 'Selected ' + vm.selectedCancellations.length + ' Cancellation(s) will be deleted. This cannot be reversed.' }, { size: 'sm' })
                    .then(function() {
                        vm.grantService.isInitialized.initialized = false;
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert({
                            type: 'info',
                            message: 'Deleting ' + vm.selectedCancellations.length + ' cancellations records.'
                        });

                        var promises = [];
                        vm.selectedCancellations.forEach(function(cancellation) {
                            if (vm.constants.baseGrantType.award === vm.baseType()) {
                                promises.push(vm.grantService.deleteAwardCancellations(vm.grantService.grant.id,
                                    cancellation.id));
                            } else if (vm.constants.baseGrantType.perfAward === vm.baseType()) {
                                promises.push(vm.grantService.deletePerformanceAwardCancellations(vm.grantService.grant.id,
                                    cancellation.id));
                            } else {
                                promises.push(vm.grantService.deleteOptionCancellations(vm.grantService.grant.id,
                                    cancellation.id));
                            }
                        });

                        $q.all(promises).then(function(results) {
                            var successfulCount = 0;
                            var warnings = [];
                            results.forEach(function(result) {
                                if (result.successfulWithWarnings) {
                                    warnings = warnings.concat(result.warnings);
                                } else if (result.successful) {
                                    successfulCount += 1;
                                }
                            });

                            uiAlertsService.clearAlerts();
                            if (successfulCount === vm.selectedCancellations.length) {
                                uiAlertsService.addNewAlert({
                                    type: 'success',
                                    message: 'Deleted ' + successfulCount + ' cancellation(s).'
                                });
                            } else if (warnings.length > 0) {

                                uiAlertsService.addNewAlert({
                                    type: 'danger',
                                    message: 'Error deleting some or all the cancellation(s). Please see the warnings below.'
                                });

                                warnings.forEach(function(warning) {
                                    uiAlertsService.addNewAlert({
                                        type: 'warning',
                                        message: warning
                                    });
                                });

                            } else {
                                uiAlertsService.addNewAlert({
                                    type: 'danger',
                                    message: 'Error deleting cancellation(s).'
                                });
                            }


                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        },
                            function(err) {
                                uiAlertsService.clearAlerts();
                                uiAlertsService.createErrorAlert(err);
                                vm.grantService.isInitialized.initialized = true;
                            });
                    });
            };


            var openCancellationInput = function() {
                uiAlertsService.clearAlerts();

                if (['unknown'].indexOf(vm.baseType()) > -1) {
                    var modalInstance = $uibModal.open({
                        templateUrl:
                            "/em/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html",
                        controller: "adminCreateGrantsCancellationsController",
                        controllerAs: 'ctrl',
                        size: 'sm',
                        resolve: {
                            cancellationInfo: function() {
                                return {
                                    id: vm.grantService.grant.id,
                                    baseType: vm.baseType()
                                };
                            }
                        }
                    });

                    modalInstance.result.then(function(cancellation) {
                        vm.grantService.isInitialized.initialized = false;
                        var alert: IAlert = {
                            type: "info",
                            message: "Cancelling grant..."
                        };
                        uiAlertsService.addNewAlert(alert);

                        var cancelPromise: ng.IPromise<ISaveResult>;
                        if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise =
                                vm.grantService.cancelOptions(grantService.grant.id, cancellation.cancellationDate);
                        } else if (['RSU', 'RSA', 'RSP', 'CRSU'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise = vm.grantService.cancelRestrictedAwards(vm.grantService.grant.id,
                                cancellation.sharesCancelled,
                                cancellation.cancellationDate);

                        } else if (['PSUM', 'PSUB', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM'].indexOf(vm.grantService.grant
                            .awardType) >=
                            0) {
                            cancelPromise = vm.grantService.cancelPerformanceAwards(vm.grantService.grant.id,
                                cancellation.sharesCancelled,
                                cancellation.cancellationDate);
                        } else if (['PNQ'].indexOf(vm.grantService.grant.awardType) >= 0) {
                            cancelPromise =
                                vm.grantService.cancelPerformanceOptions(vm.grantService.grant.id,
                                    cancellation.cancellationDate);
                        }

                        cancelPromise.then(function(resp) {
                            uiAlertsService.clearAlerts();
                            if (!resp.successful) {
                                uiAlertsService.createErrorAlert(resp.errors[0]);
                                return;
                            }

                            alert = {
                                type: "success",
                                message: "Grant cancellation successful ..."
                            };
                            uiAlertsService.addNewAlert(alert);

                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        });

                        cancelPromise.catch(function(err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                            vm.grantService.isInitialized.initialized = true;
                        });
                    });
                } else {
                    $state.go("Cancellations.NewCancellation");
                }
            };

            vm.createNewCancellation = function() {
                if (vm.baseType() === 'option' && vm.grantService.grant.awardType === 'ISO') {
                    vm.grantService.isInitialized.initialized = false;
                    var isValidPromise = vm.grantService.validateIso422d(vm.grantService.grant.id);
                    isValidPromise.then(function(result) {
                        uiAlertsService.clearAlerts();
                        if (result) {
                            if (result.value) {
                                vm.showWarningForIso422NonCompliance();
                            } else {
                                vm.grantService.isInitialized.initialized = true;
                                openCancellationInput();
                            }
                        }
                    });
                    isValidPromise.catch(function(err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                    isValidPromise.finally(function() {
                        vm.grantService.isInitialized.initialized = true;
                    });
                } else {
                    openCancellationInput();
                }
            };

            vm.showWarningForIso422NonCompliance = function() {
                if (vm.baseType() === 'option' && vm.grantService.grant.awardType === 'ISO') {
                    $uibModal.open({
                        templateUrl:
                            '/em/Areas/Administration/Angular/Grants/admin.grants.modal.warningForIso422Cancellation.html',
                        controller: 'adminGrantsIso4ddValidationCancellationWarningCtrl',
                        controllerAs: 'ctrl',
                        size: 'sm'
                    });
                }
            };

            var initializeCancellationDetails = function() {
                if (!angular.isUndefined(vm.grantService.grant.cancellations) && vm.grantService.grant.cancellations.length > 0) {
                    if (vm.baseType() === vm.constants.baseGrantType.award) {
                        vm.grantService.grant.cancellations.forEach(function(item) {
                            var segments = [];

                            vm.grantService.grant.vestingSchedules.forEach(function(schedule) {
                                schedule.vestingSegments.forEach(function(segment) {
                                    segments.push(segment);
                                });
                            });
                            item.isEventTrue = segments.filter(function(segment) {
                                return segment.processed && segment.vestDate === item.vestDateForCancelledShares;
                            }).length >
                                0;
                        });
                    } else if (vm.baseType() === vm.constants.baseGrantType.perfAward || (vm.baseType() === vm.constants.baseGrantType.option && vm.grantService.grant.awardType === 'PNQ')) {
                        var cycles;
                        if (['PSSB', 'PSUB', 'CPSUB', 'PNQ'].indexOf(vm.grantService.grant.awardType) >= 0 ||
                            (vm.grantService.grant.awardType === 'PIU' && vm.grantService.grant.performanceAwardType === 'Banking')) {
                            cycles = [];
                            vm.grantService.grant.performanceCycleSegments.forEach(function(cycle) {
                                var segments = cycle.performanceMetricSegments.filter(function(seg) {
                                    return seg.processedDate && seg.processedDate !== null && seg.metricCancelledShares && seg.metricCancelledShares > 0;
                                });

                                if (segments && segments.length > 0) {
                                    segments.forEach(function(seg) {
                                        cycles.push({
                                            cycleNumber: cycle.cycleNumber,
                                            metricNumber: seg.metricNumber,
                                            systemEntryDate: new Date(seg.processedDate).toTimeString(),
                                            processed: false
                                        });
                                    });
                                }
                            });

                            vm.grantService.grant.cancellations.forEach(function(item) {
                                item.isEventTrue = false;
                                cycles.forEach(function(cycle) {
                                    if (!item.isEventTrue) {
                                        if (cycle.systemEntryDate === item.systemEntryDate.toTimeString() && !cycle.processed) {
                                            cycle.processed = true;
                                            item.isEventTrue = true;
                                        }
                                    }
                                });
                            });
                        } else {
                            vm.grantService.grant.cancellations.forEach(function(item) {
                                cycles = [];
                                vm.grantService.grant.performanceCycleSegments.filter(function(cycle) {
                                    cycles.push({
                                        vestDate: cycle.vestDate,
                                        processed: cycle.performanceMetricSegments.filter(function(seg) {
                                            return seg.processedDate && seg.processedDate !== null;
                                        }).length >
                                            0
                                    });
                                });

                                item.isEventTrue = cycles.filter(function(cycle) {
                                    return cycle.processed && cycle.vestDate === item.vestDateForCancelledShares;
                                }).length >
                                    0;
                            });
                        }
                    }
                    if ([vm.constants.baseGrantType.option].indexOf(vm.baseType()) >= 0) {
                        vm.gridOptions.columnDefs = optionsColDef;
                    } else if ([vm.constants.baseGrantType.award, vm.constants.baseGrantType.perfAward].indexOf(vm.baseType()) >= 0) {

                        var isStockDeu = vm.grantService.grant.dividendEquivalents.some(function(item) {
                            return item.payoutType === 'Stock';
                        });

                        vm.grantService.grant.dividenEquivalentIsStockDeuAvailable = vm.grantService.grant.dividendEquivalents.length === 0 || isStockDeu;

                        if (!vm.grantService.grant.dividenEquivalentIsStockDeuAvailable) {
                            awardsColDef.splice(3, 1, { field: "deUsCashCancelled", displayName: "DE Cash Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: 'customCurrency' });
                        }
                        vm.gridOptions.columnDefs = awardsColDef;
                    } else {
                        return;
                    }
                    var cancellations = angular.copy(vm.grantService.grant.cancellations);
                    cancellations.forEach(function(item) {
                        item.isCheckboxRemoved = item.isEventTrue;
                    });
                    vm.gridOptions.data = cancellations;
                }
                vm.grantService.isInitialized.initialized = true;
            };

            initializeCancellationDetails();

            $scope.$on('grantDataReady', function() {
                vm.grantService.isInitialized.initialized = false;
                initializeCancellationDetails();
            });
        }
    })();
}