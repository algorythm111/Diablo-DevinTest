(function () {
	'use strict';
	angular.module('settings.accounting').controller('modelingController', controllerFn);

    controllerFn.$inject = ["uiAlertsService", "$q", "$scope", "validationService", "deleteService", "$localStorage", "$location", "$http", "accountingSvc", "reportPopupSvc"];

    function controllerFn(uiAlertsService, $q, $scope, validationService, deleteService, $localStorage, $location, $http, accountingSvc, reportPopupSvc) {
		var vm = this;
		vm.dateRanges = {
            M: 'Monthly',
            Q: 'Quarterly',
            Y: 'Yearly'
		};
		vm.alertsSvc = uiAlertsService;
		vm.accountingSvc = accountingSvc;
		vm.valSvc = validationService;
        vm.isInitialized = true;

		var protocol = $location.protocol();
		var host = $location.host();
        var standardReportURL = protocol + "://" + host + "/em/Reports/StandardV1";
        var standardLauncherURL = protocol + "://" + host + "/em/Reports/LauncherV1";
        var reportWindowTitle = "Fair Value and Expense Modeling";

		vm.disableFairValueParams = false;
		vm.expenseModel = {
			fairValue: "C",
            dateRange:null,
			fairValueParams: {
				exercisePrice: null,
				pricingTerm: null,
				dividendRate: null,
				marketPrice: null,
				volatilityRate: null,
				riskFreeRate: null,
				fairValueShare: null
			},
			expenseParams: {
				grantDate: null,
				forfeitureRateMethod: 'C',
				forfeitureRate: null,
				forfeitureRate1: null,
				sharesGranted: null,
				effectiveDate: null,
                effectiveDate1: null
			},
			vestingScheduleTranches: []
		};
		vm.sumOfShares = 0;

		vm.fairValueChange = function () {
			vm.disableFairValueParams = vm.expenseModel.fairValue === 'M';
		};

		vm.addTranche = function () {
		    vm.expenseModel.vestingScheduleTranches.push({
		        dateVested: null,
		        sharesVested: null
		    });
		};

		vm.deleteTranche = function (index) {
		    vm.expenseModel.vestingScheduleTranches.splice(index, 1);
		};
        
		function generateFilter(filterType, filterCode, value, isRange) {
		    var filter =  {
		        id: 0,
                filterType: filterType,
                filterCode: filterCode,
                filterName: null,
                sortOrder: null,
                gridHeader: null,
                isRange: isRange !== undefined,
                reportFilterItems: []
            };

		    if (value === undefined || value === null) { return filter; }

			else {
			    filter.reportFilterItems.push({
					id: 0,
					value: value,
					isSelected: false
				});
			}

			return filter;
		};

		vm.reportFilterItems = {
			isSummary: false,
			reportCode: 'ACCT_MODEL_EXPENSE',
			isBirtReport: false,
			isCustomBirt: false,
			useLegacyReport: false,
			includeCsv: false,
			emailOnComplete: false,
			emailAddress: false,
			filters: [],
		};

		function generateReportFilterItems() {
		    vm.reportFilterItems.filters = [];
		    vm.sumOfShares = 0;
		    vm.reportFilterItems.filters.push(generateFilter("DropDown", "MonthQuarter", vm.expenseModel.dateRange));
		    if (vm.expenseModel.fairValue === "C") {
		        vm.reportFilterItems.filters.push(generateFilter("Text", "MarketPrice", vm.expenseModel.fairValueParams.marketPrice));
		        vm.reportFilterItems.filters.push(generateFilter("Text", "ExercisePrice", vm.expenseModel.fairValueParams.exercisePrice));
		        vm.reportFilterItems.filters.push(generateFilter("Text", "PricingTerm", vm.expenseModel.fairValueParams.pricingTerm));
		        vm.reportFilterItems.filters.push(generateFilter("Text", "VolatilityRate", vm.expenseModel.fairValueParams.volatilityRate));
		        vm.reportFilterItems.filters.push(generateFilter("Text", "DividendRate", vm.expenseModel.fairValueParams.dividendRate));
		        vm.reportFilterItems.filters.push(generateFilter("Text", "RiskFreeRate", vm.expenseModel.fairValueParams.riskFreeRate));
		    }
		    else {
		        vm.reportFilterItems.filters.push(generateFilter("Text", "FairValue", vm.expenseModel.fairValueParams.fairValueShare));
		    }
		    vm.reportFilterItems.filters.push(generateFilter("Text", "ForfRateMethod", vm.expenseModel.expenseParams.forfeitureRateMethod));
		    // Updated based on : -  https://stackoverflow.com/questions/46711138/tolocaledatestring-workaround-for-ie-chrome
		    if (vm.expenseModel.expenseParams.grantDate !== null)
		        vm.reportFilterItems.filters.push(generateFilter("Text", "GrantDate", vm.expenseModel.expenseParams.grantDate.toLocaleString('en-US', {
		            day: 'numeric',
		            month: 'numeric',
		            year: 'numeric'
		        }).replace(/[^ -~]/g, '')
));
			vm.reportFilterItems.filters.push(generateFilter("Text", "SharesGranted", vm.expenseModel.expenseParams.sharesGranted));

			if (vm.expenseModel.expenseParams.forfeitureRate != null && vm.expenseModel.expenseParams.effectiveDate != null) {
			    vm.reportFilterItems.filters.push(generateFilter("Text", "PostForfRate", vm.expenseModel.expenseParams.effectiveDate.formatMMDDYYYY() + "," + vm.expenseModel.expenseParams.forfeitureRate, true));
			}
			if (vm.expenseModel.expenseParams.forfeitureRate1 != null && vm.expenseModel.expenseParams.effectiveDate1 != null) {
                vm.reportFilterItems.filters.push(generateFilter("Text", "PostForfRate", vm.expenseModel.expenseParams.effectiveDate1.formatMMDDYYYY() + "," + vm.expenseModel.expenseParams.forfeitureRate1, true));
			}

			for (var i = 0; i < vm.expenseModel.vestingScheduleTranches.length; i++) {
			    vm.sumOfShares = (vm.expenseModel.vestingScheduleTranches[i].sharesVested*1 + vm.sumOfShares*1);
                vm.reportFilterItems.filters.push(generateFilter("Text", "VestingTranche", vm.expenseModel.vestingScheduleTranches[i].dateVested.formatMMDDYYYY() + ',' + vm.expenseModel.vestingScheduleTranches[i].sharesVested, true));
            }
            
		}

		vm.viewReport = function () {
		    vm.alertsSvc.clearAlerts();
            vm.isInitialized = false;

            var activeForm = $scope.modelingForm;
		    if (!activeForm.$valid) {
		        vm.alertsSvc.clearAndError(null, "Missing required fields.");
		        vm.isInitialized = true;

		        $scope.$broadcast("manualValidation");
		        return;
		    }

		    generateReportFilterItems();

		    // send to report
			if (vm.sumOfShares != vm.expenseModel.expenseParams.sharesGranted) {
			    vm.alertsSvc.clearAndError(null, "Sum of Shares vested is not equal to Shares Granted.");
			    vm.isInitialized = true;
			    return;
			}
			if (_.find(vm.expenseModel.vestingScheduleTranches, function (item) {
                return new Date(item.dateVested) < new Date(vm.expenseModel.expenseParams.grantDate);
			}) !== undefined) {
			    vm.alertsSvc.clearAndError(null, "Vest date is less than Grant Date");
			    vm.isInitialized = true;
			    return;
            }
		    $http.post(standardReportURL, vm.reportFilterItems)
                   .success(function (data, textStatus, jqXhr) {
                       vm.isInitialized = true;
                       reportPopupSvc.popUpPrint(data, standardLauncherURL, reportWindowTitle);
                   });
		};

		$scope.$on("manualValidation", function (event, data) {
		    vm.valSvc.setFormDirty($scope.modelingForm);
		});
        
	}
})();