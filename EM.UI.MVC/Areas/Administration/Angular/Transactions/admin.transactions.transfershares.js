(function() {
    angular.module("admin.transactions")
        .controller("adminTransactionsSecurityTransactionsTransferSharesController", ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$stateParams", "$state", "$q", "uiAlertsService", "validationService", "$scope"];

    function ctrlFn(transactionSvc, $stateParams, $state, $q, uiAlertsService, validationService, $scope) {
        $scope.transferSharesForm = {};
        var vm = this;
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.isInitialized.initialized = true;
        vm.valSvc = validationService;
        uiAlertsService.clearAlerts();
        vm.selectedTransaction = $stateParams.selectedTransaction;
        vm.transactionId = Number($stateParams.id);
        vm.shareReceivers = [];
        vm.sharesRunningTotal = 0;
        vm.selectedUsers = [];
        vm.isAddToListDisabled = false;
        vm.noMoreTransferAllowed = false;
        vm.isTransferBeforeIssue = false;
        vm.issueDate;

        vm.addSelectedUsersToReceiversList = function () {
            vm.selectedUsers.forEach(function (user) {
                var alreadySelectedUser = _.findWhere(vm.shareReceivers, { id: user.id });
                if (angular.isUndefined(alreadySelectedUser) && user.id !== vm.selectedTransaction.equityHolderId) {
                    vm.shareReceivers.push(user);
                }
            });
        }

        vm.processTransfer = function () {

            var isAllSharesGreaterThan0 = isAllSharesGreaterThanZero(vm.shareReceivers);
            var alert;
            if (vm.isTransferBeforeIssue) {
	            uiAlertsService.clearAlerts();
	            alert = {
		            type: "danger",
		            message: "The transfer date " +
			            vm.transferDate.toLocaleDateString() +
			            " cannot be before the issue date " +
			            vm.issueDate.toLocaleDateString() +
			            "."
	            };
                uiAlertsService.addNewAlert(alert);
                return;
            }
            if (vm.shareReceivers.length > 0 && vm.sharesRunningTotal <= vm.selectedTransaction.sharesIssued && isAllSharesGreaterThan0) {
                vm.transactionSvc.isInitialized.initialized = false;
                uiAlertsService.clearAlerts();
                alert = {
                    type: "info",
                    message: "Processing Transfer."
                }
                uiAlertsService.addNewAlert(alert);
                var transferPromises = [];
                var transfers = [];

                vm.shareReceivers.forEach(function(receiver) {
                    var transferDetails = {
                        transferDate: vm.transferDate,
                        sharesTransferred: receiver.sharesToTransfer,
                        targetEquityholderId: receiver.id
                    }
                    transfers.push(transferDetails);
                });
                var promise = vm.transactionSvc.transferShares(vm.transactionId, transfers);
                promise.then(function(results) {
                    uiAlertsService.clearAlerts();
                    vm.transactionSvc.isInitialized.initialized = true;
                    var alert = {
                        type: "success",
                        message: "Shares Transferred Successfully."
                    }
                    uiAlertsService.addNewAlert(alert);

                    $state.go("Transactions.SecurityTransactions.Details", {
                        id: vm.selectedTransaction.id, securityTranscation: "Details", type: "success", message: "Shares Transferred Successfully."
                    });

                    // After the first successful transfer, this issuer cannot do any more transfer. Disable Process Transfer and Add Selected To List buttons.
                    for (var i = 0, m = vm.usersActionList.length; i < m; i++) {
                        if (vm.usersActionList[i].displayName === "ADD SELECTED TO LIST") {
                            vm.usersActionList[i].disabled = true;
                            break;
                        }
                    }

                    for (var j = 0, n = vm.actionList.length; j < n; j++) {
                        if (vm.actionList[j].displayName === "PROCESS SECURITY TRANSFER") {
                            vm.actionList[j].disabled = true;
                            break;
                        }
                    }
                    vm.noMoreTransferAllowed = true;

                });
                promise.catch(function(response) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(response);
                });
                promise.finally(function() {
                    vm.transactionSvc.isInitialized.initialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                alert = {};
                alert.type = "danger";
                if (vm.shareReceivers.length <= 0) {
                    alert.message = "Please fill out details for the share receivers.";
                } else if (vm.sharesRunningTotal > vm.selectedTransaction.sharesIssued) {
                    alert.message = "Shares transfer total cannot exceed shares Issued";
                } else if (!isAllSharesGreaterThan0) {
                    alert.message = "All Shares transferred must be greater than 0.";
                } else {
                    alert.message = "There are missing fields required for save. See the fields indicated below.";
                }
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }

        vm.calculateRunningTotal = function () {
            vm.sharesRunningTotal = 0;
            vm.shareReceivers.forEach(function(receiver) {
                if (receiver.sharesToTransfer) {
                    vm.sharesRunningTotal += Number(receiver.sharesToTransfer);
                }
            });
        }

        vm.loadRelevantTransactions = function () {
            vm.loadingTransactions = true;
            var filters = {};
            filters["id"] = [vm.transactionId];
            filters["issueDate"] = [vm.transferDate];
            var transactionPromise = vm.transactionSvc.getFilteredSecurityTransaction(1, filters);
            transactionPromise.then(function(result) {
	            vm.selectedTransaction = result.data[0];
	            vm.issueDate = new Date(vm.selectedTransaction.issueDate);
                vm.isTransferBeforeIssue = vm.transferDate < vm.issueDate;
                if (vm.isTransferBeforeIssue) {
	                uiAlertsService.clearAlerts();
	                var alert = {
		                type: "danger",
		                message: "The transfer date " +
			                vm.transferDate.toLocaleDateString() +
			                " cannot be before the issue date " +
                            vm.issueDate.toLocaleDateString() +
			                "."
	                };
	                uiAlertsService.addNewAlert(alert);
                }
            });
            transactionPromise.catch(function (response) {
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "danger",
                    message: "There was an error loading transactions."
                }
                uiAlertsService.addNewAlert(alert);
            });
            transactionPromise.finally(function () {
                vm.loadingTransactions = false;
            });
        }

        vm.exit = function() {
            $state.go("Transactions.SecurityTransactions");
        }
        vm.actionList = [
            {
                displayName: "Process Security Transfer",
                action: vm.processTransfer
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];

        vm.usersActionList = [
            {
                displayName: "Add Selected To List",
                action: vm.addSelectedUsersToReceiversList,
                disabled: true
            }
        ];

        vm.columnDefs = [
            // visible columns
            { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, name: 'NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, name: 'equityHolderCode' },
            { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.relationship' },
            { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.status' },
            { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.department' },
            { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.hireDate' },
            { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.branch' },
            { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.section' },
            { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.experienceGroup' },

            // hidden first columns
            { field: 'firstName', displayName: 'FIRST NAME', visible: false, name: 'firstName' },
            { field: 'middleName', displayName: 'MIDDLE NAME', visible: false, name: 'middleName' },
            { field: 'lastName', displayName: 'LAST NAME', visible: false, name: 'lastName' },
            { field: 'ownerName', displayName: 'OWNER NAME', visible: false, name: 'ownerName' },
            { field: 'nickName', displayName: 'NICK NAME', visible: false, name: 'nickName' },
            { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false, name: 'emailAddress' },
            { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false, name: 'referenceField' },
            { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'dateOfBirth' },
            { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'retirementEligibilityDate' },
            { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false, name: 'transferAgentAccountNumber' },
            { field: 'comments', displayName: 'COMMENTS', visible: false, name: 'comments' },
            { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false, name: 'equityHolderInfo.securityHolderGroup' },
            { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, name: 'equityHolderInfo.securityHolderCategory' },
            { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', visible: false, name: 'equityHolderInfo.annualSalary', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, name: 'equityHolderInfo.compensationSource' },
            { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, name: 'equityHolderInfo.citizenship' },
            { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, name: 'equityHolderInfo.exerciseTaxTreatment' },
            { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, name: 'equityHolderInfo.expatriateTaxStatus' },
            { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, name: 'equityHolderInfo.homeCountry' },
            { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, name: 'equityHolderInfo.hostCountry' },
            { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, name: 'equityHolderCompanyInfo.title' },
            { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.subsidiary' },
            { field: 'equityHolderCompanyInfo.taxEntityCode', displayName: 'TAX ENTITY CODE', visible: false, name: 'equityHolderCompanyInfo.taxEntityCode' },
            { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', name: 'equityHolderCompanyInfo.terminationDate' },
            { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.terminationType' },
            { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isBlackoutInsider' },
            { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isSection16Insider' },
            { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOfficer' },
            { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isNamedExecutive' },
            { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isOver10PercentOwner' },
            { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, name: 'equityHolderCompanyInfo.isDirector' },
            { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' }, name: 'equityHolderCompanyInfo.suspendAwardVestUponTerm' },
            { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false, name: 'equityHolderCompanyInfo.ownershipPercent' }
        ];

        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort ) {
            var promise = vm.transactionSvc.getSecurityOwners(pageNum, pageSize, asOfDate, filters, sort);
            return promise;
        }

        function isAllSharesGreaterThanZero(shareReceivers) {
            return shareReceivers.every(function(shareReceiver) {
                return shareReceiver.sharesToTransfer > 0;
            });
        }

        //Validation



        $scope.$watch(function() {
                return vm.selectedUsers;
            },
            function (newVal, oldVal) {

                if (newVal !== oldVal && vm.selectedTransaction) { //check vm.selectedTransaction because it is null when we refresh the page

                    for (var i = 0, m = vm.usersActionList.length; i < m; i++) {
                            if (vm.usersActionList[i].displayName.toUpperCase() === "ADD SELECTED TO LIST") {

                                vm.usersActionList[i].disabled = newVal.length === 0 || angular.isDefined(_.findWhere(newVal, { id: vm.selectedTransaction.equityholderId }));
                                break;
                            }
                    }
                }
            });

    }
})();