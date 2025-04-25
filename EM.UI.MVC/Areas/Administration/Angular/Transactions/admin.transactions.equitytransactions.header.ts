(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsEquityTransactionsHeaderCtrl", ctrlFn);

    ctrlFn.$inject = [
        "transactionSvc",
        "$stateParams",
        "$state",
        "uiAlertsService",
        "$scope",
        "$uibModal",
        "exerciseStatusEnum",
        "$localStorage",
        "$confirm",
        "roleEnum",
        "customModalTemplateProvider"
    ];

    function ctrlFn(
        transactionSvc: TransactionService,
        $stateParams: ng.ui.IStateParamsService,
        $state: ng.ui.IStateService,
        uiAlertsService: uic.UiAlertsService,
        $scope,
        $uibModal: ng.ui.bootstrap.IModalService,
        exerciseStatusEnum,
        $localStorage: LocalStorageService,
        $confirm: IConfirmFactory,
        roleEnum: RoleEnum,
        customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider
    ) {
        var vm = this;
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.exerciseId = Number($stateParams.id);
        vm.transactionSvc.rsEventId = Number($stateParams.id);
        vm.transactionSvc.prevExerciseStatus = null;
        vm.transactionSvc.sourceEvent = null;
        vm.transactionSvc.isInitialized.initialized = false;

        $scope.rsEventDetailForm = {};
        $scope.optionDetailForm = {};
        $scope.piuRepurchaseEventForm = {};

        vm.isDocumentsTabActive = function () {
            return $state.current.name === 'Transactions.EquityTransactions.Details.DocumentsTab'
                || $state.current.name === 'Transactions.EquityTransactions.Details.RSDocuments';
        }

        vm.isRsEventTabBarDisplayed = function () {
            if (!vm.transactionSvc.isDocumentManagementEnabled) {
                return false;
            }

            return $state.current.name === 'Transactions.EquityTransactions.Details.RSEvent'
                || $state.current.name === 'Transactions.EquityTransactions.Details.RSDocuments'
        }

        vm.isExercise = function () {
            return $state.current.name !== 'Transactions.EquityTransactions.Details.RSEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PerformanceEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PIUEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PPIUEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PiuRepurchaseEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.RSDocuments';
        }

        vm.save = function () {
            vm.prePersistExercise(false);
        };

        vm.saveAndExit = function () {
            vm.prePersistExercise(true);
        };

        vm.exit = function () {
            window.location.href = '/em/Administration/Transactions/Index';
        };

        vm.viewRelatedParticipant = function () {
            if ($state.current.name === "Transactions.EquityTransactions.Details.RSEvent" ||
                $state.current.name === "Transactions.EquityTransactions.Details.RSDocuments" ||
                $state.current.name === "Transactions.EquityTransactions.Details.PerformanceEvent" ||
                $state.current.name === "Transactions.EquityTransactions.Details.PIUEvent" ||
                $state.current.name === "Transactions.EquityTransactions.Details.PPIUEvent") {
                window.location.href = '/em/Administration/Participants/Detail/' + vm.transactionSvc.rsEvent.equityHolder.id;
                return;
            }
            if ($state.current.name === "Transactions.EquityTransactions.Details.PiuRepurchaseEvent") {
                window.location.href = '/em/Administration/Participants/Detail/' + vm.transactionSvc.piuRepurchaseEvent.equityHolder.id;
                return;
            }
            window.location.href = '/em/Administration/Participants/Detail/' + vm.transactionSvc.exercise.equityholder.id;
        };

        vm.viewRelatedGrant = function () {
            if ($state.current.name === "Transactions.EquityTransactions.Details.RSEvent" ||
                $state.current.name === "Transactions.EquityTransactions.Details.RSDocuments" ||
                $state.current.name === "Transactions.EquityTransactions.Details.PerformanceEvent" ||
                $state.current.name === "Transactions.EquityTransactions.Details.PIUEvent" ||
                $state.current.name === "Transactions.EquityTransactions.Details.PPIUEvent") {
                if (vm.transactionSvc.rsEvent.restrictedAward.performanceAwardType && vm.transactionSvc.rsEvent.restrictedAward.awardType === "PIU") {
                    window.location.href = "/em/Administration/Grants/Detail/P" + vm.transactionSvc.rsEvent.restrictedAward.awardType + "/" + vm.transactionSvc.rsEvent.awardId;
                    return;
                } else {
                    window.location.href = "/em/Administration/Grants/Detail/" + vm.transactionSvc.rsEvent.restrictedAward.awardType + "/" + vm.transactionSvc.rsEvent.awardId;
                    return;
                }
            }
            if ($state.current.name === "Transactions.EquityTransactions.Details.PiuRepurchaseEvent") {
                if (vm.transactionSvc.piuRepurchaseEvent.restrictedAward.performanceAwardType && vm.transactionSvc.piuRepurchaseEvent.restrictedAward.awardType === "PIU") {
                    window.location.href = "/em/Administration/Grants/Detail/P" + vm.transactionSvc.piuRepurchaseEvent.restrictedAward.awardType + "/" + vm.transactionSvc.piuRepurchaseEvent.awardId;
                    return;
                } else {
                    window.location.href = "/em/Administration/Grants/Detail/" + vm.transactionSvc.piuRepurchaseEvent.restrictedAward.awardType + "/" + vm.transactionSvc.piuRepurchaseEvent.awardId;
                    return;
                }
            }

            window.location.href = "/em/Administration/Grants/Detail/" + vm.transactionSvc.exercise.grant.awardType + "/" + vm.transactionSvc.exercise.grant.id;
        };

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
            recalculatePromise.then(() => {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();
                $state.go("Transactions.EquityTransactions.Details.DetailsTab", { id: $stateParams.id }, { reload: true });
                updateActionMenu();
            });
            recalculatePromise.catch(response => {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            recalculatePromise.finally(() => {
                vm.transactionSvc.initializeExercise();
            });
        };

        vm.saveAsSettled = function () {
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

            vm.transactionSvc.prevExerciseStatus = vm.transactionSvc.exercise.transaction.exerciseStatus;
            vm.transactionSvc.exercise.transaction.exerciseStatus = status;
            vm.prePersistExercise(false);
        };

        vm.isLongSharesEnabled = function () {
            return typeof $localStorage.userProfileLocal.enableLongShares === "boolean" &&
                $localStorage.userProfileLocal.enableLongShares;
        };

        function isWhtcExercise() {
            return vm.transactionSvc.exercise && vm.transactionSvc.exercise.transaction &&
                (vm.transactionSvc.exercise.transaction.grantPaymentMethod === "Withhold to Cover" ||
                    vm.transactionSvc.exercise.transaction.taxPayment === "Withhold to Cover");
        }

        function isCashExercise() {
            return vm.transactionSvc.exercise && vm.transactionSvc.exercise.transaction &&
                (vm.transactionSvc.exercise.transaction.grantPaymentMethod === "Cash/Check" ||
                    vm.transactionSvc.exercise.transaction.taxPayment === "Cash/Check");
        }

        vm.prePersistExercise = function (shouldExit) {
            // If LongShares is Enabled
            const isExercise = !!vm.transactionSvc.exercise && !!vm.transactionSvc.exercise.transaction;
            const hasAnyLots = isExercise && (
                vm.transactionSvc.exercise.transaction.hasLongSharesLots ||
                vm.transactionSvc.exercise.transaction.hasCreatedLongSharesLots);
            if (isExercise && !hasAnyLots && vm.isLongSharesEnabled() && vm.transactionSvc.exercise.transaction.roleAllowedToCreateLots) {
                const newStatus = vm.transactionSvc.exercise.transaction.exerciseStatus;
                const exerciseStatusAllowsLotCreation = newStatus === exerciseStatusEnum.settled ||
                    (!isWhtcExercise() && !isCashExercise() && newStatus === exerciseStatusEnum.transacted);
                const shouldCreateLot = vm.transactionSvc.prevExerciseStatus !== null && exerciseStatusAllowsLotCreation;

                if (shouldCreateLot) {
                    // Display a confirmation message to create lot when the exercise is saved.
                    $confirm({
                        text: `Share lots will be created and will be sent to the broker for allocation to participants' accounts. <br /><br /> \
                           <em><strong>Warning:</strong> The allocation request cannot be reversed, Continue?</em>` },
                        { size: "sm", template: customModalTemplateProvider.template })
                        .then(() => {
                            vm.persistExercise(shouldExit, true);
                        }, () => {
                            vm.transactionSvc.exercise.transaction.exerciseStatus = vm.transactionSvc.prevExerciseStatus;
                        });
                } else {
                    vm.persistExercise(shouldExit);
                }
            } else {
                vm.persistExercise(shouldExit);
            }
        };

        vm.printSummary = function () {
            const modalInstance = $uibModal.open({
                templateUrl: "/EM/Areas/Administration/Angular/Transactions/admin.transactions.modal.printTransactionSummary.html",
                controller: "adminTransactionsPrintSummaryController",
                size: "full",
                controllerAs: "ctrl"
            });
        };

        vm.savePiuRepurchase = () => {
            vm.persistPiuRepurchase(false);
        };

        vm.savePiuRepurchaseAndExit = () => {
            vm.persistPiuRepurchase(true);
        };

        vm.persistPiuRepurchase = (shouldExit: boolean): void => {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();

            const activeForm = $scope.piuRepurchaseEventForm.eventDetailForm;
            let alert = {} as IAlert;

            if (activeForm.repurchaseDate.$invalid) {
                alert = {
                    type: 'danger',
                    message: 'Repurchase date is required. See the field indicated below.'
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                vm.transactionSvc.isInitialized.initialized = true;
                return;
            }

            const repurchaseDate = new Date(this.transactionSvc.piuRepurchaseEvent.repurchaseDate.getFullYear(),
                this.transactionSvc.piuRepurchaseEvent.repurchaseDate.getMonth(),
                this.transactionSvc.piuRepurchaseEvent.repurchaseDate.getDate());
            const tempDt = new Date();
            const todayDate = new Date(tempDt.getFullYear(), tempDt.getMonth(), tempDt.getDate());

            if (repurchaseDate > todayDate) {
                alert = {
                    type: 'danger',
                    message: `Repurchase date cannot be a future date. See the field indicated below.`
                };
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                vm.transactionSvc.isInitialized.initialized = true;
                return;
            }

            const scheduleDate = this.transactionSvc.piuRepurchaseEvent.scheduledDate;
            if (repurchaseDate < scheduleDate) {
                alert = {
                    type: 'danger',
                    message: `Repurchase date cannot be before scheduled date. See the field indicated below.`
                };
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                vm.transactionSvc.isInitialized.initialized = true;
                return;
            }

            if (activeForm.repurchasePrice.$invalid) {
                alert = {
                    type: 'danger',
                    message: 'Repurchase price is required. See the field indicated below.'
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                vm.transactionSvc.isInitialized.initialized = true;
                return;
            }

            if (this.transactionSvc.piuRepurchaseEvent.repurchasePrice < 0) {
                alert = {
                    type: 'danger',
                    message: 'Repurchase price must be greater than or equal to 0. See the field indicated below.'
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                vm.transactionSvc.isInitialized.initialized = true;
                return;
            }
            vm.transactionSvc.isInitialized.initialized = false;
            const promise = this.transactionSvc.updatePiuRepurchaseEvent();
            promise.then(result => {
                if (!result.successful) {
                    alert = {
                        type: 'danger',
                        message: 'Unable to update the repurchase for this record.'
                    }
                    uiAlertsService.addNewAlert(alert);
                }
                uiAlertsService.clearAndSuccess('PIU Repurchase Event');
                if (shouldExit) {
                    this.exit();
                } else {
                    this.transactionSvc.initializePiuRepurchaseEvent();
                }
            });
            promise.catch(error => {
                uiAlertsService.clearAlerts();
                if (error.data) {
                    if (error.data.errors && error.data.errors.length > 0) {
                        error.data.errors.forEach(err => {
                            uiAlertsService.addNew('error', 'PIU Repurchase Event', err);
                        });
                    } else {
                        uiAlertsService.addNew('error', 'PIU Repurchase Event', error.data.Message);
                    }
                }
            });
            promise.finally(() => vm.transactionSvc.isInitialized.initialized = true);
        };

        // isAdvisorRole is a boolean flag that will only be true if the current user's role is
        // 'Advisor'. the flag is used to make the 'Save', 'Save and Exit', 'Save as Transacted'
        // and 'Save as Settled' actions for exercises "safe for readonly"
        var isAdvisorRole = !isNaN(+$localStorage.userProfileLocal.roleId) &&
            +$localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor;
        // isReadWriteSecurityLevel considers the current security level of the user & role
        // if true, the security level of the user and role combo is 2 or greater
        var isReadWriteSecurityLevel = !isNaN(+$localStorage.userProfileLocal.securityLevel) &&
            +$localStorage.userProfileLocal.securityLevel > 1;

        if ($state.current.name === 'Transactions.EquityTransactions.Details.RSEvent'
            || $state.current.name === 'Transactions.EquityTransactions.Details.RSDocuments') {
            // init rs event detail
            vm.transactionSvc.transactionType = "RS Event";

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                }
            ] as uic.types.ICallbackAction[];
        }
        else if ($state.current.name === 'Transactions.EquityTransactions.Details.PerformanceEvent') {

            vm.transactionSvc.transactionType = "Performance Event";

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit,
                    safeForReadOnly: false
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                }
            ] as uic.types.ICallbackAction[];
        }
        else if ($state.current.name === 'Transactions.EquityTransactions.Details.PIUEvent'
            || $state.current.name === 'Transactions.EquityTransactions.Details.PPIUEvent') {

            vm.transactionSvc.transactionType = "PIU Event";
            vm.transactionSvc.isPerformancePiu = $state.current.name === 'Transactions.EquityTransactions.Details.PPIUEvent';

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit,
                    safeForReadOnly: false
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                }
            ] as uic.types.ICallbackAction[];
        } else if ($state.current.name === 'Transactions.EquityTransactions.Details.PiuRepurchaseEvent') {
            vm.transactionSvc.transactionType = "PIU Repurchase";
            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.savePiuRepurchase,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.savePiuRepurchaseAndExit,
                    safeForReadOnly: false,
                    disabled: () => !transactionSvc.isInitialized.initialized
                }, {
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
            ] as uic.types.ICallbackAction[];
        } else {
            vm.transactionSvc.transactionType = "Exercise";

            vm.actionList = [
                {
                    displayName: 'SAVE',
                    action: vm.save,
                    safeForReadOnly: isAdvisorRole && isReadWriteSecurityLevel,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'SAVE AND EXIT',
                    action: vm.saveAndExit,
                    safeForReadOnly: isAdvisorRole && isReadWriteSecurityLevel,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'EXIT WITHOUT SAVING',
                    action: vm.exit
                },
                {
                    displayName: "VIEW PARTICIPANT RECORD",
                    action: vm.viewRelatedParticipant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: "VIEW GRANT RECORD",
                    action: vm.viewRelatedGrant,
                    disabled: () => !transactionSvc.isInitialized.initialized
                },
                {
                    displayName: 'RECALCULATE AND SAVE',
                    action: vm.recalculateAndSave,
                    safeForReadOnly: isAdvisorRole && isReadWriteSecurityLevel,
                    disabled: true
                },
                {
                    displayName: 'SAVE AS TRANSACTED',
                    action: vm.revertToTransacted,
                    safeForReadOnly: isAdvisorRole && isReadWriteSecurityLevel,
                    disabled: true
                },
                {
                    displayName: 'SAVE AS SETTLED',
                    action: vm.saveAsSettled,
                    safeForReadOnly: isAdvisorRole && isReadWriteSecurityLevel,
                    disabled: true
                },
                {
                    displayName: "PRINT SUMMARY",
                    action: vm.printSummary,
                    safeForReadOnly: true
                }
            ] as uic.types.ICallbackAction[];
        }

        vm.persistExercise = function (shouldExit, createLot) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.transactionSvc.isInitialized.initialized = false;
            vm.transactionSvc.sourceEvent = null;

            var activeForm = $scope.rsEventDetailForm.eventDetailForm;

            var savePromise;

            let alert = {} as IAlert;

            if ($state.current.name === 'Transactions.EquityTransactions.Details.RSEvent'
                || $state.current.name === 'Transactions.EquityTransactions.Details.RSDocuments'
                || $state.current.name === 'Transactions.EquityTransactions.Details.PerformanceEvent'
                || $state.current.name === 'Transactions.EquityTransactions.Details.PPIUEvent'
                || $state.current.name === 'Transactions.EquityTransactions.Details.PIUEvent'
            ) {

                if (activeForm && activeForm.$invalid) {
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
                    if (vm.transactionSvc.rseventTransactionAttributeForm.$invalid) {
                        uiAlertsService.clearAlerts();
                        alert.type = "danger";
                        alert.message = "There are invalid fields required for save. See the tabs and fields indicated below.";
                        uiAlertsService.addNewAlert(alert);
                        vm.transactionSvc.isInitialized.initialized = true;
                        return null;
                    }
                    vm.transactionSvc.rsEvent.transactionAttributes = vm.transactionSvc.rsEvent.transactionAttributes.filter(t => t.isDirty).map(t => {
                        if (t.dataTypeId == 1 && t.value) {
                            t.value = new Date(t.value).toLocaleDateString('en-US');
                        }
                        t.transactionId = vm.transactionSvc.rsEvent.id;
                        return t;
                    }); 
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
                vm.transactionSvc.sourceEvent = "OptionExercise";
                if (vm.transactionSvc.exerciseTransactionAttributeForm.$invalid) {
                    uiAlertsService.clearAlerts();
                    alert.type = "danger";
                    alert.message = "There are invalid fields required for save. See the tabs and fields indicated below.";
                    uiAlertsService.addNewAlert(alert);
                    vm.transactionSvc.isInitialized.initialized = true;
                    return null;
                }
                vm.transactionSvc.exercise.transaction.transactionAttributes = vm.transactionSvc.exercise.transaction.transactionAttributes.filter(t => t.isDirty).map(t => {
                    if (t.dataTypeId == 1 && t.value) {
                        t.value = new Date(t.value).toLocaleDateString('en-US');
                    }
                    t.transactionId = vm.transactionSvc.exercise.transaction.id;
                    return t;
                }); 
                savePromise = vm.transactionSvc.updateExercise();
            }
            savePromise.then(() => {
                if (shouldExit) {
                    vm.exit();
                }
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavedAlert();

                // Check if we need to create a lot
                if (createLot) {
                    var lotPromise;
                    if (vm.transactionSvc.sourceEvent === "OptionExercise") {
                        lotPromise = vm.transactionSvc.createlot(vm.transactionSvc.exercise.equityholder.id, vm.transactionSvc.exerciseId, vm.transactionSvc.sourceEvent);
                    }
                    lotPromise.then(function (result) {
                        if (!result.successful) {
                            alert.type = "warning";
                            alert.message = result.errors[0];
                            uiAlertsService.addNewAlert(alert);
                        }
                    });
                    lotPromise.catch(function (result) {
                        alert.type = "warning";
                        alert.message = "Failed to create lot.";
                        uiAlertsService.addNewAlert(alert);
                    });
                }

                if ($state.current.name === 'Transactions.EquityTransactions.Details.RSEvent') {
                    $state.go("Transactions.EquityTransactions.Details.RSEvent",
                        { id: $stateParams.id },
                        { reload: false }
                    );
                }
                else if ($state.current.name === 'Transactions.EquityTransactions.Details.RSDocuments') {
                    $state.go("Transactions.EquityTransactions.Details.RSDocuments", { id: $stateParams.id }, { reload: false });
                }
                else if ($state.current.name === 'Transactions.EquityTransactions.Details.DocumentsTab') {
                    $state.go("Transactions.EquityTransactions.Details.DocumentsTab", { id: $stateParams.id }, { reload: false });
                }
                else if ($state.current.name === 'Transactions.EquityTransactions.Details.PerformanceEvent') {
                    $state.go("Transactions.EquityTransactions.Details.PerformanceEvent", { id: $stateParams.id }, { reload: true });
                }
                else if ($state.current.name === 'Transactions.EquityTransactions.Details.PIUEvent') {
                    $state.go("Transactions.EquityTransactions.Details.PIUEvent", { id: $stateParams.id }, { reload: true });
                }
                else if ($state.current.name === 'Transactions.EquityTransactions.Details.PPIUEvent') {
                    $state.go("Transactions.EquityTransactions.Details.PPIUEvent", { id: $stateParams.id }, { reload: true });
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
            savePromise.catch(response => {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(response);
            });
            savePromise.finally(() => {
                if ($state.current.name === "Transactions.EquityTransactions.Details.RSEvent"
                    || $state.current.name === "Transactions.EquityTransactions.Details.RSDocuments") {
                    vm.transactionSvc.initializeRSEventDetail();
                } else if ($state.current.name !== 'Transactions.EquityTransactions.Details.PerformanceEvent'
                    && $state.current.name !== 'Transactions.EquityTransactions.Details.PPIUEvent'
                    && $state.current.name !== 'Transactions.EquityTransactions.Details.PIUEvent') {
                    vm.transactionSvc.initializeExercise(); // use initializeExercise to reload the transaction
                }
            });
            return savePromise;
        }

        function isSaleExercise() {
            return vm.transactionSvc.exercise && vm.transactionSvc.exercise.transaction &&
                (['Sell to Cover', 'Sell All', 'Cashless', 'From Sale Proceeds']
                    .indexOf(vm.transactionSvc.exercise.transaction.grantPaymentMethod) >= 0
                    || ['Sell to Cover', 'Sell All', 'Cashless', 'From Sale Proceeds', '']
                        .indexOf(vm.transactionSvc.exercise.transaction.taxPayment) >= 0);
        }

        function updateActionMenu() {
            if ($state.current.name !== 'Transactions.EquityTransactions.Details.RSEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.RSDocuments'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PerformanceEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PPIUEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PIUEvent'
                && $state.current.name !== 'Transactions.EquityTransactions.Details.PiuRepurchaseEvent') {
                vm.actionList.forEach(function (action) {
                    if (action.displayName === "RECALCULATE AND SAVE") {
                        action.disabled = vm.transactionSvc.exercise.transaction.exerciseStatus === exerciseStatusEnum.settled;
                    }
                    if (action.displayName === 'SAVE AS SETTLED') {
                        // There are three reasons "Save As Settled" may need to be disabled:
                        // 1. The exercise is already settled
                        // 2. The number of shares exercised is zero
                        // 3. The exercise requires Release for Settlement but is not yet released
                        action.disabled = vm.transactionSvc.exercise.transaction.exerciseStatus === exerciseStatusEnum.settled
                            || vm.transactionSvc.exercise.transaction.sharesExercised === 0
                            || !vm.transactionSvc.exercise.transaction.releaseForSettlement
                            && (vm.transactionSvc.exercise.transaction.requireSoaReleaseForSettlementOfSale && isSaleExercise()
                                || vm.transactionSvc.exercise.transaction.requireSoaReleaseForSettlementOfNonSale && !isSaleExercise());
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

        // Two events when we need to change the enabled/disabled state of action menu items:
        // 1. initializeExercise() has initialized transactionSvc.exercise.transaction with the data received from an API request
        //    (This happens after the page is loaded or after the transaction is saved)
        // 2. User has entered the number of shares exercised (potentially changing it to or from zero) 
        $scope.$watchGroup([
            () => { return vm.transactionSvc.exercise.transaction; },
            () => { return vm.transactionSvc.exercise.transaction && vm.transactionSvc.exercise.transaction.sharesExercised; }
        ], () => {
            if (!vm.transactionSvc.exercise.transaction) return;
            if (!vm.transactionSvc.exercise.transaction.exerciseStatus) return;
            updateActionMenu();
        });

        $scope.$watch(() => $state.current.name, (newStateName) => {
            vm.containerClassName = getContainerClassName(newStateName);
        });

        function getContainerClassName(stateName: string) {
            switch (stateName) {
                case "Transactions.EquityTransactions.Details.DocumentsTab":
                case "Transactions.EquityTransactions.Details.RSDocuments":
                    return "static-header-view-container";
                case "Transactions.EquityTransactions.Details.RSEvent":
                case "Transactions.EquityTransactions.Details.PerformanceEvent":
                case "Transactions.EquityTransactions.Details.PIUEvent":
                case "Transactions.EquityTransactions.Details.PPIUEvent":
                case "Transactions.EquityTransactions.Details.PiuRepurchaseEvent":
                case "Transactions.EquityTransactions.Details.DetailsTab":
                        return "container-fluid static-tabless-header-view-container";
                default:
                    return "container static-header-view-container";
            }
        }
    }
})();
