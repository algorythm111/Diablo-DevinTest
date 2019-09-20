(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsEquityTransactionsHeaderCtrl", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$stateParams", "$state", "uiAlertsService", "$scope", "$uibModal", "exerciseStatusEnum"];

    function ctrlFn(transactionSvc, $stateParams, $state, uiAlertsService, $scope, $uibModal, exerciseStatusEnum) {

        var vm = this;
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.exerciseId = Number($stateParams.id);
        vm.transactionSvc.rsEventId = Number($stateParams.id);
        vm.transactionSvc.isInitialized.initialized = false;

        $scope.rsEventDetailForm = {};
        $scope.optionDetailForm = {};

        vm.currentState = $state.current.name;

        vm.save = function () {
            vm.persistExercise(false);
        }
        vm.saveAndExit = function () {
            vm.persistExercise(true);
        }

        vm.exit = function () {
            window.location.href = '/em/Administration/Transactions/Index';
        }

        vm.viewRelatedParticipant = function () {
            if (vm.currentState === "Transactions.EquityTransactions.Details.RSEvent" ||
                vm.currentState === "Transactions.EquityTransactions.Details.PerformanceEvent") {
                window.location.href = '/em/Administration/Participants/Detail/' + vm.transactionSvc.rsEvent.equityHolder.id;

            }
            window.location.href = '/em/Administration/Participants/Detail/' + vm.transactionSvc.exercise.equityholder.id;
        }

        vm.viewRelatedGrant = function () {
            if (vm.currentState === "Transactions.EquityTransactions.Details.RSEvent" ||
                vm.currentState === "Transactions.EquityTransactions.Details.PerformanceEvent") {
                window.location.href = "/em/Administration/Grants/Detail/" + vm.transactionSvc.rsEvent.restrictedAward.awardType + "/" + vm.transactionSvc.rsEvent.awardId;

            }
            window.location.href = "/em/Administration/Grants/Detail/" + vm.transactionSvc.exercise.grant.awardType + "/" + vm.transactionSvc.exercise.grant.id;
        }

        vm.revertToTransacted = function () {
            if (vm.transactionSvc.exercise.transaction.exerciseStatus !== exerciseStatusEnum.settled) {
                vm.ChangeStatus(exerciseStatusEnum.transacted);
            } else {
                // check for exercise approval needed/given already
                if (vm.transactionSvc.exercise.transaction.approvalRequired && vm.transactionSvc.exercise.transaction.approvalDate.toString() === "Invalid Date") {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert("This exercise requires approval before Exercise Status can be changed.");
                    return false;
                }

                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.transactionSvc.isInitialized.initialized = false;
                var updatePromise = vm.transactionSvc.updateExerciseStatus(exerciseStatusEnum.transacted);

                updatePromise.then(function () {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: $stateParams.id }, { reload: true });
                    updateActionMenu();
                });
                updatePromise.catch(function (response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                updatePromise.finally(function () {
                    vm.transactionSvc.isInitialized.initialized = true;
                });
                return updatePromise;
            }
        };

        vm.recalculateAndSave = function () {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.transactionSvc.isInitialized.initialized = false;
            var recalculatePromise = vm.transactionSvc.recalculateAndSavePromise(vm.transactionSvc.exercise.transaction.id, vm.transactionSvc.exercise.transaction);
            recalculatePromise.then(function () {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
                $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: $stateParams.id }, { reload: true });
                updateActionMenu();
            });
            recalculatePromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            recalculatePromise.finally(function () {
                vm.transactionSvc.initializeExercise();
            });
        }

        vm.saveAsSettled = function() {
            vm.ChangeStatus(exerciseStatusEnum.settled);
        };

        vm.ChangeStatus = function (status) {
            // check for exercise approval needed/given already
            if (vm.transactionSvc.exercise.transaction.approvalRequired &&
                vm.transactionSvc.exercise.transaction.approvalDate.toString() === "Invalid Date") {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(
                    "This exercise requires approval before Exercise Status can be changed.");
                return false;
            }

            vm.transactionSvc.exercise.transaction.exerciseStatus = status;
            vm.save();
            $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: $stateParams.id }, { reload: true });
        };


        vm.printSummary = function () {
            var modalInstance = $uibModal.open({
                    templateUrl: "/EM/Areas/Administration/Angular/Transactions/admin.transactions.modal.printTransactionSummary.html",
                    controller: "adminTransactionsPrintSummaryController",
                    size: "full",
                    controllerAs: "ctrl"
                });
        }

        if (vm.currentState === 'Transactions.EquityTransactions.Details.RSEvent') {
            // init rs event detail
            vm.transactionSvc.transactionType = "RS Event";

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: false
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: false
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant
                }
            ];
        }
        else if (vm.currentState === 'Transactions.EquityTransactions.Details.PerformanceEvent') {

            vm.transactionSvc.transactionType = "Performance Event";

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: false
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: false
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit,
                    safeForReadOnly: false
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant
                }
            ];
        } else {
            vm.transactionSvc.transactionType = "Exercise";

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: false
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: false
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant
                },
                {
                    displayName: 'RECALCULATE AND SAVE',
                    action: vm.recalculateAndSave,
                    safeForReadOnly: false,
                    disabled: true

                },
                {
                    displayName: 'SAVE AS TRANSACTED',
                    action: vm.revertToTransacted,
                    safeForReadOnly: false,
                    disabled: true
                },
                {
                    displayName: 'SAVE AS SETTLED',
                    action: vm.saveAsSettled,
                    safeForReadOnly: false,
                    disabled: true
                },
                {
                    displayName: "PRINT SUMMARY",
                    action: vm.printSummary,
                    safeForReadOnly: true
                }
            ];
        }

        vm.persistExercise = function (shouldExit) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.transactionSvc.isInitialized.initialized = false;
            
            var activeForm = $scope.rsEventDetailForm.eventDetailForm;

            var savePromise;
            if (vm.currentState === 'Transactions.EquityTransactions.Details.RSEvent' || vm.currentState === 'Transactions.EquityTransactions.Details.PerformanceEvent') {

                if (activeForm.$invalid) {
                    uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidationForEventDetail", true);
                    vm.transactionSvc.isInitialized.initialized = true;
                    return null;
                } else {
                    //this can now be removed, as we have the hacky time zone converter to remove the time.
                    // if you see this, and it is after Summit 2017, please remove
                    //if (angular.isDate(vm.transactionSvc.rsEvent.eventDate)) {
                    //    vm.transactionSvc.rsEvent.eventDate = vm.transactionSvc.rsEvent.eventDate.toLocaleDateString();                        
                    //}
                    savePromise = vm.transactionSvc.updateRestrictedAwardEvent();
                }

            } else {
                // validate comment length
                if (vm.transactionSvc.exercise.transaction.comment && vm.transactionSvc.exercise.transaction.comment.length > 250) {
                    uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "Exercise comment is limited to 250 characters.";
                    uiAlertsService.addNewAlert(alert);
                    vm.transactionSvc.isInitialized.initialized = true;
                    return null;
                }
                savePromise = vm.transactionSvc.updateExercise();
            }
            savePromise.then(function () {
                if (shouldExit) {
                    vm.exit();
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();

                if (vm.currentState === 'Transactions.EquityTransactions.Details.RSEvent') {
                    $state.go("Transactions.EquityTransactions.Details.RSEvent",
                        { id: $stateParams.id },
                        { reload: false }
                    );
                }
                else if (vm.currentState === 'Transactions.EquityTransactions.Details.PerformanceEvent') {
                    $state.go("Transactions.EquityTransactions.Details.PerformanceEvent", { id: $stateParams.id }, { reload: true });
                }
                else if (window.location.href.endsWith("/Order")) {
                    $state.go("Transactions.EquityTransactions.Details.OrdersTab",
                        { id: $stateParams.id },
                        { reload: false });
                }
                else if (window.location.href.endsWith("/Detail")) {
                    $state.go("Transactions.EquityTransactions.Details.DetailsTab",
                        { id: $stateParams.id },
                        { reload: false });
                }
                else {
                    $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: $stateParams.id }, { reload: true });
                }

                updateActionMenu();
            });
            savePromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            savePromise.finally(function () {
                if (vm.currentState === "Transactions.EquityTransactions.Details.RSEvent") {
                    vm.transactionSvc.initializeRSEventDetail();
                } else {
                    vm.transactionSvc.initializeExercise(); // use initializeExercise to reload the transaction
                }
            });
            return savePromise;
        }

        function updateActionMenu() {
            if (vm.currentState !== 'Transactions.EquityTransactions.Details.RSEvent' && vm.currentState !== 'Transactions.EquityTransactions.Details.PerformanceEvent') {
                vm.actionList.forEach(function (action) {
                    if (action.displayName === "RECALCULATE AND SAVE") {
                        action.disabled = vm.transactionSvc.exercise.transaction.exerciseStatus === exerciseStatusEnum.settled;
                    }
                    if (action.displayName === 'SAVE AS SETTLED') {
                        action.disabled = vm.transactionSvc.exercise.transaction.exerciseStatus === exerciseStatusEnum.settled || vm.transactionSvc.exercise.transaction.sharesExercised === 0;
                    }
                    if (action.displayName === 'SAVE AS TRANSACTED') {
                        action.disabled = vm.transactionSvc.exercise.transaction.exerciseStatus === exerciseStatusEnum.transacted;
                    }
                    if (action.displayName === 'SAVE' || action.displayName === 'SAVE AND EXIT') {
                        action.disabled = vm.transactionSvc.exercise.transaction.sharesExercised === 0;
                    }
                });
            }
        };

        $scope.$watch(function () {
            return vm.transactionSvc.exercise.transaction;
        }, function () {
            if (!vm.transactionSvc.exercise.transaction) return;
            if (!vm.transactionSvc.exercise.transaction.exerciseStatus) return;
            updateActionMenu();
            var transactedDisabled = vm.transactionSvc.exercise.transaction.exerciseStatus === exerciseStatusEnum.transacted;
            if (transactedDisabled) {
                vm.actionList.forEach(function (action) {
                    if (action.displayName === 'SAVE AS SETTLED') {
                        if (vm.transactionSvc.exercise.transaction.requireSoaReleaseForSettlementOfSale &&
                        (['Sell to Cover', 'Sell All', 'Cashless', 'From Sale Proceeds'].indexOf(vm.transactionSvc
                                .exercise.transaction.grantPaymentMethod) >=
                            0 ||
                            ['Sell to Cover', 'Sell All', 'Cashless', 'From Sale Proceeds', ''].indexOf(vm
                                .transactionSvc
                                .exercise.transaction.taxPayment) >=
                            0)) {
                            action.disabled = !vm.transactionSvc.exercise.transaction.releaseForSettlement;
                        }
                        if (vm.transactionSvc.exercise.transaction.requireSoaReleaseForSettlementOfNonSale &&
                        (['Sell to Cover', 'Sell All', 'Cashless', 'From Sale Proceeds'].indexOf(vm.transactionSvc
                                .exercise.transaction.grantPaymentMethod) <
                            0 &&
                            ['Sell to Cover', 'Sell All', 'Cashless', 'From Sale Proceeds', ''].indexOf(vm
                                .transactionSvc
                                .exercise.transaction.taxPayment) <
                            0)) {
                            action.disabled = !vm.transactionSvc.exercise.transaction.releaseForSettlement;
                        }
                    }
                });
            }
        });

        $scope.$watch(function () {
            return vm.transactionSvc.exercise.transaction && vm.transactionSvc.exercise.transaction.sharesExercised;
        }, function () {
            if (vm.transactionSvc.exercise.transaction) {
                updateActionMenu();
            }
        });
    }
})();
