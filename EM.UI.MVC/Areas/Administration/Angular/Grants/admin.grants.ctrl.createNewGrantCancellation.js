(function () {
    'use strict';

    angular.module('admin.grants').controller('adminGrantsCreateNewCancellationController', ctrlFn);

    ctrlFn.$inject = [
        'grantService', 'validationService', '$scope', "$state", "uiAlertsService", "$confirm", "$timeout", "$uibModal"
    ];


    function ctrlFn(grantService, validationService, $scope, $state, uiAlertsService, $confirm, $timeout, $uibModal) {
        var vm = this;


        vm.grantService = grantService;

        if (!vm.grantService.grant.awardType) {
            $state.go('Cancellations');
            return;
        }

        vm.valSvc = validationService;
        //set validation context
        vm.validationContext = {};
        vm.validationContext.createNewCancellationForm = true;
        vm.validationContext.isValid = function () {
            return vm.validationContext.createNewCancellationForm;
        };


        //set cancellation Reason
        var setCancellationReason = function (item) {
            if (item.cancel > 0) {
                switch (vm.baseType()) {
                    case 'option':
                        item.cancellationReason =
                            vm.cancellation.cancellationDate >= item.vestDate ? 'Expiration' : 'Termination';
                        break;
                    case 'performanceAward':
                        item.cancellationReason = item.cancellationReason ? item.cancellationReason : 'Termination';
                        break;
                    case 'performanceOption':
                        item.cancellationReason = vm.cancellation.cancellationDate >= item.vestDate
                            ? 'Expiration'
                            : !item.cancellationReason
                                ? 'Termination'
                                : item.cancellationReason !== 'Expiration'
                                    ? item.cancellationReason
                                    : 'Termination';
                        break;
                    default:
                        item.cancellationReason = item.cancellationReason ? item.cancellationReason : 'Termination';
                        break;
                }
            } else {
                item.cancellationReason = null;
            }
        };

        //modify vesting segments with new column
        var populateVestingRecordsForCancellation = function (cancel, apply) {

            vm.cancellationPercentage = vm.cancellationPercentage === null ? 0 : vm.cancellationPercentage;

            //variable to hold deudates
            var deuDisabled = {};

            var isOption = vm.baseType() === 'option' || vm.baseType() === 'performanceOption';

            //modify vesting segments with new column
            vm.cancellation.vestingSegments.forEach(function (item) {

                item.exercised = item.exercised || 0;
                item.cancel = item.cancel || 0;

                var availableShares = item.shares - item.cancelled;
                if (isOption) {
                    availableShares = availableShares - item.exercised;
                    setCancellationReason(item);
                }

                if (isOption) {
                    item.disabled = availableShares <= 0;
                } else {
                    item.disabled = item.processed || item.vestDate <= vm.cancellation.cancellationDate;
                }


                if (item.disabled) {
                    if (!cancel && !apply) {
                        item.vested = availableShares;
                    } else if (cancel && !apply) {
                        item.vested = availableShares;
                    } else if (!cancel && apply) {
                        item.vested = availableShares;
                    }
                    item.cancel = 0;
                    item.continueToVest = 0;
                    item.cancellationReason = null;
                } else {
                    item.vested = 0;
                    if (!cancel && !apply) {
                        item.cancel = 0;
                        item.continueToVest = availableShares;
                    } else if (cancel && !apply) {
                        item.continueToVest = availableShares - item.cancel;
                    } else if (!cancel && apply) {
                        item.cancel = Math.round((availableShares) * vm.cancellationPercentage / 100);
                        item.continueToVest = availableShares - item.cancel;
                        setCancellationReason(item);
                    }
                }

                item.unvested = item.disabled ? 0 : availableShares;
                if (item.unvested < 0 || item.unvested + item.continueToVest === 0) {
                    item.disabled = true;
                }

                deuDisabled[item.vestDate.toLocaleDateString()] = item.disabled;

            });

            vm.cancellation.deuCancellations.forEach(function (deu) {
                deu.vestingSegments.forEach(function (item) {

                    var availableShares = item.shares - item.cancelled;

                    item.disabled = deuDisabled[item.vestDate.toLocaleDateString()];

                    if (item.disabled) {
                        if (!cancel && !apply) {
                            item.vested = item.shares;
                        } else if (cancel && !apply) {
                            item.vested = item.shares;
                        } else if (!cancel && apply) {
                            item.vested = item.shares;
                        }
                        item.cancel = 0;
                        item.continueToVest = 0;
                    } else {
                        item.vested = 0;
                        if (!cancel && !apply) {
                            item.cancel = 0;
                            item.continueToVest = availableShares;
                        } else if (cancel && !apply) {
                            item.continueToVest = availableShares;
                        } else if (!cancel && apply) {
                            item.cancel = Math.round((availableShares) * vm.cancellationPercentage / 100);
                            item.continueToVest = availableShares - item.cancel;
                        }
                    }

                    item.unvested = item.disabled ? 0 : availableShares;
                    if (item.unvested < 0 || item.unvested + item.continueToVest === 0) {
                        item.disabled = true;
                    }
                });
            });
        };

        var cancellationDateValidation = function (effectiveDateCheck, populate) {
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

            var alert = {};
            if (effectiveDateCheck && cancellationDate > effectiveDate) {
                alert.type = "danger";
                alert.message = 'Effective date should be greater than or equal to Cancellation date.';
                uiAlertsService.addNewAlert(alert);
                return;
            }

            if (!effectiveDateCheck && cancellationDate < vm.cancellation.vestingAsOfdate) {
                alert.type = "danger";
                alert.message = 'Cancellation date should be greater than or equal to Vesting schedule as of date.';
                uiAlertsService.addNewAlert(alert);
                return;
            }

            //call to modify the vesting segments with new column
            if (populate) {
                populateVestingRecordsForCancellation(true, false);
            }

        };

        vm.baseType = function () {
            if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(vm.grantService.grant.awardType) >= 0) {
                return 'option';
            } else if (['RSA', 'RSP', 'RSU', 'CRSU'].indexOf(vm.grantService.grant.awardType) >= 0) {
                return 'award';
            } else if (['PSSB', 'PSUB', 'CPSUB', 'PSSM', 'PSUM', 'CPSUM'].indexOf(vm.grantService.grant.awardType) >= 0) {
                return 'performanceAward';
            } else {
                return 'performanceOption';
            }
        };

        vm.showWarningForBanking = function () {

            if (['performanceAward', 'performanceOption'].indexOf(vm.baseType()) >= 0) {
                if (['PSSB', 'PSUB', 'CPSUB', 'PNQ'].indexOf(vm.grantService.grant.awardType) >= 0) {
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
        var initPartialCancellationData = function () {

            vm.showWarningForBanking();

            //get cancelled DEU details 
            vm.grantService.isInitialized.initialized = false;
            vm.exitSelected = false;

            vm.cancellationPercentage = 0;
            vm.cancellation = {};
            vm.originalCancellations = [];
            vm.reasonOptions = [];

            //get cancellation reason
            vm.reasonOptions.push('Termination');
            switch (vm.baseType()) {
                case 'option':
                    vm.reasonOptions.unshift('Expiration');
                    break;
                case 'performanceAward':
                    vm.reasonOptions.unshift('Performance');
                    break;
                case 'performanceOption':
                    vm.reasonOptions.unshift('Performance');
                    vm.reasonOptions.unshift('Expiration');
                    break;
                default:
                    break;
            }

            //get todays date   
            var d = new Date();
            var today = new Date(d.getFullYear(), d.getMonth(), d.getDate());
            vm.cancellation.cancellationDate = vm.cancellation.effectiveDate = today;


            if (vm.grantService.grant.cancellations.length > 0) {
                //get original cancellation if any and sort
                vm.originalCancellations = angular.copy(vm.grantService.grant.cancellations);

                //map only required data
                vm.originalCancellations = vm.originalCancellations.map(function (item) {
                    return {
                        id: item.id,
                        vestDate: new Date(item.vestDateForCancelledShares),
                        sharesCancelled: item.sharesCancelled
                    };
                });

                //sort cancellations based on vest date
                vm.originalCancellations.sort(function (a, b) {
                    return a.vestDate - b.vestDate;
                });
            }

            //get copy the latest vesting schedule
            vm.cancellation.vestingSegments =
                angular.copy(vm.grantService.grant.vestingSchedules[vm.grantService.grant.vestingSchedules.length - 1]
                    .vestingSegments);


            //set the date for vesting segments and set already cancelled to 0
            vm.cancellation.vestingSegments.forEach(function (item) {
                item.vestDate = new Date(item.vestDate);
                item.cancelled = 0;
            });

            //iterate through the vesting schedules and determine vested shares based on historical cancellation
            if (vm.originalCancellations.length > 0) {
                var cancelled = 0;
                if (vm.cancellation.vestingSegments.length === 1) {
                    cancelled = vm.originalCancellations.reduce(function (a, b) {
                        return a + b.sharesCancelled;
                    }, 0);
                    vm.cancellation.vestingSegments[0].cancelled = cancelled;
                } else {


                    for (let i = 0; i < vm.cancellation.vestingSegments.length; i++) {
                        var arr = {};
                        if (i === 0 && i + 1 <= vm.cancellation.vestingSegments.length) {
                            arr = vm.originalCancellations.filter(function (item) {
                                return item.vestDate < vm.cancellation.vestingSegments[i + 1].vestDate;
                            });
                        } else if (i > 0 && i + 1 < vm.cancellation.vestingSegments.length) {
                            arr = vm.originalCancellations.filter(function (item) {
                                return vm.cancellation.vestingSegments[i].vestDate <= item.vestDate &&
                                    item.vestDate < vm.cancellation.vestingSegments[i + 1].vestDate;
                            });
                        } else {
                            arr = vm.originalCancellations.filter(function (item) {
                                return vm.cancellation.vestingSegments[i].vestDate <= item.vestDate;
                            });
                        }

                        if (arr.length > 0) {
                            cancelled = arr.reduce(function (a, b) { return a + b.sharesCancelled; }, 0);
                            vm.cancellation.vestingSegments[i].cancelled = cancelled;
                        } else {
                            vm.cancellation.vestingSegments[i].cancelled = 0;
                        }
                    }
                }
            }


            //get data for excercise
            if (['option', 'performanceOption'].indexOf(vm.baseType()) >= 0) {
                var exercised = angular.copy(vm.grantService.grant.exercisedShares);
                exercised = exercised|| 0;
                vm.cancellation.vestingSegments.forEach(function (item) {
                    item.vestDate = new Date(item.vestDate);
                    var available = item.shares - item.cancelled;
                    item.exercised = available <= exercised ? available : exercised;
                    exercised = exercised - item.exercised;
                });
            }


            //get vesting as of date
            vm.cancellation.vestingAsOfdate = new Date(vm.grantService.grant.vestingSchedules[vm.grantService.grant.vestingSchedules.length - 1].vestingStart);


            //get deu cancellation
            var deuCancelPromise =
                vm.grantService.getDeuCancellationDetails(vm.grantService.grantId, vm.cancellation.vestingAsOfdate);

            deuCancelPromise.then(function (result) {
                vm.cancellation.deuCancellations = result.data;
                vm.cancellation.deuCancellations.forEach(function (item) {
                    item.recordDate = new Date(item.recordDate);
                    item.vestingSegments.forEach(function (segment) {
                        segment.vestDate = new Date(segment.vestDate);
                    });
                });
                populateVestingRecordsForCancellation(false, false);
            });
            deuCancelPromise.catch(function () {
                uiAlertsService.clearAndError('Cancellation Save', 'Error while getting DEU vesting schedule and DEU cancellation details.');
            });
            deuCancelPromise.finally(function () {
                vm.grantService.isInitialized.initialized = true;
            });

        };


        //call initialize
        initPartialCancellationData();

        //on change of cancellation data when focus out
        vm.onChangeCancellationDate = function () {
            $timeout(function () {
                vm.cancellation.effectiveDate = angular.copy(vm.cancellation.cancellationDate);
                cancellationDateValidation(false, true);
            }, 0);
        };

        //on change of effective data when focus out
        vm.onChangeEffectiveDate = function () {
            $timeout(function () {
                cancellationDateValidation(true, true);
            }, 0);
        };

        //when apply changes is clicked
        vm.applyChanges = function () {
            uiAlertsService.clearAlerts();
            vm.cancellationPercentage = vm.cancellationPercentage === null ? 0 : vm.cancellationPercentage;
            $confirm({
                text:
                    'Applying the changes will override Cancel/Forfeit and recalculate Continue to Vest based on the values in Cancellation date and Cancellation Percentage (%) fields.'
            },
                { size: 'sm' })
                .then(function () {
                    //call to modify the vesting segments with new column
                    populateVestingRecordsForCancellation(false, true);
                });
        };


        //on cancellation change index
        vm.onCancellationChange = function (index) {
            var segment = vm.cancellation.vestingSegments[index];
            segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancel || 0);
            setCancellationReason(segment);
            var percentage = (segment.cancel || 0) / segment.unvested;
            if (vm.cancellation.deuCancellations && vm.cancellation.deuCancellations.length > 0) {
                vm.cancelDeuBasedOnPercentage(index, percentage);
            }
        };

        //on deu cancellation change index
        vm.onDeuCancellationChange = function (deuId, index) {
            var deu = vm.cancellation.deuCancellations.find(function (item) {
                return item.id === deuId;
            });

            if (deu) {
                var segment = deu.vestingSegments[index];
                segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancel || 0);
            }
        };

        //on deu cancellatoion changed based on percerntage
        vm.cancelDeuBasedOnPercentage = function (index, percentage) {
            if (vm.cancellation.deuCancellations && vm.cancellation.deuCancellations.length > 0) {
                vm.cancellation.deuCancellations.forEach(function (deu) {
                    var segment = deu.vestingSegments[index];
                    segment.cancel = Math.round(segment.unvested * percentage);
                    segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancel || 0);
                });
            }
        };


        //save change and stay in the same page
        vm.saveChanges = function () {
            vm.exitSelected = false;
            vm.persistCancellation();
        };


        //save change and exit
        vm.saveChangesAndExit = function () {
            vm.exitSelected = true;
            vm.persistCancellation();
        };

        //save, save and exists persist logic and validation
        vm.persistCancellation = function () {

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

            var total = vm.cancellation.vestingSegments.reduce(function (a, b) { return a + b.cancel; }, 0);
            if (total === 0) {
                uiAlertsService.clearAndError('Cancellation', 'There are no shares to cancel.');
                return;
            }

            //validate vesting segments
            var errorMessages = [];
            var errorMessage = {};
            var cancelSegmentValid = true;
            var noAwardCancellationDates = [];
            vm.cancellation.vestingSegments.forEach(function (segment) {
                if (segment.cancel === 0) {
                    noAwardCancellationDates.push(segment.vestDate.toLocaleDateString());
                }
                if (segment && !segment.disabled && (segment.cancel === undefined || (segment.cancel || 0) > (segment.unvested || 0))) {
                    errorMessage = {
                        title: 'Cancellation Vesting segment',
                        msg: 'Cancel/Forfeit should be in the range of 0 and ' + segment.unvested + ' for the vest date - ' + segment.vestDate.toLocaleDateString() + '.'
                    };
                    errorMessages.push(errorMessage);
                    cancelSegmentValid = false;
                }
            });

            //validate deu cancellation vesting segment
            var cancelDeuSegmentValid = true;
            var deuCancelled = {};
            vm.cancellation.deuCancellations.forEach(function (deu) {
                deu.vestingSegments.forEach(function (segment) {
                    deuCancelled[segment.vestDate.toLocaleDateString()] = (deuCancelled[segment.vestDate.toLocaleDateString()] || 0) + segment.cancel;
                    if (segment && !segment.disabled && (segment.cancel === undefined || (segment.cancel || 0) > (segment.unvested || 0))) {
                        errorMessage = {
                            title: 'DEU Cancellation Vesting segment',
                            msg: 'For DEU record date - ' + deu.recordDate.toLocaleDateString() + '- Cancel/Forfeit should be in the range of 0 and ' + segment.unvested + ' for the vest date - ' + segment.vestDate.toLocaleDateString() + '.'
                        };
                        errorMessages.push(errorMessage);
                        cancelDeuSegmentValid = false;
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
                errorMessages.forEach(function (error) {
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
                $scope.$broadcast("createNewCancellationValidation", true);
            } else {

                //if valid then start saving
                vm.grantService.isInitialized.initialized = false;

                var cancelPromise = {};
                if (vm.baseType() === 'option') {
                    cancelPromise = vm.grantService.cancelOption(vm.grantService.grant.id, vm.cancellation);
                } else if (vm.baseType() === 'award') {
                    cancelPromise = vm.grantService.cancelAward(vm.grantService.grant.id, vm.cancellation);
                } else if (vm.baseType() === 'performanceAward') {
                    cancelPromise = vm.grantService.cancelPerformanceAward(vm.grantService.grant.id, vm.cancellation);
                } else if (vm.baseType() === 'performanceOption') {
                    cancelPromise = vm.grantService.cancelPerformanceOption(vm.grantService.grant.id, vm.cancellation);
                }

                cancelPromise.then(function (resp) {
                    if (!resp.successful) {
                        uiAlertsService.clearAlerts();
                        resp.errors.forEach(function (err) {
                            uiAlertsService.addNew('error', 'Cancellation', err);
                        });
                        return;
                    } else {
                        uiAlertsService.clearAndSuccess('Cancellation');
                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    }
                });
                cancelPromise.catch(function (error) {
                    uiAlertsService.clearAlerts();
                    if (error.data) {
                        if (error.data.errors && error.data.errors.length > 0) {
                            error.data.errors.forEach(function (err) {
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


        vm.exitWithoutSaving = function () {
            uiAlertsService.clearAlerts();
            $state.go('Cancellations');
            return;
        };


        vm.actionList = [
            {
                displayName: "Save",
                action: vm.saveChanges,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: vm.saveChangesAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit Without Saving",
                action: vm.exitWithoutSaving
            }
        ];

        $scope.$on('grantDataReady', function () {
            if (vm.exitSelected) {
                $state.go("Cancellations");
            } else {
                initPartialCancellationData();
            }
        });

        // validation
        $scope.$watch('createNewCancellationForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.createNewCancellationForm = value;
            }
        });

        $scope.$on("createNewCancellationValidation", function () {
            vm.valSvc.setFormDirty($scope.createNewCancellationForm);
        });
    }
})();