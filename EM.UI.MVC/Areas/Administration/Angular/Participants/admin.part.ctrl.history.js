(function () {
    angular.module('admin.participants').controller('historyController', editEmployeeInfoControllerFn);

    editEmployeeInfoControllerFn.$inject = ["$uibModalInstance", "$q", "gatewaySvc", "$scope", "historicalItems", "availableOptions", "label", "controlType", "forceReadOnly", "$localStorage", "hireDate", "modalAlertService", "participantGatewaySvc", "participantSvc", "uiAlertsService", "$uibModal"];
    function editEmployeeInfoControllerFn($uibModalInstance, $q, gatewaySvc, $scope, historicalItemsPromise, availableOptions, label, controlType, forceReadOnly, $localStorage, hireDate, modalAlertService, participantGatewaySvc, participantSvc, uiAlertsService, $uibModal) {

        modalAlertService.clearAlerts();
        var me = this;

        if (angular.isDefined(availableOptions)) {
            availableOptions.forEach(function (item) {
                if (item.id.length === 1 && typeof item.id === "string") {
                    item.id = item.id.toUpperCase();
                }
            });
        }
        if (angular.isDefined(forceReadOnly)) {
            me.forceReadOnly = forceReadOnly;
        } else {
            me.forceReadOnly = false;
        }

        me.allowOriginalDeleteItems = [
            "TITLE", "DEPARTMENT", "BRANCH/LOCATION", "SECTION", "SUBSIDIARY", "TAX ENTITY CODE", "EXPERIENCE GROUP"
        ];
        me.allowOriginalDelete = false;
        me.canModifyOriginal = false;
        if ($localStorage.userProfileLocal.roleId === 31) {
            me.safeForReadOnly = false;
        } else {
            me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        }

        me.controlType = controlType;
        me.hireDate = hireDate;
        me.earliestHireStatusAsOf = null;
        me.isDate = false;
        me.isDropdown = false;
        me.isCheckbox = false;
        me.isNumberInput = false;
        me.historicalItemsPromise = historicalItemsPromise;
        me.availableOptions = availableOptions;
        me.label = label;
        me.historicalItems = [];
        me.spinner = { active: true };
        me.deletedItems = [];
        me.changedItems = [];
        me.shouldDisableSelect = false;
        me.participantGateway = participantGatewaySvc;
        me.participantService = participantSvc;
        me.isoCount = 0;

        if (me.participantService &&
            me.participantService.equityHolder &&
            me.participantService.equityHolder.equityHolderCompanyInfo &&
            me.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf) {
            me.earliestHireStatusAsOf = me.participantService.equityHolder.equityHolderCompanyInfo.earliestHireStatusAsOf;
        }

        //me.shouldDisableSelect = true;
        me.canModifyOriginal = me.label === 'STATUS';
        me.allowOriginalDelete = _.contains(me.allowOriginalDeleteItems, me.label);

        if (angular.isUndefined(me.controlType)) {
            me.controlType = 'dropdown';
        }
        me.isDate = me.controlType === 'date';
        me.isDropdown = me.controlType === 'dropdown';
        me.isCheckbox = me.controlType === 'checkbox';
        me.isNumberInput = me.controlType === 'numberInput';

        $q.when(me.historicalItemsPromise).then(function (result) {
            me.historicalItems = result.data;
            me.historicalItems.forEach(function (item) {
                // fix the date formatting from .net
                item.asOfDate = new Date(item.asOfDate);
                if (me.isDate) {
                    item.value = new Date(item.value);//.toUTCString().toISOString()).substring(0, 10);
                }
                if (me.isNumberInput) {
                    item.value = parseFloat(item.value);
                }
                item.isChecked = item.value == 'true';
            });
            me.spinner.active = false;
        });

        var pathArray = window.location.pathname.split('/');
        var equityholderId = pathArray.pop();

        if (equityholderId !== "Detail") {
            getActiveIsoCount();
        }

        function getActiveIsoCount() {
            me.participantGateway.getActiveIsoCount(equityholderId)
                .then(function (result) {
                    me.isoCount = result.data;
                }).catch(function (err) {
                    console.log(err);
                    me.isoCount = 0;
                });
        }

        $scope.showEmploymentChangeAlert = function (value, result1) {
            uiAlertsService.clearAlerts();

            if (me.isoCount > 0) {
                var uibModalObj = $uibModal.open({
                    templateUrl: "/em/Areas/Administration/Angular/Participants/admin.part.modal.employmentRelationConfirm.html",
                    controller: "employmentRelationConfirmController",
                    controllerAs: "ctrl",
                    size: "sm"
                });
                uibModalObj.result.then(function (result) {
                    if (result && value === "save") {
                        $uibModalInstance.close(result1);
                    }   
                });
            }
        }

        me.ok = function() {
            $uibModalInstance.close(null);
        }

        me.onChange = function(item) {
            if (me.isCheckbox) {
                if (item.isChecked) {
                    item.identifier = 'Y';
                    item.value = 'true';
                } else {
                    item.identifier = 'N';
                    item.value = 'false';
                }
            } else if (me.isDate) {
                item.value = item.identifier;
            } else if (me.isNumberInput) {
                item.identifier = item.value;
            } else {
                var lookupIndex = _.findLastIndex(me.availableOptions, { value: item.value });
                item.identifier = me.availableOptions[lookupIndex].id;
            }

            if (item.identifier === 'y') { item.identifier = 'Y'; }
            if (item.identifier === 'n') { item.identifier = 'N'; }

            var index = _.findLastIndex(me.changedItems, { asOfDate: item.asOfDate });
            if (index > -1) {
                me.changedItems.splice(index, 1);
            }
            me.changedItems.push(item);
        }

        me.delete = function (item) {
            var index = _.findLastIndex(me.historicalItems, { asOfDate: item.asOfDate });
            me.deletedItems.push(item);
            me.historicalItems.splice(index, 1);
        }

        me.save = function () {
            modalAlertService.clearAlerts();

            var alert = {type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };
            // validate all status as of dates except for the first
            if (me.label === "STATUS") {
                var hasError = false;

                // check if invalidity
                var activeForm = $scope.historyBodyForm;
                if (activeForm.$invalid) {
                    vm.alertsService.addNewAlert(alert);
                    return;
                }

                // check for as of dates
                var firstStatusDateTime = me.historicalItems[0].asOfDate;
                for (var i = 1, m = me.historicalItems.length; i < m; i++) {
                    var currentDateTime = me.historicalItems[i].asOfDate;
                    if (firstStatusDateTime.getTime() < me.hireDate.getTime()) {
                        if (currentDateTime.getTime() <= firstStatusDateTime.getTime()) {
                            alert.message = "Effective date must be after the effective date " + convertToDateString(firstStatusDateTime) + ".";
                            hasError = true;
                        }
                    } else {
                        if (currentDateTime.getTime() <= me.hireDate.getTime()) {
                            alert.message = "Effective date must be after the effective date " + convertToDateString(me.hireDate) + ".";
                            hasError = true;
                        }
                    }
                    if (hasError) {
                        me.historicalItems[i].class = "part-error-field";
                        modalAlertService.addNewAlert(alert);
                        return;
                    }
                }

                if (me.earliestHireStatusAsOf && (me.earliestHireStatusAsOf.getTime() < firstStatusDateTime.getTime()) &&
                    me.participantService.equityHolder.equityHolderCompanyInfo.status === 'Active' && me.participantService.neverBeTerminated) {
                    alert.message = "Hire date cannot be later than any other participant data as of date (" + convertToDateString(me.earliestHireStatusAsOf) + ").";
                    hasError = true;
                    if (hasError) {
                        me.historicalItems[0].class = "part-error-field";
                        modalAlertService.addNewAlert(alert);
                        return;
                    }
                }
            }

            me.deletedItems.forEach(function (item) {
                var index = _.findLastIndex(me.changedItems, { asOfDate: item.asOfDate });
                if (index > -1) {
                    me.changedItems.splice(index, 1);
                }
            });

            var result = {};
            result.deletedItems = me.deletedItems;
            result.changedItems = _.sortBy(me.changedItems, 'asOfDate');
            var allItemsSorted = _.sortBy(me.historicalItems, 'asOfDate');
            result.currentItem = _.last(allItemsSorted);
            result.onlyOneDateLeft = me.historicalItems.length === 1;

            if (me.label === "RELATIONSHIP" && result.currentItem.value === "Non-Employee" && me.isoCount > 0) {
                $scope.showEmploymentChangeAlert("save", result);
            }

            $uibModalInstance.close(result);
        }

        me.cancel = function () {
            $uibModalInstance.dismiss('cancel');
        }

        function convertDateToUTC(date) {
            return new Date(date.getUTCFullYear(), date.getUTCMonth(), date.getUTCDate(), date.getUTCHours(), date.getUTCMinutes(), date.getUTCSeconds());
        }

        function convertToDateString(date) {
            return (date.getMonth() + 1) + '/' + date.getDate() + '/' + date.getFullYear();
        }

        $scope.$watch(function() {
                return $scope.historyBodyForm.$valid;
            },
            function(newVal) {
                if (me.label === "STATUS") {
                    if (newVal) {
                            me.historicalItems.forEach(function(item) {
                                item.class = "";
                            });

                    }
                }
            });
    }
})();
