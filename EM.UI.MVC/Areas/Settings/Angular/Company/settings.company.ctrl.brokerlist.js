(function() {
    'use strict';

    angular.module('settings.company').controller('settingsCompanyBrokerListController', controllerFn);

    controllerFn.$inject = ["companySvc", "$scope", "validationService", "$localStorage", "uiAlertsService", "roleEnum"];
    function controllerFn(companySvc, $scope, validationService, $localStorage, uiAlertsService, roleEnum) {
        var me = this;

        me.showBrokerTable = false;
        me.selectedBroker = "";
        me.newBroker = {};

        me.valSvc = validationService;
        me.companySvc = companySvc;
        me.companySvc.validationContext.activeForm = "Broker";

        me.brokerListSection = {};
        me.brokerListSection.open = true;
        //me.fixSettingsSection = {};
        //me.fixSettingsSection.open = true;
        me.fixExerciseSettingsSection = {};
        me.fixExerciseSettingsSection.open = true;
        me.companyTransactionDetailsSection = {};
        me.companyTransactionDetailsSection.open = true;
        me.companyCommissionSchedulesSection = {};
        me.companyCommissionSchedulesSection.open = true;
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText == "Collapse All") {
                me.brokerListSection.open = false;
                //me.fixSettingsSection.open = false;
                me.fixExerciseSettingsSection.open = false;
                me.companyTransactionDetailsSection.open = false;
                me.companyCommissionSchedulesSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.brokerListSection.open = true;
                //me.fixSettingsSection.open = true;
                me.fixExerciseSettingsSection.open = true;
                me.companyTransactionDetailsSection.open = true;
                me.companyCommissionSchedulesSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        };

        me.addNewBrokerTable = function () {
            me.showBrokerTable = true;
        };

        me.closeBrokerTable = function() {
            me.showBrokerTable = false;
        };

        me.addBrokerToCompany = function () {
            uiAlertsService.clearAlerts();
            if (me.selectedBroker) {
                me.companySvc.getBrokerDetails(me.selectedBroker, me.newBroker);

                me.showBrokerTable = false;
                me.selectedBroker = "";
                me.newBroker = {};
            } else {
                var alert = {};
                alert.message = "A broker selection is required.";
                alert.type = "danger";
                uiAlertsService.addNewAlert(alert);
            }

        };

        me.isCommissionScheduleVisible = function () {
            if ($localStorage.userProfileLocal.roleId === roleEnum.NewAdvisor) {
                return true;
            }
            return false;
        };

        me.setCommissionTierToDefault = function () {
            me.tierLBound = 0;
            me.tierUBound = 0;
            me.cost = 0;
        };

        me.addCommissionTier = function () {
            var commissionTier = {
                tierLBound: me.tierLBound,
                tierUBound: me.tierUBound,
                cost: me.cost
            };

            me.companySvc.selectedBroker.companyBrokerTierSchedules.push(commissionTier);

            me.setCommissionTierToDefault();

            $scope.tiersForm.tierLBound.$setPristine();
            $scope.tiersForm.tierLBound.$setPristine();
            $scope.tiersForm.tierLBound.$setPristine();
        };

        me.deleteCommissionTier = function (index) {
            me.companySvc.selectedBroker.companyBrokerTierSchedules.splice(index, 1);
        };

        // validation
        $scope.$watch('brokerForm.$valid', function (value) {
            if (angular.isDefined(value)) {
                me.companySvc.validationContext.brokerForm = value;

                //Force the field validation
                if (me.companySvc.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.brokerForm);
                }
            }
        });

        $scope.$on("companySettings.save.success", function (event, data) {
            me.valSvc.setFormPristine($scope.brokerForm);
        });

        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.brokerForm);
        });
    }
})();
