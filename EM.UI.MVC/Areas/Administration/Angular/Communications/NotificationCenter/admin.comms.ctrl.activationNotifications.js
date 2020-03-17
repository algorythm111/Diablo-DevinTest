(function () {

    "use strict";

    angular.module("admin.comms").controller("activationNotificationsController", dirFn);

    dirFn.$inject = ["notificationService", "$uibModal", "uiAlertsService", "commsMainSvc", "$scope", "$q", "$confirm", "$state"];

    function dirFn(notificationService, $uibModal, uiAlertsService, commsMainSvc, $scope, $q, $confirm, $state) {

        var vm = this;

        vm.commsMainSvc = commsMainSvc;
        vm.notificationService = notificationService;

        vm.isDataLoaded = false;
        vm.pageName = "Activation Notification";    
        vm.preventRowClick = true;

        // drop-down variables
        vm.notificationTypesMaster = [];
        vm.notificationTemplatesMaster = [];
        vm.notificationTypes = [];
        vm.notificationTemplates = [];

        // list-page variables
        vm.activationnoticerecipients = [];
        vm.spinnerStatus = { active: false };
        vm.selectedRows = [];

        //var insiderTemplate = '<div style=\"font-size: 10px;\" ng-repeat="item in row.entity.insider">{{item}}</div>';
        var insiderTemplate = '<div popover-class="insider-popover" class="top-buffer5" uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col) | removeHTMLTags }}<span ng-if="grid.getCellValue(row, col).length > 40">&hellip;</span></div>';
        vm.columnDefs = [
            { field: "equityholderid",    displayName: "EQUITYHOLDERID",    visible: false },
            { field: "equityholdercode",  displayName: "EQUITYHOLDERCODE",  visible: false },
            { field: "name",              displayName: "NAME",              visible: true  },
            { field: "dateofbirth",       displayName: "DOB",               visible: false },
            { field: "jobtitle",          displayName: "JOB TITLE",         visible: true  },
            { field: "emailaddress",      displayName: "EMAIL ADDRESS",     visible: true  },
            { field: "addressline1",      displayName: "ADDRESS LINE 1",     visible: false },
            { field: "zipcode",           displayName: "ZIP CODE",          visible: false },
            { field: "country",           displayName: "COUNTRY",           visible: false },
            { field: "insider",           displayName: "INSIDER",           visible: false, cellTemplate: insiderTemplate },
            { field: "department",        displayName: "DEPARTMENT",        visible: false },
            { field: "sharesoutstanding", displayName: "SHARESOUTSTANDING", visible: false },
            { field: "usercode1",         displayName: "USER CODE 1",       visible: false },
            { field: "usercode2",         displayName: "USER CODE 2",       visible: false },
            { field: "usercode3",         displayName: "USER CODE 3",       visible: false },
            { field: "usercode4",         displayName: "USER CODE 4",       visible: false },
            { field: "usercode5",         displayName: "USER CODE 5",       visible: false },
            { field: "usercode6",         displayName: "USER CODE 6",       visible: false },
            { field: "usercode7",         displayName: "USER CODE 7",       visible: false },
            { field: "usercode8",         displayName: "USER CODE 8",       visible: false },
            { field: "usercode9",         displayName: "USER CODE 9",       visible: false },
            { field: "usercode10",        displayName: "USER CODE 10",      visible: false },
            { field: "emailCount", displayName: "EMAIL SENT COUNT", visible: false },
            { field: "lastEmailSentDate", displayName: "LAST EMAIL SENT DATE", visible: false }
        ];

        vm.initActivationNoticeOptions = function () {

            vm.isLoading = true;
            vm.alerts = [];
            var alert = {};

            var getPromise = notificationService.getActivationNoticeOptions();
            getPromise.then(function (result) {
                vm.notificationTypesMaster = result.activationNoticeTypes;
                result.activationNoticeTypes.forEach(function (item) {
                    vm.notificationTypes.push({
                        id: item.typeid,
                        label: item.typename,
                        typecode: item.typecode
                    });
                });
                vm.notificationTemplatesMaster = result.activationNoticeTypeTemplates;
                result.activationNoticeTypeTemplates.forEach(function (item) {
                    vm.notificationTemplates.push({
                        id: item.typetemplateid,
                        label: item.templatecode,
                        typeid: item.typeid
                    });
                });
            });
            getPromise.catch(function (err) {
                vm.alerts = [];
                alert.type = "danger";
                alert.message = err;
                vm.alerts.push(alert);
            });
            getPromise.finally(function () {
                vm.isLoading = false;
            });
        };

        vm.resettingFields = function (source) {
            var currTypeId = null;
            var currTempateTypeId = null;
            var availableNoticeTypes = [];
            var availableNoticeTemplates = [];

            if (source === 'type') {
                vm.notificationTemplate = null;
            }

            if (typeof (vm.notificationType) !== 'undefined' && vm.notificationType !== null) {
                currTypeId = parseInt(vm.notificationType.id);
            }

            if (typeof (vm.notificationTemplate) !== 'undefined' && vm.notificationTemplate !== null) {
                currTempateTypeId = parseInt(vm.notificationTemplate.id);
            }

            if (currTypeId) {
                vm.notificationTemplatesMaster.forEach(function (item) {
                    if (item.typeid === currTypeId) {
                        availableNoticeTemplates.push({
                            id: item.typetemplateid,
                            label: item.templatecode,
                            typeid: item.typeid
                        });
                    }
                });

                vm.notificationTemplates = null;
               // vm.notificationTemplate = null;
                if (availableNoticeTemplates !== null && availableNoticeTemplates.length > 0) {
                    vm.notificationTemplates = availableNoticeTemplates;
                    if (vm.notificationTemplate === null) {
                        vm.notificationTemplate = availableNoticeTemplates[0];
                    }
                }
            }

            if (currTempateTypeId) {
                vm.notificationTypesMaster.forEach(function (item) {
                    if (item.typeid === currTempateTypeId) {
                        availableNoticeTypes.push({
                            id: item.typeid,
                            label: item.typename,
                            typecode: item.typecode
                        });
                    }
                });
                if (availableNoticeTypes.length > 0) {
                    vm.notificationType = availableNoticeTypes[0];
                }
            }

            if (vm.notificationType.typecode !== 'undefined' && vm.notificationType.typecode !== null && vm.notificationTemplate.id !== 'undefined' && vm.notificationTemplate.id !== null ) {
                vm.isDataLoaded = false;

                uiAlertsService.clearAlerts();
                vm.spinnerStatus.active = true;
                var alert = {
                    type: 'info',
                    message: 'Loading Activation Notice Recipients...'
                };
                uiAlertsService.addNewAlert(alert);

                var dataPromise = vm.notificationService.getActivationNoticeRecipients(vm.notificationTemplate.id);
                vm.datasourcePromise = dataPromise;
                vm.datasourcePromise.then(function (response) {
                    vm.activationnoticerecipients = response.data;
                    vm.isDataLoaded = true;
                    uiAlertsService.clearAlerts();
                    vm.spinnerStatus.active = false;
                });
            }
        };

        vm.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                
                if (item.insider) {
                    //var str = [];
                    //str = item.insider.split(",");
                    var str = item.insider.replace(/,/g, ',<br/>');
                    item.insider = str;
                }

                if (item.emailCount <= 0) {
                    item.lastEmailSentDate = null;
                }

                newData.push(item);
            });
            return origData;
        };

        vm.sendNotifications = function () {
            var equityHolderIds = [];
            var typeTemplateId  = vm.notificationTemplate.id;
            vm.selectedRows.forEach(function (item) {
                equityHolderIds.push(item.equityholderid);
            });

            uiAlertsService.clearAlerts();
            vm.spinnerStatus.active = true;
            var alert = {
                type: 'info',
                message: 'Queueing notifications for ' + vm.selectedRows.length + ' participants...'
            };
            uiAlertsService.addNewAlert(alert);

            var promise = vm.notificationService.queueNotifications(typeTemplateId, equityHolderIds);
            promise.then(function (results) {
                uiAlertsService.clearAlerts();
                alert.type = 'success';
                alert.message = 'Queued notifications successfully for ' + results.recordsChanged + ' participants.';
                uiAlertsService.addNewAlert(angular.copy(alert));


            });
            promise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                vm.spinnerStatus.active = false;
            });
        };

        vm.initActivationNoticeOptions();

        vm.actionList = [
            {
                displayName: 'Send Notification',
                action: vm.sendNotifications,
                disabled: false,
                safeForReadOnly: false
            }
        ];

        $scope.$watch(function () {
            return vm.selectedRows;
        }, function () {

            vm.actionList[0].disabled = vm.selectedRows.length === 0;
        });

    }

})();