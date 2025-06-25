namespace admin.grants {
    (() => {

        angular.module('admin.grants').controller('adminGrantsCreateNewCancellationController', ctrlFn);

        ctrlFn.$inject = [
            'grantService', 'validationService', '$scope', '$state', 'uiAlertsService', '$confirm', '$timeout', '$uibModal', 'grantConstants',
            "admin.grants.services.enumDetailLookup", "$localStorage"
        ];

        function ctrlFn(
            grantService,
            validationService,
            $scope,
            $state: ng.ui.IStateService,
            uiAlertsService: uic.UiAlertsService,
            $confirm: IConfirmFactory,
            $timeout: ng.ITimeoutService,
            $uibModal: ng.ui.bootstrap.IModalService,
            grantConstants: IGrantConstants,
            grantEnumDetailLookup: admin.grants.services.IEnumDetailProvider,
            $localStorage: LocalStorageService,
        ) {

            let vm = this;
            const localStorage = $localStorage;

            vm.grantEnumDetailLookup = grantEnumDetailLookup;
            vm.enhancedAccountingEnabled = localStorage.userProfileLocal?.enhancedAccountingEnabled;
            vm.grantService = grantService;
            vm.constants = grantConstants;
            vm.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;

            vm.isExpenseTreatmentReadonly = () => {
                return vm.grantService.isFieldReadonly(AccessRestrictionFieldComponents.GrantDetailsCancellationExpenseTreatment);
            }

            if (!vm.grantService.grant.awardType) {
                $state.go('Cancellations');
                return;
            }

            vm.valSvc = validationService;
            //set validation context
            vm.validationContext = {};
            vm.validationContext.createNewCancellationForm = true;
            vm.validationContext.isValid = () => this.validationContext.createNewCancellationForm;


            //set cancellation Reason
            const setCancellationReason = item => {
                if (item.cancelShares > 0 && [this.constants.baseGrantType.option, this.constants.baseGrantType.perfOption].indexOf(this.baseType()) >= 0) {
                    if (this.cancellation.cancellationDate >= item.vestDate) {
                        item.cancellationReason = this.constants.cancellationReason.cancellation;
                        item.expenseTreatment = null;
                    } else if (item.cancellationReason === this.constants.cancellationReason.termination) {
                        item.expenseTreatment = null;
                    }

                }
            };

            //modify vesting segments with new column
            const populateVestingRecordsForCancellation = (cancel, apply) => {

                this.enteredCancellationPercentage = this.enteredCancellationPercentage === null ? 0 : this.enteredCancellationPercentage;

                //variable to hold deu dates
                const deuDisabled = {};

                const isOption = this.baseType() === this.constants.baseGrantType.option || this.baseType() === this.constants.baseGrantType.perfOption;
                const isRepurchase = (!isOption && this.grantService.grant.repurchases && this.grantService.grant.repurchases.length > 0) || false;
                this.cancellation.repurchaseLatestDate = !isOption && isRepurchase ? new Date(Math.max(...this.grantService.grant.repurchases.map(repurchase => new Date(repurchase.vestDate)))) : null;

                const perfAwardTypes = [
                    this.constants.awardOrSecurityType.pssb,
                    this.constants.awardOrSecurityType.psub,
                    this.constants.awardOrSecurityType.cpsub,
                    this.constants.awardOrSecurityType.pssm,
                    this.constants.awardOrSecurityType.psum,
                    this.constants.awardOrSecurityType.cpsum
                ];

                //modify vesting segments with new column
                this.cancellation.vestingSegments.forEach(item => {

                    item.exercised = item.exercised || 0;
                    item.cancelShares = item.cancelShares || 0;

                    let availableShares = item.shares - item.cancelledShares;
                    if (isOption) {
                        availableShares = availableShares - item.exercised;
                        setCancellationReason(item);
                    }

                    if (isOption) {
                        item.disabled = availableShares <= 0;
                    } else {
                        item.disabled = item.processed || item.vestDate <= this.cancellation.cancellationDate || (this.cancellation.repurchaseLatestDate !== null && item.vestDate <= this.cancellation.repurchaseLatestDate);
                    }


                    if (item.disabled) {
                        item.cancelShares = 0;
                        item.continueToVest = 0;
                        item.cancellationReason = null;
                    } else {
                        if (!cancel && !apply) {
                            item.cancelShares = 0;
                            item.continueToVest = availableShares;
                        } else if (cancel && !apply) {
                            item.continueToVest = availableShares - item.cancelShares;
                        } else if (!cancel && apply) {
                            if (vm.isPerformanceHybridEnabled) {
                                if (perfAwardTypes.indexOf(vm.grantService.grant.awardType) >= 0) {
                                    item.cancelShares = Math.round((availableShares) * this.enteredCancellationPercentage / 100);
                                } else {
                                    item.cancelShares = availableShares;
                                }                                
                            }
                            item.continueToVest = availableShares - item.cancelShares;
                            setCancellationReason(item);
                        }
                    }

                    if (item.vestDate <= this.cancellation.cancellationDate) {
                        item.vested = item.shares - item.cancelledShares;
                        item.unvested = 0;
                    }
                    else {
                        item.vested = 0;
                        item.unvested = item.shares - item.cancelledShares;
                    }

                    if (item.unvested < 0 || item.unvested + item.continueToVest === 0) {
                        item.disabled = true;
                    }

                    deuDisabled[item.vestDate.toLocaleDateString()] = item.disabled;

                });

                this.cancellation.deuCancellations.forEach(deu => {
                    const isCashDeu = _.some<any>(deu.vestingSegments, item => item.cashDeu > 0);
                    deu.cashOrStockDeu = isCashDeu === true ? this.constants.cashDeuType : this.constants.stockDeuType;
                    deu.vestingSegments.forEach(item => {
                        item.cashOrStockDeu = deu.cashOrStockDeu;
                        const availableShares = item.shares - item.cancelledShares;
                        const availableCash = item.cashDeu - item.cancelledCash;  // double check the calculation here once we have a cancellation of cash
                        const availableCashInterest = item.cashDeuInterest - item.cancelledCashInterest;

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
                                if (this.enteredCancellationPercentage === 100) {
                                    item.cancelCash = availableCash;
                                    // when deleting the 100% we need to round down so we don't cancel $.01 too many
                                    item.cancelCashInterest = Math.floor(availableCashInterest * 100) / 100 || 0;
                                } else {
                                    item.cancelCash = parseFloat(((availableCash) * this.enteredCancellationPercentage / 100).toFixed(2));
                                    item.cancelCashInterest = this.calculateInterestToCancel(availableCashInterest, this.enteredCancellationPercentage / 100);
                                }
                                item.cancelShares = Math.round((availableShares) * this.enteredCancellationPercentage / 100);
                                item.continueToVest = availableShares - item.cancelShares;
                                item.continueToVestCash = Math.round((availableCash - item.cancelCash) * 100) / 100;
                            }
                        }

                        if (deu.cashOrStockDeu === this.constants.stockDeuType) {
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

            const cancellationDateValidation = (effectiveDateCheck, populate) => {
                uiAlertsService.clearAlerts();
                let cancellationDateField = $scope.createNewCancellationForm.cancellationDate;
                let effectiveDateField = $scope.createNewCancellationForm.effectiveDate;
                if (!cancellationDateField.$valid && !effectiveDateField.$valid) {
                    validationService.setFieldDirty(cancellationDateField);
                    cancellationDateField.$valid = false;
                    validationService.setFieldDirty(effectiveDateField);
                    effectiveDateField.$valid = false;
                    return;
                }

                const cancellationDate = new Date(this.cancellation.cancellationDate);
                const effectiveDate = new Date(this.cancellation.effectiveDate);

                const alert = {} as IAlert;
                if (effectiveDateCheck && cancellationDate > effectiveDate) {
                    alert.type = 'danger';
                    alert.message = 'Effective date should be greater than or equal to Cancellation date.';
                    uiAlertsService.addNewAlert(alert);
                    return;
                }

                if (!effectiveDateCheck && cancellationDate < this.cancellation.vestingAsOfdate) {
                    alert.type = 'danger';
                    alert.message = 'Cancellation date should be greater than or equal to Vesting schedule as of date.';
                    uiAlertsService.addNewAlert(alert);
                    return;
                }

                //call to modify the vesting segments with new column
                if (populate) {
                    populateVestingRecordsForCancellation(true, false);
                }

            };

            vm.baseType = () => {
                const optionTypes = [
                    this.constants.awardOrSecurityType.iso,
                    this.constants.awardOrSecurityType.nqso,
                    this.constants.awardOrSecurityType.ssar,
                    this.constants.awardOrSecurityType.csar
                ];

                const awardTypes = [
                    this.constants.awardOrSecurityType.rsa,
                    this.constants.awardOrSecurityType.rsp,
                    this.constants.awardOrSecurityType.rsu,
                    this.constants.awardOrSecurityType.crsu
                ];

                const perfAwardTypes = [
                    this.constants.awardOrSecurityType.pssb,
                    this.constants.awardOrSecurityType.psub,
                    this.constants.awardOrSecurityType.cpsub,
                    this.constants.awardOrSecurityType.pssm,
                    this.constants.awardOrSecurityType.psum,
                    this.constants.awardOrSecurityType.cpsum
                ];

                const isTimeBasedPiu = (grant: any): boolean => {
                    return grant.awardType === 'PIU' && grant.piuVestingType === 'Time Based';
                }

                const isPerformanceBasedPiu = (grant: any): boolean => {
                    return grant.awardType === 'PIU' && grant.piuVestingType === 'Performance Based';
                }

                if (optionTypes.indexOf(this.grantService.grant.awardType) >= 0) {
                    return this.constants.baseGrantType.option;
                } else if (awardTypes.indexOf(this.grantService.grant.awardType) >= 0 || isTimeBasedPiu(this.grantService.grant)) {
                    return this.constants.baseGrantType.award;
                } else if (perfAwardTypes.indexOf(this.grantService.grant.awardType) >= 0 || isPerformanceBasedPiu(this.grantService.grant)) {
                    return this.constants.baseGrantType.perfAward;
                } else {
                    return this.constants.baseGrantType.perfOption;
                }
            };

            vm.showWarningForBanking = () => {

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
            const initPartialCancellationData = () => {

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

                vm.expenseTreatments = vm.enhancedAccountingEnabled ? vm.constants.expenseTreatments : vm.constants.expenseTreatments.filter(item => item.value !== 'ContinuetoExpense');

                //get today's date
                const d = new Date();
                const today = new Date(d.getFullYear(), d.getMonth(), d.getDate());
                vm.cancellation.cancellationDate = vm.cancellation.effectiveDate = today;


                if (vm.grantService.grant.cancellations.length > 0) {
                    //get original cancellation if any and sort
                    vm.originalCancellations = angular.copy(vm.grantService.grant.cancellations);

                    //map only required data
                    vm.originalCancellations = vm.originalCancellations.map(item => ({
                        id: item.id,
                        vestDate: new Date(item.vestDateForCancelledShares),
                        sharesCancelled: item.sharesCancelled
                    }));

                    //sort cancellations based on vest date
                    vm.originalCancellations.sort((a, b) => a.vestDate - b.vestDate);
                }

                //get copy the latest vesting schedule
                vm.cancellation.vestingSegments =
                    angular.copy(vm.grantService.grant.vestingSchedules[vm.grantService.grant.vestingSchedules.length - 1]
                        .vestingSegments);


                //set the date for vesting segments and set already cancelled to 0
                vm.cancellation.vestingSegments.forEach(item => {
                    item.vestDate = new Date(item.vestDate);
                    item.cancelledShares = 0;
                });

                //iterate through the vesting schedules and determine vested shares based on historical cancellation
                if (vm.originalCancellations.length > 0) {
                    let cancelled = 0;
                    if (vm.cancellation.vestingSegments.length === 1) {
                        cancelled = vm.originalCancellations.reduce((a, b) => a + b.sharesCancelled, 0);
                        vm.cancellation.vestingSegments[0].cancelledShares = cancelled;
                    } else {
                        for (let i = 0; i < vm.cancellation.vestingSegments.length; i++) {
                            let arr: any[] = [];
                            if (i === 0 && i + 1 <= vm.cancellation.vestingSegments.length) {
                                arr = vm.originalCancellations.filter(item => item.vestDate < vm.cancellation.vestingSegments[i + 1].vestDate);
                            } else if (i > 0 && i + 1 < vm.cancellation.vestingSegments.length) {
                                arr = vm.originalCancellations.filter(item => vm.cancellation.vestingSegments[i].vestDate <= item.vestDate &&
                                    item.vestDate < vm.cancellation.vestingSegments[i + 1].vestDate);
                            } else {
                                arr = vm.originalCancellations.filter(item => vm.cancellation.vestingSegments[i].vestDate <= item.vestDate);
                            }

                            if (arr.length > 0) {
                                cancelled = arr.reduce((a, b) => a + b.sharesCancelled, 0);
                                vm.cancellation.vestingSegments[i].cancelledShares = cancelled;
                            } else {
                                vm.cancellation.vestingSegments[i].cancelledShares = 0;
                            }
                        }
                    }
                }


                //get data for exercise
                if ([vm.constants.baseGrantType.option, vm.constants.baseGrantType.perfOption].indexOf(vm.baseType()) >= 0) {
                    let exercised = angular.copy(vm.grantService.grant.exercisedShares);
                    exercised = exercised || 0;
                    vm.cancellation.vestingSegments.forEach(item => {
                        item.vestDate = new Date(item.vestDate);
                        const shares = item.shares || 0;
                        const optionCancelled = item.cancelled || 0;
                        const available = shares - optionCancelled;
                        item.exercised = available <= exercised ? available : exercised;
                        exercised = exercised - item.exercised;
                    });
                }


                //get vesting as of date
                vm.cancellation.vestingAsOfdate = new Date(vm.grantService.grant.vestingSchedules[vm.grantService.grant.vestingSchedules.length - 1].vestingStart);


                //get deu cancellation
                let deuCancelPromise =
                    vm.grantService.getDeuCancellationDetails(vm.grantService.grantId, vm.cancellation.vestingAsOfdate);

                deuCancelPromise.then(result => {
                    vm.cancellation.deuCancellations = result.data;
                    vm.cancellation.deuCancellations.forEach(item => {
                        item.recordDate = new Date(item.recordDate);
                        item.vestingSegments.forEach(segment => {
                            segment.vestDate = new Date(segment.vestDate);
                        });
                    });
                    populateVestingRecordsForCancellation(false, false);
                });
                deuCancelPromise.catch(() => {
                    uiAlertsService.clearAndError('Cancellation Save', 'Error while getting DEU vesting schedule and DEU cancellation details.');
                });
                deuCancelPromise.finally(() => {
                    vm.grantService.isInitialized.initialized = true;
                });

            };


            //call initialize
            initPartialCancellationData();

            //on change of cancellation data when focus out
            vm.onChangeCancellationDate = () => {
                $timeout(() => {
                    this.cancellation.effectiveDate = angular.copy(this.cancellation.cancellationDate);

                    let segments = this.cancellation.vestingSegments.filter(item => {
                        return item.vestDate <= this.cancellation.cancellationDate &&
                            (item.cancellationReason &&
                                item.cancellationReason !== this.constants.cancellationReason.cancellation ||
                                item.expenseTreatment);
                    });

                    segments.forEach(segment => {
                        if (segment.cancelShares > 0) {
                            segment.cancellationReason = this.constants.cancellationReason.cancellation;
                            segment.expenseTreatment = null;
                        }
                    });

                    cancellationDateValidation(false, true);
                }, 0);
            };

            //on change of effective data when focus out
            vm.onChangeEffectiveDate = () => {
                $timeout(() => {
                    cancellationDateValidation(true, true);
                }, 0);
            };

            //when apply changes is clicked
            vm.applyChanges = () => {
                uiAlertsService.clearAlerts();
                this.enteredCancellationPercentage = this.enteredCancellationPercentage === null ? 0 : this.enteredCancellationPercentage;
                $confirm({
                    text:
                        'Applying the changes will override Cancel/Forfeit and recalculate Continue to Vest based on the values in Cancellation date and Cancellation Percentage (%) fields.'
                },
                    { size: 'sm' })
                    .then(() => {
                        //call to modify the vesting segments with new column
                        populateVestingRecordsForCancellation(false, true);
                    });
            };


            //on cancellation change index
            vm.onCancellationChange = index => {
                let segment = this.cancellation.vestingSegments[index];
                segment.continueToVest = segment.shares - segment.exercised - segment.cancelledShares - (segment.cancelShares || 0);

                if (segment && (segment.cancelShares || 0) === 0) {
                    segment.cancellationReason = null;
                    segment.expenseTreatment = null;
                }

                setCancellationReason(segment);

                segment.calculatedPercentage = this.calculateCancellationPercentage(segment.cancelShares, segment.continueToVest + (segment.cancelShares || 0));
                if (this.cancellation.deuCancellations && this.cancellation.deuCancellations.length > 0) {
                    this.cancelDeuBasedOnPercentage(index, segment.calculatedPercentage);
                }
            };

            vm.onCancellationReasonChange = index => {
                let segment = this.cancellation.vestingSegments[index];
                if (segment &&
                    [
                        this.constants.cancellationReason.expiration, this.constants.cancellationReason.performance
                    ].indexOf(segment.cancellationReason) >=
                    0) {
                    segment.expenseTreatment = null;
                }
                else if (vm.enhancedAccountingEnabled && segment && (segment.cancellationReason === this.constants.cancellationReason.cancellation || segment.cancellationReason === this.constants.cancellationReason.termination)) {
                    segment.expenseTreatment = vm.grantEnumDetailLookup.cancellationExpenseTreatment[vm.grantService.grant.cancellationExpenseTreatment]?.description;
                }
            };

            //on deu cancellation change index
            vm.onDeuCancellationChange = (deuId, index) => {
                const deu = this.cancellation.deuCancellations.find(item => item.id === deuId);

                if (deu) {
                    let segment = deu.vestingSegments[index];
                    const availableCashInterest = segment.cashDeuInterest - segment.cancelledCashInterest;
                    if (deu.cashOrStockDeu === this.constants.stockDeuType) {
                        segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancelShares || 0);
                    } else {
                        segment.continueToVestCash = Math.round(((segment.unvestedCash || segment.cashDeu) - (segment.cancelCash || 0)) * 100) / 100 || 0;
                        // if deu cancellation manually entered, recalculate the interest to cancel based on that amount
                        segment.calculatedPercentage =
                            this.calculateCancellationPercentage(segment.cancelCash, segment.unvestedCash);
                        if (segment.calculatedPercentage === 1) {
                            // when deleting the 100% we need to round down so we don't cancel $.01 too many
                            segment.cancelCashInterest = Math.floor(availableCashInterest * 100) / 100 || 0;
                        } else {
                            segment.cancelCashInterest = this.calculateInterestToCancel(availableCashInterest, segment.calculatedPercentage);
                        }
                    }

                }
            };

            //on deu cancellation changed based on percentage
            vm.cancelDeuBasedOnPercentage = (index, percentage) => {
                if (this.cancellation.deuCancellations && this.cancellation.deuCancellations.length > 0) {
                    this.cancellation.deuCancellations.forEach(deu => {
                        let segment = deu.vestingSegments[index];
                        const availableCashInterest = segment.cashDeuInterest - segment.cancelledCashInterest;
                        segment.cancelShares = Math.round(segment.unvested * percentage);
                        segment.continueToVest = (segment.unvested || segment.shares) - (segment.cancelShares || 0);

                        if (percentage === 1) {
                            segment.cancelCash = segment.unvestedCash;
                            // when deleting the 100% we need to round down so we don't cancel $.01 too many
                            segment.cancelCashInterest = Math.floor(availableCashInterest * 100) / 100 || 0;
                            segment.continueToVestCash = 0;
                        } else {
                            segment.cancelCash = parseFloat(((segment.unvestedCash * percentage)).toFixed(2));
                            segment.cancelCashInterest = this.calculateInterestToCancel(availableCashInterest, percentage);
                            segment.continueToVestCash =
                                Math.round(((segment.unvestedCash || segment.cashDeu) - (segment.cancelCash || 0)) * 100) / 100 || 0;
                        }

                    });
                }
            };

            vm.calculateCancellationPercentage = (amountToCancel, totalAmount) => {
                if (totalAmount === 0) {
                    return 0;
                } else {
                    return (amountToCancel || 0) / totalAmount;
                }
            };

            vm.calculateInterestToCancel = (interestAmount, percentage) => Math.round((interestAmount * percentage) * 100) / 100 || 0;

            //save change and exit
            vm.ProcessCancellationsAndExit = () => {
                this.exitSelected = true;
                this.persistCancellation();
            };

            //persist logic and validation
            vm.persistCancellation = () => {
                uiAlertsService.clearAndSaving();
                const cancellationDate = new Date(this.cancellation.cancellationDate);
                const effectiveDate = new Date(this.cancellation.effectiveDate);

                if (cancellationDate < this.cancellation.vestingAsOfdate) {
                    uiAlertsService.clearAndError('Cancellation', 'Cancellation date should be greater than or equal to Vesting schedule as of date.');
                    return;
                }

                if (cancellationDate > effectiveDate) {
                    uiAlertsService.clearAndError('Cancellation', 'Effective date should be greater than or equal to Cancellation date.');
                    return;
                }

                let total = this.cancellation.vestingSegments.reduce((a, b) => a + b.cancelShares, 0);
                this.cancellation.deuCancellations.forEach(deu => total += deu.vestingSegments.reduce((a, b) => a + b.cancelShares, 0));

                if (total === 0) {
                    uiAlertsService.clearAndError('Cancellation', 'There are no shares to cancel.');
                    return;
                }

                //validate vesting segments
                let errorMessages = [];
                let errorMessage: { title?: string; msg?: string } = {};
                let cancelSegmentValid = true;
                let noAwardCancellationDates = [];
                this.cancellation.vestingSegments.forEach(segment => {
                    if (segment.cancelShares === 0) {
                        noAwardCancellationDates.push(segment.vestDate.toLocaleDateString());
                    }
                    if (segment && !segment.disabled && (segment.cancelShares === undefined || (segment.cancelShares || 0) > ((segment.shares - segment.exercised - segment.cancelledShares) || 0))) {
                        errorMessage = {
                            title: 'Cancellation Vesting segment',
                            msg: 'Cancel/Forfeit should be in the range of 0 and ' + (segment.shares - segment.exercised - segment.cancelledShares) + ' for the vest date - ' + segment.vestDate.toLocaleDateString() + '.'
                        };
                        errorMessages.push(errorMessage);
                        cancelSegmentValid = false;
                    }
                    if (segment && !segment.disabled && segment.cancelShares > 0 && segment.cancellationReason === this.constants.cancellationReason.cancellation && !segment.expenseTreatment) {
                        if ([this.constants.baseGrantType.award, this.constants.baseGrantType.perfAward].indexOf(this.baseType()) >= 0 ||
                            [this.constants.baseGrantType.option, this.constants.baseGrantType.perfOption].indexOf(this.baseType()) >= 0 &&
                            segment.vestDate > this.cancellation.cancellationDate) {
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
                let cancelDeuSegmentValid = true;
                let deuCancelled = {};
                this.cancellation.deuCancellations.forEach(deu => {
                    deu.vestingSegments.forEach(segment => {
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
                            const cashIsNumber = parseFloat(segment.cancelCash);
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

                let deuWithNoAwardCancellationValid = true;
                let deuVestDatesWithIssue = '';
                for (let key in deuCancelled) {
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
                    errorMessages.forEach(error => {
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
                const isValid = this.validationContext.isValid();
                if (!isValid) {
                    uiAlertsService.clearAndError('Cancellation', 'Fix all the issues on the webpage before continuing.');
                    $scope.$broadcast('createNewCancellationValidation', true);
                } else {
                    //if valid then start saving
                    this.grantService.isInitialized.initialized = false;

                    let cancelPromise: ng.IPromise<any>;
                    // this is where we save the changes for the cancellation
                    if (this.baseType() === this.constants.baseGrantType.option) {
                        cancelPromise = this.grantService.cancelOption(this.grantService.grant.id, this.cancellation);
                    } else if (this.baseType() === this.constants.baseGrantType.award) {
                        cancelPromise = this.grantService.cancelAward(this.grantService.grant.id, this.cancellation);
                    } else if (this.baseType() === this.constants.baseGrantType.perfAward) {
                        cancelPromise = this.grantService.cancelPerformanceAward(this.grantService.grant.id, this.cancellation);
                    } else if (this.baseType() === this.constants.baseGrantType.perfOption) {
                        cancelPromise = this.grantService.cancelPerformanceOption(this.grantService.grant.id, this.cancellation);
                    }

                    cancelPromise.then(resp => {
                        if (!resp.successful) {
                            uiAlertsService.clearAlerts();
                            resp.errors.forEach(err => {
                                uiAlertsService.addNew('error', 'Cancellation', err);
                            });
                            return;
                        } else {
                            uiAlertsService.clearAndSuccess('Cancellation');
                            $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                        }
                    });
                    cancelPromise.catch(error => {
                        uiAlertsService.clearAlerts();
                        if (error.data) {
                            if (error.data.errors && error.data.errors.length > 0) {
                                error.data.errors.forEach(err => {
                                    uiAlertsService.addNew('error', 'Cancellation', err);
                                });
                            } else {
                                uiAlertsService.addNew('error', 'Cancellation', error.data.Message);
                            }
                        }
                        this.grantService.isInitialized.initialized = true;
                    });
                }
            };


            vm.exitWithoutSaving = () => {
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

            $scope.$on('grantDataReady', () => {
                if (this.exitSelected) {
                    $state.go('Cancellations', null, { reload: true });
                } else {
                    initPartialCancellationData();
                }
            });

            // validation
            $scope.$watch('createNewCancellationForm.$valid', value => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.createNewCancellationForm = value;
                }
            });

            $scope.$on('createNewCancellationValidation', () => {
                this.valSvc.setFormDirty($scope.createNewCancellationForm);
            });
        }

    })();
}