(function () {

    'use strict';

    angular.module('admin.transactions').controller('adminTransactionsSecurityTransactionsNewTransactionHeaderController', ctrlFn);

    ctrlFn.$inject = ["transactionSvc", "$scope", "uiAlertsService", "$state", "validationService", "$q"];
    function ctrlFn(transactionSvc, $scope, uiAlertsService, $state, validationService, $q) {

        var vm = this;
        vm.newTransaction = { issueType: 'Stock Sale' };
        vm.certificatePrefix = "";
        vm.transactionSvc = transactionSvc;
        vm.valSvc = validationService;
        vm.pageName = "Participants Selection";
        vm.validationContext = {
            newSecurityTransactionForm: true
        }
        vm.spinner = {
            active: false
        };
        vm.selectUsersTemplate = "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newTransactionSelectUser.html";
        vm.completeDetailsTemplate = "/EM/Areas/Administration/Angular/Transactions/admin.transactions.tmpl.newTransactionDetails.html";
        vm.goToSelectUsers = function () {
            vm.selectingUsers = true;
            $state.go("Transactions.SecurityTransactions.NewTransaction.SelectSecurityOwner");
        }

        vm.goToCompleteDetails = function() {
            vm.selectingUsers = false;
            $state.go("Transactions.SecurityTransactions.NewTransaction.CompleteDetails");
        }
        if (!angular.isDefined(vm.selectingUsers)) {
            vm.goToSelectUsers();
        }

        vm.save = function() {
            vm.persist(false);
        }

        vm.saveAndExit = function() {
            vm.persist(true);
        }

        vm.exit = function() {
            $state.go("Transactions.SecurityTransactions");
        }

        vm.validateSelectedUsers = function() {
            let alert;
            if(vm.selectedSecurityOwners.length > 0) {                
                uiAlertsService.clearAlerts();
                vm.goToCompleteDetails();
            }
            else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                if (vm.selectedSecurityOwners.length === 0) {
                    alert.message = "A Security Owner must be selected";
                }
                uiAlertsService.addNewAlert(alert);
            }
        }

        vm.persist = function(shouldExit) {
            
            var isValid = vm.validationContext.newSecurityTransactionForm;
            var alert;
            if (isValid && vm.selectedSecurityOwners.length > 0) {
                var promises = [];
                vm.transactionSvc.isInitialized.initialized = false;
                uiAlertsService.clearAlerts();
                alert = {
                    type: "info",
                    message: "Saving Transaction(s)."
                };
                uiAlertsService.addNewAlert(alert);
                vm.selectedSecurityOwners.forEach(function (owner) {
                    vm.newTransaction.issueType = 'Stock Sale'; // hard coded type for new security issuances
                    vm.newTransaction.registeredOwner = owner;
                    vm.newTransaction.issueStatus = "Active";
                    vm.newTransaction.equityholderId = owner.id;
                    var savePromise = vm.transactionSvc.createSecurityTransaction(vm.newTransaction);
                    promises.push(savePromise);
                });
                $q.all(promises)
                    .then(function() {
                            vm.transactionSvc.isInitialized.initialized = true;
                            uiAlertsService.clearAlerts();
                            var alert = {
                                type: "success",
                                message: "Transaction Saved."
                            }
                            uiAlertsService.addNewAlert(alert);
                            if (shouldExit) {
                                vm.exit();
                            }
                        },
                        function(response) {
                            vm.transactionSvc.isInitialized.initialized = true;
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(response);
                        });
            } else {
                uiAlertsService.clearAlerts();
                vm.validationContext.persistTabErrors = true;
                alert = {};
                alert.type = "danger";
                if (vm.selectedSecurityOwners.length === 0) {
                    alert.message = "A Security Owner must be selected";
                } else {
                    alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                }
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }
        vm.actionList = [
            {
                displayName: 'Save',
                action: vm.save
            },
            {
                displayName: 'Save and Exit',
                action: vm.saveAndExit
            },
            {
                displayName: 'Exit Without Saving',
                action: vm.exit
            }
        ];

        // column definitions to be passed into the list page directive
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

        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var promise = vm.transactionSvc.getSecurityOwners(pageNum, pageSize, asOfDate, filters, sort);
            return promise;
        }

        vm.updateCertificateNumberFromSecurity = function() {
            var selectedSecurity = _.findWhere(vm.securities, { id: vm.newTransaction.security.id });
            vm.newTransaction.certificateNumber = selectedSecurity.nextCertificateNumber;
            vm.certificatePrefix = selectedSecurity.certificatePrefix;
        }

        vm.loadSecurities = function() {
            var promise = vm.transactionSvc.getSecurities();
            promise.then(function(result) {
                vm.securities = result.data;
            });
        }();

        // validation
        $scope.$watch('newSecurityTransactionForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.newSecurityTransactionForm = value;
                vm.valSvc.setFormDirty($scope.newSecurityTransactionForm);
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.newSecurityTransactionForm);
        });
    }
})();