(function() {
    'use strict';
    angular.module("admin.status").controller("esppExportFilterController", ctrl);


    ctrl.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "$location", "profileState", "uiAlertsService", "$window", "$state"];
    function ctrl($scope, statusGateway, $uibModal, $q, $location, profileState, uiAlertsService, $window, $state) {
    
        var me = this;
        me.gateway = statusGateway;
        me.profileState = profileState;
        me.connectorCompanyId = 0;
        me.esppProfile = {};
        me.defaultConfig = {};

        // initialize our profile
        var profilePromise = me.profileState.reload();
        profilePromise.then(function () {
            var loadBrokerProfilePromise = me.gateway.getBrokerProfile();
            loadBrokerProfilePromise.then(function (result) {
                me.esppProfile = result;
                me.connectorInterfaceType = result.connectorInterfaceType;
                me.connectorCompanyId = result.connectorCompanyId;
            });
        });
        
        me.pageName = "ESPP Integration > Export Filters";
        me.spinner = {
            active: true
        };

        // data for the list page
        me.dataPager = function () {
            var deferredValue = $q.defer();
            var connectorId = me.esppProfile.connectorId;
            var promises = {};

            promises.filterPromise = me.gateway.getEsppFilters(me.connectorCompanyId);

            $q.all(promises).then(function (results) {

                // build the UI for existing filters
                var combined = { data: [], totalResults: results.filterPromise.data.filters.length };
                results.filterPromise.data.filters.forEach(function (item) {
                    item.siteDisplay = item.siteID != null ? me.buildSiteDisplay(item.siteID) : "";
                    item.filterDisplay = item.filter != null ? me.buildFilterDisplay(item.filter) : "";
                    item.scheduleDisplay = item.scheduleType != null ? me.buildScheduleDisplay(item.scheduleType, item.scheduleDay) : "";
                    item.headerFooterDisplay = item.headerFooter ? me.buildHeaderFooterDisplay(item.headerFooter === "Y") : "";
                    combined.data.push(item);
                });
                
                // sets the default filter configuration
                if (results.filterPromise.data.defaultFilter != null) {
                    me.defaultConfig = results.filterPromise.data.defaultFilter;
                }

                // sets the user restrictions 
                if (results.filterPromise.data.defaultConfiguration != null) {
                    me.defaultConfiguration = results.filterPromise.data.defaultConfiguration;
                }

                deferredValue.resolve(combined);
            });

            return deferredValue.promise;
        }

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'fileID', minWidth: 250, displayName: 'FILE IDENTIFIER', visible: true, enableColumnMenu: false },
            { field: 'type', width: 75, displayName: 'TYPE', visible: true, enableColumnMenu: false },
            { field: 'filterDisplay', width: 75, displayName: 'FILTER', visible: true, enableColumnMenu: false },
            { field: 'siteDisplay', width: 150, displayName: 'SITE ID', visible: true, enableColumnMenu: false },
            { field: 'scheduleDisplay', width: 200, displayName: 'SCHEDULE', visible: true, enableColumnMenu: false },
            { field: 'fileName', minWidth: 400, displayName: 'FILE NAME', visible: true, enableColumnMenu: false },
            { field: 'format', width: 75, displayName: 'FORMAT', visible: true, enableColumnMenu: false },
            { field: 'headerFooterDisplay', width: 150, displayName: 'HEADER/FOOTER?', visible: true, enableColumnMenu: false },
            { field: 'holidayProcessing', width: 200, displayName: 'HOLIDAY PROCESSING', visible: true, enableColumnMenu: false }
        ];

        me.onFileConfigListClick = function (row) {
            me.updateFileConfig("Edit", row);
        };

        me.refresh = function () {
            $state.reload();
        }

        // builds the string shown on the grid for siteID
        me.buildSiteDisplay = function (siteId) {
            var siteDisplay = "";
            siteId.forEach(function (id) {
                if (siteDisplay.length > 0) {
                    siteDisplay = siteDisplay.concat("-");
                }
                siteDisplay = siteDisplay.concat(id);
            });

            return siteDisplay;
        }

        // builds the string shown on the grid for filter
        me.buildFilterDisplay = function (filter) {
            var filterDisplay = "";
            if (typeof filter === 'string') {
                filter = Array(filter);
            }
            filter.forEach(function (id) {
                if (filterDisplay.length > 0) {
                    filterDisplay = filterDisplay.concat("-");
                }
                filterDisplay = filterDisplay.concat(id);
            });
            return filterDisplay;
        }

        // builds the string to show on grid for schedule
        me.buildScheduleDisplay = function(scheduleType, scheduleDay) {
            if (scheduleDay && scheduleDay.length > 0) {
                if (scheduleType && "Weekly" === scheduleType) {
                    return scheduleType + ", on " + scheduleDay + "s";
                } else if (scheduleType && "Monthly" === scheduleType) {
                    var s = ["th", "st", "nd", "rd"],
                        v = scheduleDay % 100;
                    var suffix = (s[(v - 20) % 10] || s[v] || s[0]);
                    return scheduleType + ", on the " + scheduleDay + suffix;
                } else {
                    return scheduleType;
                }
            } else {
                return scheduleType;
            }
        }

        // builds the string to show on grid for header/footer
        me.buildHeaderFooterDisplay = function (headerFooter) {
            return headerFooter ? "Yes" : "No";
        }

        me.addFileConfig = function() {
            me.updateFileConfig("New", me.defaultConfig);
        }

        me.updateFileConfig = function (type, item) {
            uiAlertsService.clearAlerts();

            // template locator
            var protocol = $location.protocol();
            var host = $location.host();
            var configureTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.newesppexportfilter.html";

            var modalInstance = $uibModal.open({
                templateUrl: configureTemplate,
                controller: 'newEsppExportFilterController',
                controllerAs: 'ctrl',
                size: 'medium',
                scope: $scope,
                resolve: {
                    connectorCompanyId: me.connectorCompanyId,
                    filterConfig: angular.copy(item),
                    modalPageName: function () { return type === "New" ? "Add New File Configuration" : "Edit File Configuration" },
                    defaultConfiguration: me.defaultConfiguration
                }
            });

            modalInstance.result.then(function (result) {
                uiAlertsService.clearAlerts();
                me.spinner.active = true;
                alert.type = "info";
                alert.message = type === "New" ? "Adding Configuration..." : "Updating Configuration...";
                uiAlertsService.addNewAlert(alert);

                var savePromise = me.gateway.updateEsppFilter(me.connectorCompanyId, result);
                savePromise.then(function () {
                        uiAlertsService.clearAlerts();
                        alert.type = "success";
                        alert.message = type === "New" ? "Configuration Added Successfully" : "Update Successful";
                        uiAlertsService.addNewAlert(alert);
                        me.refresh();
                    })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        me.spinner.active = false;
                    });
                return;
            });
            
        };

        me.deleteFileConfig = function () {
            uiAlertsService.clearAlerts();
            var deleteItems = [];
            me.selectedFileConfigs.forEach(function (item) {
                deleteItems.push(item.connectorCompanyFileId);
            });
            if (deleteItems.length === 0) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("No File Configurations Selected.");
                return;
            }

            alert.type = "info";
            alert.message = "Deleting Selected...";
            uiAlertsService.addNewAlert(alert);
            me.spinner.active = true;

            var delPromise = me.gateway.deleteEsppFilter(me.connectorCompanyId, deleteItems);
            delPromise.then(function () {
                    uiAlertsService.clearAlerts();
                    alert.type = "success";
                    alert.message = "Delete Successful";
                    uiAlertsService.addNewAlert(alert);
                    me.spinner.active = false;
                    me.refresh();
                })
                .catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    me.spinner.active = false;
                });
        };

        me.actionList = [
            {
                displayName: 'Add New File Configuration',
                action: me.addFileConfig,
                safeForReadOnly: false
            },
            {
                displayName: 'Delete Selected',
                action: me.deleteFileConfig,
                safeForReadOnly: false
            }
        ];

    }
})();