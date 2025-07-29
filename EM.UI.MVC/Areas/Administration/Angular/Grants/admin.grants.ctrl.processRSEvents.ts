(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsProcessRSEventsController', controllerFn);

    controllerFn.$inject = ["grantService", "$scope", "uiAlertsService", "validationService", "$localStorage"];

    function controllerFn(grantService, $scope, uiAlertsService, validationService, $localStorage) {

        var vm = this;
        vm.grantService = grantService;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.selectedEventType = "";
        vm.isUnsuspended = false;
        vm.higherFixedHeight = true;
        vm.isUnsuspendedCheckboxDisabled = true;
        vm.marketPriceDates = [];
        vm.showRecords = false;
        vm.noRecordsFound = false;
        vm.isFilterDisabled = false;
        vm.retEligDateRangeEnabled = false;
        vm.deferredReleaseDateRangeEnabled = false;
        window.currentContext.set('ADMINISTRATION.GRANTS.VIEWPROCESSEVENTS.RS');

        var todayDate = new Date();
        var monthAgoDate = new Date();
        monthAgoDate.setMonth(monthAgoDate.getMonth() - 1);
        vm.processEventsFilters = {
            grantNumber: null,
            vestDateStart: monthAgoDate,
            vestDateEnd: todayDate,
            grantDateStart: null,
            grantDateEnd: null,
            deferredReleaseDateStart: null,
            deferredReleaseDateEnd: null,
            retirementEligibilityDateStart: null,
            retirementEligibilityDateEnd: null,
            taxationRetirementEligibilityDateStart: null,
            taxationRetirementEligibilityDateEnd: null,
            participantAttributeFilters: null,
            grantAttributeFilters: null
        }

        // grid options

        var columnDefSet2 = [
            { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150, maskColumns: 'f_RELATIONSHIP' },
            { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200, maskColumns: 'f_STATUS' },
            { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
            { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
            { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
        ];

        var rsEventMapper = {
            'nv': "NV",
            'dv': "DV",
            'dr': "DR",
            'crsuPayout': "CRSUPayout",
            '83b': "83b",
            'rsareDate': "RSAREDate",
            'rsareVestWRel': "RSAREVestWRel",
            'rsareVestWDef': "rsareVestWDef",
            'rsureDate': "RSUREDate",
            'rsureVestWRel': "RSUREVestWRel",
            'rsureVestWDef': "RSUREVestWDef",
            'deuVestNotRel': "DEUVestNotRel",
            'vR83b': "VR83b"
        }
        const rsEventMapperReverse = Object.fromEntries(Object.entries(rsEventMapper)
            .map(([key, value]) => [value, key])
        );

        vm.actionList = [];
        vm.gridOptions = {};
        vm.gridOptions.data = [];


        vm.generateEventGrid = function () {
            vm.showRecords = false;
            vm.noRecordsFound = false;
            vm.isFilterDisabled = false;
            vm.processEventsFilters.vestDateStart = null;
            vm.processEventsFilters.vestDateEnd = null;
            
            var columnDefSet1 = [
                { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, 
                { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
                { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
                { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                { field: 'eventType', displayName: 'EVENT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
                { field: 'eventDate', displayName: 'EVENT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 }
            ];

            var columns = [];

            if (vm.selectedEventType === 'nv' || vm.selectedEventType === 'vR83b') {
                vm.isUnsuspendedCheckboxDisabled = false;
                vm.processEventsFilters.vestDateStart = monthAgoDate;
                vm.processEventsFilters.vestDateEnd = todayDate;

                columnDefSet1.pop();
                columns = [
                    { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150, filters: [{}, { term: new Date() }] },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 },
                    { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'sharesGranted', displayName: 'SHARES GRANTED', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'deuSharesAwarded', displayName: 'DEU SHARES', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150, cellFilter: formatNumber() },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            } else if (vm.selectedEventType === 'dv' || vm.selectedEventType === 'deuVestNotRel') {
                vm.isUnsuspendedCheckboxDisabled = false;
                vm.processEventsFilters.vestDateStart = monthAgoDate;
                vm.processEventsFilters.vestDateEnd = todayDate;

                columns = [
                    { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 },
                    { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'suspensionReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'grantAcceptanceReleaseDate ', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'releaseDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            } else if (vm.selectedEventType === 'dr') {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'suspensionReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 200 },
                    { field: 'releaseDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 }
                ];
            } else if (vm.selectedEventType === 'crsuPayout') {
                vm.isUnsuspendedCheckboxDisabled = false;
                vm.processEventsFilters.vestDateStart = monthAgoDate;
                vm.processEventsFilters.vestDateEnd = todayDate;

                columns = [
                    { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            } else if (vm.selectedEventType === '83b') {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 }
                ];
            } else if (vm.selectedEventType === 'rsureDate') {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                ];
            }else if (vm.selectedEventType === rsEventMapperReverse.RSAREDate) {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'taxationRetirementEligibilityDate', displayName: 'TAXATION RETIREMENT ELIGIBILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 }
                ];
            } else if (vm.selectedEventType === 'rsureVestWRel') {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'vestAfterRetirementEligibilityDate', displayName: 'VEST AFTER RETIREMENT ELIGIILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 }
                ];
            } else if (vm.selectedEventType === rsEventMapperReverse.RSAREVestWRel) {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'taxationRetirementEligibilityDate', displayName: 'TAXATION RETIREMENT ELIGIBILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'vestAfterRetirementEligibilityDate', displayName: 'VEST AFTER RETIREMENT ELIGIILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 }
                ];
            }
            else if (vm.selectedEventType === 'rsureVestWDef' || vm.selectedEventType === rsEventMapperReverse.rsareVestWDef) {
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'retirementEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'releaseDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'vestAfterRetirementEligibilityDate', displayName: 'VEST AFTER RETIREMENT ELIGIILITY DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'fmv', displayName: 'FAIR MARKET VALUE', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 200 }
                ];
            }
            vm.deferredReleaseDateRangeEnabled = ['dv', 'dr', rsEventMapperReverse.rsareVestWDef, 'rsureVestWDef', 'deuVestNotRel'].some(val => val === vm.selectedEventType);
            vm.retEligDateRangeEnabled = [rsEventMapperReverse.RSAREDate, rsEventMapperReverse.RSAREVestWRel, rsEventMapperReverse.rsareVestWDef, 'rsureDate', 'rsureVestWRel', 'rsureVestWDef'].some(val => val === vm.selectedEventType);
            vm.gridOptions.columnDefs = columnDefSet1.concat(columns, columnDefSet2 as any);
        };


        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision;
        }
        vm.viewRecord = function () {
            // ReSharper disable AssignedValueIsNeverUsed
            var alert = {};
            // ReSharper restore AssignedValueIsNeverUsed
            uiAlertsService.clearAlerts();

            var activeForm = $scope.RSViewProcessEventForm;
            if (activeForm.$invalid) {
                alert = {
                    type: 'danger',
                    message: 'There are missing fields required for view precess. See the fields indicated below....'
                }
                uiAlertsService.addNewAlert(alert);
                validationService.setFormDirty(activeForm);
            } else {
                alert = {
                    type: 'info',
                    message: 'Getting event type information...'
                }
                uiAlertsService.addNewAlert(alert);


                vm.grantService.isInitialized.intialized = false;

                // getting grid data for the selected type
                vm.processEventsFilters.isUnsuspended = vm.isUnsuspended;
                vm.processEventsFilters.taxEventTypeCode = rsEventMapper[vm.selectedEventType];

                // store the latest filter dto to grant service for processing
                vm.grantService.processInterimSelectedAward = {};
                vm.grantService.processInterimSelectedAward.eventsFilters = vm.processEventsFilters;
                vm.grantService.processInterimSelectedAward.eventsFilters.isUnsuspended = vm.isUnsuspended;
                vm.grantService.processInterimSelectedAward.eventsFilters.taxEventTypeCode = rsEventMapper[vm.selectedEventType];
                vm.grantService.processInterimSelectedAward.overrideEventDate = null;
                vm.grantService.processInterimSelectedAward.overrideTaxCompensationFmv = null;
                vm.grantService.processInterimSelectedAward.overrideWhtcFmv = null;
                vm.grantService.processInterimSelectedAward.overrideAcctEffectiveDateType = "";
                vm.grantService.processInterimSelectedAward.overrideAcctEffectiveDate = null;

                var eventFilters = JSON.stringify(vm.processEventsFilters);
                var getPromise = vm.grantService.getAwardsForRs(eventFilters);
                getPromise.then(function (rsAwards) {
                    vm.marketPriceDates = [];
                    vm.gridOptions.data = [];
                    var dateLookup = {};
                    var marketPriceDates = [];
                    uiAlertsService.clearAlerts();
                    if (rsAwards.isPlansWithoutFmvRecords) {
                        uiAlertsService.createErrorAlert(rsAwards.plansWithoutFmvRecordsMessage);
                    } else {

                        uiAlertsService.clearAlerts();
                        vm.grantService.processAward = rsAwards;
                        vm.showRecords = rsAwards.awards.length > 0;
                        vm.noRecordsFound = !vm.showRecords;
                        vm.isFilterDisabled = vm.showRecords;

                        if (vm.grantService.processAward.isWithoutMarketPrice) {
                            if (['nv', 'dv', 'crsuPayout', 'deuVestNotRel','vR83b'].indexOf(vm.selectedEventType) >= 0) {
                                var col = _.findWhere(vm.gridOptions.columnDefs, { 'field': 'vestDate' });
                                if (col && col.filters) {
                                    if (col.filters.length === 2 && vm.grantService.processAward.isWithoutMarketPrice) {
                                        var array = _.reject(vm.grantService.processAward.marketPriceZeros,
                                            function(item) {
                                                return filterMarketPriceDates(item, col.filters[0].term, col.filters[1].term);
                                            });

                                        if (array.length > 0) {
                                            marketPriceDates = getDatesFromArrary(array);
                                        }
                                    }
                                } else {
                                    marketPriceDates = getDatesFromArrary(vm.grantService.processAward.marketPriceZeros);
                                }
                            } else {
                                marketPriceDates = getDatesFromArrary(vm.grantService.processAward.marketPriceZeros);
                            }

                            if (vm.grantService.processAward.isWithoutMarketPrice && marketPriceDates.length === 0) {
                                marketPriceDates = getDatesFromArrary(vm.grantService.processAward.marketPriceZeros);
                            }
                        }

                        // set the prices to the look up hash table for the purpose of fast lookup and the removal of duplicates
                        marketPriceDates.forEach(function (date) {
                            if (date) {
                                dateLookup[date.formatMMDDYYYY()] = true;
                            }
                        });

                        // remove duplicates
                        marketPriceDates.forEach(function (date) {
                            if (date && dateLookup[date.formatMMDDYYYY()]) {
                                vm.marketPriceDates.push(date);
                            }
                        });

                        // remove checkbox
                        vm.grantService.processAward.awards.forEach(function (award) {
                            award.isCheckboxRemoved = dateLookup[award.marketPriceDate];
                        });

                        vm.gridOptions.data = vm.grantService.processAward.awards;
                    }
                });
                getPromise.catch(function (error) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(error);
                });
                getPromise.finally(function () {
                    vm.grantService.isInitialized.intialized = true;
                });
            }
        };

        vm.resetRecord = function () {
            vm.showRecords = false;
            vm.isFilterDisabled = false;
            vm.noRecordsFound = false;
            for (var key in vm.processEventsFilters) {
                if (vm.processEventsFilters.hasOwnProperty(key)) {
                    vm.processEventsFilters[key] = null;
                };
            }
            vm.processEventsFilters.vestDateStart = monthAgoDate;
            vm.processEventsFilters.vestDateEnd = todayDate;
            vm.gridOptions.data = [];

            $scope.selectedRecords.rows = [];

            vm.selectedEventType = "";
            vm.isUnsuspended = false;
            vm.isUnsuspendedCheckboxDisabled = true;
            validationService.setFormPristine($scope.RSViewProcessEventForm);
        }

        vm.isRERuleEnabled = function () {
            return this.grantService.enableRetirementEligibilityRule;
        }

        //filter changed
        vm.onFilterChangedFunc = function () {
            uiAlertsService.clearAlerts();
            if (['nv', 'dv', 'crsuPayout', 'deuVestNotRel', 'vR83b'].indexOf(vm.selectedEventType) >= 0) {
                var col = _.findWhere(vm.gridOptions.columnDefs, { 'field': 'vestDate' });
                if (col) {

                    if (col.filters.length === 2 && vm.grantService.processAward.isWithoutMarketPrice) {

                        var masterList = _.reject(vm.grantService.processAward.awards,
                            function(item) {
                                return filtermychanges(item.vestDate, col.filters[0].term, col.filters[1].term);
                            });

                        var array = _.reject(vm.grantService.processAward.marketPriceZeros,
                            function(item) {
                                return filterMarketPriceDates(item, col.filters[0].term, col.filters[1].term);
                            });

                        var datalist = _.uniq(_.map(masterList, function (item) { return item.marketPriceDate; }));

                        _.each(datalist,
                            function(item) {
                                if (!array.includes(item)) {
                                    array.push(item);
                                }
                            });


                        if (array.length > 0) {
                            vm.marketPriceDates = getDatesFromArrary(array);
                        } else {
                            vm.marketPriceDates = [];
                        }
                    } else {
                        vm.marketPriceDates = [];
                    }
                }
            }
        };

        vm.onColClick = function (data1, data2) {
            debugger;
        }

        //get array for market price notification
        function getDatesFromArrary(array) {
            return _.map(array, function (item) { return new Date(item) });
        };


        function filtermychanges(item, from, to) {
            var term = item.replace(/\\/g, "");

            if (from == undefined) from = '';
            if (to == undefined) to = '';

            if (from.length === 0 && to.length === 0) {
                return false;
            }

            var now;
            var compare;
            if (from.length === 0 && to.length > 0) {
                now = moment(to);
                if (term) {
                    compare = moment(term);
                    if (compare.isSameOrBefore(now, 'day')) return false;
                }
            } else if (from.length > 0 && to.length === 0) {
                now = moment(from);
                if (term) {
                    compare = moment(term);
                    if (compare.isSameOrAfter(now, 'day')) return false;
                }
            } else {
                var now1 = moment(from);
                var now2 = moment(to);

                if (now1.isAfter(now2)) return true;

                if (term) {
                    compare = moment(term);

                    if (compare.isSameOrAfter(now1, 'day') && compare.isSameOrBefore(now2, 'day')) return false;

                }
            }
            return true;
        };

        //filter market price
        function filterMarketPriceDates(term, from, to) {
            term = term.replace(/\\/g, "");

            if (from == undefined) from = '';
            if (to == undefined) to = '';

            if (from.length === 0 && to.length === 0) {
                return false;
            }

            var now;
            var compare;
            if (from.length === 0 && to.length > 0) {
                now = moment(to);
                if (term) {
                    compare = moment(term);
                    if (compare.isSameOrBefore(now, 'day')) return false;
                }
            } else if (from.length > 0 && to.length === 0) {
                now = moment(from);
                if (term) {
                    compare = moment(term);
                    if (compare.isSameOrAfter(now, 'day')) return false;
                }
            } else {
                var now1 = moment(from);
                var now2 = moment(to);

                if (now1.isAfter(now2)) return true;

                if (term) {
                    compare = moment(term);

                    if (compare.isSameOrAfter(now1, 'day') && compare.isSameOrBefore(now2, 'day')) return false;

                }
            }
            return true;
        };

        $scope.$watch('selectedRecords.rows', function (newVal, oldVal) {
            if (newVal !== oldVal) {
                $scope.$parent.headerCtrl.actionList.forEach(function (actionItem) {
                    if (actionItem.displayName === "PROCESS SELECTED") {
                        actionItem.disabled = newVal.length === 0;
                    }
                });
            }
        });
    }

})();