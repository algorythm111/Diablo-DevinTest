"use strict";
(function () {
    'use strict';
    angular.module("admin.transactions").controller("adminTransactionsCapControlsMainController", ctrlFn);
    //Injection notation needed for proper minification
    ctrlFn.$inject = ["capControlSvc", "uiAlertsService"];
    function ctrlFn(capControlSvc, uiAlertsService) {
        var vm = this;
        vm.initialized = false;
        vm.capSvc = capControlSvc;
        vm.transferErrorsVisible = false;
        vm.transferSharesNotSentVisible = false;
        vm.downloadListPageVisible = false;
        vm.gridOptions = {};
        vm.gridOptions.data = [];
        var toggleVisibleGrids = function (gridName) {
            // to reset download grid must set vm.gridOptions.data = []
            if (gridName === "transferErrors") {
                vm.transferErrorsVisible = true;
                vm.transferSharesNotSentVisible = false;
                vm.gridOptions.data = [];
            }
            else if (gridName === "transferSharesNotSent") {
                vm.transferErrorsVisible = false;
                vm.transferSharesNotSentVisible = true;
                vm.gridOptions.data = [];
            }
            else if (gridName === "downloadData") {
                vm.transferErrorsVisible = false;
                vm.transferSharesNotSentVisible = false;
            }
            else if (gridName === "") {
                vm.transferErrorsVisible = false;
                vm.transferSharesNotSentVisible = false;
                vm.gridOptions.data = [];
            }
        };
        ////////////////
        //transfer data
        // column definitions to be passed into the ui-grid for errors
        var errorColumnDefs = [
            {
                field: 'errorDescr',
                displayName: 'ERROR DESCRIPTION',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false
            }
        ];
        // ui-grid options for errors from transfer
        vm.errorGridOptions = {
            columnDefs: errorColumnDefs,
            enableSelectAll: false,
            enableCellEditOnFocus: false,
            rowHeight: 40,
            onRegisterApi: function (gridApi) {
                vm.gridApi = gridApi;
            }
        };
        // column definitions to be passed into the ui-grid for shares not sent
        var sharesNotSentColumnDefs = [
            {
                field: 'categoryName',
                displayName: 'CATEGORY NAME',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false,
                headerCellClass: 'capcontrols-grid-align-number-header',
                cellClass: 'capcontrols-grid-align-number-cell-left',
                maxWidth: 250
            },
            {
                field: 'sharesImpacted',
                displayName: 'SHARES IMPACTED',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false,
                headerCellClass: 'capcontrols-grid-align-number-header',
                cellClass: 'capcontrols-grid-align-number-cell-left',
                maxWidth: 150
            },
            {
                field: 'recordKeyInfo',
                displayName: 'RECORD IDENTIFIERS',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false,
                headerCellClass: 'capcontrols-grid-align-number-header',
                cellClass: 'capcontrols-grid-align-number-cell-left',
                minWidth: 800
            },
            {
                field: 'joinId',
                displayName: 'PRIMARY KEY',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false,
                headerCellClass: 'capcontrols-grid-align-number-header',
                cellClass: 'capcontrols-grid-align-number-cell-left',
                maxWidth: 200
            },
            {
                field: 'errorDescr',
                displayName: 'ERROR DESCRIPTION',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false,
                headerCellClass: 'capcontrols-grid-align-number-header',
                cellClass: 'capcontrols-grid-align-number-cell-left'
            }
        ];
        // ui-grid options for shares not sent from transfer
        vm.sharesNotSentGridOptions = {
            columnDefs: sharesNotSentColumnDefs,
            enableSelectAll: false,
            enableCellEditOnFocus: false,
            rowHeight: 40,
            onRegisterApi: function (gridApi) {
                vm.gridApi = gridApi;
            }
        };
        // transfer data function
        vm.transferData = function () {
            uiAlertsService.clearAlerts();
            vm.initialized = false;
            var promise = vm.capSvc.transferCapData();
            promise.then(function (result) {
                if (result.hasErrors) {
                    if (result.isUserSA) {
                        vm.transferErrors = [];
                        var i;
                        for (i = 0; i < result.errors.length; i++) {
                            vm.transferErrors.push({ errorDescr: result.errors[i] });
                        }
                        ;
                        toggleVisibleGrids("transferErrors");
                        vm.errorGridOptions.data = vm.transferErrors;
                        uiAlertsService.addNewAlert({
                            type: "success",
                            message: "There was an error in transferring the data.  See below."
                        });
                    }
                    else {
                        uiAlertsService.addNewAlert({
                            type: "success",
                            message: "There was an error in transferring the data.  Please contact Client Services."
                        });
                    }
                }
                else if (result.hasSharesNotSent) {
                    toggleVisibleGrids("transferSharesNotSent");
                    vm.sharesNotSentGridOptions.data = result.sharesNotSent;
                    uiAlertsService.addNewAlert({
                        type: "success",
                        message: "Some shares did not transfer successfully. See below"
                    });
                }
                else {
                    uiAlertsService.addNewAlert({
                        type: "success",
                        message: "The data has been transferred successfully"
                    });
                }
            });
            promise.catch(function (err) {
                toggleVisibleGrids("transferErrors");
                vm.errData = [];
                vm.errData.push({ errorDescr: err.data });
                vm.errorGridOptions.data = vm.errData;
                uiAlertsService.addNewAlert({
                    type: "success",
                    message: "There was an exception transferring the data.  See below."
                });
            });
            promise.finally(function () {
                vm.initialized = true;
            });
        };
        //see if user is SA
        vm.checkUser = function () {
            var promise = vm.capSvc.isUserSA();
            promise.then(function (result) {
                //if 
                vm.isUserSA = result.successful;
                if (!vm.isUserSA) {
                    vm.actionList[2].hide = true;
                }
            });
        };
        ///////////////////////////////////
        //last transfer data for page load
        vm.lastTransferData = function () {
            var promise = vm.capSvc.lastTransferData();
            promise.then(function (result) {
                vm.lastTransferLogin = result.data.lastRunLoginId;
                vm.lastTransferDate = result.data.lastRunTime;
                vm.initialized = true;
            });
        };
        //////////////////////////////
        //run Cap Table Analytics
        vm.RunCapTableAnalytics = function () {
            toggleVisibleGrids("");
            var promise = vm.capSvc.RunCapTableAnalytics();
            promise.then(function (result) {
                vm.userPortalUrl = result.data;
                // is the right way to populate the url string?
                window.location.href = vm.userPortalUrl;
            });
        };
        ////////////////////////////////
        //reset cap controls data
        vm.resetCapControlData = function () {
            toggleVisibleGrids("");
            uiAlertsService.clearAlerts();
            uiAlertsService.addNewAlert({
                type: "info",
                message: "(This may take several minutes to complete). After Reset run Transfer again to make your data current."
            });
            var promise = vm.capSvc.resetCapControlData();
            promise.then(function (result) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNewAlert({
                    type: "success",
                    message: "The data has been reset successfully."
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "danger",
                        message: "There is an error in resetting the data. Contact Customer Service."
                    });
                });
            });
        };
        /////////////////////////////////
        //download selected dataset
        vm.pageNum = 1;
        vm.pageSize = 100;
        vm.downloadComplete = false;
        vm.downloadGridData = [];
        vm.download = function () {
            uiAlertsService.clearAlerts();
            vm.initialized = false;
            vm.gridOptions.data = [];
            if (vm.datasetSelect.id === "I" ||
                vm.datasetSelect.id === "CS" ||
                vm.datasetSelect.id === "CO" ||
                vm.datasetSelect.id === "PC" ||
                vm.datasetSelect.id === "PNC" ||
                vm.datasetSelect.id === "PO" ||
                vm.datasetSelect.id === "OPS" ||
                vm.datasetSelect.id === "OPO" ||
                vm.datasetSelect.id === "OPE" ||
                vm.datasetSelect.id === "WPS" ||
                vm.datasetSelect.id === "WPO" ||
                vm.datasetSelect.id === "WPE" ||
                vm.datasetSelect.id === "VS") {
                var promise = vm.capSvc.downloadDataSet(vm.datasetSelect.id);
                promise.then(function (result) {
                    var resultData = [];
                    if (vm.datasetSelect.id === "I") {
                        resultData = result.data.investorDataObjects;
                    }
                    if (vm.datasetSelect.id === "CS") {
                        resultData = result.data.commonSeriesData;
                    }
                    if (vm.datasetSelect.id === "CO") {
                        resultData = result.data.commonOwnershipData;
                    }
                    if (vm.datasetSelect.id === "PC") {
                        resultData = result.data.preferredConvertibleSeriesData;
                    }
                    if (vm.datasetSelect.id === "PNC") {
                        resultData = result.data.preferredNonConvertibleSeriesData;
                    }
                    if (vm.datasetSelect.id === "PO") {
                        resultData = result.data.preferredOwnershipData;
                    }
                    if (vm.datasetSelect.id === "OPS") {
                        resultData = result.data.optionPlanSeriesData;
                    }
                    if (vm.datasetSelect.id === "OPO") {
                        resultData = result.data.optionPlanOwnershipData;
                    }
                    if (vm.datasetSelect.id === "OPE") {
                        resultData = result.data.optionPlanExerciseData;
                    }
                    if (vm.datasetSelect.id === "WPS") {
                        resultData = result.data.warrantPlanSeriesData;
                    }
                    if (vm.datasetSelect.id === "WPO") {
                        resultData = result.data.warrantPlanOwnershipData;
                    }
                    if (vm.datasetSelect.id === "WPE") {
                        resultData = result.data.warrantPlanExerciseData;
                    }
                    if (vm.datasetSelect.id === "VS") {
                        resultData = result.data.vestingScheduleObjectData;
                    }
                    vm.gridOptions.data = resultData;
                    vm.selectedRecords = resultData;
                });
                promise.catch(function (err) {
                    uiAlertsService.addNewAlert({ type: "danger", message: "There was a problem downloading the data." });
                });
                promise.finally(function () {
                    vm.initialized = true;
                    toggleVisibleGrids("downloadData");
                });
            }
            else {
                uiAlertsService.addNewAlert({ type: "danger", message: "Please select a data set to download." });
            }
            ;
        };
        vm.resetRecord = function () {
            vm.datasetSelect = {};
            vm.gridOptions.data = [];
            vm.selectedRecords = [];
        };
        // set column defs from download action
        vm.generateDownloadGrid = function () {
            var columnDef = [];
            if (vm.datasetSelect.id === "I") {
                columnDef = [
                    { field: "clientCompanyId", displayName: "CLIENT COMPANY ID", visible: true, name: "clientCompanyId" },
                    { field: "equityHolderId", displayName: "EQUITY HOLDER ID", visible: true, name: "equityHolderId" },
                    { field: "legalName", displayName: "LEGAL NAME", visible: true, name: "legalName" },
                    { field: "investorId", displayName: "INVESTOR ID", visible: true, name: "investorId" },
                    { field: "investorGroup", displayName: "INVESTOR GROUP", visible: true, name: "investorGroup" },
                    { field: "employee", displayName: "EMPLOYEE", visible: true, name: "employee" },
                    { field: "terminationDate", displayName: "TERMINATION DATE", visible: true, name: "terminationDate" }
                ];
            }
            else if (vm.datasetSelect.id === "CS") {
                columnDef = [
                    {
                        field: "externalSecuritySeriesKey",
                        displayName: "EXTERNAL SECURITY SERIES KEY",
                        visible: true,
                        name: "externalSecuritySeriesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    { field: "authShares", displayName: "AUTH SHARES", visible: true, name: "authShares" }
                ];
            }
            else if (vm.datasetSelect.id === "CO") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalOwnershipKey",
                        displayName: "EXTERNAL OWNERSHIP KEY",
                        visible: true,
                        name: "externalOwnershipKey"
                    },
                    { field: "equityHolderId", displayName: "EQUITY HOLDER ID", visible: true, name: "equityHolderId" },
                    {
                        field: "securitySeriesKey",
                        displayName: "SECURITY SERIES KEY",
                        visible: true,
                        name: "securitySeriesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    { field: "issueDate", displayName: "ISSUE DATE", visible: true, name: "issueDate" },
                    { field: "numberOfShares", displayName: "NUMBER OF SHARES", visible: true, name: "numberOfShares" },
                    { field: "status", displayName: "STATUS", visible: true, name: "status" },
                    { field: "cancelDate", displayName: "CANCEL DATE", visible: true, name: "cancelDate" },
                    { field: "legalName", displayName: "LEGAL NAME", visible: true, name: "legalName" },
                    {
                        field: "certificateNumber",
                        displayName: "CERTIFICATE NUMBER",
                        visible: true,
                        name: "certificateNumber"
                    },
                    {
                        field: "previousOwnershipKey",
                        displayName: "PREVIOUS OWNERSHIP KEY",
                        visible: true,
                        name: "previousOwnershipKey"
                    },
                    {
                        field: "exerciseReleaseId",
                        displayName: "EXERCISE RELEASE ID",
                        visible: true,
                        name: "exerciseReleaseId"
                    },
                ];
            }
            else if (vm.datasetSelect.id === "PC") {
                columnDef = [
                    {
                        field: "easiSecuritySecuritiesKey",
                        displayName: "EASI SECURITY SECURITIES KEY",
                        visible: true,
                        name: "easiSecuritySecuritiesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    { field: "closedDate", displayName: "CLOSED DATE", visible: true, name: "closedDate" },
                    { field: "pricePerShare", displayName: "PRICE PER SHARE", visible: true, name: "pricePerShare" },
                    { field: "seniority", displayName: "SENIORITY", visible: true, name: "seniority" },
                    { field: "originalPrice", displayName: "ORIGINAL PRICE", visible: true, name: "originalPrice" },
                    { field: "conversionPrice", displayName: "CONVERSION PRICE", visible: true, name: "conversionPrice" },
                    { field: "conversionRatio", displayName: "CONVERSION RATIO", visible: true, name: "conversionRatio" },
                    {
                        field: "liquidationPrefMultiplier",
                        displayName: "LIQUIDATION PREF MULTIPLIER",
                        visible: true,
                        name: "liquidationPrefMultiplier"
                    },
                    {
                        field: "dividendCompounding",
                        displayName: "DIVIDEND COMPOUNDING",
                        visible: true,
                        name: "dividendCompounding"
                    },
                    { field: "dividendYield", displayName: "DIVIDEND YIELD", visible: true, name: "dividendYield" },
                    { field: "frequency", displayName: "FREQUENCY", visible: true, name: "frequency" },
                    {
                        field: "dividendsPaidConvertible",
                        displayName: "DIVIDENDS PAID CONVERTIBLE",
                        visible: true,
                        name: "dividendsPaidConvertible"
                    },
                    {
                        field: "dividendsPaidNonConvertible",
                        displayName: "DIVIDENDS PAID NON CONVERTIBLE",
                        visible: true,
                        name: "dividendsPaidNonConvertible"
                    },
                    { field: "participation", displayName: "PARTICIPATION", visible: true, name: "participation" },
                    {
                        field: "participationCapMultiple",
                        displayName: "PARTICIPATION CAP MULTIPLE",
                        visible: true,
                        name: "participationCapMultiple"
                    },
                    { field: "authShares", displayName: "AUTH SHARES", visible: true, name: "authShares" }
                ];
            }
            else if (vm.datasetSelect.id === "PNC") {
                columnDef = [
                    {
                        field: "easiSecuritySecuritiesKey",
                        displayName: "EASI SECURITY SECURITIES KEY",
                        visible: true,
                        name: "easiSecuritySecuritiesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    { field: "closedDate", displayName: "CLOSED DATE", visible: true, name: "closedDate" },
                    { field: "pricePerShare", displayName: "PRICE PER SHARE", visible: true, name: "pricePerShare" },
                    { field: "seniority", displayName: "SENIORITY", visible: true, name: "seniority" },
                    { field: "originalPrice", displayName: "ORIGINAL PRICE", visible: true, name: "originalPrice" },
                    { field: "conversionPrice", displayName: "CONVERSION PRICE", visible: true, name: "conversionPrice" },
                    { field: "conversionRatio", displayName: "CONVERSION RATIO", visible: true, name: "conversionRatio" },
                    {
                        field: "liquidationPrefMultiplier",
                        displayName: "LIQUIDATION PREF MULTIPLIER",
                        visible: true,
                        name: "liquidationPrefMultiplier"
                    },
                    {
                        field: "dividendCompounding",
                        displayName: "DIVIDEND COMPOUNDING",
                        visible: true,
                        name: "dividendCompounding"
                    },
                    { field: "dividendYield", displayName: "DIVIDEND YIELD", visible: true, name: "dividendYield" },
                    { field: "frequency", displayName: "FREQUENCY", visible: true, name: "frequency" },
                    {
                        field: "dividendsPaidConvertible",
                        displayName: "DIVIDENDS PAID CONVERTIBLE",
                        visible: true,
                        name: "dividendsPaidConvertible"
                    },
                    {
                        field: "dividendsPaidNonConvertible",
                        displayName: "DIVIDENDS PAID NON CONVERTIBLE",
                        visible: true,
                        name: "dividendsPaidNonConvertible"
                    },
                    { field: "participation", displayName: "PARTICIPATION", visible: true, name: "participation" },
                    {
                        field: "participationCapMultiple",
                        displayName: "PARTICIPATION CAP MULTIPLE",
                        visible: true,
                        name: "participationCapMultiple"
                    },
                    { field: "authShares", displayName: "AUTH SHARES", visible: true, name: "authShares" }
                ];
            }
            else if (vm.datasetSelect.id === "PO") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalOwnershipKey",
                        displayName: "EXTERNAL OWNERSHIP KEY",
                        visible: true,
                        name: "externalOwnershipKey"
                    },
                    { field: "equityHolderId", displayName: "EQUITY HOLDER ID", visible: true, name: "equityHolderId" },
                    {
                        field: "securitySeriesKey",
                        displayName: "SECURITY SERIES KEY",
                        visible: true,
                        name: "securitySeriesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    { field: "issueDate", displayName: "ISSUE DATE", visible: true, name: "issueDate" },
                    { field: "numberOfShares", displayName: "NUMBER OF SHARES", visible: true, name: "numberOfShares" },
                    { field: "status", displayName: "STATUS", visible: true, name: "status" },
                    { field: "cancelDate", displayName: "CANCEL DATE", visible: true, name: "cancelDate" },
                    { field: "legalName", displayName: "LEGAL NAME", visible: true, name: "legalName" },
                    {
                        field: "certificateNumber",
                        displayName: "CERTIFICATE NUMBER",
                        visible: true,
                        name: "certificateNumber"
                    },
                    {
                        field: "previousOwnershipKey",
                        displayName: "PREVIOUS OWNERSHIP KEY",
                        visible: true,
                        name: "previousOwnershipKey"
                    },
                    {
                        field: "exerciseReleaseId",
                        displayName: "EXERCISE RELEASE ID",
                        visible: true,
                        name: "exerciseReleaseId"
                    }
                ];
            }
            else if (vm.datasetSelect.id === "OPS") {
                columnDef = [
                    {
                        field: "externalSecuritySeriesKey",
                        displayName: "EXTERNAL SECURITY SERIES KEY",
                        visible: true,
                        name: "externalSecuritySeriesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    { field: "stockOptionPlanId", displayName: "STOCK OPTION PLAN ID", visible: true, name: "stockOptionPlanId" },
                    { field: "companyId", displayName: "COMPANY ID", visible: true, name: "companyId" },
                    {
                        field: "authorizedSharesAllPlans",
                        displayName: "AUTHORIZED SHARES ALL PLANS",
                        visible: true,
                        name: "authorizedSharesAllPlans"
                    },
                    { field: "terminationDate", displayName: "TERMINATION DATE", visible: true, name: "terminationDate" }
                ];
            }
            else if (vm.datasetSelect.id === "OPO") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalOwnershipKey",
                        displayName: "EXTERNAL OWNERSHIP KEY",
                        visible: true,
                        name: "externalOwnershipKey"
                    },
                    {
                        field: "externalSecuritySeriesKey",
                        displayName: "EXTERNAL SECURITY SERIES KEY",
                        visible: true,
                        name: "externalSecuritySeriesKey"
                    },
                    {
                        field: "externalInvestorKey",
                        displayName: "EXTERNAL INVESTOR KEY",
                        visible: true,
                        name: "externalInvestorKey"
                    },
                    { field: "grantType", displayName: "GRANT TYPE", visible: true, name: "grantType" },
                    { field: "sharesGranted", displayName: "SHARES GRANTED", visible: true, name: "sharesGranted" },
                    { field: "grantPrice", displayName: "GRANT PRICE", visible: true, name: "grantPrice" },
                    { field: "grantDate", displayName: "GRANT DATE", visible: true, name: "grantDate" },
                    {
                        field: "vestingStartDate",
                        displayName: "VESTING START DATE",
                        visible: true,
                        name: "vestingStartDate"
                    },
                    { field: "expirationDate", displayName: "EXPIRATION DATE", visible: true, name: "expirationDate" },
                    { field: "grantNumber", displayName: "GRANT NUMBER", visible: true, name: "grantNumber" },
                    {
                        field: "cancellationDate",
                        displayName: "CANCELLATION DATE",
                        visible: true,
                        name: "cancellationDate"
                    },
                    {
                        field: "nbrDaysGrantExpires",
                        displayName: "NUMBER DAYS GRANT EXPIRES",
                        visible: true,
                        name: "nbrDaysGrantExpires"
                    },
                    {
                        field: "vestingScheduleId",
                        displayName: "VESTING SCHEDULE ID",
                        visible: true,
                        name: "vestingScheduleId"
                    },
                    { field: "status", displayName: "STATUS", visible: true, name: "status" },
                    { field: "totalVested", displayName: "TOTAL VESTED", visible: true, name: "totalVested" },
                    { field: "baseSharesGranted", displayName: "BASE SHARES GRANTED", visible: true, name: "baseSharesGranted" }
                ];
            }
            else if (vm.datasetSelect.id === "OPE") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalOwnershipKey",
                        displayName: "EXTERNAL OWNERSHIP KEY",
                        visible: true,
                        name: "externalOwnershipKey"
                    },
                    {
                        field: "externalExerciseKey",
                        displayName: "EXTERNAL EXERCISE KEY",
                        visible: true,
                        name: "externalExerciseKey"
                    },
                    {
                        field: "sharesToExercise",
                        displayName: "SHARES TO EXERCISE",
                        visible: true,
                        name: "sharesToExercise"
                    },
                    { field: "exercisePrice", displayName: "EXERCISE PRICE", visible: true, name: "exercisePrice" },
                    { field: "exerciseDate", displayName: "EXERCISE DATE", visible: true, name: "exerciseDate" },
                    { field: "sharesGranted", displayName: "SHARES GRANTED", visible: true, name: "sharesGranted" },
                    { field: "shrsCan", displayName: "SHARES CANCELLED", visible: true, name: "shrsCan" }
                ];
            }
            else if (vm.datasetSelect.id === "WPS") {
                columnDef = [
                    {
                        field: "externalSecuritySeriesKey",
                        displayName: "EXTERNAL SECURITY SERIES KEY",
                        visible: true,
                        name: "externalSecuritySeriesKey"
                    },
                    { field: "seriesName", displayName: "SERIES NAME", visible: true, name: "seriesName" },
                    {
                        field: "convertsExtSecuritySeriesKey",
                        displayName: "CONVERTS EXT SECURITY SERIES KEY",
                        visible: true,
                        name: "convertsExtSecuritySeriesKey"
                    },
                    { field: "exercisePrice", displayName: "EXERCISE PRICE", visible: true, name: "exercisePrice" },
                    { field: "expiresInMonths", displayName: "EXPIRES IN MONTHS", visible: true, name: "expiresInMonths" }
                ];
            }
            else if (vm.datasetSelect.id === "WPO") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalOwnershipKey",
                        displayName: "EXTERNAL OWNERSHIP KEY",
                        visible: true,
                        name: "externalOwnershipKey"
                    },
                    {
                        field: "externalInvestorKey",
                        displayName: "EXTERNAL INVESTOR KEY",
                        visible: true,
                        name: "externalInvestorKey"
                    },
                    {
                        field: "externalSecuritySeriesKey",
                        displayName: "EXTERNAL SECURITY SERIES KEY",
                        visible: true,
                        name: "externalSecuritySeriesKey"
                    },
                    { field: "sharesIssued", displayName: "SHARES ISSUED", visible: true, name: "sharesIssued" },
                    { field: "issuedDate", displayName: "ISSUED DATE", visible: true, name: "issuedDate" },
                    { field: "ownershipId", displayName: "OWNERSHIP ID", visible: true, name: "ownershipId" },
                    { field: "grantPrice", displayName: "GRANT PRICE", visible: true, name: "grantPrice" },
                    { field: "expirationDate", displayName: "EXPIRATION DATE", visible: true, name: "expirationDate" },
                    { field: "cancelDate", displayName: "CANCEL DATE", visible: true, name: "cancelDate" },
                    {
                        field: "vestingStartDate",
                        displayName: "VESTING START DATE",
                        visible: true,
                        name: "vestingStartDate"
                    },
                    {
                        field: "expireDaysAfterTermination",
                        displayName: "EXPIRE DAYS AFTER TERMINATION",
                        visible: true,
                        name: "expireDaysAfterTermination"
                    },
                    { field: "status", displayName: "STATUS", visible: true, name: "status" }
                ];
            }
            else if (vm.datasetSelect.id === "WPE") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalOwnershipKey",
                        displayName: "EXTERNAL OWNERSHIP KEY",
                        visible: true,
                        name: "externalOwnershipKey"
                    },
                    {
                        field: "externalExerciseKey",
                        displayName: "EXTERNAL EXERCISE KEY",
                        visible: true,
                        name: "externalExerciseKey"
                    },
                    {
                        field: "sharesToExercise",
                        displayName: "SHARES TO EXERCISE",
                        visible: true,
                        name: "sharesToExercise"
                    },
                    { field: "exercisePrice", displayName: "EXERCISE PRICE", visible: true, name: "exercisePrice" },
                    { field: "exerciseDate", displayName: "EXERCISE DATE", visible: true, name: "exerciseDate" }
                ];
            }
            else if (vm.datasetSelect.id === "VS") {
                columnDef = [
                    { field: "investorName", displayName: "INVESTOR NAME", visible: true, name: "investorName" },
                    {
                        field: "externalVestingScheduleKey",
                        displayName: "EXTERNAL VESTING SCHEDULE KEY",
                        visible: true,
                        name: "externalVestingScheduleKey"
                    },
                    { field: "scheduleName", displayName: "SCHEDULE NAME", visible: true, name: "scheduleName" },
                    { field: "vestAsOfDate", displayName: "VEST AS OF DATE", visible: true, name: "vestAsOfDate" },
                    {
                        field: "numberOfSharesVested",
                        displayName: "NUMBER OF SHARES VESTED",
                        visible: true,
                        name: "numberOfSharesVested"
                    }
                ];
            }
            vm.gridOptions.columnDefs = columnDef;
        };
        /////////////////////////////////
        //load datasets for drop down list
        vm.datasetList = [
            { id: "I", label: "Investors" },
            { id: "CS", label: "Common Series" },
            { id: "CO", label: "Common Ownership" },
            { id: "PC", label: "Preferred Convertible" },
            { id: "PNC", label: "Preferred Non-Convertible" },
            { id: "PO", label: "Preferred Ownership" },
            { id: "OPS", label: "Option Plan Series" },
            { id: "OPO", label: "Option Plan Ownership" },
            { id: "OPE", label: "Option Plan Exercises" },
            { id: "WPS", label: "Warrant Plan Series" },
            { id: "WPO", label: "Warrant Plan Ownership" },
            { id: "WPE", label: "Warrant Plan Exercises" },
            { id: "VS", label: "Vesting Schedules" }
        ];
        /////////////////////////////
        //set up action lists
        vm.actionList = [
            {
                displayName: "Transfer Data",
                action: vm.transferData,
                safeForReadOnly: false
            },
            {
                displayName: "Launch Cap Table Analytics",
                action: vm.RunCapTableAnalytics,
                safeForReadOnly: false
            },
            {
                displayName: "Reset data",
                action: vm.resetCapControlData,
                safeForReadOnly: false
            }
        ];
        ///////////////////////
        //set up download action lists
        vm.downloadActionList = [];
        vm.lastTransferData();
        vm.checkUser();
    }
})();
//# sourceMappingURL=admin.transactions.capcontrols.ctrl.js.map