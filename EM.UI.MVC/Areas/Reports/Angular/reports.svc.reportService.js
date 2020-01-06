(function () {

    angular.module("reports").service("reportSvc", svcFn);

    svcFn.$inject = ["reportGatewaySvc", "$q", "$uibModal", "gatewaySvc", "uiGridConstants", "uiAlertsService", "$http", "$location","$window", "profileState", "$localStorage", "tokenSvc", "reportPopupSvc"];
    function svcFn(reportGatewaySvc, $q, $uibModal, gatewaySvc, uiGridConstants, uiAlertsService, $http, $location, $window, profileState, $localStorage, tokenSvc, reportPopupSvc) {
        var windowOnload = window.onload || function () { };
        window.onload = function () { windowOnload(); };
        var me = this;
        me.gateway = reportGatewaySvc;

        var profileStorage = $localStorage["userProfileLocal"];

        var protocol = $location.protocol();
        var host = $location.host();
        var formReportURL = protocol + "://" + host + "/em/Reports/Form";
        var standardReportURL = protocol + "://" + host + "/em/Reports/Standard";
        var interactiveReportURL = protocol + "://" + host + "/em/Reports/Interactive";
        var loaderUrl = protocol + "://" + host + "/em/Reports/Loader";
        var formLaunchUrl = protocol + "://" + host + "/em/Reports/FormLauncher";
        var standardLaunchUrl = protocol + "://" + host + "/em/Reports/Launcher";
        var saveInteractiveUrl = protocol + "://" + host + "/em/api/Reports/interactive";
        var customColumnUrl = protocol + "://" + host + "/em/api/Reports/computedcolumn";
        var deleteuColumnUrl = protocol + "://" + host + "/em/api/Reports/deletecomputedcolumn";
        var formulaValidationUrl = protocol + "://" + host + "/em/api/Reports/validateexpression";

        //Actuate URLs
        var standardv1ReportURL = protocol + "://" + host + "/em/Reports/Standardv1";
        var interactivev1ReportURL = protocol + "://" + host + "/em/Reports/Interactivev1";
        var loaderv1Url = protocol + "://" + host + "/em/Reports/LoaderV1";
        var standardv1LaunchUrl = protocol + "://" + host + "/em/Reports/LauncherV1";
        var saveInteractivev1Url = protocol + "://" + host + "/em/api/Reports/interactivev1";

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
        me.handsFree = {};
        me.handsFree.emailAddress = profileState.storage.userEmail;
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

        me.getPurchasePeriodsForEsppReports = function (offeringPeriodId) {
            return me.gateway.getPurchasePeriodsForEsppReports(offeringPeriodId);
        }

        var getFilters = function (reportCode) {
            var getFiltersPromise = me.gateway.getFilters(reportCode);
            getFiltersPromise.then(function (response) {
                me.useLegacyReport = response.useLegacyReport;
                me.reportFilterObj = response;

                _.each(me.reportFilterObj.filters,
                    function (filter) {
                        var selectedFilterItems = [];
                        _.each(filter.reportFilterItems,
                            function (fItem) {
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

        me.getCSHID = function (reportCode) {
            if (!String.prototype.startsWith) {
                String.prototype.startsWith = function (searchString, position) {
                    position = position || 0;
                    return this.indexOf(searchString, position) === position;
                };
            }
            if (reportCode.toLowerCase().startsWith("user")) {
                return "USER";
            }
            return reportCode;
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
                    if (results[1].isCustomizable && !me.hideInteractive) {
                        var reportTypeFilter = _.find(results[0].filters, function (x) { return x.filterCode === "ReportType"; });
                        reportTypeFilter.reportFilterItems.push({ id: "custom", value: "Customize Report", isSelected: false });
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

        me.initializeFormReportData = function (reportCode) {
            me.isInitialized.initialized = false;

            var getFiltersPromise = me.gateway.getFormReportFilters(reportCode);
            getFiltersPromise.then(function (result) {
                me.formFilterObj = result;
                me.formFilterObj.selectedParticipants = [];
                me.formFilterObj.participants = [];
                me.isInitialized.initialized = true;

            });
        }

        me.columnDefs = [
            {
                field: "category",
                displayName: "CATEGORY",
                visible: true,
                minWidth: 100,
                filter: { type: "select" },
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.category}}</div>"
            },
            {
                field: "subCategory",
                displayName: "SUBCATEGORY",
                visible: true,
                minWidth: 125,
                filter: { type: "select" },
                child: true,
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.subCategory}}</div>"
            },
            {
                field: "reportCode",
                displayName: "REPORT CODE",
                visible: false,
                minWidth: 50,
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.reportCode}}</div>"
            },
            {
                field: "title",
                displayName: "REPORT TITLE",
                visible: true,
                minWidth: 400,
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-title-ellipsis report-text-down-5'>{{row.entity.title}}</div>"
            },
            {
                field: "isCustomizable",
                displayName: "CUSTOMIZABLE",
                width: 150,
                visible: true,
                cellFilter: "friendlyBoolFilter",
                filterCellFiltered: true,
                filter: {
                    term: "1",
                    type: uiGridConstants.filter.SELECT,
                    selectOptions: [{ value: "Yes", label: "Yes" }, { value: "No", label: "No" }]
                }
            },
            {
                field: "reportOrigin",
                displayName: "TYPE",
                visible: false,
                minWidth: 100,
                filter: { type: "select" },
                cellTemplate:
                    "<div ng-click=\"grid.appScope.detailClick(row, $event)\" class='report-text-down-5'>{{row.entity.reportOrigin}}</div>"
            },
            { field: "displayFrequency", displayName: "FREQUENCY", visible: true, minWidth: 75, filter: { type: "select" } },
            { field: "displayAudience", displayName: "AUDIENCE", visible: true, minWidth: 75, filter: { type: "select" } },
            {
                field: "isFavorite",
                displayName: "FAVORITE",
                width: 100,
                visible: true,
                cellFilter: "friendlyBoolFilter",
                filterCellFiltered: true,
                filter: {
                    term: "1",
                    type: uiGridConstants.filter.SELECT,
                    selectOptions: [{ value: "Yes", label: "Yes" }, { value: "No", label: "No" }]
                },
                cellTemplate:
                    "<div class='text-center'><i ng-class='{\"fa fa-star fa-2x fa-icon-favorite\": row.entity.isFavorite && row.entity.reportCode !== \"FORM3921\", \"fa fa-star-o fa-2x report-icon-not-favorite\": !row.entity.isFavorite && row.entity.reportCode !== \"FORM3921\"}' aria-hidden='true' ng-click='grid.appScope.favoriteClick(row.entity)'></i></div>"
            },
            {
                field: "reportCode",
                displayName: "QUICK LOOK",
                visible: true,
                filteringDisabled: true,
                width: 108,
                cellTemplate:
                    "<div class='text-center'><i ng-class='{\"fa fa-eye fa-2x report-icon-not-favorite\": row.entity.reportCode !== \"FORM3921\"}' aria-hidden='true' ng-click='grid.appScope.showQuickLook(row.entity)'><a href='#' onclick='grid.appScope.showQuickLook(row.entity)'></a></i></div>"
            }
        ];

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                // modify data here
                //item.category = item.category + " > " + item.subCategory;
                var freqIterator = 0;
                item.frequencies.forEach(function (freq) {
                    if (freqIterator === 0) {
                        item.displayFrequency = freq.frequency;
                    }
                    if (freqIterator < 3 && freqIterator > 0) {
                        item.displayFrequency = item.displayFrequency + ", " + freq.frequency;
                    }
                    if (freqIterator === 4) {
                        item.displayFrequency = item.displayFrequency + "...";
                    }
                    freqIterator = freqIterator + 1;
                });
                var audIterator = 0;
                item.audiences.forEach(function (aud) {
                    if (audIterator === 0) {
                        item.displayAudience = aud.audience;
                    }
                    if (audIterator < 3 && audIterator > 0) {
                        item.displayAudience = item.displayAudience + ", " + aud.audience;
                    }
                    if (audIterator === 4) {
                        item.displayAudience = item.displayAudience + "...";
                    }
                    audIterator = audIterator + 1;
                });

                newData.push(item);
            });

            return newData;
        };

        me.updateFavorite = function () {
            me.report.isFavorite = !me.report.isFavorite;
            me.gateway.updateFavorite(me.report);
        };

        me.showQuickLook = function (report) {
            //var w = window.open("/em/help/Content/B_Help_Topics/"+report.category+" Reports/"+report.reportCode+".htm", "_blank", "fullscreen=no;location=no;resizable=yes;scrollbars=yes;titlebar=no;top=10;toolbar=no;");
            //            $(w.document.body).html(data);
            //            w.focus();
            var modalTemplate = "/em/Areas/Reports/Angular/reports.modal.quickLook.html";
            me.quickLookCode = report.reportCode;
            me.quickLookTitle = report.name;
            var linkPromise = me.gateway.getQuickLookUrl(report.reportCode);
            linkPromise.then(function (result) {
                var url = result.value;
                var modalInstance = $uibModal.open({
                    templateUrl: modalTemplate,
                    controller: "quickLookController",
                    controllerAs: "ctrl",
                    //size: "lg",
                    windowClass: "quicklook-modal-width",
                    resolve: {
                        reportCode: function () {
                            return me.quickLookCode;
                        },
                        reportTitle: function () {
                            return me.quickLookTitle;
                        },
                        helpUrl: function () {
                            return url;
                        }
                    }
                });
            });
        };

        me.updateReportDatesWithFiscalPeriods = function () {
            var selectedPeriod = _.find(me.options.fiscalPeriods,
                function (item) {
                    return item.fiscalPeriodCode === me.fromFiscalPeriodSelected;
                });
            var reportDates = _.filter(me.reportFilterObj.filters,
                function (filter) {
                    return filter.filterType === "DateRange" && filter.filterName === "Report Date Range:";
                });

            reportDates[0].reportFilterItems[0] = { value: new Date(selectedPeriod.startDate) };
            reportDates[0].reportFilterItems[1] = { value: new Date(selectedPeriod.endDate) };
        };

        me.updateToReportDateWithFiscalPeriod = function () {
            var selectedPeriod = _.find(me.options.fiscalPeriods,
                function (item) {
                    return item.fiscalPeriodCode === me.toFiscalPeriodSelected;
                });
            var reportDates = _.filter(me.reportFilterObj.filters,
                function (filter) {
                    return filter.filterType === "DateRange" && filter.filterName === "Report Date Range:";
                });

            reportDates[0].reportFilterItems[1] = { value: new Date(selectedPeriod.endDate) };
        }

        me.saveCriteria = function () {
            var filterObj = getCleanFilters();
            var saveCriteriaPromise = me.gateway.saveCriteria(me.reportCode, me.criteriaName, filterObj);
            return saveCriteriaPromise;
        };



        me.updateFiltersWithCriteria = function () {
            var criteriaName = me.selectedCriteria;
            me.criteriaName = criteriaName;

            var selectedCriteria = _.find(me.criterias,
                function (criteria) {
                    return criteria.name === me.criteriaName;
                });

            if (selectedCriteria
                .criteriaFilterGraph ===
                undefined ||
                selectedCriteria.criteriaFilterGraph.length === 0) {
                return;
            }

            // should do this strip in the server side. (or when saving criterias, don"t save empty)
            selectedCriteria.criteriaFilterGraph.filters = _.filter(selectedCriteria.criteriaFilterGraph.filters,
                function (filter) {
                    return filter.reportFilterItems.length > 0;
                });

            me.reportFilterObj.isSummary = selectedCriteria.criteriaFilterGraph.isSummary;

            _.map(me.reportFilterObj.filters,
                function (filter) {
                    var criteriaFilter = _.find(selectedCriteria.criteriaFilterGraph.filters,
                        function (item) {
                            return item.filterName === filter.filterName && item.filterType === filter.filterType;
                        });

                    if (criteriaFilter === undefined || criteriaFilter === null) {
                        return filter;
                    }
                    //var newFilter = filter;
                    var criteriaFilterItems = criteriaFilter.reportFilterItems;
                    if (filter.filterType === "DateRange") {
                        filter.reportFilterItems = [
                            { value: new Date(criteriaFilterItems[0].value) },
                            { value: new Date(criteriaFilterItems[1].value) }
                        ];
                    } else if (filter.filterType === "Checkbox") {
                        filter.selectedFilterItems = criteriaFilterItems[0] && criteriaFilterItems[0].value ? criteriaFilterItems[0].value.toLowerCase() === "true" : false;
                    } else if (filter.filterType === "Text") {
                        filter.selectedFilterItems = criteriaFilterItems[0].value;
                    } else if (filter.filterType === "DropDown" || filter.filterType === "RadioList") {
                        filter.selectedFilterItems = [];
                        filter.selectedFilterItems = _.filter(filter.reportFilterItems,
                            function (item) {
                                return item.id === criteriaFilterItems[0].id &&
                                    item.value === criteriaFilterItems[0].value;
                            })[0];
                    } else {
                        filter.selectedFilterItems = criteriaFilterItems;
                    }
                    return filter;
                });
        };

        me.searchFilterItems = function (filterName, searchText) {
            var searchFilterItemsPromise = me.gateway.searchFilterItems(filterName, searchText);
            return searchFilterItemsPromise;
        };

        me.saveCustomReport = function (customInteractiveReport) {
            var promise = me.gateway.saveCustomReport(customInteractiveReport);
            return promise;
        }

        me.runFormReport = function () {
            me.isInitialized.initialized = false;
            // extract the equityholder ids 
            var ids = [];
            me.formFilterObj.selectedParticipants.forEach(function (equityHolder) {
                ids.push(equityHolder.id);
            });
            me.formFilterObj.equityHolderIds = ids;

            $http.post(formReportURL, me.formFilterObj)
                .success(function (data) {
                    me.isInitialized.initialized = true;
                    reportPopupSvc.popUpPrint(data, formLaunchUrl, me.formFilterObj.pageTitle);
                });
        }

        me.runStandardReport = function () {
            debugger
            var runTime = [];
            //runTime.push({
            //    "Click event triggered : ": new Date().toLocaleString()
            //});

            var filterObj = getCleanFilters();

            var filter = _.find(filterObj.filters, function (f) { return f.filterCode === "ReportType" });
            if (filter != undefined)
                me.reportFormat = filter.reportFilterItems[0].id;

            var report = me.gateway.runReport("standard", filterObj, false);

            //runTime.push({
            //    "Request submitted to server (Request to start db que): ": new Date().toLocaleString()
            //});

            report.then(function (result) {

                //runTime.push({
                //    "Received Response from server : ": new Date().toLocaleString()
                //});

                var script = "listenReport('" + standardReportURL + "/" + result.createdIds[0] + "/" + me.reportFormat + "','" + me.reportFormat + "','" + JSON.stringify(runTime) + "');";
                reportPopupSvc.popUpPrint("", standardLaunchUrl, me.report.name, [script]);
                me.isInitialized.initialized = true;
                //  $http.post(standardReportURL + '/'+resul.CreatedId[0], filterObj)
                //.success(function (data, textStatus, jqXhr) {
                //    me.isInitialized.initialized = true;
                //    var script = "var filterObj = " + JSON.stringify(filterObj) + ";";

                //});
            });



            //return report;

            //if (me.reportFormat === "html") {

            //    // totango tracking
            //    if (useTotango) {
            //        if (me.report.category === "Accounting" && me.report.subCategory.indexOf("Expense") > -1) {
            //            totango.track("Run Expense Report", totangoModules.report);
            //        } else if (me.report.category === "Capital") {
            //            totango.track("Run Cap Table Report", totangoModules.report);
            //        }
            //    }
            //     //$http.post(standardReportURL, filterObj)
            //    //    .success(function (data, textStatus, jqXhr) {
            //    //        me.isInitialized.initialized = true;
            //    //        debugger
            //    //        var script = "var filterObj = " + JSON.stringify(filterObj) + ";";
            //    //        reportPopupSvc.popUpPrint(data, standardLaunchUrl, me.report.name, [script]);
            //    //    });
            //} else {
            //    return me.gateway.runReport("standard", filterObj, me.responseAsByteArray);
            //}

        };

        me.runStandardReportV1 = function () {

            var filterObj = getCleanFilters();

            var filter = _.find(filterObj.filters, function (f) { return f.filterCode === "ReportType" });
            if (filter != undefined)
                me.reportFormat = filter.reportFilterItems[0].id;

            if (me.reportFormat === "html") {

                // totango tracking
                if (useTotango) {
                    if (me.report.category === "Accounting" && me.report.subCategory.indexOf("Expense") > -1) {
                        totango.track("Run Expense Report", totangoModules.report);
                    } else if (me.report.category === "Capital") {
                        totango.track("Run Cap Table Report", totangoModules.report);
                    }
                }


                $http.post(standardv1ReportURL, filterObj)
                    .success(function (data, textStatus, jqXhr) {
                        me.isInitialized.initialized = true;

                        var script = "var filterObj = " + JSON.stringify(filterObj) + ";";
                        reportPopupSvc.popUpPrint(data, standardv1LaunchUrl, me.report.name, [script]);
                    });
            } else {
                return me.gateway.runReport("standardv1", filterObj, me.responseAsByteArray);
            }
        };

        //  Below 2 functions commented by Shravan 19-Sep-18 added new method
        /*  me.runInteractiveReport = function () {
  
              //(me.loadScript = function () {
              //    $("<script>").attr({ src: "http://engihub1.easiadmin.local:8700/iportal/jsapi" }).appendTo("body");
              //})();
  
              var filterObj = getCleanFilters();
              
              $http.post(interactiveReportURL, filterObj)
                  .success(function (data, textStatus, jqXhr) {
                      me.isInitialized.initialized = true;
                      me.createInteractivePopupWindow(data);
                  });
  
  
              //return me.gateway.runReport("interactive", filterObj, false);
  
          };
  
          me.createInteractivePopupWindow = function(data) {
  
              var target = "_blank";
              var w = window.open(loaderUrl,
                  target,
                  "top=20,status=no,resizable=yes,scrollbars=yes,menubar=yes,toolbar=no");
              
              var ie = navigator.userAgent.indexOf("Trident") >= 0;
  
              var token = JSON.stringify(tokenSvc.getToken());
              var url = JSON.stringify(saveInteractiveUrl);
  
              //why it needs to be in the onload? onload function is executed once the new window content is completed.
              //why IE needs a 'new' function? IE specific. Lots of answers can be found in stackoverflow.
              //why the doc = w.document can't be outside the onload? Better not be. For some reason, IE sometimes has error creating the page.
              // that is why the elements passing to appendChild() should be all inside the new function scope.
              if (ie) {
                  w.onload = new function () {
                      data.reportTitle = me.report.name;
                      var scriptText = "interactiveReport.construct(" + JSON.stringify(data) + ", " + token + ", " + url + "," + JSON.stringify(me.options.subcategories) + "); interactiveReport.init();";
                      var doc = w.document;
                      var initScript = w.document.createElement("script");
                      initScript.setAttribute("type", "text/javascript");
                      initScript.text = scriptText;
                      // It keeps checking if doc state is ready and then appendChild. 
                      // Sometimes doc.body is null for some reason, so using timeInterval to solve the problem for now.
                      var tid = setInterval(function () {
                          if (doc.readyState !== 'complete') return;
                          doc.body.appendChild(initScript);
                          clearInterval(tid);
                      }, 1000);
                  }
              }
              else
              {
                  w.onload = function () {
                      data.reportTitle = me.report.name;
                      var scriptText = "interactiveReport.construct(" + JSON.stringify(data) + ", " + token + ", " + url + "," + JSON.stringify(me.options.subcategories) + "); interactiveReport.init();";
                      var doc = w.document;
                      var initScript = w.document.createElement("script");
                      initScript.setAttribute("type", "text/javascript");
                      initScript.text = scriptText;
                      doc.body.appendChild(initScript);
                  };
              }
              w.focus();
              return false;
          };
         */


        ////Below 2 methods added by Shravan 19-Sep-18
        me.runInteractiveReport = function () {

            var filterObj = getCleanFilters();

            //var filter = _.find(filterObj.filters, function (f) { return f.filterCode === "ReportType" });
            //if (filter != undefined)
            //    me.reportFormat = filter.reportFilterItems[0].id;

            //if (me.reportFormat === "html") {

            // totango tracking
            if (useTotango) {
                if (me.report.category === "Accounting" && me.report.subCategory.indexOf("Expense") > -1) {
                    totango.track("Run Expense Report", totangoModules.report);
                } else if (me.report.category === "Capital") {
                    totango.track("Run Cap Table Report", totangoModules.report);
                }
            }
            $http.post(interactiveReportURL, filterObj)
                .success(function (data, textStatus, jqXhr) {
                    me.isInitialized.initialized = true;
                    debugger
                    var script = "var filterObj = " + JSON.stringify(filterObj) + "; var rptDefination = " + JSON.stringify(data) + "; ";
                    me.createInteractivePopupWindow(data, [script]);
                    //   reportPopupSvc.popUpInteractive(data, loaderUrl, me.report.name, [script]);
                });
            // } else {
            // return me.gateway.runReport("interactive", filterObj, me.responseAsByteArray);
            // }     
        };

        me.createInteractivePopupWindow = function (data, scripts) {

            var target = "_blank";
            var w = window.open(loaderUrl,
                target,
                "top=20,status=no,resizable=yes,scrollbars=yes,menubar=yes,toolbar=no,width=" + screen.availWidth + ",height=" + screen.availHeight);

            var ie = navigator.userAgent.indexOf("Trident") >= 0;
            debugger
            var token = JSON.stringify(tokenSvc.getToken());
            var url = JSON.stringify(saveInteractiveUrl);
            var computedColumnUrl = JSON.stringify(customColumnUrl);
            var deleteCustomColumnUrl = JSON.stringify(deleteuColumnUrl);
            var validationUrl = JSON.stringify(formulaValidationUrl);

            //var scriptText = "var textFile = null; " +
            //     "var createTextFile = function(text){ " +
            //     "    var textData = text.replace(/\\n/g, '\\r\\n');" +
            //     "    var data = new Blob([textData], { type: 'text/plain' } ); " +
            //     "    if(textFile !== null){ " +
            //     "       window.URL.revokeObjectURL(textFile); " +
            //     "    } " +
            //     "    textFile = window.URL.createObjectURL(data); " +
            //     "    return textFile; " +
            //     "}; " +
            //     "var msgLink = document.getElementById('viewErrors'); " +
            //     "if(msgLink && errors){" +
            //     "var errors = document.getElementById('errorMsgs');" +
            //     "msgLink.href = createTextFile(errors.innerText); " +
            //     "msgLink.style.display = 'block'; }";

            //// elements to load
            //var div = w.document.createElement("div");
            //// div.innerHTML = data;
            ////console.log(data);
            //var script = w.document.createElement("script");
            //script.setAttribute("type", "text/javascript");
            //script.text = scriptText;

            //why it needs to be in the onload? onload function is executed once the new window content is completed.
            //why IE needs a 'new' function? IE specific. Lots of answers can be found in stackoverflow.
            //why the doc = w.document can't be outside the onload? Better not be. For some reason, IE sometimes has error creating the page.
            // that is why the elements passing to appendChild() should be all inside the new function scope.
            if (ie) {
                w.onload = new function () {
                    data.reportTitle = me.report.name;

                    var scriptText = "interactiveReport.construct(" + JSON.stringify(data) + ", " + token + ", " + url + "," + computedColumnUrl + "," + deleteCustomColumnUrl + "," + validationUrl + "," + JSON.stringify(me.options.subcategories) + "); interactiveReport.init();";
                    var doc = w.document;
                    var initScript = w.document.createElement("script");
                    initScript.setAttribute("type", "text/javascript");
                    initScript.text = scriptText;
                    // It keeps checking if doc state is ready and then appendChild. 
                    // Sometimes doc.body is null for some reason, so using timeInterval to solve the problem for now.
                    var tid = setInterval(function () {
                        if (doc.readyState !== 'complete') return;

                        if (scripts && scripts.length > 0) {
                            scripts.forEach(function (oneScript) {
                                var bodyScript = w.document.createElement("script");
                                bodyScript.setAttribute("type", "text/javascript");
                                bodyScript.text = oneScript;
                                doc.body.appendChild(bodyScript);
                            });
                        }

                        doc.body.appendChild(initScript);
                        // doc.body.appendChild(div);
                        //doc.body.appendChild(script);
                        clearInterval(tid);
                    }, 1000);
                }
            }
            else {
                w.onload = function () {
                    data.reportTitle = me.report.name;
                    var scriptText = "interactiveReport.construct(" + JSON.stringify(data) + ", " + token + ", " + url + "," + computedColumnUrl + "," + deleteCustomColumnUrl + "," + validationUrl + "," + JSON.stringify(me.options.subcategories) + "); interactiveReport.init();";
                    var doc = w.document;
                    // doc.body.appendChild(div);
                    // doc.body.appendChild(script);

                    if (scripts && scripts.length > 0) {
                        debugger
                        scripts.forEach(function (oneScript) {
                            var bodyScript = w.document.createElement("script");
                            bodyScript.setAttribute("type", "text/javascript");
                            bodyScript.text = oneScript;
                            doc.body.appendChild(bodyScript);
                        });
                    }


                    var initScript = w.document.createElement("script");
                    initScript.setAttribute("type", "text/javascript");
                    initScript.text = scriptText;
                    doc.body.appendChild(initScript);


                };
            }
            w.focus();
            // return false;
        };

        me.runInteractiveReportV1 = function () {

            //(me.loadScript = function () {
            //    $("<script>").attr({ src: "http://engihub1.easiadmin.local:8700/iportal/jsapi" }).appendTo("body");
            //})();
            var filterObj = getCleanFilters();

            $http.post(interactivev1ReportURL, filterObj)
                .success(function (data, textStatus, jqXhr) {
                    me.isInitialized.initialized = true;
                    me.createInteractiveV1PopupWindow(data);
                });
            //return me.gateway.runReport("interactive", filterObj, false);

        };

        me.createInteractiveV1PopupWindow = function (data) {

            var target = "_blank";
            var w = window.open(loaderv1Url,
                target,
                "top=20,status=no,resizable=yes,scrollbars=yes,menubar=yes,toolbar=no");

            var ie = navigator.userAgent.indexOf("Trident") >= 0;

            var token = JSON.stringify(tokenSvc.getToken());
            var url = JSON.stringify(saveInteractivev1Url);

            //why it needs to be in the onload? onload function is executed once the new window content is completed.
            //why IE needs a 'new' function? IE specific. Lots of answers can be found in stackoverflow.
            //why the doc = w.document can't be outside the onload? Better not be. For some reason, IE sometimes has error creating the page.
            // that is why the elements passing to appendChild() should be all inside the new function scope.
            if (ie) {
                w.onload = new function () {
                    data.reportTitle = me.report.name;
                    var scriptText = "interactiveReport.construct(" + JSON.stringify(data) + ", " + token + ", " + url + "," + JSON.stringify(me.options.subcategories) + "); interactiveReport.init();";
                    var doc = w.document;
                    var initScript = w.document.createElement("script");
                    initScript.setAttribute("type", "text/javascript");
                    initScript.text = scriptText;
                    // It keeps checking if doc state is ready and then appendChild. 
                    // Sometimes doc.body is null for some reason, so using timeInterval to solve the problem for now.
                    var tid = setInterval(function () {
                        if (doc.readyState !== 'complete') return;
                        doc.body.appendChild(initScript);
                        clearInterval(tid);
                    }, 1000);
                }
            }
            else {
                w.onload = function () {
                    data.reportTitle = me.report.name;
                    var scriptText = "interactiveReport.construct(" + JSON.stringify(data) + ", " + token + ", " + url + "," + JSON.stringify(me.options.subcategories) + "); interactiveReport.init();";
                    var doc = w.document;
                    var initScript = w.document.createElement("script");
                    initScript.setAttribute("type", "text/javascript");
                    initScript.text = scriptText;
                    doc.body.appendChild(initScript);
                };
            }
            w.focus();
            return false;
        };

        me.runHandsFree = function () {
            uiAlertsService.addNew("info", null, "Running hands-free");
            me.isInitialized.initialized = false;
            //preCheckDefaults();

            var filterObj = getCleanFilters();
            filterObj.includeCSV = me.handsFree.includeCSV;
            filterObj.includeCCSV = me.handsFree.includeCCSV;
            filterObj.includeHTML = me.handsFree.includeHTML;
            filterObj.includeXLSX = me.handsFree.includeXLSX;
            filterObj.includeTXT = me.handsFree.includeTXT;
            filterObj.emailOnComplete = me.handsFree.emailOnComplete;
            filterObj.emailAddress = me.handsFree.emailAddress;

            var promise = me.gateway.runReport("handsfree", filterObj, false);

            promise.then(function () {
                me.isInitialized.initialized = true;
                uiAlertsService.clearAlerts();
                uiAlertsService.addNew("success", null, "The report has been submitted for Hands Free processing. Go to Reports > Batch Reporting > Batch Queue to check status.");
            });
            return promise;
        };

        me.deleteReport = function (reportId) {
            var promise = me.gateway.deleteReport(reportId);
            promise.then(function () {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Report Deleted.  Redirecting After 5 Seconds.");
                setTimeout(function () {
                    me.toReports()
                }, 5000);
            });
            promise.catch(function () {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert('Report no delete');
            });
        };

        me.keepAlive = function () {
            var currTime = new Date();
            if (getNextUpdateTime() <= currTime) {
                var promise = me.gateway.keepAlive();
                promise.then(function () {
                    uiAlertsService.clearAlerts();
                    me.lastTimeUpdate = currTime;
                });
                promise.catch(function () {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert('Timeout Session');
                });
            }
        };
        me.toReports = function () {
            var url = protocol + "://" + host + "/EM/Reports/Index";
            $window.location.href = url;
        }

        function getNextUpdateTime() {
            return new Date(me.lastTimeUpdate.getTime() + me.waitingTime)
        };

        function getCleanFilters() {
            var filterObj = newFilterObject(me.reportFilterObj);
            filterObj.isBirtReport = me.report.isBirtReport;
            filterObj.isCustomBirt = me.report.isCustomBirt;

            return filterObj;
        };

        function newFilterObject(filters) {
            var filterObj = {};
            filterObj = $.extend(true, {}, filters);
            filterObj.filters = replaceAndFilterSelected(filterObj.filters);
            return filterObj;
        };
        me.replaceAndFilterSelected = function (flt) {
            return replaceAndFilterSelected(flt);
        };
        function replaceAndFilterSelected(filters) {
            return _.each(filters,
                function (filter) {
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
            var reportDates = _.filter(me.reportFilterObj.filters, function (filter) { return filter.filterType === "DateRange" && filter.filterName === "Report Date Range:"; });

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
            var filter = _.filter(me.reportFilterObj.filters, function (item) { return item.filterType === filterType && item.filterCode === filterCode; });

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

        function cleanForUrl(inputStr) {
            return inputStr.replace(/&|\/|%/g, "").trim();
        }

        // use this to manually add additional rows to the report list page
        function initReportModel() {
            return {
                audiences: [],
                awardTypes: [],
                category: "",
                companyId: 0,
                companySpecific: false,
                description: "",
                enableCsvFlag: false,
                enableTxtFlag: false,
                frequencies: [],
                isBirtReport: false,
                isCsv: false,
                isCustomBirt: false,
                isFavorite: false,
                isPdf: false,
                isReportBatchable: false,
                isSummary: false,
                name: "",
                reportCode: "",
                reportSource: "",
                requiresExpenseCaching: false,
                requiresFairValueCaching: false,
                role: 0,
                standardReport: false,
                storedProcedureName: "",
                subCategory: "",
                tempTable: "",
                title: "",
                userId: 0
            }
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