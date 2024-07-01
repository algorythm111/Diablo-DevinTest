(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantTransfereeController', ctrlFn);

    ctrlFn.$inject = ["grantService", "$scope", "grantValidationService", "uiAlertsService", "$q", "gatewaySvc", "grantGateway", "$sessionStorage", "$timeout", "$state"];
    function ctrlFn(grantService: GrantService, $scope, grantValidationService, uiAlertsService, $q, gatewaySvc, grantGateway: GrantGateway, $sessionStorage, $timeout, $state) {
        var me = this;
        me.grantService = grantService;
        me.gatewaySvc = gatewaySvc;
        me.grantGateway = grantGateway;
        me.valService = grantValidationService;

        me.pageName = "Participants Selection";
       
        me.spinner = {
            active: false
        };
        me.storage = $sessionStorage;
        me.isLoaded = true;
        // column definitions to be passed into the list page directive
        me.nextStep = function () {
            $state.go("Details");
        }
        me.columnDefs = [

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
            { field: 'equityHolderInfo.annualSalary', displayName: 'ANNUAL SALARY', type: 'number', visible: false, name: 'equityHolderInfo.annualSalary' },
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

        me.dataPager = getDataPager();

        function getDataPager() {
            return function (pageSize, pageNum, theDate, filters, sort) {
                if (angular.isUndefined(theDate)) {
                    if (angular.isUndefined(me.asOfDate)) {
                        theDate = new Date();
                    } else {
                        theDate = me.asOfDate;
                    }
                }
                if (!filters) {
                    filters = {};
                }
                filters['status'] = ['A'];
                filters['']

                var equityHolderIds = me.storage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["id"] = equityHolderIds;
                }
                var promise = me.grantService.getParticipantList(pageSize, pageNum, theDate, filters, sort);
                promise.then(() => {
                });
                return promise;
            };
        }

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {

            let transfereeCode = me.storage["participant_code"];
            var newData = [];
            var equityHolderIds = me.storage["participant_ids"];
            origData.forEach(function (item) {
                // modify data here
                if (item.equityHolderCode != transfereeCode) {
                    newData.push(item);

                    if (equityHolderIds) {
                        $timeout(function () {
                            equityHolderIds.forEach(function (equityHolderId) {
                                if (item.id === equityHolderId) {
                                    me.grantService.preselectedTransfees.rows.push(item);
                                }
                            });

                        });
                    }
                }
                
            });

            return newData;
        }

        var defer = $q.defer();
        var pptOptionsPromise = me.grantGateway.getPPTOptions();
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

        $scope.$watch(function () {
            return me.grantService.preselectedTransfees.rows;
        }, function (newSelected) {
            if (newSelected.length > 0) {
                me.valService.validationContext.isValidGranteesTab = true;
                me.grantService.isGranteeListTouched = true;
            }
            else if (me.grantService.isGranteeListTouched) {
                me.valService.validationContext.isValidGranteesTab = false;
            }
        });


        window.onbeforeunload = clearStorage;
        function clearStorage() {
            $sessionStorage["participant_ids"] = null;
            $sessionStorage.$apply();
        }
        $scope.$on("filtersChanged",
            function () {
                me.isLoaded = false;
                me.dataPager = getDataPager();
                $timeout(function () {
                    me.isLoaded = true;
                });
            });

    }

})();