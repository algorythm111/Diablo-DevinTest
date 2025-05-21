(() => {
    angular.module('admin.participants').controller('historyController', editEmployeeInfoControllerFn);

    editEmployeeInfoControllerFn.$inject = [
        "$uibModalInstance",
        "$q",
        "gatewaySvc",
        "$scope",
        "historicalItems",
        "availableOptions",
        "label",
        "controlType",
        "forceReadOnly",
        "$localStorage",
        "hireDate",
        "modalAlertService",
        "participantGatewaySvc",
        "participantSvc",
        "$confirm",
    ];

    function editEmployeeInfoControllerFn(
        $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        $q: ng.IQService,
        gatewaySvc: GatewayService,
        $scope/*: ng.IScope*/,
        historicalItemsPromise,
        availableOptions,
        label: string,
        controlType: string,
        forceReadOnly,
        $localStorage: LocalStorageService,
        hireDate: Date,
        modalAlertService,
        participantGatewaySvc,
        participantSvc,
        $confirm: IConfirmFactory,
    ) {

        modalAlertService.clearAlerts();
        var vm = this;

        vm.allowOriginalDeleteItems = [
            "TITLE", "DEPARTMENT", "BRANCH/LOCATION", "SECTION", "SUBSIDIARY", "TAX ENTITY CODE", "EXPERIENCE GROUP", "TAX GROUP"
        ];

        if (angular.isArray(availableOptions)) {
            availableOptions.forEach(function (item) {
                if (item.id && item.id.length === 1 && typeof item.id === "string") {
                    item.id = item.id.toUpperCase();
                }
            });
            vm.isRequired = _.first(availableOptions)?.isRequired;
            const allowDeleteItem = _.first(availableOptions)?.allowDeleteItem;
            vm.isParticipantAttribute = _.first(availableOptions)?.isParticpanAttribute;
            if (allowDeleteItem)
                vm.allowOriginalDeleteItems.push(allowDeleteItem);
        }
        if (angular.isDefined(forceReadOnly)) {
            vm.forceReadOnly = forceReadOnly;
        } else {
            vm.forceReadOnly = false;
        }

        vm.allowOriginalDelete = false;
        vm.canModifyOriginal = false;
        if ($localStorage.userProfileLocal.roleId === 31) {
            vm.safeForReadOnly = false;
        } else {
            vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        }

        vm.controlType = controlType;
        vm.hireDate = hireDate;
        vm.earliestHireStatusAsOf = null;
        vm.isDate = false;
        vm.isDropdown = false;
        vm.isCheckbox = false;
        vm.isNumberInput = false;
        vm.isTextInput = false;
        vm.historicalItemsPromise = historicalItemsPromise;
        vm.availableOptions = availableOptions;
        vm.label = label;
        vm.historicalItems = [];
        vm.spinner = { active: true };
        vm.deletedItems = [];
        vm.changedItems = [];
        vm.shouldDisableSelect = false;
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.isoCount = 0;
        vm.inputMaxLength = 100;
        vm.isRequired = false;

        if (vm.participantService &&
            vm.participantService.equityHolder &&
            vm.participantService.equityHolder.equityHolderCompanyInfo &&
            vm.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf) {
            vm.earliestHireStatusAsOf = vm.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf;
        }

        //vm.shouldDisableSelect = true;
        vm.canModifyOriginal = vm.label === 'STATUS';
        vm.allowOriginalDelete = _.contains(vm.allowOriginalDeleteItems, vm.label);

        if (angular.isUndefined(vm.controlType)) {
            vm.controlType = 'dropdown';
        }
        vm.isDate = vm.controlType === 'date';
        vm.isDropdown = vm.controlType === 'dropdown';
        vm.isCheckbox = vm.controlType === 'checkbox';
        vm.isNumberInput = vm.controlType === 'numberInput';
        vm.isTextInput = vm.controlType === 'textInput';
        vm.isTypeahead = vm.controlType === 'typeahead';

        $q.when(vm.historicalItemsPromise).then(function (result) {
            vm.historicalItems = result.data;
            vm.historicalItems.forEach(function (item) {
                // fix the date formatting from .net
                item.asOfDate = new Date(item.asOfDate);
                if (vm.isDate) {
                    item.value = new Date(item.value);//.toUTCString().toISOString()).substring(0, 10);
                }
                if (vm.isNumberInput) {
                    item.value = parseFloat(item.value);
                }
                item.isChecked = item.value == 'true';
            });
            vm.spinner.active = false;
        });
        var pathArray = window.location.pathname.split('/');
        var equityholderId = pathArray.pop();

        if (equityholderId !== "Detail") {
            getActiveIsoCount();
        }

        function getActiveIsoCount() {
            vm.participantGateway.getActiveIsoCount(equityholderId)
                .then(function (result) {
                    vm.isoCount = result.data;
                }).catch(function (err) {
                    console.log(err);
                    vm.isoCount = 0;
                });
        }

        vm.ok = function () {
            $uibModalInstance.close(null);
        }

        vm.onChange = function (item) {
            if (vm.isCheckbox) {
                if (item.isChecked) {
                    item.identifier = 'Y';
                    item.value = 'true';
                } else {
                    item.identifier = 'N';
                    item.value = 'false';
                }
            } else if (vm.isDate) {
                item.value = item.identifier;
            } else if (vm.isNumberInput) {
                item.identifier = item.value;
            } else {
                var lookupIndex = _.findLastIndex(vm.availableOptions, { value: item.value });
                item.identifier = vm.availableOptions[lookupIndex]?.id;
            }

            if (item.identifier === 'y') { item.identifier = 'Y'; }
            if (item.identifier === 'n') { item.identifier = 'N'; }

            var index = _.findLastIndex(vm.changedItems, { asOfDate: item.asOfDate });
            if (index > -1) {
                vm.changedItems.splice(index, 1);
            }
            vm.changedItems.push(item);

            vm.isRequired = _.first(availableOptions)?.isRequired;
        }

        vm.typeaheadSelect = function ($item, $model, $label, $event, item) {
            vm.changedItems.push({ asOfDate: item.asOfDate, identifier: item.value.id });
        }

        function showTerminationOverrideWarning(item) {
            if (item && item.identifier === 'T' && item.value === 'Terminated') {
                const arr = participantSvc.equityHolder.terminationOverrides as Array<any>;
                if (Array.isArray(arr) && arr.length) {
                    return $confirm({
                        title: 'Warning',
                        text: 'You are about to remove a termination for this participant. This participant has a grant that was modified due to a termination override. Removing this termination will revert the grant modification. Please ensure this is the intended action.',
                        ok: 'Proceed',
                    }, { size: 'sm' });
                }
            }

            return $q.resolve();
        }

        vm.delete = function (item) {
            showTerminationOverrideWarning(item).then(() => {
                var index = _.findLastIndex(vm.historicalItems, { asOfDate: item.asOfDate });
                vm.deletedItems.push(item);
                vm.historicalItems.splice(index, 1);
            });
        }

        vm.save = function () {
            if (vm.typeaheadLoading) return;
            modalAlertService.clearAlerts();
            // get status history to compare changes against
            var origStatuspromise = vm.participantGateway.getStatusHistory(vm.participantService.equityHolderId);
            origStatuspromise.then(function (result) {
                vm.origHistoricalItems = result.data;

                var alert = { type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };
                // validate all status as of dates except for the first
                if (vm.label === "STATUS") {
                    var hasError = false;

                    // check if invalidity
                    var activeForm = $scope.historyBodyForm;
                    if (activeForm.$invalid) {
                        vm.alertsService.addNewAlert(alert);
                        return;
                    }

                    // check for as of dates
                    var firstStatusDateTime = vm.historicalItems[0].asOfDate;
                    for (var i = 1, m = vm.historicalItems.length; i < m; i++) {
                        var currentDateTime = vm.historicalItems[i].asOfDate;
                        if (firstStatusDateTime.getTime() < vm.hireDate.getTime()) {
                            if (currentDateTime.getTime() <= firstStatusDateTime.getTime()) {
                                alert.message = "Effective date must be after the effective date " + convertToDateString(firstStatusDateTime) + ".";
                                hasError = true;
                            }
                        } else {
                            if (currentDateTime.getTime() <= vm.hireDate.getTime()) {
                                alert.message = "Effective date must be after the effective date " + convertToDateString(vm.hireDate) + ".";
                                hasError = true;
                            }
                        }
                        // only allow change date of 1st item
                        // if other item changed we remove it from changeditem and reset the asofdate back to the original
                        var origDate = new Date(vm.origHistoricalItems[i].asOfDate);
                        if (currentDateTime.getTime() !== origDate.getTime() && i !== 0
                            && (vm.origHistoricalItems[i].value === 'Active' || vm.origHistoricalItems[i].value === 'Terminated')) {
                            alert.message = "Only the earliest status date can be updated, reverting change back to " + convertToDateString(origDate) + ".";
                            var index = _.findLastIndex(vm.changedItems, { asOfDate: currentDateTime });
                            vm.changedItems.splice(index, 1);
                            vm.historicalItems[i].asOfDate = origDate;
                            modalAlertService.addNewAlert(alert);
                            return;
                        }
                        if (hasError) {
                            vm.historicalItems[i].class = "part-error-field";
                            modalAlertService.addNewAlert(alert);
                            return;
                        }
                    }
                }
                result.changedItems = _.sortBy(vm.changedItems, 'asOfDate');
                const allItemsSorted = _.sortBy(vm.historicalItems, 'asOfDate');
                result.currentItem = _.last(allItemsSorted);
                result.onlyOneDateLeft = vm.historicalItems.length === 1;
                result.isoCount = 0;
                vm.deletedItems.forEach(function (item) {
                    let index = _.findLastIndex(vm.changedItems, { asOfDate: item.asOfDate });
                    if (index > -1) {
                        vm.changedItems.splice(index, 1);
                    }
                });
                result.deletedItems = vm.deletedItems;

                if (vm.isParticipantAttribute) {
                    vm.historicalItems = filterSkipNextIfSame(allItemsSorted, 'value');
                }

                if (vm.label === "RELATIONSHIP" && result.currentItem.value === "Non-Employee" && vm.isoCount > 0) {
                    result.isoCount = vm.isoCount;
                }
                $uibModalInstance.close(result);
            });
        }

        const filterSkipNextIfSame = <T, K extends keyof T>(arr: T[], key: K): T[] => {
            const result: T[] = [];

            for (let i = 0; i < arr.length; i++) {
                // Check if the current object's key value is the same as the previous object's key value
                if (i > 0 && arr[i][key].toString().toUpperCase() === arr[i - 1][key].toString().toUpperCase()) {
                    // Skip the next object
                    vm.deletedItems.push(arr[i]);
                    continue;
                }
                // Add the current object to the result array
                result.push(arr[i]);
            }

            return result;
        };

        vm.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        vm.limitTo = (event, maxLength) => {
            if (event.target.value.length === maxLength)
                event.preventDefault();
        };

        function convertDateToUTC(date) {
            return new Date(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(), date.getUTCSeconds());
        }

        function convertToDateString(date) {
            return (date.getMonth() + 1) + '/' + date.getDate() + '/' + date.getFullYear();
        }

        $scope.$watch(function () {
            return $scope.historyBodyForm.$valid;
        },
            function (newVal) {
                if (vm.label === "STATUS") {
                    if (newVal) {
                        vm.historicalItems.forEach(function (item) {
                            item.class = "";
                        });

                    }
                }
            });
    }
})();
