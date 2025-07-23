(function () {
    'use strict';

    angular.module("admin.status").controller("statusBrokerInterfaceController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "$location", "profileState", "uiAlertsService", "$window", "$localStorage"];
    function headerControlFunction($scope, statusGateway, $uibModal, $q, $location, profileState, uiAlertsService: uic.UiAlertsService, $window, $localStorage) {
        var me = this;
        me.gateway = statusGateway;
        me.profileState = profileState;
        me.brokerProfile = {};
        me.brokerProfileLoading = true;
        me.hideESPP = true;
        me.hasAutomaticApproval = false;
        me.hideApproval = true;
        me.approveText = 'ONE TIME APPROVAL';
        me.todayPendingCount = 0;
        me.todayActiveCount = 0;
        me.todayApprovalCount = 0;
        me.oneTimeApproval = false;
        me.isApproved = false;
        me.connectorCompanyId = 0;
        me.connectorInterfaceType = "BDBI";
        me.hideEnableDisableExportsModal = true;

        // Start BAML & Schwab fields
        me.connectorCompanyName = "";
        me.connectorClientCompanyId = "";
        me.udbiDescription = "";
        me.releaseStartDate = "";
        me.releaseEndDate = "";
        me.fileDestination = "";
        me.approvalDateTime = "";
        me.approvedBy = "";
        me.approvedFlag = false;
        me.lastRunDate = "";
        // End BAML & Schwab fields

        me.spinner = {
            active: true
        };
        var alert = {};
        uiAlertsService.clearAlerts();

        // initialize our profile
        var profilePromise = me.profileState.reload();
        profilePromise.then(function () {
            var loadBrokerProfilePromise = me.gateway.getBrokerProfile();
            loadBrokerProfilePromise.then(function (result: ConnectorCompanyBrokerProfile) {
                me.brokerProfile = result;
                me.connectorInterfaceType = result.connectorInterfaceType;
                me.connectorCompanyId = result.connectorCompanyId;
                me.connectorClientCompanyId = result.connectorClientCompanyId;

                if (result.connectorCompanyName === "UBS") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.UBS");
                }
                if (result.connectorCompanyName === "BAML") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.BAML");
                }
                if (result.connectorCompanyName === "Schwab") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.SCHWAB");
                }
                if (result.connectorCompanyName === "Fidelity Investments Corporate Account") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.FIDELITY");
                }
                if (result.connectorCompanyName === "TD Ameritrade") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.TDA");
                }
                if (result.connectorCompanyName === "Morgan Stanley") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.MS");
                }

                if (me.brokerProfile.importScheduleStart) {
                    me.brokerProfile.importScheduleStart = new Date(me.brokerProfile.importScheduleStart);
                }
                if (me.brokerProfile.importScheduleEnd) {
                    me.brokerProfile.importScheduleEnd = new Date(me.brokerProfile.importScheduleEnd);
                }
                if (me.brokerProfile.exportScheduleStart) {
                    me.brokerProfile.exportScheduleStart = new Date(me.brokerProfile.exportScheduleStart);
                }
                if (me.brokerProfile.exportScheduleEnd) {
                    me.brokerProfile.exportScheduleEnd = new Date(me.brokerProfile.exportScheduleEnd);
                }

                me.brokerProfile.connectorDataFilters.forEach(function (item) {
                    if (item.startDate) {
                        item.startDate = new Date(item.startDate);
                    }
                    if (item.endDate) {
                        item.endDate = new Date(item.endDate);
                    }
                });

                if (me.connectorInterfaceType == "UDBI") {
                    // BAML & Schwab fields
                    me.connectorCompanyName = me.brokerProfile.connectorCompanyName;
                    me.udbiDescription = me.brokerProfile.udbiDescription;
                    me.releaseStartDate = me.brokerProfile.releaseStartDate;
                    me.releaseEndDate = me.brokerProfile.releaseEndDate;
                    me.fileDestination = me.brokerProfile.fileDestination;
                    me.approvalDateTime = me.brokerProfile.approvalDateTime;
                    me.approvedBy = me.brokerProfile.approvedBy;
                    me.approvedFlag = me.brokerProfile.approvedFlag == "Y";
                    me.lastRunDate = me.brokerProfile.lastRunDate;
                }

                me.hideESPP = me.brokerProfile.enableESPP == false;
                me.hideEnableDisableExportsModal = me.brokerProfile.showEnableDisableExportsModal === false;
                me.hasAutomaticApproval = me.brokerProfile.automaticApproval === true;
                me.brokerProfileLoading = false;
                me.oneTimeApproval = me.brokerProfile.oneTimeApproval;
                me.updateApprovalFlags();

            });
        });

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Broker Interface";

        me.enableReloadButton = true;

        me.updateApprovalFlags = function () {
            if (me.hasAutomaticApproval) {
                me.hideApproval = true;
                me.isApproved = true;
                return;
            }
            else {
                me.hideApproval = false;
            }

            if (me.todayPendingCount === 0 && me.todayActiveCount === 0) {
                me.hideApproval = false;
            }

            if (me.todayPendingCount === 0 && me.todayActiveCount > 0) {
                me.hideApproval = true;
            }

            if (me.todayPendingCount > 0 && me.todayActiveCount === 0) {
                me.hideApproval = false;
            }

            if (!me.oneTimeApproval) {
                me.approveText = 'ONE TIME APPROVAL';
                me.isApproved = false;
            } else {
                me.approveText = 'UNAPPROVE';
                me.isApproved = true;
            }
        }

        me.dataPager = function (pageSize, pageNum, theDate) {
            var deferredValue = $q.defer();
            var promises = {} as any;
            promises.transfers = me.gateway.getTransfers(me.connectorCompanyId, pageSize, pageNum);

            $q.all(promises).then(function (results) {
                var combined = { data: [], totalResults: results.transfers.totalResults };

                results.transfers.data.forEach(function (item) {
                    if (item.scheduleTime) {
                        item.scheduleTime = new Date(item.scheduleTime);
                    }
                    if (item.lastAttemptedTime) {
                        item.lastAttemptedTime = new Date(item.lastAttemptedTime);
                    }

                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var compareDate = new Date(item.scheduleTime);
                    compareDate.setHours(0, 0, 0, 0);
                    var day1 = today.getDate();
                    var mon1 = today.getMonth();
                    var year1 = today.getFullYear();
                    var day2 = compareDate.getDate();
                    var mon2 = compareDate.getMonth();
                    var year2 = compareDate.getFullYear();

                    if (item.status === 'Pending') {
                        if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                            me.todayPendingCount = me.todayPendingCount + 1;
                        }
                    }
                    if (item.status === 'Active' || item.status === 'Retrying') {
                        if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                            me.todayActiveCount = me.todayActiveCount + 1;
                        }
                    }
                    if (item.isApproved) {
                        if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                            me.todayApprovalCount = me.todayApprovalCount + 1;
                        }
                    }

                    combined.data.push(item);
                });
                me.updateApprovalFlags();
                deferredValue.resolve(combined);
            });
            return deferredValue.promise;
        }

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'scheduleTime', width: 200, displayName: 'SCHEDULED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'fileTypeDiplayName', width: 300, displayName: 'FILE TYPE', visible: true, filter: { type: 'select' } },
            { field: 'transferType', width: 150, displayName: 'TRANSFER TYPE', visible: true, filter: { type: 'select' } },
            { field: 'status', width: 150, displayName: 'STATUS', visible: true, filter: { type: 'select' } },
            { field: 'retries', width: 100, displayName: 'RETRIES', visible: true, type: 'number' },
            { field: 'lastAttemptedTime', width: 200, displayName: 'LAST ATTEMPTED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'message', displayName: 'MESSAGE', visible: true, minWidth: 500, cellTemplate: '<div class="ui-grid-cell-contents" title="{{row.entity.message}}"><a href="" ng-if="row.entity.hasErrors">{{row.entity.message}} &nbsp;&nbsp; <b class="color-red">See Validation Log</b></a><span ng-if="!row.entity.hasErrors">{{row.entity.message}}</span></div>' }
        ];

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.brokererrordetail.html";
        var nextGenImpDetailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.nextgenimpbrokererrordetail.html";
        var nextGenExpDetailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.nextgenexpbrokererrordetail.html";
        var exportTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.brokerexport.html";
        var importTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.brokerimport.html";
        var configureTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.configureinterface.html";
        var esppFilesTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.deliveresppfiles.html";
        var udbiApprovalTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.updateapproval.html";
        var enableDisableTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.enabledisablefiletransfer.html";
        var enableDisableFileTransferMode = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.enabledisablefiletransferMode.html";

        // the grid will use this function to fire on-click
        me.onclickfunc = function (row) {
            if (!row.hasErrors) {
                return;
            }
            var fileTypes = ['Broker Transaction', 'Participant Information Data - OS', 'Grant Acceptance Info', 'Disposition'];
            if (me.brokerProfile.connectorClientCompanyId === 'NEXTGEN111111') {
                if (fileTypes.includes(row.fileType)) {
                    var modalInstance = $uibModal.open({
                        templateUrl: nextGenImpDetailTemplate,
                        controller: 'StatusNextGenImpBrokerErrModalController',
                        controllerAs: 'ctrl',
                        size: 'bulk-edit',
                        scope: $scope,
                        // feed these into the controller
                        resolve: {
                            brokerlog: row
                        }
                    });
                    modalInstance.result.then(function (result) {
                        return;
                    });
                }
                else {
                    var modalInstance = $uibModal.open({
                        templateUrl: nextGenExpDetailTemplate,
                        controller: 'StatusNextGenExpBrokerErrModalController',
                        controllerAs: 'ctrl',
                        size: 'bulk-edit',
                        scope: $scope,
                        // feed these into the controller
                        resolve: {
                            brokerlog: row
                        }
                    });
                    modalInstance.result.then(function (result) {
                        return;
                    });
                }
            }
            else {
                var modalInstance = $uibModal.open({
                    templateUrl: detailTemplate,
                    controller: 'statusBrokerErrModalController',
                    controllerAs: 'ctrl',
                    size: 'bulk-edit',
                    scope: $scope,
                    // feed these into the controller
                    resolve: {
                        brokerlog: row
                    }
                });
                modalInstance.result.then(function (result) {
                    return;
                });
            }
        }

        me.exportNow = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: exportTemplate,
                controller: 'statusBrokerExportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return me.brokerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                uiAlertsService.addInfo("Submitting Export...");

                // Create the request object to send to the backend
                var exportRequest = {
                    connectorId: result.connectorId,
                    brokerId: result.brokerId,
                    exportType: result.exportType,
                    asOfDate: result.asOfDate,
                    startDate: result.startDate,
                    endDate: result.endDate,
                    includePrevious: result.includePrevious,
                    isDelta: result.isDelta,
                    includeFilters: result.includeFilters,
                    manualExportFileIds: result.manualExportFileIds // Include selected file IDs
                };

                // Use the new gateway method that sends the request object
                var exportPromise = me.gateway.brokerExportWithRequest(result.connectorId, exportRequest);
                exportPromise.then(function () {
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        }

        me.importNow = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: importTemplate,
                controller: 'statusBrokerImportModalController',
                controllerAs: 'ctrl',
                size: 'lg', // Changed from 'sm' to 'lg' to accommodate the multiselect
                scope: $scope,
                // feed these into the controller
                resolve: {
                    userProfile: function () {
                        return me.profileState;
                    },
                    brokerProfile: function () {
                        return me.brokerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                uiAlertsService.addInfo("Submitting Import File...");

                var importPromise = me.gateway.brokerImport(result.connectorId, result.brokerId, result.fileType.id, result.file);
                importPromise.then(function () {
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        }

        me.configureInterface = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: configureTemplate,
                controller: 'statusBrokerIntConfigModalController',
                controllerAs: 'ctrl',
                size: 'lg',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    brokerProfile: function () {
                        return me.brokerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                me.brokerProfileLoading = true;
                uiAlertsService.addInfo("Updating Configuration...");
                var tempAutoApprove = result.profile.automaticApproval;
                var importPromise = me.gateway.updateBrokerProfile(result.profile);
                importPromise.then(function () {
                    uiAlertsService.success("Update Successful");

                    if (!tempAutoApprove) {
                        me.oneTimeApproval = false;
                        me.updateApprovalFlags();
                    }
                }).catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                }).finally(function () {
                    me.brokerProfileLoading = false;
                });

                return;
            });
        }

        me.deliverESPPFiles = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: esppFilesTemplate,
                controller: 'statusBrokerEsppFilesModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return me.brokerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                uiAlertsService.addInfo("Submitting ESPP Export...");

                var exportPromise = me.gateway.esppExport(result);
                exportPromise.then(function () {
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        }

        me.cancelPending = function () {
            uiAlertsService.info("Cancelling Today's Pending Operations...");
            var cancelPromise = me.gateway.cancelPending();
            cancelPromise.then(function () {
                $window.location.reload();
            }).catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        me.setapproval = function () {
            uiAlertsService.info("Changing Approval Status...");
            var approve = !me.isApproved;
            var approvePromise = me.gateway.setApproval(me.profileState.brokerId, approve);
            approvePromise.then(function () {
                $window.location.reload();
            }).catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        };

        me.enableDisableFileTransfer = function () {

            if (me.brokerProfile.connectorClientCompanyId === 'NEXTGEN111111') {
                me.enableDisableFileTransfetModeModal();
                return;
            }

            me.enableDisableFileTransferModal();
        };

        me.enableDisableFileTransfetModeModal = () => {
            uiAlertsService.clearAlerts();

            var modalInstance = $uibModal.open({
                templateUrl: enableDisableFileTransferMode,
                controller: 'statusEnableDisableFileTransferModeModalController',
                controllerAs: 'ctrl',
                size: 'multiselect',
                scope: $scope,
                resolve: {
                    profile: () => me.brokerProfile
                }
            });

            modalInstance.result.then(function (result) {
                uiAlertsService.info("Updating company file status...");

                var connectorId = result.connectorId;

                if (me.brokerProfile.connectorClientCompanyId === 'NEXTGEN111111') {
                    const data: Record<string, any> = {};
                    if (result.scheduledExportSelectedFileIds != null) {
                        data.scheduledExportFileIds = result.scheduledExportSelectedFileIds;
                    }

                    if (result.manualExportSelectedFileIds != null) {
                        data.manualExportFileIds = result.manualExportSelectedFileIds;
                    }

                    if (result.importSelectedFileIds != null) {
                        data.importFileIds = result.importSelectedFileIds;
                    }

                    // Add hold export options to the data payload
                    data.holdIndefinitely = result.holdIndefinitely;
                    data.holdUntilTime = result.holdUntilTime;

                    var enableDisableFilePromise = me.gateway.enableDisableFilesTransferMode(connectorId, data);
                }
                enableDisableFilePromise.then(function () {
                    uiAlertsService.success("Update Successful");
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        };

        me.enableDisableFileTransferModal = () => {
            uiAlertsService.clearAlerts();
            const transferTypeCode = 'P';
            var modalInstance = $uibModal.open({
                templateUrl: enableDisableTemplate,
                controller: 'statusEnableDisableFileModalController',
                controllerAs: 'ctrl',
                size: 'multiselect',
                scope: $scope,
                resolve: {
                    profile: () => me.brokerProfile,
                    transferTypeCode: () => transferTypeCode
                }
            });

            modalInstance.result.then(function (result) {
                uiAlertsService.info("Updating company file status...");
                var connectorId = result.connectorId;
                var enabledFiles = {
                    fileIds: result.selectedFileIds,
                    transferTypeCode: transferTypeCode
                }
                var enableDisableFilePromise = me.gateway.enableDisableFiles(connectorId, enabledFiles);

                enableDisableFilePromise.then(function () {
                    uiAlertsService.success("Update Successful");
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        };

        me.actionList = [
            {
                displayName: 'Export Now',
                action: me.exportNow,
                disabled: function () { return me.brokerProfileLoading; }
            },
            {
                displayName: 'Import Now',
                action: me.importNow,
                disabled: function () { return me.brokerProfileLoading; }
            },
            {
                displayName: 'Export ESPP Files',
                action: me.deliverESPPFiles,
                hide: me.hideESPP,
                safeForReadOnly: false
            },
            {
                displayName: 'Configure Interface',
                action: me.configureInterface,
                safeForReadOnly: false,
                disabled: function () { return me.brokerProfileLoading; }
            },
            {
                displayName: me.approveText,
                action: me.setapproval,
                hide: me.hideApproval,
                safeForReadOnly: false
            },
            {
                displayName: 'Enable/Disable File Transfer',
                action: me.enableDisableFileTransfer,
                hide: me.hideEnableDisableExportsModal
            }
        ];

        me.UpdateApproval = function () {
            uiAlertsService.clearAlerts();
            if (me.approvedFlag == false) {
                me.brokerProfile.approvedFlag = "N";
                me.brokerProfile.releaseStartDate = me.releaseStartDate = "";
                me.brokerProfile.releaseEndDate = me.releaseEndDate = "";

                uiAlertsService.addInfo("Updating Approval...");

                var updateApprovalPromise = me.gateway.updateBrokerProfile(me.brokerProfile);
                updateApprovalPromise.then(function () {
                    uiAlertsService.success("Update Successful");
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;

            } else {

                var modalInstance = $uibModal.open({
                    templateUrl: udbiApprovalTemplate,
                    controller: 'statusUpdateApprovalModalController',
                    controllerAs: 'ctrl',
                    size: 'sm',
                    scope: $scope,
                    // feed these into the controller
                    resolve: {
                        profile: function () {
                            me.brokerProfile.fileDestination = me.fileDestination;
                            return me.brokerProfile;
                        }
                    }
                });
                modalInstance.result.then(function (result) {
                    uiAlertsService.addInfo("Updating Approval...");

                    var updateApprovalPromise = me.gateway.updateBrokerProfile(result.profile);
                    updateApprovalPromise.then(function () {
                        uiAlertsService.success("Update Successful");
                        $window.location.reload();
                    })
                        .catch(function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                        });
                    return;
                });
            }
        }

        me.udbiActionList = [
            {
                displayName: "Update Approval",
                action: me.UpdateApproval,
                safeForReadOnly: false
            }
        ];

        $scope.$watch(function () {
            return me.brokerProfileLoading;
        },
            function () {
                me.actionList[0].hide = $localStorage.userProfileLocal.securityLevel < 2;
                me.actionList[1].hide = $localStorage.userProfileLocal.securityLevel < 2;

                me.actionList[0].disabled = me.brokerProfileLoading || (me.brokerProfile.exportCount <= 0) || (me.brokerProfile.queueCount > 0);
                me.actionList[1].disabled = me.brokerProfileLoading || (me.brokerProfile.importCount <= 0) || (me.brokerProfile.queueCount > 0);
                me.actionList[2].disabled = (me.brokerProfile.queueCount > 0);
            });

        $scope.$watch(function () {
            return me.hideESPP;
        },
            function () {
                me.actionList[2].hide = me.hideESPP || $localStorage.userProfileLocal.securityLevel < 2;
            });

        $scope.$watch(function () {
            return me.hideEnableDisableExportsModal;
        },
            function () {
                me.actionList[5].hide = me.hideEnableDisableExportsModal;
            });

        $scope.$watch(function () {
            return me.approveText;
        },
            function () {
                me.actionList[4].displayName = me.approveText;
            });

        $scope.$watch(function () {
            return me.hideApproval;
        },
            function () {
                me.actionList[4].hide = me.hideApproval || $localStorage.userProfileLocal.securityLevel < 2;
            });

        $scope.$watch(function () {
            return me.brokerProfile.automaticApproval;
        },
            function () {
                me.hideApproval = me.brokerProfile.automaticApproval;
            });

    }

})();
