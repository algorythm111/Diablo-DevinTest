"use strict";
var __spreadArray = (this && this.__spreadArray) || function (to, from, pack) {
    if (pack || arguments.length === 2) for (var i = 0, l = from.length, ar; i < l; i++) {
        if (ar || !(i in from)) {
            if (!ar) ar = Array.prototype.slice.call(from, 0, i);
            ar[i] = from[i];
        }
    }
    return to.concat(ar || Array.prototype.slice.call(from));
};
(function () {
    var constants = {
        formName: "Participants"
    };
    /**
     * Constructor function creates a new instance of the newIssuanceParticipantsController angular controller.
     * @constructor
     */
    function newIssuanceParticipantsController(newIssuanceService, $q, $scope, $sessionStorage, $timeout, $window, uiGridConstants) {
        this.$storage = $sessionStorage;
        this.$timeout = $timeout;
        this.columnDefinitions = getColumnDefinitions(uiGridConstants);
        this.dataPager = dataPager;
        this.dataTransformer = dataTransformer;
        this.isDataLoaded = true;
        this.isLoadingSpinnerActive = false;
        this.serverFilters = newIssuanceService.getParticipantsListFilters();
        this.service = newIssuanceService;
        this.viewName = "Participants Selection";
        this.service.validator.context.activeForm = constants.formName;
        $window.onbeforeunload = onBeforeWindowUnload;
        $scope.$watch(getSelectedParticipants, onSelectedParticipantsChange);
        $scope.$on("filtersChanged", onFiltersChanged);
        //#region private functions
        var vm = this;
        function dataPager(pageSize, pageNumber, dateFilter, filters, sort) {
            var dateFilterLocal;
            if (angular.isUndefined(dateFilter)) {
                dateFilterLocal = new Date();
            }
            else {
                dateFilterLocal = dateFilter;
            }
            if (angular.isUndefined(filters)) {
                filters = {};
            }
            filters.status = ["A"];
            var equityHolderIds = vm.$storage["participant_ids"];
            if (typeof equityHolderIds !== "undefined" && equityHolderIds !== null && equityHolderIds.length > 0) {
                filters.id = equityHolderIds;
            }
            return vm.service.getParticipantsList(pageSize, pageNumber, dateFilterLocal, filters, sort);
        }
        function dataTransformer(originalData) {
            var equityHolderIds = vm.$storage["participant_ids"], newData = [];
            originalData.forEach(function (item) {
                newData.push(item);
                if (typeof equityHolderIds !== "undefined" && equityHolderIds !== null) {
                    vm.$timeout(function () {
                        equityHolderIds.forEach(function (equityHolderId) {
                            if (item.id === equityHolderId) {
                                vm.service.selectedParticipants.push(item);
                            }
                        });
                    });
                }
            });
            return newData;
        }
        function getSelectedParticipants() {
            return vm.service.model.selectedParticipants;
        }
        function onBeforeWindowUnload() {
            vm.$storage["participant_ids"] = null;
            vm.$storage.$apply();
        }
        function onFiltersChanged() {
            vm.isDataLoaded = false;
            vm.dataPager = dataPager;
            vm.$timeout(function () {
                vm.isDataLoaded = true;
            });
        }
        function onSelectedParticipantsChange(newValue, oldValue) {
            if (newValue === oldValue) {
                return;
            }
            if (newValue.length > 0) {
                vm.service.validator.context.participantsTabIsValid = true;
                vm.service.participantsListTouched = true;
            }
            else if (vm.service.participantsListTouched) {
                vm.service.validator.context.participantsTabIsValid = false;
            }
        }
        //#endregion
    }
    //#region utility functions
    function getColumnDefinitions(uiGridConstants) {
        // #region Default visible columns
        var visible = [
            {
                displayName: "NAME",
                field: "displayName",
                minWidth: 200,
                name: "name",
                visible: true
            },
            {
                defaultSort: { direction: uiGridConstants.ASC, priority: 0 },
                displayName: "PARTICIPANT ID",
                field: "equityHolderCode",
                name: "equityHolderCode",
                visible: true
            },
            {
                displayName: "RELATIONSHIP",
                field: "equityHolderCompanyInfo.relationship",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.relationship",
                visible: true
            },
            {
                displayName: "STATUS",
                field: "equityHolderCompanyInfo.status",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.status",
                visible: true
            },
            {
                displayName: "DEPARTMENT",
                field: "equityHolderCompanyInfo.department",
                filter: { type: "select" },
                filterCellFiltered: true,
                headerCellClass: "grid-align-center",
                name: "equityHolderCompanyInfo.department",
                visible: true
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "HIRE DATE",
                field: "equityHolderCompanyInfo.hireDate",
                name: "equityHolderCompanyInfo.hireDate",
                type: "date",
                visible: true
            },
            {
                displayName: "BRANCH",
                field: "equityHolderCompanyInfo.branch",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.branch",
                visible: true
            },
            {
                displayName: "SECTION",
                field: "equityHolderCompanyInfo.section",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.section",
                visible: true
            },
            {
                displayName: "EXPERIENCE GROUP",
                field: "equityHolderCompanyInfo.experienceGroup",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.experienceGroup",
                visible: true
            }
        ];
        // #endregion
        // #region Default hidden columns
        var hidden = [
            {
                displayName: "FIRST NAME",
                field: "firstName",
                name: "firstName",
                visible: false
            },
            {
                displayName: "MIDDLE NAME",
                field: "middleName",
                name: "middleName",
                visible: false
            },
            {
                displayName: "LAST NAME",
                field: "lastName",
                name: "lastName",
                visible: false
            },
            {
                displayName: "OWNER NAME",
                field: "ownerName",
                name: "ownerName",
                visible: false
            },
            {
                displayName: "NICK NAME",
                field: "nickName",
                name: "nickName",
                visible: false
            },
            {
                displayName: "EMAIL ADDRESS",
                field: "emailAddress",
                name: "emailAddress",
                visible: false
            },
            {
                displayName: "REFERENCE FIELD",
                field: "referenceField",
                name: "referenceField",
                visible: false
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "DATE OF BIRTH",
                field: "dateOfBirth",
                filterCellFiltered: true,
                headerCellClass: "grid-align-center",
                name: "dateOfBirth",
                type: "date",
                visible: false
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "RETIREMENT ELIGIBILITY DATE",
                field: "retirementEligibilityDate",
                filterCellFiltered: true,
                headerCellClass: "grid-align-center",
                name: "retirementEligibilityDate",
                type: "date",
                visible: false
            },
            {
                displayName: "TRANSFER AGENT ACCOUNT NUMBER",
                field: "transferAgentAccountNumber",
                name: "transferAgentAccountNumber",
                visible: false
            },
            {
                displayName: "COMMENTS",
                field: "comments",
                name: "comments",
                visible: false
            },
            {
                displayName: "SECURITY HOLDER GROUP",
                field: "equityHolderInfo.securityHolderGroup",
                name: "equityHolderInfo.securityHolderGroup",
                visible: false
            },
            {
                displayName: "SECURITY HOLDER CATEGORY",
                field: "equityHolderInfo.securityHolderCategory",
                name: "equityHolderInfo.securityHolderCategory",
                visible: false
            },
            {
                displayName: "ANNUAL SALARY",
                field: "equityHolderInfo.annualSalary",
                name: "equityHolderInfo.annualSalary",
                type: "number",
                visible: false
            },
            {
                displayName: "COMPENSATION SOURCE",
                field: "equityHolderInfo.compensationSource",
                name: "equityHolderInfo.compensationSource",
                visible: false
            },
            {
                displayName: "CITIZENSHIP",
                field: "equityHolderInfo.citizenship",
                name: "equityHolderInfo.citizenship",
                visible: false
            },
            {
                displayName: "EXERCISE TAX TREATMENT",
                field: "equityHolderInfo.exerciseTaxTreatment",
                name: "equityHolderInfo.exerciseTaxTreatment",
                visible: false
            },
            {
                displayName: "EXPATRIATE TAX STATUS",
                field: "equityHolderInfo.expatriateTaxStatus",
                name: "equityHolderInfo.expatriateTaxStatus",
                visible: false
            },
            {
                displayName: "HOME COUNTRY",
                field: "equityHolderInfo.homeCountry",
                name: "equityHolderInfo.homeCountry",
                visible: false
            },
            {
                displayName: "HOST COUNTRY",
                field: "equityHolderInfo.hostCountry",
                name: "equityHolderInfo.hostCountry",
                visible: false
            },
            {
                displayName: "TITLE",
                field: "equityHolderCompanyInfo.title",
                name: "equityHolderCompanyInfo.title",
                visible: false
            },
            {
                displayName: "SUBSIDIARY",
                field: "equityHolderCompanyInfo.subsidiary",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.subsidiary",
                visible: false
            },
            {
                displayName: "TAX ENTITY CODE",
                field: "equityHolderCompanyInfo.taxEntityCode",
                name: "equityHolderCompanyInfo.taxEntityCode",
                visible: false
            },
            {
                cellClass: "grid-align-center",
                cellFilter: "date:'MM/dd/yyyy'",
                displayName: "TERMINATION DATE",
                field: "equityHolderCompanyInfo.terminationDate",
                filterCellFiltered: true,
                headerCellClass: "grid-align-center",
                name: "equityHolderCompanyInfo.terminationDate",
                type: "date",
                visible: false
            },
            {
                displayName: "TERMINATION TYPE",
                field: "equityHolderCompanyInfo.terminationType",
                filter: { type: "select" },
                name: "equityHolderCompanyInfo.terminationType",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "BLACKOUT INSIDER",
                field: "equityHolderCompanyInfo.isBlackoutInsider",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.isBlackoutInsider",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "SECTION 16 INSIDER",
                field: "equityHolderCompanyInfo.isSection16Insider",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.isSection16Insider",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "OFFICER",
                field: "equityHolderCompanyInfo.isOfficer",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.isOfficer",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "NAMED EXECUTIVE",
                field: "equityHolderCompanyInfo.isNamedExecutive",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.isNamedExecutive",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "OVER 10% OWNER",
                field: "equityHolderCompanyInfo.isOver10PercentOwner",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.isOver10PercentOwner",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "DIRECTOR",
                field: "equityHolderCompanyInfo.isDirector",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.isDirector",
                visible: false
            },
            {
                cellFilter: "friendlyBoolFilter",
                displayName: "SUSPEND VESTING ON TERM",
                field: "equityHolderCompanyInfo.suspendAwardVestUponTerm",
                filter: { type: "select" },
                filterCellFiltered: true,
                name: "equityHolderCompanyInfo.suspendAwardVestUponTerm",
                visible: false
            },
            {
                displayName: "OWNERSHIP PERCENT",
                field: "equityHolderCompanyInfo.ownershipPercent",
                name: "equityHolderCompanyInfo.ownershipPercent",
                type: "number",
                visible: false
            }
        ];
        // #endregion
        return __spreadArray(__spreadArray([], visible, true), hidden, true);
    }
    //#endregion
    newIssuanceParticipantsController.$inject = ["newIssuanceService", "$q", "$scope", "$sessionStorage", "$timeout", "$window", "uiGridConstants"];
    angular.module("admin.transactions.seedcapital")
        .controller("newIssuanceParticipantsController", newIssuanceParticipantsController);
})();
//# sourceMappingURL=newIssuance.participants.ctrl.js.map