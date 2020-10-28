namespace admin.analytics {
  (function () {

    angular.module("admin.analytics")
      .service("reportSvc", svcFn);

    svcFn.$inject = ["reportGatewaySvc", "$q", "$uibModal", "gatewaySvc", "uiGridConstants", "uiAlertsService", "$http", "$location","$window", "profileState", "$localStorage", "tokenSvc", "reportPopupSvc"];
    function svcFn(reportGatewaySvc, $q, $uibModal, gatewaySvc, uiGridConstants, uiAlertsService, $http, $location, $window, profileState, $localStorage, tokenSvc, reportPopupSvc) {
      var windowOnload : any = window.onload || function () { };
      window.onload = function () { windowOnload(); };
      var me = this;
      me.gateway = reportGatewaySvc;

      var profileStorage = $localStorage["userProfileLocal"];

      var protocol = $location.protocol();
      var host = $location.host();
      var standardReportURL = protocol + "://" + host + "/em/Reports/Standard";
      var standardLaunchUrl = protocol + "://" + host + "/em/Reports/Launcher";

      me.hideInteractive = profileStorage["hideInteractive"] === "Y";
      me.hideVersion1 = profileStorage["hideInteractiveV1"] === "Y";

      me.isInitialized = { initialized: false };
      me.selectedCriteria = { id: "", value: "" };
      me.options = { frequencies: [], audiences: [], types: [], subcategories: [], fiscalPeriods: [] };
      me.fromFiscalPeriodSelected = null;
      me.toFiscalPeriodSelected = null;
      me.filters = {};
      me.reportFilterObj = {};
      me.report = {};
      me.reportFormat = "html";
      me.state = profileState.storage;
      me.criterias = [];

      me.useLegacyReport = true;
      me.optionsLoaded = false;
      me.responseAsByteArray = false;
      me.criteriaName = "",
        me.reportCode = "";

      // for form
      me.formFilterObj = initFormFilterObj();

      var resetReport = function () {
        me.report = {};
        me.report.frequency = "";
        me.report.audience = "";
        //me.report.type = ""; //TODO - fix this after Brad tells us how to handle type vs category
        me.selectedCriteria = { id: "", value: "Default" };
      };
      resetReport();

      var getFilters = function (reportCode) {
        var getFiltersPromise = me.gateway.getFilters(reportCode);
        getFiltersPromise.then(function (response) {
          me.useLegacyReport = response.useLegacyReport;
          me.reportFilterObj = response;

          _.each(me.reportFilterObj.filters,
            function (filter : any) {
              var selectedFilterItems = [];
              //Sorting the list values for the "Grant Type" dropdown.
              if (filter.filterCode == "AwardType") {
                filter.reportFilterItems.sort(function (a, b) { return a.value.localeCompare(b.value) });
              }
              _.each(filter.reportFilterItems,
                function (fItem : any) {
                  if (fItem.isSelected) {
                    selectedFilterItems.push(fItem);
                  }
                });
              filter.selectedFilterItems = selectedFilterItems;
            });
        });
        return getFiltersPromise;
      };

      var getReport = function (reportCode) {
        var getReportPromise = me.gateway.getReport(reportCode);
        getReportPromise.then(function (response) {
          me.report = response;
          if (!angular.isDefined(me.report.frequency)) {
            me.report.frequency = { id: "", value: "" };
          }
        });
        return getReportPromise;
      };

      var getOptions = function () {
        var getOptionsPromise = me.gateway.getOptions();
        getOptionsPromise.then(function (response) {
          response.fiscalPeriods.forEach(function (item) {
            me.options.fiscalPeriods.push(item);
          });
          response.frequencies.forEach(function (item) {
            me.options.frequencies.push(item);
          });
          response.audiences.forEach(function (item) {
            me.options.audiences.push(item);
          });
          me.options.subcategories = response.subcategories;
          var types = gatewaySvc.propToArray(response.types);
          types.forEach(function (item) {
            me.options.types.push(item);
          });

          me.optionsLoaded = true;
        });
        return getOptionsPromise;
      };

      var getAllCriteria = function (reportCode) {
        var getAllCriteriaPromise = me.gateway.getAllCriteria(reportCode);
        getAllCriteriaPromise.then(function (response) {
          me.criterias = response.data;
          if (me.criterias.length === 0) {
            me.criterias.push({ id: "", name: "Default", criteriaFilterGraph: [] });
          }
        });
        return getAllCriteriaPromise;
      };

      me.initializeData = function (reportCode) {
        resetReport();
        me.reportCode = reportCode;

        var promise1 = getFilters(me.reportCode);
        var promise2 = getReport(me.reportCode);
        var promise3 = getOptions();
        var promise4 = getAllCriteria(me.reportCode);

        $q.all([promise1, promise2, promise3, promise4])
          .then(function (results) {
            // Move Report Type to last
            var reportTypeFilterIndex = _.findIndex(results[0].filters, function (x : any) { return x.filterCode === "ReportType"; });
            if(reportTypeFilterIndex >= 0) {
              var reportTypeFilter = results[0].filters.splice(reportTypeFilterIndex, 1)[0];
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
                  value: 'Pdf File (PDF)',
                  isSelected: false
                }
              ];
              results[0].filters.push(reportTypeFilter);
            }

            if (results[1][0] == "D") {
              uiAlertsService.clearAlerts();
              uiAlertsService.createErrorAlert("Report Deleted");
            }
            me.isInitialized.initialized = true;
            preCheckDefaults();
            return true;
          });
      };


      me.runStandardReport = function (isInteractive = false) {
      debugger
        var runTime = [];
        var filterObj = getCleanFilters() as any;

        var filter = _.find(filterObj.filters, function (f : any) { return f.filterCode === "ReportType" });
        if (filter != undefined)
          me.reportFormat = filter.reportFilterItems[0].id;

        var reportType = isInteractive ? "interactivestandard" : "standard";

        var report = me.gateway.runReport(reportType, filterObj, false);
        report.then(function (result) {
          var script = "listenReport('" + standardReportURL + "/" + result.createdIds[0] + "/" + me.reportFormat + "','" + me.reportFormat + "','" + JSON.stringify(runTime) + "');";
          reportPopupSvc.popUpPrint("", standardLaunchUrl, me.report.name, [script]);
          me.isInitialized.initialized = true;
        });
      };

      function getCleanFilters() {
        var filterObj : any = newFilterObject(me.reportFilterObj);
        filterObj.isBirtReport = me.report.isBirtReport;
        filterObj.isCustomBirt = me.report.isCustomBirt;

        return filterObj;
      }

      function newFilterObject(filters) {
        var filterObj = {} as any;
        filterObj = $.extend(true, {}, filters);
        filterObj.filters = replaceAndFilterSelected(filterObj.filters);
        return filterObj;
      }

      me.replaceAndFilterSelected = function (flt) {
        return replaceAndFilterSelected(flt);
      };
      function replaceAndFilterSelected(filters) {
        return _.each(filters,
          function (filter : any) {
            if (filter.hasOwnProperty("selectedFilterItems")) {
              if (filter.filterType === "DateRange") {
                //filter.reportFilterItems -=> [from, to]
                if (filter.reportFilterItems.length > 0) {
                  filter.reportFilterItems[0].value = filter.reportFilterItems[0].value.toDateString();
                  if (filter.reportFilterItems.length > 1)
                    filter.reportFilterItems[1].value = filter.reportFilterItems[1].value
                      .toDateString();
                }
              }
              else if (filter.filterType === "Checkbox" || filter.filterType === "Text") {
                filter.reportFilterItems = [];
                var filterItem = {
                  id: 0,
                  isSelected: false,
                  value: filter.selectedFilterItems.constructor !== Array ? filter.selectedFilterItems : ""
                  //value: filter.selectedFilterItems
                };
                filter.reportFilterItems.push(filterItem);
              } else if (filter.filterType === "CheckboxDropDown" ||
                filter.filterType === "DropDown" ||
                filter.filterType === "SearchAndAdd" ||
                filter.filterType === "RadioList") {
                if (filter.selectedFilterItems.constructor === Array)
                  filter.reportFilterItems = filter.selectedFilterItems;
                else {
                  filter.reportFilterItems = [];
                  filter.reportFilterItems.push(filter.selectedFilterItems);
                }
                if (filter.filterCode === "ReportType" && filter.reportFilterItems.length > 0)
                  me.responseAsByteArray = filter.reportFilterItems[0].id !== "html";
              }
            }
          });
      };

      function preCheckDates() {
        var reportDates : any = _.filter(me.reportFilterObj.filters, function (filter : any) { return filter.filterType === "DateRange" && filter.filterName === "Report Date Range:"; });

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

      function preCheckFilter(filterType, filterCode) {
        var filter = _.filter(me.reportFilterObj.filters, function (item : any) { return item.filterType === filterType && item.filterCode === filterCode; });

        if (filter.length > 0) {
          if (filter[0].selectedFilterItems === undefined || filter[0].selectedFilterItems.length < 1) {
            filter[0].selectedFilterItems = filter[0].reportFilterItems[0];
          }
        }
      }

      function preCheckDefaults() {
        preCheckDates();
        preCheckFilter("DropDown", "ReportType");
        preCheckFilter("DropDown", "MonthQuarter");
        preCheckFilter("DropDown", "AcctStandard");
        preCheckFilter("DropDown", "TwoClass");
        preCheckFilter("RadioList", "TaxRateAsOf");
        preCheckFilter("RadioList", "UseEffectiveDateForCert");
      }

      function initFormFilterObj() {
        return {
          formId: 0,
          exerciseFromDate: null,
          exerciseToDate: null,
          selectedParticipants: [],
          equityHolderIds: [],
          formReportName: "",
          pageTitle: ""
        };
      }
    }

  })();

}
