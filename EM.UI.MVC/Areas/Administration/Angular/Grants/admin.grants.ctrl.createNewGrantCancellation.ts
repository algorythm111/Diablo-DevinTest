namespace admin.grants {
    (function() {
        'use strict';

        angular.module('admin.grants').controller('adminGrantsCreateNewCancellationController', ctrlFn);

        ctrlFn.$inject = [
            'grantService', 'validationService', '$scope', '$state', 'uiAlertsService', '$confirm', '$timeout', '$uibModal', 'grantConstants'
        ];


        function ctrlFn(
            grantService,
            validationService,
            $scope,
            $state: ng.ui.IStateService,
            uiAlertsService: IUiAlertsService,
            $confirm: IConfirmFactory,
            $timeout: ng.ITimeoutService,
            $uibModal: ng.ui.bootstrap.IModalService,
            grantConstants: IGrantConstants) {

            var vm = this;

            vm.grantService = grantService;
            vm.constants = grantConstants;

            if (!vm.grantService.grant.awardType) {
                $state.go('Cancellations');
                return;
            }

            vm.valSvc = validationService;
            //set validation context
            vm.validationContext = {};
            vm.validationContext.createNewCancellationForm = true;
            vm.validationContext.isValid = function() {
                return vm.validationContext.createNewCancellationForm;
            };


            //set cancellation Reason
            var setCancellationReason = function(item) {
                if (item.cancelShares > 0 && [vm.constants.baseGrantType.option, vm.constants.baseGrantType.perfOption].indexOf(vm.baseType()) >= 0) {
                    if (vm.cancellation.cancellationDate >= item.vestDate) {
                        item.cancellationReason = vm.constants.cancellationReason.cancellation;
                        item.expenseTreatment = null;
                    } else if (item.cancellationReason === vm.constants.cancellationReason.termination) {
                        item.expenseTreatment = null;
                    }

                }
            };

            //modify vesting segments with new column
            var populateVestingRecordsForCancellation = function(cancel, apply) {

                vm.enteredCancellationPercentage = vm.enteredCancellationPercentage === null ? 0 : vm.enteredCancellationPercentage;

                //variable to hold deu dates
                var deuDisabled = {};

                var isOption = vm.baseType() === vm.constants.baseGrantType.option || vm.baseType() === vm.constants.baseGrantType.perfOption;

                vm.grantService.grant.repurchases.forEach(x => {
                    if (!vm.cancellation.repurchaseLatestDate || vm.cancellation.repurchaseLatestDate < new Date(x.repurchasedate)) {
                        vm.cancellation.repurchaseLatestDate = new Date(x.repurchasedate);
                    }
                });

                //modify vesting segments with new column
                vm.cancellation.vestingSegments.forEach(function(item) {

                    item.exercised = item.exercised || 0;
                    item.cancelShares = item.cancelShares || 0;

                    var availableShares = item.shares - item.cancelledShares;
                    if (isOption) {
                        availableShares = availableShares - item.exercised;
                        setCancellationReason(item);
                    }

                    if (isOption) {
                        item.disabled = availableShares <= 0;
                    } else {
                        item.disabled = item.processed || item.vestDate < vm.cancellation.cancellationDate || item.vestDate <= vm.cancellation.repurchaseLatestDate;
                    }


                    if (item.disabled) {
                        if (!cancel && !apply) {
                            item.vested = availableShares;
                        } else if (cancel && !apply) {
                            item.vested = availableShares;
                        } else if (!cancel && apply) {
                            item.vested = availableShares;
                        }
                        item.cancelShares = 0;
                        item.continueToVest = 0;
                        item.cancellationReason = null;
                    } else {
                        item.vested = 0;
                        if (!cancel && !apply) {
                            item.cancelShares = 0;
                            item.continueToVest = availableShares;
                        } else if (cancel && !apply) {
                            item.continueToVest = availableShares - item.cancelShares;
                        } else if (!cancel && apply) {
                            item.cancelShares = Math.round((availableShares) * vm.enteredCancellationPercentage / 100);
                            item.continueToVest = availableShares - item.cancelShares;
                            setCancellationReason(item);
                        }
                    }

                    item.unvested = item.disabled ? 0 : availableShares;
                    if (item.unvested < 0 || item.unvested + item.continueToVest === 0) {
                        item.disabled = true;
                    }

                    deuDisabled[item.vestDate.toLocaleDateString()] = item.disabled;

                });

                vm.cancellation.deuCancellations.forEach(function(deu) {
                    var isCashDeu = _.some<any>(deu.vestingSegments, function(item) { return item.cashDeu > 0; });
                    deu.cashOrStockDeu = isCashDeu === true ? vm.constants.cashDeuType : vm.constants.stockDeuType;
                    deu.vestingSegments.forEach(function(item) {
                        item.cashOrStockDeu = deu.cashOrStockDeu;
                        var availableShares = item.shares - item.cancelledShares;
                        var availableCash = item.cashDeu - item.cancelledCash;  // double check the calculation here once we have a cancellation of cash
                        var availableCashInterest = item.cashDeuInterest - item.cancelledCashInterest;

                        item.disabled = deuDisabled[item.vestDate.toLocaleDateString()];
                        if (item.disabled) {
                            if ((!cancel && !apply) || (cancel && !apply) || (!cancel && apply)) {
                                item.vested = availableShares;
                                item.vestedCash = availableCash;
                            }
                            item.cancelShares = 0;
                            item.cancelCash = 0;
                            item.continueToVest = 0;
                            item.continueToVestCash = 0;
                        } else {
                            item.vested = 0;
                            item.vestedCash = 0;
                            if (!cancel && !apply) {
                                item.cancelShares = 0;
                                item.cancelCash = 0;
                                item.continueToVest = availableShares;
                                item.continueToVestCash = Math.round(availableCash * 100) / 100 || 0;
                            } else if (cancel && !apply) {
                                item.continueToVest = availableShares;
                                item.continueToVestCash = Math.round(availableCash * 100) / 100 || 0;
                            } else if (!cancel && apply) {
                                if (vm.enteredCancellationPercentage === 100) {
                                    item.cancelCash = availableCash;
                                    // when deleting the 100% we need to round down so we don't cancel $.01 too many
                                    item.cancelCashInterest = Math.floor(availableCashInterest * 100) / 100 || 0;
                                } else {
                                    item.cancelCash = parseFloat(((availableCash) * vm.enteredCancellationPercentage / 100).toFixed(2));
                                    item.cancelCashInterest = vm.calculateInterestToCancel(availableCashInterest, vm.enteredCancellationPercentage / 100);
                                }
                                item.cancelShares = Math.round((availableShares) * vm.enteredCancellationPercentage / 100);
                                item.continueToVest = availableShares - item.cancelShares;
                                item.continueToVestCash = Math.round((availableCash - item.cancelCash) * 100) / 100;
                            }
                        }

                        if (deu.cashOrStockDeu === vm.constants.stockDeuType) {
                            item.unvested = item.disabled ? 0 : availableShares;
                            if (item.unvested < 0 || item.unvested + item.continueToVest === 0) {
                                item.disabled = true;
                            }
                        } else {
                            item.unvestedCash = parseFloat((item.disabled ? 0 : availableCash).toFixed(2));
                            if (item.unvestedCash < 0 || item.unvestedCash + item.continueToVestCash === 0) {
                                item.disabled = true;
                            }
                        }
                    });
                });
            };

            var cancellationDateValidation = function(effectiveDateCheck, populate) {
                uiAlertsService.clearAlerts();
                var cancellationDateField = $scope.createNewCancellationForm.cancellationDate;
                var effectiveDateField = $scope.createNewCancellationForm.effectiveDate;
                if (!cancellationDateField.$valid && !effectiveDateField.$valid) {
                    validationService.setFieldDirty(cancellationDateField);
                    cancellationDateField.$valid = false;
                    validationService.setFieldDirty(effectiveDateField);
                    effectiveDateField.$valid = false;
                    return;
                }

                var cancellationDate = new Date(vm.cancellation.cancellationDate);
                var effectiveDate = new Date(vm.cancellation.effectiveDate);

                var alert = {} as IAlert;
                if (effectiveDateCheck && cancellationDate > effectiveDate) {
                    alert.type = 'danger';
                    alert.message = 'Effective date should be greater than or equal to Cancellation date.';
                    uiAlertsService.addNewAlert(alert);
                    return;
                }

                if (!effectiveDateCheck && cancellationDate < vm.cancellation.vestingAsOfdate) {
                    alert.type = 'danger';
                    alert.message = 'Cancellation date should be greater than or equal to Vesting schedule as of date.';
                    uiAlertsService.addNewAlert(alert);
                    return;
                }

                if (!effectiveDateCheck && cancellationDate <= vm.cancellation.repurchaseLatestDate) {
                    alert.type = 'danger';
                    alert.message = 'Cancellation date should be greater than Repurchase date.';
                    uiAlertsService.addNewAlert(alert);
                    return;
                }

                //call to modify the vesting segments with new column
                if (populate) {
                    populateVestingRecordsForCancellation(true, false);
                }

            };

            vm.baseType = function() {
                let optionTypes = [
                    vm.constants.awardOrSecurityType.iso,
                    vm.constants.awardOrSecurityType.nqso,
                    vm.constants.awardOrSecurityType.ssar,
                    vm.constants.awardOrSecurityType.csar
                ];

                let awardTypes = [
                    vm.constants.awardOrSecurityType.rsa,
                    vm.constants.awardOrSecurityType.rsp,
                    vm.constants.awardOrSecurityType.rsu,
                    vm.constants.awardOrSecurityType.crsu
                ];

                let perfAwardTypes = [
                    vm.constants.awardOrSecurityType.pssb,
                    vm.constants.awardOrSecurityType.psub,
                    vm.constants.awardOrSecurityType.cpsub,
                    vm.constants.awardOrSecurityType.pssm,
                    vm.constants.awardOrSecurityType.psum,
                    vm.constants.awardOrSecurityType.cpsum
                ];

                let isTimeBasedPIU = (grant: any): boolean => {
                    return grant.awardType === 'PIU' && grant.piuVestingType === 'Time Based';
                }

                let isPerformanceBasedPIU = (grant: any): boolean => {
                    return grant.awardType === 'PIU' && grant.piuVestingType === 'Performance Based';
                }

                if (optionTypes.indexOf(vm.grantService.grant.awardType) >= 0) {
                    return vm.constants.baseGrantType.option;
                } else if (awardTypes.indexOf(vm.grantService.grant.awardType) >= 0 || isTimeBasedPIU(vm.grantService.grant)) {
                    return vm.constants.baseGrantType.award;
                } else if (perfAwardTypes.indexOf(vm.grantService.grant.awardType) >= 0 || isPerformanceBasedPIU(vm.grantService.grant)) {
                    return vm.constants.baseGrantType.perfAward;
                } else {
                    return vm.constants.baseGrantType.perfOption;
                }
            };

            vm.showWarningForBanking = function() {

                if ([vm.constants.baseGrantType.perfAward, vm.constants.baseGrantType.perfOption].indexOf(vm.baseType()) >= 0) {
                    if ([vm.constants.awardOrSecurityType.pssb, vm.constants.awardOrSecurityType.psub,
                    vm.constants.awardOrSecurityType.cpsub, vm.constants.awardOrSecurityType.pnq]
                        .indexOf(vm.grantService.grant.awardType) >= 0) {
                        $uibModal.open({
                            templateUrl:
                                '/em/Areas/Administration/Angular/Grants/admin.grants.modal.warningForBanking.html',
                            controller: 'adminGrantsBankingCancellationWarningCtrl',
                            controllerAs: 'ctrl',
                            size: 'sm'
                        });
                    }
                }
            };

            //get cancellation data
            var initPartialCancellationData = function() {

                vm.showWarningForBanking();

                //get cancelled DEU details 
                vm.grantService.isInitialized.initialized = false;
                vm.exitSelected = false;

                vm.enteredCancellationPercentage = 0;
                vm.cancellation = {};
                vm.originalCancellations = [];
                vm.reasonOptions = [];
                vm.expenseTreatments = [];

                //get cancellation Reasons
                switch (vm.baseType()) {
                    case vm.constants.baseGrantType.option:
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.cancellation);
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.termination);
                        break;
                    case vm.constants.baseGrantType.perfAward:
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.cancellation);
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.performance);
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.termination);
                        break;
                    case vm.constants.baseGrantType.perfOption:
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.cancellation);
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.performance);
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.termination);
                        break;
                    default:
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.cancellation);
                        vm.reasonOptions.unshift(vm.constants.cancellationReason.termination);
                        break;
                }

                vm.expenseTreatments = vm.constants.expenseTreatments;

                //get today's date
                var d = new Date();
                var today = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                vm.cancellation.cancellationDate = vm.cancellation.effectiveDate = today;


                if (vm.grantService.grant.cancellations.length > 0) {
                    //get original cancellation if any and sort
                    vm.originalCancellations = angular.copy(vm.grantService.grant.cancellations);

                    //map only required data
                    vm.originalCancellations = vm.originalCancellations.map(function(item) {
                        return {
                            id: item.id,
                            vestDate: new Date(item.vestDateForCancelledShares),
                            sharesCancelled: item.sharesCancelled
                        };
                    });

                    //sort cancellations based on vest date
                    vm.originalCancellations.sort(function(a, b) {
                        return a.vestDate - b.vestDate;
                    });
                }

                //get copy the latest vesting schedule
                vm.cancellation.vestingSegments =
                    angular.copy(vm.grantService.grant.vestingSchedules[vm.grantService.grant.vestingSchedules.length - 1]
                        .vestingSegments);


                //set the date for vesting segments and set already cancelled to 0
                vm.cancellation.vestingSegments.forEach(function(item) {
                    item.vestDate = new Date(item.vestDate);
                    item.cancelledShares = 0;
                });

                //iterate through the vesting schedules and determine vested shares based on historical cancellation
                if (vm.originalCancellations.length > 0) {
                    var cancelled = 0;
                    if (vm.cancellation.vestingSegments.length === 1) {
                        cancelled = vm.originalCancellations.reduce(function(a, b) {
                            return a + b.sharesCancelled;
                        }, 0);
                        vm.cancellation.vestingSegments[0].cancelledShares = cancelled;
                    } else {
                        for (let i = 0; i < vm.cancellation.vestingSegments.length; i++) {
                            var arr: any[] = [];
                            if (i === 0 && i + 1 <= vm.cancellation.vestingSegments.length) {
                                arr = vm.originalCancellations.filter(function(item) {
                                    return item.vestDate < vm.cancellation.vestingSegments[i + 1].vestDate;
                                });
                            } else if (i > 0 && i + 1 < vm.cancellation.vestingSegments.length) {
                                arr = vm.originalCancellations.filter(function(item) {
                                    return vm.cancellation.vestingSegments[i].vestDate <= item.vestDate &&
                                        item.vestDate < vm.cancellation.vestingSegments[i + 1].vestDate;
                                });
                            } else {
                                arr = vm.originalCancellations.filter(function(item) {
                                    return vm.cancellation.vestingSegments[i].vestDate <= item.vestDate;
                                });
                            }

                            if (arr.length > 0) {
                                cancelled = arr.reduce(function(a, b) { return a + b.sharesCancelled; }, 0);
                                vm.cancellation.vestingSegments[i].cancelledShares = cancelled;
                            } else {
                                vm.cancellation.vestingSegments[i].cancelledShares = 0;
                            }
                        }
                    }
                }


                //get data for exercise
                if ([vm.constants.baseGrantType.option, vm.constants.baseGrantType.perfOption].indexOf(vm.baseType()) >= 0) {
                    var exercised = angular.copy(vm.grantService.grant.exercisedShares);
                    exercised = exercised || 0;
                    vm.cancellation.vestingSegments.forEach(function(item) {
                        item.vestDate = new Date(item.vestDate);
                        var shares = item.shares || 0;
                        var optionCancelled = item.cancelled || 0;
                        var available = shares - optionCancelled;
                        item.exercised = available <= exercised ? available : exercised;
                        exercised = exercised - item.exercised;
                    });
                }


                //get vesting as of date
                vm.cancellation.vestingAsOfdate = new Date(vm.grantService.grant.vestingSchedules[vm.grantService.grant.vestingSchedules.length - 1].vestingStart);


                //get deu cancellation
                var deuCancelPromise =
                    vm.grantService.getDeuCancellationDetails(vm.grantService.grantId, vm.cancellation.vestingAsOfdate);

                deuCancelPromise.then(function(result) {
                    vm.cancellation.deuCancellations = result.data;
                    vm.cancellation.deuCancellations.forEach(function(item) {
                        item.recordDate = new Date(item.recordDate);
                        item.vestingSegments.forEach(function(segment) {
                            segment.vestDate = new Date(segment.vestDate);
                        });
                    });
                    populateVestingRecordsForCancellation(false, false);
                });
                deuCancelPromise.catch(function() {
                    uiAlertsService.clearAndError('Cancellation Save', 'Error while getting DEU vesting schedule and DEU cancellation details.');
                });
                deuCancelPromise.finally(function() {
                    vm.grantService.isInitialized.initialized = true;
                });

            };


            //call initialize
            initPartialCancellationData();

            //on change of cancellation data when focus out
            vm.onChangeCancellationDate = function() {
                $timeout(function() {
                    vm.cancellation.effectiveDate = angular.copy(vm.cancellation.cancellationDate);

                    var segments = vm.cancellation.vestingSegments.filter(function(item) {
                        return item.vestDate <= vm.cancellation.cancellationDate &&
                            (item.cancellationReason &&
                                item.cancellationReason !== vm.constants.cancellationReason.cancellation ||
                                item.expenseTreatment);
                    });

                    segments.forEach(function(segment) {
                        if (segment.cancelShares > 0) {
                            segment.cancellationReason = vm.constants.cancellationReason.cancellation;
                            segment.expenseTreatment = null;
                        }
                    });

                    cancellationDateValidation(false, true);
                }, 0);
            };

            //on change of effective data when focus out
            vm.onChangeEffectiveDate = function() {
                $timeout(function() {
                    cancellationDateValidation(true, true);
                }, 0);
            };

            //when apply changes is clicked
            vm.applyChanges = function() {
                uiAlertsService.clearAlerts();
                vm.enteredCancellationPercentage = vm.enteredCancellationPercentage === null ? 0 : vm.enteredCancellationPercentage;
                $confirm({
                    text:
                        'Applying the changes will override Cancel/Forfeit and recalculate Continue to Vest based on the values in Cancellation date and Cancellation Percentage (%) fields.'
                },
                    { size: 'sm' })
                    .then(function() {
                        //call to modify the vesting segments with new column
                        populateVestingRecordsForCancellation(false, true);
                    });
            };


            //on cancellation change index
            vm.onCancellationChange = function(index) {
                var segment = vm.cancellation.vestingSegments[index];
                segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancelShares || 0);

                if (segment && (segment.cancelShares || 0) === 0) {
                    segment.cancellationReason = null;
                    segment.expenseTreatment = null;
                }

                setCancellationReason(segment);

                segment.calculatedPercentage = vm.calculateCancellationPercentage(segment.cancelShares, segment.unvested);
                if (vm.cancellation.deuCancellations && vm.cancellation.deuCancellations.length > 0) {
                    vm.cancelDeuBasedOnPercentage(index, segment.calculatedPercentage);
                }
            };

            vm.onCancellationReasonChange = function(index) {
                var segment = vm.cancellation.vestingSegments[index];
                if (segment &&
                    [
                        vm.constants.cancellationReason.expiration, vm.constants.cancellationReason.performance,
                        vm.constants.cancellationReason.termination
                    ].indexOf(segment.cancellationReason) >=
                    0) {
                    segment.expenseTreatment = null;
                }
            };

            //on deu cancellation change index
            vm.onDeuCancellationChange = function(deuId, index) {
                var deu = vm.cancellation.deuCancellations.find(function(item) {
                    return item.id === deuId;
                });

                if (deu) {
                    var segment = deu.vestingSegments[index];
                    var availableCashInterest = segment.cashDeuInterest - segment.cancelledCashInterest;
                    if (deu.cashOrStockDeu === vm.constants.stockDeuType) {
                        segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancelShares || 0);
                    } else {
                        segment.continueToVestCash = Math.round(((segment.unvestedCash || segment.cashDeu) - (segment.cancelCash || 0)) * 100) / 100 || 0;
                        // if deu cancellation manually entered, recalculate the interest to cancel based on that amount
                        segment.calculatedPercentage =
                            vm.calculateCancellationPercentage(segment.cancelCash, segment.unvestedCash);
                        if (segment.calculatedPercentage === 1) {
                            // when deleting the 100% we need to round down so we don't cancel $.01 too many
                            segment.cancelCashInterest = Math.floor(availableCashInterest * 100) / 100 || 0;
                        } else {
                            segment.cancelCashInterest = vm.calculateInterestToCancel(availableCashInterest, segment.calculatedPercentage);
                        }
                    }

                }
            };

            //on deu cancellation changed based on percentage
            vm.cancelDeuBasedOnPercentage = function(index, percentage) {
                if (vm.cancellation.deuCancellations && vm.cancellation.deuCancellations.length > 0) {
                    vm.cancellation.deuCancellations.forEach(function(deu) {
                        var segment = deu.vestingSegments[index];
                        var availableCashInterest = segment.cashDeuInterest - segment.cancelledCashInterest;
                        segment.cancelShares = Math.round(segment.unvested * percentage);
                        segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancelShares || 0);

                        if (percentage === 1) {
                            segment.cancelCash = segment.unvestedCash;
                            // when deleting the 100% we need to round down so we don't cancel $.01 too many
                            segment.cancelCashInterest = Math.floor(availableCashInterest * 100) / 100 || 0;
                            segment.continueToVestCash = 0;
                        } else {
                            segment.cancelCash = parseFloat(((segment.unvestedCash * percentage)).toFixed(2));
                            segment.cancelCashInterest = vm.calculateInterestToCancel(availableCashInterest, percentage);
                            segment.continueToVestCash =
                                Math.round(((segment.unvestedCash || segment.cashDeu) - (segment.cancelCash || 0)) * 100) / 100 || 0;
                        }

                    });
                }
            };

            vm.calculateCancellationPercentage = function(amountToCancel, totalAmount) {
                if (totalAmount === 0) {
                    return 0;
                } else {
                    return (amountToCancel || 0) / totalAmount;
                }
            };

            vm.calculateInterestToCancel = function(interestAmount, percentage) {
                // round to 2 decimals using 5/4 rule
                return Math.round((interestAmount * percentage) * 100) / 100 || 0;

            };

            //save change and exit
            vm.ProcessCancellationsAndExit = function() {
                vm.exitSelected = true;
                vm.persistCancellation();
            };

            //persist logic and validation
            vm.persistCancellation = function() {
                uiAlertsService.clearAndSaving();
                var cancellationDate = new Date(vm.cancellation.cancellationDate);
                var effectiveDate = new Date(vm.cancellation.effectiveDate);

                if (cancellationDate < vm.cancellation.vestingAsOfdate) {
                    uiAlertsService.clearAndError('Cancellation', 'Cancellation date should be greater than or equal to Vesting schedule as of date.');
                    return;
                }

                if (cancellationDate > effectiveDate) {
                    uiAlertsService.clearAndError('Cancellation', 'Effective date should be greater than or equal to Cancellation date.');
                    return;
                }

                var total = vm.cancellation.vestingSegments.reduce(function(a, b) { return a + b.cancel; }, 0);
                if (total === 0) {
                    uiAlertsService.clearAndError('Cancellation', 'There are no shares to cancel.');
                    return;
                }

                //validate vesting segments
                var errorMessages = [];
                var errorMessage: { title?: string, msg?: string } = {};
                var cancelSegmentValid = true;
                var noAwardCancellationDates = [];
                vm.cancellation.vestingSegments.forEach(function(segment) {
                    if (segment.cancelShares === 0) {
                        noAwardCancellationDates.push(segment.vestDate.toLocaleDateString());
                    }
                    if (segment && !segment.disabled && (segment.cancelShares === undefined || (segment.cancelShares || 0) > (segment.unvested || 0))) {
                        errorMessage = {
                            title: 'Cancellation Vesting segment',
                            msg: 'Cancel/Forfeit should be in the range of 0 and ' + segment.unvested + ' for the vest date - ' + segment.vestDate.toLocaleDateString() + '.'
                        };
                        errorMessages.push(errorMessage);
                        cancelSegmentValid = false;
                    }
                    if (segment && !segment.disabled && segment.cancelShares > 0 && segment.cancellationReason === vm.constants.cancellationReason.cancellation && !segment.expenseTreatment) {
                        if ([vm.constants.baseGrantType.award, vm.constants.baseGrantType.perfAward]
                            .indexOf(vm.baseType()) >=
                            0 ||
                            [vm.constants.baseGrantType.option, vm.constants.baseGrantType.perfOption]
                                .indexOf(vm.baseType()) >=
                            0 &&
                            segment.vestDate > vm.cancellation.cancellationDate) {
                            errorMessage = {
                                title: 'Cancellation Vesting segment',
                                msg: 'Expense Treatment is required when Reason is Cancellation for the vest date - ' +
                                    segment.vestDate.toLocaleDateString() +
                                    '.'
                            };
                            errorMessages.push(errorMessage);
                            cancelSegmentValid = false;
                        }
                    }
                });

                //validate deu cancellation vesting segment
                var cancelDeuSegmentValid = true;
                var deuCancelled = {};
                vm.cancellation.deuCancellations.forEach(function(deu) {
                    deu.vestingSegments.forEach(function(segment) {
                        deuCancelled[segment.vestDate.toLocaleDateString()] = (deuCancelled[segment.vestDate.toLocaleDateString()] || 0) + segment.cancel;
                        if (segment && !segment.disabled && (segment.cancelShares === undefined || (segment.cancelShares || 0) > (segment.unvested || 0))) {
                            errorMessage = {
                                title: 'DEU Cancellation Vesting segment',
                                msg: 'For DEU record date - ' + deu.recordDate.toLocaleDateString() + '- Cancel/Forfeit should be in the range of 0 and ' + segment.unvested + ' for the vest date - ' + segment.vestDate.toLocaleDateString() + '.'
                            };
                            errorMessages.push(errorMessage);
                            cancelDeuSegmentValid = false;
                        }
                        if (segment.cashOrStockDeu === 'cash') {
                            var cashIsNumber = parseFloat(segment.cancelCash);
                            if (isNaN(cashIsNumber)) {
                                errorMessage = {
                                    title: 'DEU Cancellation Vesting segment',
                                    msg: 'Input value must be a number.'
                                };
                                errorMessages.push(errorMessage);
                                cancelDeuSegmentValid = false;
                            }
                        }
                    });
                });

                var deuWithNoAwardCancellationValid = true;
                var deuVestDatesWithIssue = '';
                for (var key in deuCancelled) {
                    if (deuCancelled.hasOwnProperty(key)) {
                        if (deuCancelled[key] > 0 && noAwardCancellationDates.indexOf(key) > -1) {
                            deuWithNoAwardCancellationValid = false;
                            deuVestDatesWithIssue = deuVestDatesWithIssue.length === 0 ? key : deuVestDatesWithIssue + ', ' + key;
                        }
                    }
                }

                //if error, then show error on screen
                if (!cancelSegmentValid || !cancelDeuSegmentValid || !deuWithNoAwardCancellationValid) {
                    uiAlertsService.clearAlerts();
                    errorMessages.forEach(function(error) {
                        uiAlertsService.addNew('error', error.title, error.msg);
                    });
                    if (!deuWithNoAwardCancellationValid) {
                        errorMessage = {
                            title: 'DEU Cancellation Vesting segment',
                            msg: 'DEU vesting segment cancellation is only possible if the related vesting segment for the grant has Cancel/Forfeit shares greater than 0. One of the DEU segment with these vest dates do not follow this rule - ' + deuVestDatesWithIssue
                        };
                        uiAlertsService.addNew('error', errorMessage.title, errorMessage.msg);
                    }
                    return;
                }

                //check input state if valid
                var isValid = vm.validationContext.isValid();
                if (!isValid) {
                    uiAlertsService.clearAndError('Cancellation', 'Fix all the issues on the webpage before continuing.');
                    $scope.$broadcast('createNewCancellationValidation', true);
                } else {
                    //if valid then start saving
                    vm.grantService.isInitialized.initialized = false;

                    var cancelPromise: ng.IPromise<any>;
                    // this is where we save the changes for the cancellation
                    if (vm.baseType() === vm.constants.baseGrantType.option) {
                        cancelPromise = vm.grantService.cancelOption(vm.grantService.grant.id, vm.cancellation);
                    } else if (vm.baseType() === vm.constants.baseGrantType.award) {
                        cancelPromise = vm.grantService.cancelAward(vm.grantService.grant.id, vm.cancellation);
                    } else if (vm.baseType() === vm.constants.baseGrantType.perfAward) {
                        cancelPromise = vm.grantService.cancelPerformanceAward(vm.grantService.grant.id, vm.cancellation);
                    } else if (vm.baseType() === vm.constants.baseGrantType.perfOption) {
                        cancelPromise = vm.grantService.cancelPerformanceOption(vm.grantService.grant.id, vm.cancellation);
                    }

                    cancelPromise.then(function(resp) {
                        if (!resp.successful) {
                            uiAlertsService.clearAlerts();
                            resp.errors.forEach(function(err) {
                                uiAlertsService.addNew('error', 'Cancellation', err);
                            });
                            return;
                        } else {
                            uiAlertsService.clearAndSuccess('Cancellation');
                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        }
                    });
                    cancelPromise.catch(function(error) {
                        uiAlertsService.clearAlerts();
                        if (error.data) {
                            if (error.data.errors && error.data.errors.length > 0) {
                                error.data.errors.forEach(function(err) {
                                    uiAlertsService.addNew('error', 'Cancellation', err);
                                });
                            } else {
                                uiAlertsService.addNew('error', 'Cancellation', error.data.Message);
                            }
                        }
                        vm.grantService.isInitialized.initialized = true;
                    });
                }
            };


            vm.exitWithoutSaving = function() {
                uiAlertsService.clearAlerts();
                $state.go('Cancellations');
                return;
            };


            vm.actionList = [
                {
                    displayName: 'Process Cancellations',
                    action: vm.ProcessCancellationsAndExit,
                    safeForReadOnly: false
                },
                {
                    displayName: 'Exit Without Saving',
                    action: vm.exitWithoutSaving
                }
            ];

            $scope.$on('grantDataReady', function() {
                if (vm.exitSelected) {
                    $state.go('Cancellations', null, { reload: true });
                } else {
                    initPartialCancellationData();
                }
            });

            // validation
            $scope.$watch('createNewCancellationForm.$valid', function(value) {
                if (!angular.isUndefined(value)) {
                    vm.validationContext.createNewCancellationForm = value;
                }
            });

            $scope.$on('createNewCancellationValidation', function() {
                vm.valSvc.setFormDirty($scope.createNewCancellationForm);
            });
        }
    })();
}