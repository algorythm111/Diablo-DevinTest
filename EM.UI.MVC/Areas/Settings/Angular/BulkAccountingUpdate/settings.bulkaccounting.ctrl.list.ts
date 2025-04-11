namespace settings.bulkAccountingUpdate {
    class BulkAccountingUpdateListController {

        public static readonly $inject = [
            "$q",
            "bulkAccountingService",
            "$sessionStorage",
            "$localStorage",
            "$scope",
            "$timeout",
            "uiGridConstants",
            "uiAlertsService",
            "$uibModal"
        ];

        private readonly pageSource: string;
        private dataPager: Function;
        private readonly dataAsOfDate: Date;
        private readonly pageName: string;
        private readonly spinnerStatus: { active: boolean };
        private refreshAfterDelDirFn: Function | null;
        private callingDataPagerDirFn: Function | null;
        private storage: ngStorage.StorageService;
        private readonly justAddedGrantIdsToStorage: boolean;
        private readonly justAddedEquityHolderIdsToStorage: boolean;
        private grantsLoaded: number;
        private awardsLoaded: number;
        private readonly showPIU: boolean;
        private readonly readonlyMenu: boolean;
        private readonly awardTypes: string[];
        private readonly detailRelativeUrl = null;
        private readonly optionTypes: string[];
        private serverFilters: ng.IPromise<any>;
        private isLoaded: boolean;
        columnDefs: uiGrid.IColumnDef[];
        attributes: IParticipantAttributes[];
        grantAttributes: IGrantAttributes[];
        participantAttributeFilters: IAttributeFilters = {};
        grantAttributeFilters: IAttributeFilters = {};
        confirmUploadModal = "/em/Scripts/Angular/modules/uicomponents/participantAttributePopUp.html"
        private readonly selectedRows;
        private selectedGrants;
        private IsGrantListLoading: boolean;
        private readonly isHybridModelEnabled: boolean;
        private readonly filterMessage = "Filters applied successfully.";

        constructor(
            private readonly $q: ng.IQService,
            private readonly bulkAccountingService: BulkAccountingService,
            private $sessionStorage: ngStorage.StorageService,
            private readonly $localStorage: LocalStorageService,
            private readonly $scope: ng.IScope,
            private readonly $timeout: ng.ITimeoutService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly uiAlertService: uic.UiAlertsService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService
        ) {
            this.pageSource = 'award';
            this.dataAsOfDate = new Date();
            this.pageName = "Grants";
            this.spinnerStatus = { active: true };
            this.refreshAfterDelDirFn = null;
            this.callingDataPagerDirFn = null;
            this.storage = $sessionStorage;
            this.dataPager = this.getDataPager();
            this.justAddedGrantIdsToStorage = false;
            this.justAddedEquityHolderIdsToStorage = false;
            this.grantsLoaded = 0;
            this.awardsLoaded = 0;
            this.isHybridModelEnabled = this.$localStorage.userProfileLocal.enabledHybridModel;
            this.showPIU = this.$localStorage.showPIU;
            this.readonlyMenu = false;
            this.awardTypes = [
                "ISO", "NQSO", "PNQ", "CSAR", "SSAR", "RSA", "RSU", "RSP", "CRSU", "PSSM", "PSSB", "PSUM", "PSUB",
                "CPSUB", "CPSUM"
            ];
            this.optionTypes = ["ISO", "NQSO", "PNQ", "CSAR", "SSAR"];

            if (this.isHybridModelEnabled) {
                this.awardTypes.push("PSSH", "PSUH", "CPSUH");
            }
            this.isLoaded = true;
            this.columnDefs = this.getColumnDefs();
            this.updateColumnsBasedOnConditions();
            this.initializeWindowUnload();

            this.setupEventListeners();
            this.getFilters();
            this.watchActionList();
            this.selectedGrants = null;
            this.attributes = [];
            this.grantAttributes = [];
            this.bulkAccountingService.participantAttributes = [];
            this.bulkAccountingService.participantAttributesCopy = [];
            this.bulkAccountingService.grantAttributes = [];
            this.bulkAccountingService.grantAttributesCopy = [];
            this.loadParticipantAndGrantAttributes();
            this.IsGrantListLoading = false;
        }

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Bulk Update',
                action: () => this.bulkUpdate(),
                safeForReadOnly: true,
                disabled: true
            }
        ];
        loadParticipantAndGrantAttributes() {
            this.bulkAccountingService.getCategoryNames().then((result) => {
                this.bulkAccountingService.categories = result.data;
                this.updateParticipantAttributes();
            });
            this.bulkAccountingService.getGrantAttributeCategoryNames().then((result) => {
                this.bulkAccountingService.grantAttributeCategories = result.data;
                this.updateGrantAttributes();
            });
        }

        public isPAFiltered = () => Object.keys(this.participantAttributeFilters).length > 0;
        public isGAFiltered = () => Object.keys(this.grantAttributeFilters).length > 0;

        private updateParticipantAttributes() {
            if (!this.attributes) return;

            const attributePromises = this.attributes.map(attribute => this.updateParticipantAttributeDetails(attribute));

            this.$q.all(attributePromises).finally(() => {
                this.bulkAccountingService.participantAttributes = [...this.attributes];
                this.bulkAccountingService.participantAttributesCopy = angular.copy(this.attributes);
            });
        }

        private updateGrantAttributes() {
            if (!this.grantAttributes) return;

            const attributePromises = this.grantAttributes.map(attribute => this.updateGrantAttributeDetails(attribute));

            this.$q.all(attributePromises).finally(() => {
                this.bulkAccountingService.grantAttributes = [...this.grantAttributes];
                this.bulkAccountingService.grantAttributesCopy = angular.copy(this.grantAttributes);
            });
        }

        private updateParticipantAttributeDetails(attribute: IParticipantAttributes) {
            this.setParticipantAttributeCategoryDetails(attribute);

            return this.bulkAccountingService.getSelectedCategoryValues({ id: attribute.participantAttributeId })
                .then(result => this.setParticipantAttributeDropdownValues(attribute, result));
        }

        private updateGrantAttributeDetails(attribute: IGrantAttributes) {
            this.setGrantAttributeCategoryDetails(attribute);

            return this.bulkAccountingService.getSelectedGrantAttributeCategoryValues({ id: attribute.grantAttributeId })
                .then(result => this.setGrantAttributeDropdownValues(attribute, result));
        }

        private setParticipantAttributeCategoryDetails(attribute: IParticipantAttributes) {
            if (!this.bulkAccountingService.categories) return;

            attribute.categoryDetails = this.bulkAccountingService.categories.filter(category =>
                !this.attributes.some(attributeCategory =>
                    attributeCategory.participantAttributeId === category.id && attributeCategory.participantAttributeId !== attribute.participantAttributeId
                )
            );
        }
        private setGrantAttributeCategoryDetails(attribute: IGrantAttributes) {
            if (!this.bulkAccountingService.categories) return;

            attribute.grantCategoryDetails = this.bulkAccountingService.categories.filter(category =>
                !this.grantAttributes.some(attributeCategory =>
                    attributeCategory.grantAttributeId === category.id && attributeCategory.grantAttributeId !== attribute.grantAttributeId
                )
            );
        }

        private setParticipantAttributeDropdownValues(attribute: IParticipantAttributes, apiValues: any[]) {
            const allDropdownValues = apiValues.map(categoryValue => ({
                equityHolderAttributeValue: categoryValue.equityHolderAttributeValue,
                disabled: false
            }));

            const unavailableValues = attribute.participantAttributeValues
                .filter(selectedValue => !allDropdownValues.some(unavailableVal => unavailableVal.equityHolderAttributeValue === selectedValue))
                .map(eachDelVal => ({
                    equityHolderAttributeValue: eachDelVal,
                    disabled: true
                }));

            attribute.participantAttributeDropdownValues = [...allDropdownValues, ...unavailableValues];

            attribute.participantAttributeValues = attribute.participantAttributeValues.map(selectedValue => {
                const foundValue = allDropdownValues.find(val => val.equityHolderAttributeValue === selectedValue.equityHolderAttributeValue);
                return {
                    equityHolderAttributeValue: selectedValue.equityHolderAttributeValue,
                    disabled: !foundValue
                };
            });
        }

        private setGrantAttributeDropdownValues(attribute: IGrantAttributes, apiValues: any[]) {
            const allDropdownValues = apiValues.map(categoryValue => ({
                grantAttributeValue: categoryValue.grantAttributeValue,
                disabled: false
            }));

            const unavailableValues = attribute.grantAttributeValues
                .filter(selectedValue => !allDropdownValues.some(unavailableVal => unavailableVal.grantAttributeValue === selectedValue))
                .map(eachDelVal => ({
                    grantAttributeValue: eachDelVal,
                    disabled: true
                }));

            attribute.grantAttributeDropdownValues = [...allDropdownValues, ...unavailableValues];

            attribute.grantAttributeValues = attribute.grantAttributeValues.map(selectedValue => {
                const foundValue = allDropdownValues.find(val => val.grantAttributeValue === selectedValue.grantAttributeValue);
                return {
                    grantAttributeValue: selectedValue.grantAttributeValue,
                    disabled: !foundValue
                };
            });
        }


        private watchActionList() {
            this.$scope.$watch(
                () => this.selectedRows,
                (newVal) => {
                    this.actionList.forEach((item) => {
                        if (item.displayName === "BULK UPDATE") {
                            item.disabled = !newVal || newVal.length === 0 || this.IsGrantListLoading;
                        }
                    });
                },
                true
            );
        }


        bulkUpdate() {
            this.selectedGrants = this.selectedGrants || {};
            this.selectedGrants.optionIds = this.selectedGrants.optionIds || [];
            this.selectedGrants.awardIds = this.selectedGrants.awardIds || [];

            this.selectedRows?.forEach(row => {
                if (row?.id != null) {
                    if (this.optionTypes.includes(row.awardType || '')) {
                        this.selectedGrants.optionIds.push(row.id);
                    } else {
                        this.selectedGrants.awardIds.push(row.id);
                    }
                }
            });
            this.storage["grantIds"] = this.selectedGrants;
            window.location.href = "/em/Settings/BulkAccountingUpdate/BulkUpdate";
        }


        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public setCallingDataPagerFn = (directiveFn: Function) => {
            this.callingDataPagerDirFn = directiveFn;
        };

        mashValues(result: any): any[] {
            const retItems = [];
            const items = this.bulkAccountingService.propToArray(result);
            items.forEach((item) => {
                retItems.push(item.value);
            });
            return retItems;
        }
        public openPAFilterModal(result) {
            this.$uibModal.open({
                templateUrl: this.confirmUploadModal,
                controller: 'settingsUtilParticpantAttributeControllerDir',
                size: 'lg',
                controllerAs: 'ctrl',
                resolve:
                {
                    filterPopupTitle: () => "Participant Attributes",
                    attributeslist: () => this.attributes,
                    participantAttrPopUpEditMode: () => result === "edit",
                    isCreatingNew: () => null,
                    categories: () => this.bulkAccountingService.categories,
                    participantAttributesCopy: () => this.bulkAccountingService.participantAttributesCopy,
                    getselectedcategoryvalues: () => this.bulkAccountingService.getSelectedCategoryValues.bind(this.bulkAccountingService)
                }
            }).result.then((participantAttributeResult) => {
                this.attributes = participantAttributeResult.participantAttributes;
                let participantAttributeFilters = participantAttributeResult.participantAttributes.reduce((participantAttributeKey, participantAttributeValue) => {
                    participantAttributeKey[`participantAttributeId_${participantAttributeValue.participantAttributeId}`] = participantAttributeValue.participantAttributeValues
                        .filter(value => !value.disabled)
                        .map(value => value.equityHolderAttributeValue);
                    this.uiAlertService.success(this.filterMessage);
                    return participantAttributeKey;
                }, {});
                this.participantAttributeFilters = participantAttributeFilters;
                this.callingDataPagerDirFn();
            });
        }
        public openGAFilterModal(result) {
            this.$uibModal.open({
                templateUrl: this.confirmUploadModal,
                controller: 'settingsUtilParticpantAttributeControllerDir',
                size: 'lg',
                controllerAs: 'ctrl',
                resolve:
                {
                    filterPopupTitle: () => "Grant Attributes",
                    attributeslist: () => this.grantAttributes,
                    participantAttrPopUpEditMode: () => result === "edit",
                    isCreatingNew: () => null,
                    categories: () => this.bulkAccountingService.grantAttributeCategories,
                    participantAttributesCopy: () => this.bulkAccountingService.grantAttributesCopy,
                    getselectedcategoryvalues: () => this.bulkAccountingService.getSelectedGrantAttributeCategoryValues.bind(this.bulkAccountingService)
                }
            }).result.then((result) => {
                this.grantAttributes = result.participantAttributes;
                let grantAttributeFilters = result.participantAttributes.reduce((grantAttributeKey, grantAttributeValue) => {
                    grantAttributeKey[`grantAttributeId_${grantAttributeValue.participantAttributeId}`] = grantAttributeValue.participantAttributeValues
                        .filter(value => !value.disabled)
                        .map(value => value.equityHolderAttributeValue);
                    this.uiAlertService.success(this.filterMessage);
                    return grantAttributeKey;
                }, {});
                this.grantAttributeFilters = grantAttributeFilters;
                this.callingDataPagerDirFn();
            });
        }

        getDataPager() {
            return (pageSize: number, pageNum: number, asOfDate: Date, filters: any, sort: any, loadAll: boolean) => {
                this.IsGrantListLoading = true;
                const isHybridModelEnabled = this.isHybridModelEnabled;
                const deferredValue = this.$q.defer();
                if (angular.isUndefined(asOfDate)) {
                    asOfDate = angular.isUndefined(this.dataAsOfDate) ? new Date() : this.dataAsOfDate;
                }

                if (angular.isUndefined(filters)) {
                    filters = {};
                }

                if (angular.isUndefined(sort)) {
                    sort = {
                        sortColumn: "grantDate",
                        sortDescending: true
                    };
                }

                const equityHolderIds = this.storage["participant_ids"];
                if (equityHolderIds && equityHolderIds.length > 0) {
                    filters["equityHolderId"] = equityHolderIds;
                }

                if (this.storage["grant_ids"] && this.storage["grant_ids"].length > 0) {
                    filters["id"] = this.storage["grant_ids"];
                }

                if (pageNum === 1) {
                    this.grantsLoaded = this.awardsLoaded = 0;
                }

                filters = { ...filters, ...this.participantAttributeFilters, ...this.grantAttributeFilters };
                filters = JSON.stringify(filters);

                const grantDataPromise = this.bulkAccountingService.getAllGrantsList(
                    pageSize,
                    this.grantsLoaded,
                    this.awardsLoaded,
                    asOfDate,
                    filters,
                    sort,
                    loadAll
                );

                grantDataPromise.then((result) => {
                    result.data.forEach((row) => {
                        if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(row.awardType) >= 0) {
                            this.grantsLoaded += 1;
                        } else {
                            this.awardsLoaded += 1;
                        }

                        if (typeof row.releaseAtTermination === "boolean" && row.releaseAtTermination) {
                            row.releaseAtTermination = "Yes";
                        } else if (typeof row.releaseAtTermination === "boolean" && !row.releaseAtTermination) {
                            row.releaseAtTermination = "No";
                        }
                    });
                    result.data.forEach(function (row) {
                        if (row.isHybridModel === true && isHybridModelEnabled) {
                            switch (row.awardType) {
                                case "CPSUB":
                                    row.awardType = "CPSUH";
                                    break;
                                case "PSSB":
                                    row.awardType = "PSSH";
                                    break;
                                case "PSUB":
                                    row.awardType = "PSUH";
                                    break;
                                default:
                                    return row.awardType;
                            }
                        }
                    });
                    this.IsGrantListLoading = false;
                    deferredValue.resolve(result);
                });

                return deferredValue.promise;
            };
        }

        private getFilters() {
            const defer = this.$q.defer();
            const experienceGroup = this.bulkAccountingService.getExperienceGroup();
            experienceGroup.then((result) => {
                const filterOptionsObj = [
                    { id: 'opted83bElection', value: ['Yes', 'No'] },
                    { id: 'planProvisionOverride.allowEarlyExercise', value: ['Yes', 'No'] },
                    { id: 'planProvisionOverride.requireExerciseApproval', value: ['Yes', 'No'] },
                    { id: "awardType", value: this.awardTypes },
                    { id: "grantStatus", value: ["Active", "Inactive", "Pending", "Repriced"] },
                    { id: "awardSuspensionType", value: ["None", "Termination", "Other"] },
                    { id: "specialInstructions", value: ["None", "Bypass", "No Reporting", "Special Process"] },
                    { id: "grantActionSetup", value: ["None", "Acknowledgement", "Acceptance Requested", "Acceptance Required"] },
                    { id: "grantActionStatus", value: ["None", "Pending", "Acknowledged", "Accepted", "Declined"] },
                    { id: "expenseStartType", value: ["Grant Date", "Vesting Start Date"] },
                    { id: "releaseAtTermination", value: ["No", "Yes"] },
                    { id: "performanceTreatmentType", value: ["Market", "Performance"] }
                ];
                filterOptionsObj.push({ id: 'equityHolder.equityHolderCompanyInfo.experienceGroup', value: this.mashValues(result.data.experienceGroups) });
                defer.resolve(filterOptionsObj);
            });
            this.serverFilters = defer.promise;
        }

        getColumnDefs(): uic.UiGridColumnDef[] {
            return [
                { field: 'equityHolder.displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
                { field: 'equityHolder.equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
                { field: 'prefix', displayName: 'PREFIX', visible: false },
                { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'suffix', displayName: 'SUFFIX', visible: false },
                { field: 'awardType', displayName: 'GRANT TYPE', visible: true, filter: { type: 'select' } },
                { field: 'grantDate', displayName: 'GRANT DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: this.uiGridConstants.DESC } },
                { field: 'grantPriceInput.value', displayName: 'GRANT PRICE INPUT', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.grantPriceInput.currency || entity.grantPriceInput.currency)', filterCellFiltered: true },
                { field: 'grantPriceInput.currency', displayName: 'GRANT PRICE INPUT CURRENCY', visible: false, },
                { field: 'grantPrice', displayName: 'GRANT PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.stockExchangeCurrency || entity.stockExchangeCurrency)', filterCellFiltered: true },
                { field: 'stockExchangeCurrency', displayName: 'GRANT PRICE CURRENCY', visible: false, },
                { field: 'grantStatus', displayName: 'GRANT STATUS', visible: true, filter: { type: 'select' } },
                { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'transferIn', displayName: 'TRANSFER IN', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'transferOut', displayName: 'TRANSFER OUT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'planName', displayName: 'PLAN', visible: true },
                { field: 'sharesVested', displayName: 'SHARES VESTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'exercisedShares', displayName: 'OPTIONS EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'sharesReleased', displayName: 'SHARES RELEASED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'cancelledShares', displayName: 'OPTIONS / SHARES CANCELLED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'unvestedShares', displayName: 'UNVESTED BALANCE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'shareBalance', displayName: 'OUTSTANDING', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'exercisableShares', displayName: 'EXERCISABLE SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'employeeAwardAccountingMethod', displayName: 'ACCOUNTING METHOD', visible: false },
                { field: 'accountingCreateDate', displayName: 'ACCOUNTING CREATE DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'systemEntryDate', displayName: 'SYSTEM ENTRY DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'grantActionSetup', displayName: 'GRANT ACTION SETUP', visible: false, filter: { type: 'select' } },
                { field: 'grantActionStatus', displayName: 'GRANT ACTION STATUS', visible: false, filter: { type: 'select' } },
                { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: false, filter: { type: 'select' } },
                { field: 'specialInstructions', displayName: 'SPECIAL INSTRUCTIONS', visible: false, filter: { type: 'select' } },
                { field: 'expenseStartType', displayName: 'EXPENSE START TYPE', visible: false, filter: { type: 'select' } },
                { field: 'vestingStartDate', displayName: 'VESTING START DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'awardSuspensionType', displayName: 'AWARD SUSPENSION TYPE', visible: false, filter: { type: 'select' } },
                { field: 'suspenseEffectiveDate', displayName: 'SUSPENSE EFFECTIVE DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'suspenseReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'expirationDate', displayName: 'EXPIRATION DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'planProvisionOverride.allowEarlyExercise', displayName: 'ALLOW EARLY EXERCISE', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: 'planProvisionOverride.requireExerciseApproval', displayName: 'REQUIRE EXERCISE APPROVAL', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: 'marketPriceAtAward', displayName: 'MARKET PRICE AT GRANT', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
                { field: 'releaseDateAfterDeferral', displayName: 'RELEASE DATE AFTER DEFERRAL', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'releaseAtTermination', displayName: 'RELEASE AT TERMINATION', visible: false, filter: { type: 'select' } },
                { field: 'opted83bElection', displayName: 'OPTED 83B ELECTION', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
                { field: 'filingDate83b', displayName: '83B FILING DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'performanceTreatmentType', displayName: 'PERFORMANCE TYPE', visible: false, filter: { type: 'select' } },
                { field: 'minimumPerformanceFactor', displayName: 'MIN PERF FACTOR', visible: false, type: 'number' },
                { field: 'maximumPerformanceFactor', displayName: 'MAX PERF FACTOR', visible: false, type: 'number' },
                { field: 'performanceSchedule', displayName: 'PERFORMANCE SCHEDULE', visible: false },
                { field: 'targetSharesGranted', displayName: 'TARGET SHARES GRANTED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'actualSharesEarned', displayName: 'ACTUAL SHARES EARNED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'piuVestingType', displayName: 'PIU VESTING TYPE', visible: false },
                { field: 'piuDistributionMethod', displayName: 'PIU DISTRIBUTION METHOD', visible: false, type: 'number' },
                { field: 'piuSharesRepurchased', displayName: 'PIU SHARES REPURCHASED', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: this.bulkAccountingService.formatShareNumber() },
                { field: 'vestingTemplateName', displayName: 'VESTING SCHEDULE NAME', visible: false },
                { field: 'exerciseExpirationDate', displayName: 'EXERCISE EXPIRATION DATE', visible: false, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'equityHolder.equityHolderCompanyInfo.experienceGroup', displayName: 'EXPERIENCE GROUP', visible: true, filter: { type: 'select' }, name: 'equityHolder.equityHolderCompanyInfo.experienceGroup', filterCellFiltered: false, maskColumns: 'g_Employment' }
            ];
        }
        private updateColumnsBasedOnConditions(): void {
            if (!this.bulkAccountingService.isMultiCurrencyEnabled) {
                this.removeMultiCurrencyColumns();
            }

        }

        private removeMultiCurrencyColumns(): void {
            const columnDefs = this.columnDefs as uiGrid.IColumnDef[];
            ['grantPriceInput.value', 'grantPriceInput.currency', 'stockExchangeCurrency'].forEach(c => {
                const idx = columnDefs.findIndex(x => x.field === c);
                if (idx >= 0) columnDefs.splice(idx, 1);
            });
        }

        private initializeWindowUnload(): void {
            window.onbeforeunload = () => this.clearStorage();
        }

        private clearStorage(): void {
            if (!this.justAddedEquityHolderIdsToStorage) {
                this.clearSessionStorageKey('participant_ids');
            }

            if (!this.justAddedGrantIdsToStorage) {
                this.clearSessionStorageKey('grant_ids');
            }
        }

        private clearSessionStorageKey(key: string): void {
            if (this.$sessionStorage.hasOwnProperty(key)) {
                this.$sessionStorage[key] = null;
            }
        }

        private setupEventListeners(): void {
            this.$scope.$on("filtersChanged", this.handleFiltersChanged.bind(this));
        }

        private handleFiltersChanged(): void {
            this.isLoaded = false;
            this.dataPager = this.getDataPager();

            this.$timeout(() => {
                this.isLoaded = true;
            });
        }
    }
    angular.module("settings.bulkAccountingUpdate")
        .controller("BulkAccountingUpdateListController", BulkAccountingUpdateListController);

}