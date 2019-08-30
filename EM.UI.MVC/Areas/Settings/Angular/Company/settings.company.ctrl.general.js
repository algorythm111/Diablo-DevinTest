(function() {
    'use strict';

    angular.module('settings.company').controller('settingsCompanyGeneral', ctrlFn);

    ctrlFn.$inject = ["companySvc", "$scope", "validationService", "$localStorage", "roleEnum", "$state"];
    function ctrlFn(companySvc, $scope, validationService, $localStorage, roleEnum, $state) {
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin_AS ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_REPORTS_ONLY ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ANONYMOUS ||
            $localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            $state.go("ESPPGeneral");
            return;
        }

        //setting currentcontext as below,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        currentContext.set("SETTINGS.COMPANY.GENERAL");
       
        var me = this;
        me.valSvc = validationService;
        me.companySvc = companySvc;

        me.companySvc.validationContext.activeForm = "General";
        me.companyProfileSection = {};
        me.companyProfileSection.open = true;
        me.primaryContactSection = {};
        me.primaryContactSection.open = true;
        me.generalSettingsSection = {};
        me.generalSettingsSection.open = true;
        me.ftpSettingsSection = {};
        me.ftpSettingsSection.open = true;
        me.executiveCompSection = {};
        me.executiveCompSection.open = true;
        me.participantLabelsSection = {};
        me.participantLabelsSection.open = true;
        me.grantLablesSection = {};
        me.grantLablesSection.open = true;


        me.ftpDisabled = true;

        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText == "Collapse All") {
                me.companyProfileSection.open = false;
                me.primaryContactSection.open = false;
                me.generalSettingsSection.open = false;
                me.ftpSettingsSection.open = false;
                me.executiveCompSection.open = false;
                me.participantLabelsSection.open = false;
                me.grantLablesSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.companyProfileSection.open = true;
                me.primaryContactSection.open = true;
                me.generalSettingsSection.open = true;
                me.ftpSettingsSection.open = true;
                me.executiveCompSection.open = true;
                me.participantLabelsSection.open = true;
                me.grantLablesSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        me.updateUrl = function() {
            var value = me.companySvc.company.webAddress;
            if (!~value.indexOf("http")) {
                value = "http://" + value;
            }
            me.companySvc.company.webAddress = value;
        }
        
        // validation
        $scope.$watch('generalForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.companySvc.validationContext.generalForm = value;

                //Force the field validation
                if (me.companySvc.validationContext.persistTabErrors) {
                    me.valSvc.setFormDirty($scope.generalForm);
                }
            }
        });
        
        $scope.$on("manualValidation", function (event, data) {
            me.valSvc.setFormDirty($scope.generalForm);
        });

    }
})();