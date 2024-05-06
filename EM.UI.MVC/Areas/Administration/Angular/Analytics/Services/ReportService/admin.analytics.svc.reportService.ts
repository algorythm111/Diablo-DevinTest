namespace admin.analytics {

    export class ReportService {

        public hideInteractive = this.profileStorage['hideInteractive'] === 'Y';
        public hideVersion1 = this.profileStorage['hideInteractiveV1'] === 'Y';
        public isInitialized = { initialized: false };
        public selectedCriteria = { id: '', value: '' };
        public options = { frequencies: [], audiences: [], types: [], subcategories: [], fiscalPeriods: [] };
        public fromFiscalPeriodSelected = null;
        public toFiscalPeriodSelected = null;
        public filters: any = {};
        public reportFilterObj: ReportFilterGraphDTO = {} as any;
        public report: any = {};
        public reportFormat = 'html';
        public state = this.profileState.storage;
        public criterias = [];
        public useLegacyReport = true;
        public optionsLoaded = false;
        public responseAsByteArray = false;
        public criteriaName = '';
        public reportCode = '';
        public showParametersOnReports = false;

        // for form
        public formFilterObj = this.initFormFilterObj();

        public static readonly $inject = [
            'reportGatewaySvc',
            '$q',
            '$uibModal',
            'gatewaySvc',
            'uiGridConstants',
            'uiAlertsService',
            '$http',
            '$location',
            '$window',
            'profileState',
            '$localStorage',
            'tokenSvc',
            'reportPopupSvc'
        ];

        constructor(
            private reportGatewaySvc: ReportGatewayService,
            private $q: ng.IQService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private gatewaySvc: GatewayService,
            private uiGridConstants: uiGrid.IUiGridConstants,
            private uiAlertsService: uic.UiAlertsService,
            private $http: ng.IHttpService,
            private $location: ng.ILocationService,
            private $window: ng.IWindowService,
            private profileState,
            private $localStorage: ng.ILocationService,
            private tokenSvc,
            private reportPopupSvc
        ) {
            const windowOnload: any = window.onload || function () { };
            window.onload = function () { windowOnload() };

            this.resetReport();
        }

        public get gateway() {
            return this.reportGatewaySvc;
        }

        public get profileStorage() {
            return this.$localStorage['userProfileLocal'];
        }

        public get standardReportURL() {
            const protocol = this.$location.protocol();
            const host = this.$location.host();
            const standardReportURL = `${protocol}://${host}/em/Reports/Standard`;
            return standardReportURL;
        }

        public get standardLaunchUrl() {
            const protocol = this.$location.protocol();
            const host = this.$location.host();
            const standardLaunchUrl = `${protocol}://${host}/em/Reports/Launcher`;
            return standardLaunchUrl
        }

        public initializeData(reportCode) {
            this.resetReport();
            this.reportCode = reportCode;

            const promise1 = this.getFilters(this.reportCode);
            const promise2 = this.getReport(this.reportCode);
            const promise3 = this.getOptions();
            const promise4 = this.getAllCriteria(this.reportCode);

            this.$q.all([promise1, promise2, promise3, promise4])
                .then((results) => {
                    //Move Include Profit Interest Units to the last
                    const includeProfitInterestUnitsFilterIndex = _.findIndex(results[0].filters, (x: any) => x.filterCode === 'IncProfitInterest');
                    if (includeProfitInterestUnitsFilterIndex >= 0) {
                        const includeProfitInterestUnits = results[0].filters.splice(includeProfitInterestUnitsFilterIndex, 1)[0];
                        results[0].filters.push(includeProfitInterestUnits);
                    }

                    // Move Show Ownership With Zero Proceeds to last
                    const applyInvestorBuyInValueFilterIndex = _.findIndex(results[0].filters, (x: any) => x.filterCode === 'ApplyInvestorBuyInValue');
                    if (applyInvestorBuyInValueFilterIndex >= 0) {
                        const applyInvestorBuyInValue = results[0].filters.splice(applyInvestorBuyInValueFilterIndex, 1)[0];
                        results[0].filters.push(applyInvestorBuyInValue);
                    }

                    //Move Include Seed Capital Issuances to the last
                    const includeSeedCapitalIssuances = _.findIndex(results[0].filters, (x: any) => x.filterCode === 'IncludeSeedCapitalIssuances');
                    if (includeSeedCapitalIssuances >= 0) {
                        const includeProfitInterestUnits = results[0].filters.splice(includeSeedCapitalIssuances, 1)[0];
                        results[0].filters.push(includeProfitInterestUnits);
                    }

                    // Move Show Ownership With Zero Proceeds to last
                    const showOwnershipWithZeroProceedsFilterIndex = _.findIndex(results[0].filters, (x: any) => x.filterCode === 'ShowOwnershipWithZeroProceeds');
                    if (showOwnershipWithZeroProceedsFilterIndex >= 0) {
                        const showOwnershipWithZeroProceeds = results[0].filters.splice(showOwnershipWithZeroProceedsFilterIndex, 1)[0];
                        results[0].filters.push(showOwnershipWithZeroProceeds);
                    }

                    // Set "-- None --" as selected default value for Participants dropdown
                    const ParticipantsFilterIndex = _.findIndex(results[0].filters, (x: any) => x.filterCode === 'Participants');
                    if (ParticipantsFilterIndex >= 0) {
                        const noneIdIndex = _.findIndex(results[0].filters[ParticipantsFilterIndex].reportFilterItems, (x: any) => x.id === 'none');
                        if (noneIdIndex >= 0) {
                            const allIdIndex = _.findIndex(results[0].filters[ParticipantsFilterIndex].reportFilterItems, (x: any) => x.id === 'all');
                            if (allIdIndex >= 0)
                                results[0].filters[ParticipantsFilterIndex].reportFilterItems[allIdIndex].isSelected = false;

                            results[0].filters[ParticipantsFilterIndex].reportFilterItems[noneIdIndex].isSelected = true;
                            const noneItem = results[0].filters[ParticipantsFilterIndex].reportFilterItems[noneIdIndex];
                            results[0].filters[ParticipantsFilterIndex].reportFilterItems.splice(noneIdIndex, 1)[0];
                            results[0].filters[ParticipantsFilterIndex].reportFilterItems.unshift(noneItem);
                            results[0].filters[ParticipantsFilterIndex].selectedFilterItems = noneItem;
                        }
                    }

                    // Move Report Type to last
                    const reportTypeFilterIndex = _.findIndex(results[0].filters, (x: any) => x.filterCode === 'ReportType');
                    if (reportTypeFilterIndex >= 0) {
                        const reportTypeFilter = results[0].filters.splice(reportTypeFilterIndex, 1)[0];
                        reportTypeFilter.reportFilterItems = [
                            {
                                id: 'html',
                                value: 'Web Report (HTML)',
                                isSelected: false
                            },
                            {
                                id: 'xlsx',
                                value: 'Excel File (XLSX)',
                                isSelected: false
                            },
                            {
                                id: 'pdf',
                                value: 'PDF File (PDF)',
                                isSelected: false
                            }
                        ];
                        results[0].filters.push(reportTypeFilter);
                    }

                    if (results[1][0] == 'D') {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert('Report Deleted');
                    }
                    this.isInitialized.initialized = true;
                    this.preCheckDefaults();
                    return true;
                });
        }

        public runStandardReport(isInteractive = false): IPromise<any> {

            const runTime = [];
            const filterObj = this.getCleanFilters() as any;

            const filter = _.find(filterObj.filters, (f: any) => f.filterCode === 'ReportType');
            if (filter != undefined) {
                this.reportFormat = filter.reportFilterItems[0].id;
            }

            const reportType = isInteractive ? 'interactivestandard' : 'standard';

            const report = this.gateway.runReport(reportType, filterObj, false);
            return report.then((result) => {
                if (result.errors.indexOf('Cap Control Configuration Error') === -1) {
                    const script = `listenReport('${this.standardReportURL}/${result.createdIds[0]}/${this.reportFormat}','${
                        this.reportFormat}','${JSON.stringify(runTime)}', '${this.report.name}');`;
                    this.reportPopupSvc.popUpPrint('', this.standardLaunchUrl, this.report.name, [script]);
                    this.isInitialized.initialized = true;
                }
                return result;
            });
        }

        public replaceAndFilterSelected(flt) {
            return this._replaceAndFilterSelected(flt);
        }

        public addFilter(filter: ReportFilterDTO) {
            // initialize filters if they are empty
            if (!this.reportFilterObj.filters) {
                this.reportFilterObj.filters = [];
            }

            // remove existing filter
            var index = this.reportFilterObj.filters.findIndex(x => x.filterCode === filter.filterCode);
            if (index > -1) {
                this.reportFilterObj.filters.splice(index, 1);
            }

            // add filter
            this.reportFilterObj.filters.push(filter);
        }

        public addFilters(filters: ReportFilterDTO[]) {
            filters.forEach(x => this.addFilter(x));
        }

        public getCSHID(reportCode: string) {
            if (reportCode.toLowerCase().startsWith("user")) {
                return "USER";
            }
            return reportCode;
        };

        private getFilters(reportCode) {
            const getFiltersPromise = this.gateway.getFilters(reportCode);
            getFiltersPromise.then((response) => {
                this.useLegacyReport = response.useLegacyReport;
                this.reportFilterObj = response;
                this.showParametersOnReports = response.ShowParametersOnReports;

                this.reportFilterObj.filters.forEach(filter => {
                    filter.dateSpan = filter.dateSpan.map(dateStr => new Date(dateStr));
                });

                _.each(this.reportFilterObj.filters,
                    (filter: any) => {
                        const selectedFilterItems = [];
                        //Sorting the list values for the 'Grant Type' dropdown.
                        if (filter.filterCode == 'AwardType') {
                            filter.reportFilterItems.sort((a, b) => a.value.localeCompare(b.value));
                        }
                        _.each(filter.reportFilterItems,
                            (fItem: any) => {
                                if (fItem.isSelected) {
                                    selectedFilterItems.push(fItem);
                                }
                            });
                        filter.selectedFilterItems = selectedFilterItems;
                    });
            });
            return getFiltersPromise;
        }

        private getReport(reportCode) {
            const getReportPromise = this.gateway.getReport(reportCode);
            getReportPromise.then((response) => {
                this.report = response;
                this.report.isCapTableAnalytics = true;
                if (!angular.isDefined(this.report.frequency)) {
                    this.report.frequency = { id: '', value: '' };
                }
            });
            return getReportPromise;
        }

        private getOptions() {
            const getOptionsPromise = this.gateway.getOptions();
            getOptionsPromise.then((response) => {
                response.fiscalPeriods.forEach((item) => {
                    this.options.fiscalPeriods.push(item);
                });
                response.frequencies.forEach((item) => {
                    this.options.frequencies.push(item);
                });
                response.audiences.forEach((item) => {
                    this.options.audiences.push(item);
                });
                this.options.subcategories = response.subcategories;
                const types = this.gatewaySvc.propToArray(response.types);
                types.forEach((item) => this.options.types.push(item));

                this.optionsLoaded = true;
            });
            return getOptionsPromise;
        }

        private getAllCriteria(reportCode) {
            const getAllCriteriaPromise = this.gateway.getAllCriteria(reportCode);
            getAllCriteriaPromise.then((response) => {
                this.criterias = response.data;
                if (this.criterias.length === 0) {
                    this.criterias.push({ id: '', name: 'Default', criteriaFilterGraph: [] });
                }
            });
            return getAllCriteriaPromise;
        }

        private getCleanFilters() {
            const filterObj: any = this.newFilterObject(this.reportFilterObj);
            filterObj.isBirtReport = this.report.isBirtReport;
            filterObj.isCustomBirt = this.report.isCustomBirt;
            filterObj.isCapTableAnalytics = true;

            return filterObj;
        }

        private newFilterObject(filters) {
            let filterObj = {} as any;
            filterObj = $.extend(true, {}, filters);
            filterObj.filters = this.replaceAndFilterSelected(filterObj.filters);
            return filterObj;
        }

        private resetReport() {
            this.report = {};
            this.report.frequency = '';
            this.report.audience = '';
            //this.report.type = ''; //TODO - fix this after Brad tells us how to handle type vs category
            this.selectedCriteria = { id: '', value: 'Default' };
        }

        private _replaceAndFilterSelected(filters) {
            return _.each(filters,
                (filter: any) => {
                    if (filter.hasOwnProperty('selectedFilterItems')) {
                        if (filter.filterType === 'DateRange') {
                            //filter.reportFilterItems -=> [from, to]
                            if (filter.reportFilterItems.length > 0) {
                                filter.reportFilterItems[0].value = filter.reportFilterItems[0].value.toDateString();
                                if (filter.reportFilterItems.length > 1)
                                    filter.reportFilterItems[1].value = filter.reportFilterItems[1].value
                                        .toDateString();
                            }
                        }
                        else if (filter.filterType === 'Checkbox' || filter.filterType === 'Text') {
                            filter.reportFilterItems = [];
                            const filterItem = {
                                id: 0,
                                isSelected: false,
                                value: filter.selectedFilterItems.constructor !== Array ? filter.selectedFilterItems : ''
                                //value: filter.selectedFilterItems
                            };
                            filter.reportFilterItems.push(filterItem);
                        } else if (filter.filterType === 'CheckboxDropDown' ||
                            filter.filterType === 'DropDown' ||
                            filter.filterType === 'SearchAndAdd' ||
                            filter.filterType === 'RadioList') {
                            if (filter.selectedFilterItems.constructor === Array)
                                filter.reportFilterItems = filter.selectedFilterItems;
                            else {
                                filter.reportFilterItems = [];
                                filter.reportFilterItems.push(filter.selectedFilterItems);
                            }
                            if (filter.filterCode === 'ReportType' && filter.reportFilterItems.length > 0)
                                this.responseAsByteArray = filter.reportFilterItems[0].id !== 'html';
                        }
                    }
                });
        };

        private preCheckDates() {
            const reportDates: any = _.filter(this.reportFilterObj.filters,
                (filter: any) => filter.filterType === 'DateRange' && filter.filterName === 'Report Date Range:'
            );

            if (reportDates.length > 0) {
                if (reportDates[0].reportFilterItems[0] === undefined) {
                    reportDates[0].reportFilterItems[0] = {
                        value: new Date(1900, 0)
                    };
                }
                if (reportDates[0].reportFilterItems[1] === undefined) {
                    reportDates[0].reportFilterItems[1] = {
                        value: new Date()
                    };
                }
            }
        }

        private preCheckFilter(filterType, filterCode) {
            const filter = _.filter(this.reportFilterObj.filters,
                (item: any) => item.filterType === filterType && item.filterCode === filterCode
            );

            if (filter.length > 0) {
                if (filter[0].selectedFilterItems === undefined || (filter[0].selectedFilterItems as ReportFilterItemDTO[]).length < 1) {
                    filter[0].selectedFilterItems = filter[0].reportFilterItems[0];
                }
            }
        }

        private preCheckDefaults() {
            this.preCheckDates();
            this.preCheckFilter('DropDown', 'ReportType');
            this.preCheckFilter('DropDown', 'MonthQuarter');
            this.preCheckFilter('DropDown', 'AcctStandard');
            this.preCheckFilter('DropDown', 'TwoClass');
            this.preCheckFilter('RadioList', 'TaxRateAsOf');
            this.preCheckFilter('RadioList', 'UseEffectiveDateForCert');
            this.preCheckFilter('DropDown', 'IncProfitInterest');
            this.preCheckFilter('DropDown', 'IncludeSeedCapitalIssuances');
            this.preCheckFilter('Text', 'ApplyInvestorBuyInValue');
        }

        private initFormFilterObj() {
            return {
                formId: 0,
                exerciseFromDate: null,
                exerciseToDate: null,
                selectedParticipants: [],
                selectedCountries: [],
                equityHolderIds: [],
                formReportName: '',
                pageTitle: ''
            };
        }
    }

    (function () {

        angular.module('admin.analytics')
            .service('reportSvc', ReportService);

    })();

}
