(function() {
    'use strict';

    angular.module('settings.company').controller('settingsCompanyConfigPPTPortalController', controllerFn);
    
    controllerFn.$inject = ["companySvc", "$scope", "validationService", "uiAlertsService", "$uibModal", "$localStorage"];

    function controllerFn(companySvc, $scope, validationService, uiAlertsService, $uibModal, $localStorage) {
        var me = this;

        let userProfile: UserProfileLocalStorage = $localStorage.userProfileLocal;

        me.alertsSvc = uiAlertsService;
        me.valSvc = validationService;
        me.companySvc = companySvc;
        me.companySvc.validationContext.activeForm = "ConfigureParticipantPortal";

        me.imgSelected = null;
        me.allowedTypes = ["png","jpg","gif"];

        me.companyLogoAndMessagingSection = {};
        me.companyLogoAndMessagingSection.open = true;
        me.participantPortalSettingsSection = {};
        me.participantPortalSettingsSection.open = true;
        me.otherSection = {};
        me.otherSection.open = true;
        me.dashboardSettingsSection = {};
        me.dashboardSettingsSection.open = true;
        me.companyGrantTypesSelection = {};
        me.companyGrantTypesSelection.open = true;
        me.dashboardPieChartSection = {};
        me.dashboardPieChartSection.open = true;
        me.portfolioPageSettings = {};
        me.portfolioPageSettings.open = true;
        me.portfolioColumnsSection = {};        
        me.portfolioColumnsSection.open = true;
        me.dashboardPortfolioDetailSection = {};
        me.dashboardPortfolioDetailSection.open = true;
        me.statementSection = {};
        me.statementSection.open = true;
        me.esppColumnsSection = {};
        me.esppColumnsSection.open = true;

        me.toggleAllText = "Collapse All";
        const availablePrecisions = [0, 1, 2, 3, 4, 5, 6];
        const availableShareQuantityPrecisions = [0, 1, 2, 3, 4, 5, 6, 7, 8];
        me.shareQuantityPrecisions = availableShareQuantityPrecisions;
        me.stockPricePrecisions = availablePrecisions;
        me.dollarAmountPrecisions = availablePrecisions;
        me.showPIU = $localStorage.userProfileLocal.showPIU;
        me.showExerciseAgreementType = userProfile.enabledFeatures.indexOf('ExerciseAgreementTypeSelection') >= 0;

        me.roundingTreatments = [
            {
                id: 1,
                displayValue: "Up"
            },
            {
                id: 2,
                displayValue: "Down"
            },
            {
                id: 3,
                displayValue: "5/4"
            },
            {
                id: 4,
                displayValue: "Drop"
            },
        ];

        me.toggleAll = function() {
            if (me.toggleAllText == "Collapse All") {
                me.companyLogoAndMessagingSection.open = false;
                me.participantPortalSettingsSection.open = false;
                me.otherSection.open = false;
                me.dashboardSettingsSection.open = false;
                me.dashboardPieChartSection.open = false;
                me.companyGrantTypesSelection = false;
                me.portfolioPageSettings.open = false;
                me.portfolioColumnsSection.open = false;
                me.dashboardPortfolioDetailSection.open = false;
                me.statementSection.open = false;
                me.esppColumnsSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.companyLogoAndMessagingSection.open = true;
                me.participantPortalSettingsSection.open = true;
                me.otherSection.open = true;
                me.dashboardSettingsSection.open = true;
                me.companyGrantTypesSelection = true;
                me.dashboardPieChartSection.open = true;
                me.portfolioPageSettings.open = true;
                me.portfolioColumnsSection.open = true;
                me.dashboardPortfolioDetailSection.open = true;
                me.statementSection.open = true;
                me.esppColumnsSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        me.viewImageAsModal = function () {
            var imgData = me.companySvc.company.participantPortalConfiguration.companyLogoImg;
            var imgName = me.companySvc.company.participantPortalConfiguration.companyLogoName;
            $uibModal.open({
                templateUrl: "companyLogoImg.html",
                controller: "companyLogoControl",
                controllerAs: "elControl",
                size: "sm",
                resolve: {
                    dataString: function() {
                        return imgData;
                    },
                    imgName: function() {
                        return imgName;
                    }
                }
            });
        };

        me.uploadImg = function () {
            me.alertsSvc.clearAlerts();
            if (me.imgSelected === null) {
                me.alertsSvc.addNew("error", null, "No image selected");
                return;
            }
            me.alertsSvc.addNew("saving", null, "Uploading logo");
            me.companySvc.isInitialized.initialized = false;
            var promise = me.companySvc.uploadLogo(me.imgSelected);
            promise.then(function(response) {
                me.alertsSvc.clearAlerts();
                if (response.successful) {
                    me.alertsSvc.addNew("success", "Logo uploaded");
                    me.companySvc.isInitialized.initialized = true;
                } else {
                    me.alertsSvc.addNew("error", null, "Error uploading logo");
                    me.companySvc.isInitialized.initialized = true;
                }
            });
        };

        me.deleteImg = function () {
            me.alertsSvc.clearAlerts();
            me.alertsSvc.addNew("saving", null, "Deleting logo.");
            me.companySvc.isInitialized.initialized = false;

            var promise = me.companySvc.deleteLogo();
            promise.then(function (response) {
                me.alertsSvc.clearAlerts();
                if (response.successful) {
                    me.alertsSvc.addNew("success", "Company logo deleted successfully.");
                    me.companySvc.isInitialized.initialized = true;
                }
                else {
                    me.alertsSvc.addNew("error", null, "Error deleting logo");
                    me.companySvc.isInitialized.initialized = true;
                }
            });
        };

        // validation
        $scope.$watch('configpptPortalForm.$valid',
            function(value) {
                if (!angular.isUndefined(value)) {
                    me.companySvc.validationContext.configpptPortalForm = value;

                    //Force the field validation
                    if (me.companySvc.validationContext.persistTabErrors) {
                        me.valSvc.setFormDirty($scope.configpptPortalForm);
                    }
                }
            });

        $scope.$on("manualValidation",
            function(event, data) {
                me.valSvc.setFormDirty($scope.configpptPortalForm);
            });
    }


    angular.module('settings.company').controller('companyLogoControl', imgCtrlFn);
    imgCtrlFn.$inject = ["$uibModalInstance", "dataString", "imgName"];
    function imgCtrlFn($uibModalInstance, dataString, imgName) {
        var me = this;
        me.dataString = dataString;
        me.imgName = imgName;
    }
})();
