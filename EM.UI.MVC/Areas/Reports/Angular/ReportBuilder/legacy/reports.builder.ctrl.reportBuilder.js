(function () {
    //"use strict";

    //angular.module("reports.reportbuilder").controller("reportBuilderController", ctrlFn);

    ctrlFn.$inject = ["reportBuilderSvc", "reportBuilderGatewaySvc", "$scope", "$uibModal", "uiGridConstants", "uiAlertsService", "validationService", "$timeout", "profileState", "$localStorage"];
    function ctrlFn(reportBuilderSvc, reportBuilderGatewaySvc, $scope, $uibModal, uiGridConstants, uiAlertsService, validationService, $timeout, profileState, $localStorage) {

        var me = this;
        var profileStorage = $localStorage["userProfileLocal"];
        me.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        uiAlertsService.clearAlerts();

        currentContext.set("REPORTS.REPORTBUILDER");

        me.reportService = reportBuilderSvc;
        me.gateway = reportBuilderGatewaySvc;
        me.audienceOptions = me.reportService.options.audiences;
        me.frequencyOptions = me.reportService.options.frequencies;
        me.roleId = profileState.storage.roleId;
        me.options = { sourceCategory: [], sourceSubCategory: [] };
        me.builder = { selectSource: 0, sourceCategory: 0, sourceSubCategory: 0, reportDetails: {}, columnSpecification: {} };

        me.initializer = { sourceCategory: {}, sourceSubCategory: {}, reportDetails: {}, sourceReports: {}, columnSpec: {} };
        me.initializer.sourceCategory = { isInitialized: true };
        me.initializer.sourceSubCategory = { isInitialized: true };
        me.initializer.reportDetails = { isInitialized: true };
        me.initializer.sourceReports = { isInitialized: true };
        me.initializer.columnSpec = { isInitialized: true };

        me.builder.columnSpecification = { isAdded: true };

        var pathArray = window.location.pathname.split("/");
        var reportCode = pathArray.pop();
        if (reportCode === "") {
            reportCode = pathArray.pop();
        }
        if (me.reportService.reportCode !== reportCode) {
            me.reportService.initializeData(reportCode);
        };

        me.quickLook = function () {
            var cshid = me.reportService.getCSHID(me.reportService.reportCode);
            if (me.roleId !== 23) {
                MadCap.OpenHelp(cshid, null, null, null, "../../help");
            } else {
                MadCap.OpenHelp(cshid, null, null, null, "../../help_espp");
            }
        };

        me.favoriteClick = function () {
            me.reportService.updateFavorite();
        };

        me.saveCriteria = function () {
            uiAlertsService.clearAlerts();
            if (me.reportService.criteriaName === "" || me.reportService.criteriaName === undefined) {
                uiAlertsService.addNew("validation", null, "Empty criteria name");
                return;
            }

            if (/&|\/|%/g.test(me.reportService.criteriaName)) {
                uiAlertsService.addNew("danger", " - The following characters are illegal: &, %, \/.  Please remove them from your Criteria Name and save again.");
            }

            uiAlertsService.addNew("saving", "Criteria");

            var promise = me.reportService.saveCriteria();
            promise.then(function (response) {
                if (!response.data.successful) {
                    errorAlert(response);
                    return;
                }
                uiAlertsService.addNew("saved", "Criteria");
            });
            promise.catch(function (err) {
                errorAlert(err, "Criteria");
            });
            promise.finally(function () {
                cleanupAlerts();
            });
        };

        me.saveCategorization = function () {
            uiAlertsService.clearAlerts();
            uiAlertsService.addNew("saving", "Categorization");

            var options = {
                frequencies: me.reportService.report.frequencies,
                audiences: me.reportService.report.audiences,
                types: []
            };

            var promise = me.gateway.updateOptions(me.reportService.reportCode, options);
            promise.then(function (response) {
                uiAlertsService.addNew("saved", "Categorization");
            });
            promise.catch(function (err) {
                errorAlert(err, "Criteria");
            });
            promise.finally(function () {
                cleanupAlerts();
            });
        };

        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        me.runStandard = function () {
            var isValid = validateFields();
            if (!isValid) return;

            me.reportService.isInitialized.initialized = false;
            var promise = me.reportService.runStandardReport();

            if (promise === "undefined" || me.reportService.reportFormat === "html") return;

            promise.then(function (response) {
                // detected octet-stream means I'm receiving a csv.
                if (response.headers !== undefined && response.headers["content-type"] === "application/octet-stream") {
                    var headers = response.headers;
                    var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                    var contentType = headers["content-type"];

                    me.downloadFileSvc.downloadFile(response.data, fileName, contentType);

                    me.reportService.isInitialized.initialized = true;
                    return;
                }
            });
        };
        me.log = function (obj) {
            console.log(obj);
        }
        me.getColumnSpecification = function (columnId) {

            me.initializer.columnSpec.isInitialized = false;
            const availColIndex = me.builder.reportDetails.availableColumns.findIndex(function (t) { return t.id === columnId });            

            if (me.builder.reportDetails.availableColumns[availColIndex].columnSpecification != undefined) {
                me.builder.columnSpecification = me.builder.reportDetails.availableColumns[availColIndex].columnSpecification;
                me.initializer.columnSpec.isInitialized = true;
            }
            else {
                $timeout(function () {
                    var promise = me.reportService.getColumnSpecification(columnId);
                    promise.then(function (result) {
                        if (result) {
                            me.builder.columnSpecification = result;
                            const index = me.builder.reportDetails.sortPriorityColumns.findIndex(function (t) { return parseInt(t.id) === result.id });
                            if (index > 0)
                                me.builder.columnSpecification.isAdded = true;

                            me.builder.reportDetails.availableColumns[availColIndex].columnSpecification = me.builder.columnSpecification;
                        }
                        me.initializer.columnSpec.isInitialized = true;
                    });
                });
            }
        };

        me.AddColumnToPriorityList = function (columnId) {
            var sortPriorityListIndex = -1;
            const index = me.builder.reportDetails.availableColumns.findIndex(function (t) { return parseInt(t.id) === columnId });
            var selectedCol = me.builder.reportDetails.availableColumns[index];

            if (me.builder.reportDetails.sortPriorityColumns != undefined)
                sortPriorityListIndex = me.builder.reportDetails.sortPriorityColumns.findIndex(function (t) { return parseInt(t.id) === columnId });

            if (selectedCol != undefined && sortPriorityListIndex == -1) {
                me.builder.reportDetails.sortPriorityColumns.push(selectedCol);
                me.builder.columnSpecification.isAdded = true;
            }
        }

        me.RemoveColumnsFromPriorityList = function (cols) {
            debugger
            if (cols != undefined && cols.length > 0) {
                for (var i = 0; i < cols.length; i++) {
                    const index = me.builder.reportDetails.sortPriorityColumns.findIndex(function (t) { return t.id === cols[i] });
                    if (index > -1)
                        me.builder.reportDetails.sortPriorityColumns.splice(index, 1);
                }
            }
            me.builder.reportDetails.selectedSortPriorityColumns = [];
        }

        me.updateColumnHeading = function (colSpec) {
            const sortListIndex = me.builder.reportDetails.sortPriorityColumns.findIndex(function (t) { return parseInt(t.id) === colSpec.id });
            if (sortListIndex > -1) {
                me.builder.reportDetails.sortPriorityColumns[sortListIndex].columnHeading = colSpec.columnHeading;
            }
        }


        me.saveReport = function () {
         
            uiAlertsService.clearAlerts();
            var alert = {
                type: "info",
                message: "Saving report..."
            }
            uiAlertsService.addNew(alert);
            
            var reportdetail = {
                ReportCode: me.builder.reportDetails.reportCode,
                ReportName: me.builder.reportDetails.reportName,
                ReportTitle: me.builder.reportDetails.reportTitle,
                ReportCategory: me.builder.reportDetails.reportCategory,
                ReportSubCategory: me.builder.reportDetails.reportSubCategory,
                AvailableColumns: [],
                SortPriorityColumns: me.builder.reportDetails.sortPriorityColumns
            }

            for (var i = 0; i < me.builder.reportDetails.selectedAvailableColumns.length; i++) {
                if (me.builder.reportDetails.selectedAvailableColumns[i].columnSpecification != undefined) {
                    me.builder.reportDetails.selectedAvailableColumns[i].columnSpecification.isSelected = true;
                    reportdetail.AvailableColumns.push(me.builder.reportDetails.selectedAvailableColumns[i].columnSpecification);
                }
                else {
                    me.builder.reportDetails.selectedAvailableColumns[i].isSelected = true;
                    reportdetail.AvailableColumns.push(me.builder.reportDetails.selectedAvailableColumns[i]);
                }
            }
           
            var promise = me.reportService.SaveReport(reportdetail);
            promise.then(function (response) {
                uiAlertsService.clearAlerts();
                if (response.successful) {
                    alert = {
                        type: "success",
                        message: "Report saved successfully..."
                    }
                    uiAlertsService.addNew(alert);
                }
                else {
                    _.each(response.errors, function (error) {
                        console.log(" ", error);
                    });
                    alert = {
                        type: "danger",
                        message: "Error saving report..."
                    }
                    uiAlertsService.addNew(alert);
                }
            });
        };


        me.dropDownSelectChange = function (filterName, selectedValue) {
            if (filterName === "reportSource") {
                me.initializer.sourceCategory.isInitialized = false;
                $timeout(function () {
                    var promise = me.reportService.getReportSourceCategory(selectedValue);
                    promise.then(function (result) {
                        if (result) {
                            me.options.sourceCategory = result;
                        }
                        me.initializer.sourceCategory.isInitialized = true;
                    });
                });
            }
            else if (filterName === "sourceCategory") {
                $timeout(function () {
                    me.initializer.sourceSubCategory.isInitialized = false;
                    var promise = me.reportService.getReportSourceSubCategory(me.builder.selectSource, selectedValue.id);
                    promise.then(function (result) {
                        if (result) {
                            me.options.sourceSubCategory = result;
                        }
                        me.initializer.sourceSubCategory.isInitialized = true;
                    });
                });
            }
            else if (filterName === "sourceSubCategory") {
                $timeout(function () {
                    me.initializer.sourceReports.isInitialized = false;
                    var promise = me.reportService.getSourceReports(me.builder.selectSource, me.builder.sourceCategory.id, selectedValue.id);
                    promise.then(function (result) {
                        if (result) {
                            me.options.sourceReports = result;
                        }
                        me.initializer.sourceReports.isInitialized = true;
                    });
                });
            }
            else if (filterName === "sourceReport") {
                $timeout(function () {
                    me.initializer.reportDetails.isInitialized = false;
                    var promise = me.reportService.getReportDetails(me.builder.selectSource, me.builder.sourceReport);
                    promise.then(function (result) {
                        if (result) {
                            console.log(me.builder.reportDetails);
                            me.builder.reportDetails = result;
                            me.builder.reportDetails.selectedSortPriorityColumnsers = [];
                            debugger
                            me.builder.reportDetails.selectedAvailableColumns = me.builder.reportDetails.availableColumns.map(function (col) {
                                return col.isSelected == true;
                            });
                        }
                        me.initializer.reportDetails.isInitialized = true;
                    });
                });
            }
        }



        function errorAlert(resp, itemSaved) {
            if (angular.isDefined(resp.data)) {
                resp.data.errors.forEach(function (errorMsg) {
                    uiAlertsService.addNew("error", itemSaved + " ", errorMsg);
                });
            } else {
                uiAlertsService.addNew("error", itemSaved, null);
            }
        }

        function cleanupAlerts() {
            for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                if (uiAlertsService.alerts[i].message === "Saving...") {
                    uiAlertsService.closeAlert(i);
                }
            };
        }

       


    }

})();;
