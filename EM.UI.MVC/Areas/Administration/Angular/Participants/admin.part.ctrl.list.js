(function () {
    angular.module("admin.participants")
        .controller("adminParticipantListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "$uibModal", "$scope", "$q", "participantGatewaySvc", "gatewaySvc", "$window", "$sessionStorage", "deleteService", "uiAlertsService", "uiGridConstants", "$localStorage", "listpageSvc"];
    function ctrlFn(participantSvc, $uibModal, $scope, $q, participantGatewaySvc, gatewaySvc, $window, $sessionStorage, deleteService, uiAlertsService, uiGridConstants, $localStorage, listpageSvc) {
        var me = this;
        currentContext.set("ADMINISTRATION.PARTICIPANTS.PARTICIPANTLIST");

        me.participantService = participantSvc;
        me.pptGateway = participantGatewaySvc;
        me.gatewaySvc = gatewaySvc;
        me.listpageSvc = listpageSvc;
        me.showErrorMsg = false;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];

        var readonlyMenus = me.localStorage["readOnlyMenusPerRole"];

        me.readonlyMenu = false;
        if (angular.isDefined(readonlyMenus) &&
            readonlyMenus.length > 0 &&
            readonlyMenus.indexOf("ADMINISTRATION.GRANTS.GRANTLIST") > -1) {
            me.readonlyMenu = true;
        }

        me.hideAction = false;
        //Hide the menus for ESPP PLan Admin role
        if (me.localStorage.roleId === 23) {
            me.hideAction = true;
        }

        me.hideMenus = false;
        if (me.readonlyMenu || me.hideAction) {
            me.hideMenus = true;
        }

        //check to see if we should show or hide participant id for espp roles
        me.eqhCodeVisible = me.listpageSvc.EqhCodeVisible();

        me.spinner = {
            active: true
        };

        // kill the hash
        $window.location.hash = '';

        me.storage = $sessionStorage;
        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Participants";

        // selected participants for bulk edit
        $scope.selectedParticipants = [];

        // all list page data
        me.listPageData = [];

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'displayName', displayName: 'NAME', visible: true, minWidth: 200, sort: { direction: uiGridConstants.ASC } },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
            { field: 'dateOfBirth', displayName: 'DATE OF BIRTH', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'equityHolderCompanyInfo.relationship', displayName: 'RELATIONSHIP', visible: true, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.status', displayName: 'STATUS', visible: true, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.department', displayName: 'DEPARTMENT', visible: true, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.hireDate', displayName: 'HIRE DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'equityHolderCompanyInfo.terminationDate', displayName: 'TERMINATION DATE', cellFilter: 'datetimeformat', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'equityHolderCompanyInfo.isSection16Insider', displayName: 'SECTION 16 INSIDER', visible: true, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'firstName', displayName: 'FIRST NAME', visible: false },
            { field: 'middleName', displayName: 'MIDDLE NAME', visible: false },
            { field: 'lastName', displayName: 'LAST NAME', visible: false },
            { field: 'ownerName', displayName: 'OWNER NAME', visible: false },
            { field: 'nickName', displayName: 'NICK NAME', visible: false },
            { field: 'emailAddress', displayName: 'EMAIL ADDRESS', visible: false },
            { field: 'referenceField', displayName: 'REFERENCE FIELD', visible: false },
            { field: 'transferAgentAccountNumber', displayName: 'TRANSFER AGENT ACCOUNT NUMBER', visible: false },
            { field: 'comments', displayName: 'COMMENTS', visible: false },
            { field: 'equityHolderInfo.securityHolderGroup', displayName: 'SECURITY HOLDER GROUP', visible: false },
            { field: 'equityHolderInfo.securityHolderCategory', displayName: 'SECURITY HOLDER CATEGORY', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', visible: false },
            { field: 'equityHolderInfo.compensationSource', displayName: 'COMPENSATION SOURCE', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderInfo.citizenship', displayName: 'CITIZENSHIP', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderInfo.exerciseTaxTreatment', displayName: 'EXERCISE TAX TREATMENT', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderInfo.expatriateTaxStatus', displayName: 'EXPATRIATE TAX STATUS', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderInfo.homeCountry', displayName: 'HOME COUNTRY', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderInfo.hostCountry', displayName: 'HOST COUNTRY', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.title', displayName: 'TITLE', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.branch', displayName: 'BRANCH', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.section', displayName: 'SECTION', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.subsidiary', displayName: 'SUBSIDIARY', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.taxEntityID', displayName: 'TAX ENTITY CODE', visible: false },
            { field: 'equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.terminationType', displayName: 'TERMINATION TYPE', visible: false, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.isBlackoutInsider', displayName: 'BLACKOUT INSIDER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'equityHolderCompanyInfo.isOfficer', displayName: 'OFFICER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'equityHolderCompanyInfo.isNamedExecutive', displayName: 'NAMED EXECUTIVE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'equityHolderCompanyInfo.isOver10PercentOwner', displayName: 'OVER 10% OWNER', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'equityHolderCompanyInfo.isDirector', displayName: 'DIRECTOR', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'equityHolderCompanyInfo.suspendAwardVestUponTerm', displayName: 'SUSPEND VESTING ON TERM', visible: false, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true, filter: { type: 'select' } },
            { field: 'equityHolderCompanyInfo.ownershipPercent', displayName: 'OWNERSHIP PERCENT', type: 'number', visible: false },
            { field: "payrollSiteId", displayName: "PAYROLL SITE ID", visible: false }
        ];

        if (me.localStorage && me.localStorage.enableLongShares) {
            me.columnDefs.push(
                {
                    cellFilter: 'friendlyBoolFilter',
                    displayName: 'VALID BROKERAGE ACCT',
                    field: 'validBrokerageAccount',
                    filter: { type: 'select' },
                    filterCellFiltered: true,
                    name: 'hasValidBrokerageAccount',
                    visible: false
                });
        }

        var defer = $q.defer();
        var pptOptionsPromise = me.pptGateway.getOptions();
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
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOfficer', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isNamedExecutive', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isOver10PercentOwner', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderCompanyInfo.isDirector', value: ['Yes', 'No'] });
            filterOptionsObj.push({ id: 'equityHolderInfo.citizenship', value: mashValues(result.citizenship) });

            me.taxEntities = result.taxEntities;
            defer.resolve(filterOptionsObj);
        });
        me.serverFilters = defer.promise;

        function mashValues(pptOption) {
            var retItems = [];
            var items = me.gatewaySvc.propToArray(pptOption);
            items.forEach(function (item) {
                retItems.push(item.value);
            });
            return retItems;
        }

        // functions MUST appear above the action list due to hoisting issues
        me.newParticipant = function () {
            // redirect to the MVC controller
            window.location.href = '/em/Administration/Participants/Detail';
        }

        // pop up a modal for bulk edit
        me.bulkEdit = function () {
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Participants/admin.part.modal.bulkEdit.html',
                controller: 'adminParticipantBulkEditController',
                controllerAs: 'ctrl',
                size: 'bulk-edit'
            });

            modalInstance.result.then(function (results) {

                var participantIds = [];
                var participantUpdatedInfo = {};
                var updatedFields = results.map;
                me.spinner.active = true;
                $scope.selectedParticipants.forEach(function (participant) {
                    participantIds.push(participant.id);
                    var participantProfile = participant.equityHolderInfo;
                    var participantEmployment = participant.equityHolderCompanyInfo;
                    for (key in updatedFields) {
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

                var bulkUpdatePromise = me.participantService.bulkUpdate(participantUpdatedInfo);
                bulkUpdatePromise.then(function result() {
                });
                bulkUpdatePromise.finally(function () {
                    me.spinner.active = false;
                });
            });
        }

        me.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                "Deleting participants is permanent. Are you sure?",
                "sm",
                $scope.selectedParticipants,
                "participants",
                me,
                me.spinner.active,
                uiAlertsService,
                me.participantService.deleteParticipant);
        };

        me.reloadData = function () {
            me.reloadAfterDelete();
        }

        me.reloadAfterDeleteFn = function (directiveFn) {
            me.reloadAfterDelete = directiveFn;
        }

        me.newGrant = function () {
            storeSelectedIds();
            window.location.href = "/em/Administration/Grants/Detail#/Grantees";
        }

        me.viewTransactions = function () {
            storeSelectedIds();
            window.location.href = "/em/Administration/Transactions/Index";
        }

        me.viewGrants = function () {
            storeSelectedIds();
            window.location.href = "/em/Administration/Grants/Index";
        }

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                if (me.taxEntities) {
                    // Assigned the display name based on the ID 
                    item.equityHolderCompanyInfo.taxEntityID =  me.taxEntities[item.equityHolderCompanyInfo.taxEntityID];
                }

                // modify data here
                newData.push(item);

                // grab a pointer to the list page data in case we need it for later to show all participant ids
                me.listPageData.push(item);
            });

            return newData;
        }

        me.showParticipantId = function () {
            $scope.selectedParticipants.forEach(function (item) {
                item.equityHolderCode = item.equityHolderCodeActual;
            });
        }

        me.showAllParticipantIds = function () {
            me.eqhCodeVisible = true;

            // show participant ID 
            me.listPageData.forEach(function (item) {
                item.equityHolderCode = item.equityHolderCodeActual;
            });
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'New Participant',
                action: me.newParticipant,
                safeForReadOnly: false
            },
            {
                displayName: 'Bulk Edit',
                action: me.bulkEdit,
                disabled: true,
                safeForReadOnly: false
            },
            {
                displayName: "New Grant",
                action: me.newGrant,
                safeForReadOnly: false,
                hide: me.hideMenus
            },
            {
                displayName: "View Transactions",
                action: me.viewTransactions,
                hide: me.hideAction
            },
            {
                displayName: "Delete Selected",
                action: me.deleteSelected,
                safeForReadOnly: false
            },
            {
                displayName: "View Grants",
                action: me.viewGrants,
                hide: me.hideAction
            },
            {
                displayName: "Reveal Participant ID",
                action: me.showParticipantId,
                hide: me.eqhCodeVisible,
                disabled: true
            },
            {
                displayName: "Reveal All Participant IDs",
                action: me.showAllParticipantIds,
                hide: me.eqhCodeVisible
            }
        ];

        // the grid will use this url and tack on the "id" property of the row entity on the end to get to a detail page
        me.detailRelativeUrl = '/em/Administration/Participants/Detail/';

        me.asOfDate = new Date();

        // Data load
        //var dataPromise = me.participantService.getParticipantList(pageSize, pageNum, me.asOfDate);
        //me.datasourcePromise = dataPromise;

        me.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            var deferredValue = $q.defer();
            if (angular.isUndefined(theDate)) {
                if (angular.isUndefined(me.asOfDate)) {
                    theDate = new Date();
                } else {
                    theDate = me.asOfDate;
                }
            }
            var promise = me.participantService.getParticipantList(pageSize, pageNum, theDate, filters, sort);
            promise.then(function (result) {

                // hide participant ID if flag is set
                if (!me.eqhCodeVisible) {
                    result.data.forEach(function (item) {
                        item.equityHolderCodeActual = item.equityHolderCode;
                        item.equityHolderCode = me.listpageSvc.EqhBuffer;
                    });
                }

                deferredValue.resolve(result);
            });
            return deferredValue.promise;
        }

        $scope.$watch('selectedParticipants',
            function () {
                me.actionList.forEach(function (action) {
                    if (action.displayName === "BULK EDIT") {
                        action.disabled = $scope.selectedParticipants.length === 0;
                    } else if (action.displayName === "REVEAL PARTICIPANT ID") {
                        action.disabled = $scope.selectedParticipants.length === 0;
                    }
                });
            });
        function storeSelectedIds() {
            if ($scope.selectedParticipants.length > 0) {
                me.storage["participant_ids"] = _.pluck($scope.selectedParticipants, "id");
            }
        }
    }
})();
