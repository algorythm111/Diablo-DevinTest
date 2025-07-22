(function () {
    angular.module("admin.participants")
        .controller("adminParticipantListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "$uibModal", "$scope", "$q", "participantGatewaySvc", "gatewaySvc", "$window", "$sessionStorage", "deleteService", "uiAlertsService", "uiGridConstants", "$localStorage", "listpageSvc", "roleEnum", "uiMessageProvider", "$confirm"];
    function ctrlFn(participantSvc, $uibModal, $scope, $q, participantGatewaySvc, gatewaySvc, $window, $sessionStorage, deleteService, uiAlertsService: uic.UiAlertsService, uiGridConstants, $localStorage, listpageSvc, roleEnum, uiMessageProvider: util.interfaces.IUiMessageProvider, $confirm: IConfirmFactory) {
        var vm = this;
        currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTLIST");

        vm.participantService = participantSvc;
        vm.pptGateway = participantGatewaySvc;
        vm.gatewaySvc = gatewaySvc;
        vm.listpageSvc = listpageSvc;
        vm.showErrorMsg = false;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        vm.localStorage = $localStorage["userProfileLocal"];

        var enableLongShares = vm.localStorage && vm.localStorage.enableLongShares;
        var readonlyMenus = vm.localStorage["readOnlyMenusPerRole"];

        vm.readonlyMenu = false;
        if (angular.isDefined(readonlyMenus) &&
            readonlyMenus.length > 0 &&
            readonlyMenus.indexOf("ADMINISTRATION.GRANTS.GRANTLIST") > -1) {
            vm.readonlyMenu = true;
        }

        vm.hideAction = false;
        //Hide the menus for ESPP PLan Admin role
        if (vm.localStorage.roleId === roleEnum.ESPP_Plan_Admin || vm.localStorage.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.hideAction = true;
        }

        vm.hideMenus = false;
        if (vm.readonlyMenu || vm.hideAction) {
            vm.hideMenus = true;
        }

        vm.isActionMasked = (groupId) => {
            return participantSvc.accessRestrictionConfigurations.maskedGroups.includes(groupId);
        }

        //check to see if we should show or hide participant id for espp roles
        vm.eqhCodeVisible = vm.listpageSvc.EqhCodeVisible();

        vm.spinner = {
            active: true
        };

        // kill the hash
        $window.location.hash = '';

        vm.storage = $sessionStorage;
        // data to be passed into the list page directive
        vm.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        vm.pageName = "Participants";

        // selected participants for bulk edit
        $scope.selectedParticipants = [];

        // all list page data
        vm.listPageData = [];

        // column definitions to be passed into the list page directive
        vm.columnDefs = [
            { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, sort: { direction: uiGridConstants.ASC }, maskColumns: 'f_FIRST NAME|f_LAST NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', maskColumns: 'f_BIRTH DATE' },
            { field: 'participantRetEligibilityDate', displayName: 'PARTICIPANT RETIREMENT ELIGIBILITY DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', maskColumns: 'f_PARTICIPANT RETIREMENT ELIGIBILITY DATE' },
            { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', maskColumns: 'f_RETIREMENT ELIGIBILITY DATE' },
            { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' }, maskColumns: 'f_RELATIONSHIP' },
            { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' }, maskColumns: 'f_STATUS' },
            { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: true, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', maskColumns: 'f_HIRE DATE' },
            { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', maskColumns: 'f_TERMINATION DATE'},
            { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: true, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: 'firstName', displayName: 'FIRST NAME', visible: false, maskColumns: 'f_FIRST NAME' },
            { field: 'middleName', displayName: 'MIDDLE NAME', visible: false, maskColumns: 'f_MIDDLE NAME' },
            { field: 'lastName', displayName: 'LAST NAME', visible: false, maskColumns: 'f_LAST NAME' },
            { field: 'ownerName', displayName: 'OWNER NAME', visible: false, maskColumns: 'f_OWNER NAME' },
            { field: 'nickName', displayName: 'NICK NAME', visible: false, maskColumns: 'f_NICKNAME' },
            { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false, maskColumns: 'g_Contact' },
            { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false, maskColumns: 'f_REFERENCE FIELD' },
            { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false, maskColumns: 'f_TRANSFER AGENT ACCOUNT #' },
            { field: 'comments', displayName: 'COMMENTS', visible: false, maskColumns: 'f_COMMENTS' },
            { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false, maskColumns: 'f_SECURITY OWNER GROUP' },
            { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, filter: { type: 'select' }, maskColumns: 'f_SECURITY OWNER CATEGORY' },
            { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', visible: false, maskColumns: 'f_ANNUAL SALARY' },
            { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, filter: { type: 'select' }, maskColumns: 'f_COMPENSATION SOURCE' },
            { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, filter: { type: 'select' }, maskColumns: 'f_CITIZENSHIP' },
            { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, filter: { type: 'select' }, maskColumns: 'f_EXERCISE TAX TREATMENT' },
            { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, filter: { type: 'select' }, maskColumns: 'f_EXPATRIATE TAX STATUS' },
            { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, filter: { type: 'select' }, maskColumns: 'f_HOME COUNTRY' },
            { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, filter: { type: 'select' }, maskColumns: 'f_HOST COUNTRY' },
            { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: false, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: false, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.taxEntityID', displayName: 'TAX ENTITY CODE', visible: false, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: false, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' }, maskColumns: 'g_Employment' },
            { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false, maskColumns: 'g_Employment' },
            { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false },
            { field: "payrollLocation", displayName: "PAYROLL LOCATION", visible: false },
            { field: "equityHolderInfo.is10b51", displayName: "10b5-1 ", visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
          // to do  { field: "equityHolderInfo.isMobileTaxGroup", displayName: "Mobility", visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, maskColumns: 'g_Employment' },
            { field: "preClearanceRequired", displayName: "PRECLEARANCE", visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true }
        ];


        if (enableLongShares) {
            vm.columnDefs.push(
                {
                    cellFilter: 'friendlyBoolFilter',
                    displayName: 'VALID BROKERAGE ACCT',
                    field: 'validBrokerageAccount',
                    filter: { type: 'select' },
                    filterCellFiltered: true,
                    name: 'hasValidBrokerageAccount',
                    visible: false
                },
                { field: "prohibitEsppLongShares", displayName: "PROHIBIT ESPP LONG SHARES", visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: "prohibitOptionLongShares", displayName: "PROHIBIT OPTION LONG SHARES", visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: "prohibitRsLongShares", displayName: "PROHIBIT RS LONG SHARES", visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true })
        }

        var defer = $q.defer();
        var pptOptionsPromise = vm.pptGateway.getOptions();
        pptOptionsPromise.then(function (result) {
            var filterOptionsObj = [];
            filterOptionsObj.push({ id: 'equityHolderInfo.securityHolderCategory', value: mashValues(result.securityHolderCategories) });
            filterOptionsObj.push({ id: 'equityHolderInfo.compensationSource', value: mashValues(result.compensationSources) });
            filterOptionsObj.push({ id: 'equityHolderInfo.exerciseTaxTreatment', value: mashValues(result.exerciseTaxTreatments) });
            filterOptionsObj.push({ id: 'equityHolderInfo.expatriateTaxStatus', value: mashValues(result.expatriateTaxStatuses) });
            filterOptionsObj.push({ id: 'equityHolderInfo.homeCountry', value: mashValues(result.homeCountries) });
            filterOptionsObj.push({ id: 'equityHolderInfo.hostCountry', value: mashValues(result.hostCountries) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.relationship', value: ['Employee', 'Non-Employee'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.status', value: ['Active', 'Terminated'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.title', value: mashValues(result.titles) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.department', value: mashValues(result.departments) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.branch', value: mashValues(result.branches) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.section', value: mashValues(result.sections) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.subsidiary', value: mashValues(result.subsidiaries) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.taxEntityCode', value: mashValues(result.taxEntities) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.experienceGroup', value: mashValues(result.experienceGroups) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.terminationType', value: mashValues(result.terminationTypes) });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isBlackoutInsider', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isSection16Insider', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderInfo.is10b51', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderInfo.isMobileTaxGroup', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'preClearanceRequired', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOfficer', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isNamedExecutive', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOver10PercentOwner', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isDirector', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderInfo.citizenship', value: mashValues(result.citizenship) });

            if (enableLongShares) {
                filterOptionsObj.push({ id: 'validBrokerageAccount', value: ['Yes', 'No'] });
                filterOptionsObj.push({ id: 'prohibitEsppLongShares', value: ['Yes', 'No'] });
                filterOptionsObj.push({ id: 'prohibitOptionLongShares', value: ['Yes', 'No'] });
                filterOptionsObj.push({ id: 'prohibitRsLongShares', value: ['Yes', 'No'] });

            }

            vm.taxEntities = result.taxEntities;
            defer.resolve(filterOptionsObj);
        });
        vm.serverFilters = defer.promise;

        function mashValues(pptOption) {
            var retItems = [];
            var items = vm.gatewaySvc.propToArray(pptOption);
            items.forEach(function (item) {
                retItems.push(item.value);
            });
            return retItems;
        }

        // functions MUST appear above the action list due to hoisting issues
        vm.newParticipant = function () {
            // redirect to the MVC controller
            window.location.href = '/em/Administration/Participants/Detail';
        }

        // pop up a modal for bulk edit
        vm.bulkEdit = function () {
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Participants/admin.part.modal.bulkEdit.html',
                controller: 'adminParticipantBulkEditController',
                controllerAs: 'ctrl',
                size: 'bulk-edit'
            });

            modalInstance.result.then(function (results) {

                var participantIds = [];
                var participantUpdatedInfo = {} as any;
                var updatedFields = results.map;
                vm.spinner.active = true;
                $scope.selectedParticipants.forEach(function (participant) {
                    participantIds.push(participant.id);
                    var participantProfile = participant.equityHolderInfo;
                    var participantEmployment = participant.equityHolderCompanyInfo;
                    for (var key in updatedFields) {
                        if (participantProfile.hasOwnProperty(key)) {
                            participantProfile[key] = updatedFields[key];
                        }
                        else if (participantEmployment.hasOwnProperty(key)) {
                            participantEmployment[key] = updatedFields[key];
                        }
                    }
                });

                participantUpdatedInfo.ids = participantIds;
                participantUpdatedInfo.asOfDate = results.asOfDate;
                participantUpdatedInfo.map = updatedFields;

                var bulkUpdatePromise = vm.participantService.bulkUpdate(participantUpdatedInfo);
                bulkUpdatePromise.then(function result() {
                });
                bulkUpdatePromise.finally(function () {
                    vm.spinner.active = false;
                });
            });
        }

        vm.deleteSelected = function () {
            if ($scope.selectedParticipants.some(x => x.hasLongShareLot)) {
                uiAlertsService.warning(uiMessageProvider.ActiveLotsWarning);
                return;
            }

            $confirm({ text: "Deleting participants is permanent. Are you sure?" }, { size: "sm" })
                .then(() => {
                    const ids = $scope.selectedParticipants.map(x => x.id);
                    uiAlertsService.info(ids.length > 1 ? `Deleting ${ids.length} participants...` : 'Deleting participant...');
                    vm.spinner.active = true;
                    vm.participantService.deleteParticipants(ids).then((result) => {
                        uiAlertsService.success(ids.length > 1 ? 'Participants deleted successfully.' : 'Participant deleted successfully.');
                        vm.reloadData();
                    }).catch((response) => {
                        if (ids.length > 1) {
                            uiAlertsService.danger('Some participants were not deleted. Please refresh the page and try again.');
                        } else {
                            uiAlertsService.clearAndErrors(null, response.data[0]?.errors);
                        }
                    }).finally(() => {
                        vm.spinner.active = false;
                    });
                });
        };

        vm.reloadData = function () {
            vm.reloadAfterDelete();
        }

        vm.reloadAfterDeleteFn = function (directiveFn) {
            vm.reloadAfterDelete = directiveFn;
        }

        vm.newGrant = function () {
            storeSelectedIds();
            window.location.href = "/em/Administration/Grants/Detail#/Grantees";
        }

        vm.viewTransactions = function () {
            storeSelectedIds();
            window.location.href = "/em/Administration/Transactions/Index";
        }

        vm.viewGrants = function () {
            storeSelectedIds();
            window.location.href = "/em/Administration/Grants/Index";
        }

        // transforms the list page data after it has been received by the list page directive
        vm.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                if (item.equityHolderCompanyInfo.hireDate) {
                    var parsedDate = new Date(item.equityHolderCompanyInfo.hireDate);
                    if (!isNaN(parsedDate.getTime())) {
                        var formattedDate = (parsedDate.getMonth() + 1) + '/' + parsedDate.getDate() + '/' + parsedDate.getFullYear();
                        item.equityHolderCompanyInfo.hireDate = formattedDate;
                    } else {
                        item.equityHolderCompanyInfo.hireDate = null;
                    }
                }
                if (vm.taxEntities) {
                    // Assigned the display name based on the ID 
                    item.equityHolderCompanyInfo.taxEntityID = vm.taxEntities[item.equityHolderCompanyInfo.taxEntityID];
                }

                // modify data here
                newData.push(item);

                // grab a pointer to the list page data in case we need it for later to show all participant ids
                vm.listPageData.push(item);
            });

            return newData;
        }

        vm.showParticipantId = function () {
            $scope.selectedParticipants.forEach(function (item) {
                item.equityHolderCode = item.equityHolderCodeActual;
            });
        }

        vm.showAllParticipantIds = function () {
            vm.eqhCodeVisible = true;

            // show participant ID 
            vm.listPageData.forEach(function (item) {
                item.equityHolderCode = item.equityHolderCodeActual;
            });
        }

        // action list to be passed into the list page directive
        vm.actionList = [
            {
                displayName: 'New Participant',
                action: vm.newParticipant,
                safeForReadOnly: false,
                hide: vm.isActionMasked(AccessRestrictionGroupComponents.ParticipantActionNewParticipant)
            },
            {
                displayName: 'Bulk Edit',
                action: vm.bulkEdit,
                disabled: () => !$scope.selectedParticipants?.length,
                safeForReadOnly: false,
                hide: vm.isActionMasked(AccessRestrictionGroupComponents.ParticipantActionBulkEdit)
            },
            {
                displayName: "New Grant",
                action: vm.newGrant,
                safeForReadOnly: false,
                hide: vm.hideMenus || vm.isActionMasked(AccessRestrictionGroupComponents.GrantActionNewGrant)
            },
            {
                displayName: "View Transactions",
                action: vm.viewTransactions,
                hide: vm.hideAction
            },
            {
                displayName: "Delete Selected",
                action: vm.deleteSelected,
                safeForReadOnly: false,
                disabled: () => !$scope.selectedParticipants?.length,
                hide: vm.isActionMasked(AccessRestrictionGroupComponents.ParticipantActionDeleteSelected)
            },
            {
                displayName: "View Grants",
                action: vm.viewGrants,
                hide: vm.hideAction
            },
            {
                displayName: "Reveal Participant ID",
                action: vm.showParticipantId,
                hide: vm.eqhCodeVisible,
                disabled: () => !$scope.selectedParticipants?.length
            },
            {
                displayName: "Reveal All Participant IDs",
                action: vm.showAllParticipantIds,
                hide: vm.eqhCodeVisible
            }
        ];

        // the grid will use this url and tack on the "id" property of the row entity on the end to get to a detail page
        vm.detailRelativeUrl = '/em/Administration/Participants/Detail/';

        vm.asOfDate = new Date();

        // Data load
        //var dataPromise = vm.participantService.getParticipantList(pageSize, pageNum, vm.asOfDate);
        //vm.datasourcePromise = dataPromise;

        vm.dataPager = (pageSize, pageNum, theDate, filters, sort) => {
            if (angular.isUndefined(theDate)) {
                if (angular.isUndefined(vm.asOfDate)) {
                    theDate = new Date();
                } else {
                    theDate = vm.asOfDate;
                }
            }

            return vm.participantService.getParticipantList(pageSize, pageNum, theDate, filters, sort)
                .then((result) => {
                    // hide participant ID if flag is set
                    // TODO this must be done via a directive or a filter, but not here!
                    if (!vm.eqhCodeVisible) {
                        result.data.forEach(function (item) {
                            item.equityHolderCodeActual = item.equityHolderCode;
                            item.equityHolderCode = vm.listpageSvc.EqhBuffer;
                        });
                    }

                    return result;
                });
        }

        function storeSelectedIds() {
            if ($scope.selectedParticipants.length > 0) {
                vm.storage["participant_ids"] = _.pluck($scope.selectedParticipants, "id");
            }
        }
    }
})();
