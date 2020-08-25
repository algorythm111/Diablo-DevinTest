(function () {
    'use strict';

    angular.module("settings.company").controller("settingsCompanyHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["companySvc", "acctProfileSvc", "$scope", "uiAlertsService", "$confirm", "$localStorage", "profileState", "roleEnum"];
    function headerControlFunction(companySvc, acctProfileSvc, $scope, uiAlertsService, $confirm, $localStorage, profileState, roleEnum) {

        var me = this;
        //me.hkSvc = hotKeyService;
        //me.hkSvc.registerHotKeys($scope, $event, $window);
        me.companySvc = companySvc;
        me.companySvc.initializeData();
        me.profileState = profileState;
        me.saveFormAsOf = new Date();
        me.shouldExitAfterOperation = false;
        uiAlertsService.clearAlerts();
        angular.autoValidate.errorMessages.default.pattern = 'Please use the following pattern ##-###.';
        //setting currentcontext as below,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        currentContext.set("SETTINGS.COMPANY");
        me.currentContext = currentContext;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];

        me.EnableLongShares = me.localStorage.enableLongShares === true;
        me.utxEnabled = me.localStorage.utxEnabled === true;

        me.closeAlert = function (index) {
            uiAlertsService.closeAlert(index);
        };

        me.displayConfigurePptTab = function() {
            return this.accessibleMenus.indexOf("SETTINGS.COMPANY.CONFIGUREPARTICIPANTPORTAL") > 0

        };

        me.isNewAdvisorRole = function () {
            return this.localStorage.roleId === roleEnum.NewAdvisor;
        };

        me.isSOA = function () {
            return this.localStorage.roleId === roleEnum.Stock_Option_Admin;
        };
        //me.isNewCompany = isNewCompany(me.companySvc.companyId);
        me.isNewCompany = false;

        me.persistCompany = function (shouldExit) {
            uiAlertsService.clearAlerts();
            if (angular.isDefined(me.companySvc.company.ftpProfile.newPassword) &&
                me.companySvc.company.ftpProfile.newPassword.length > 0) {
                me.companySvc.company.ftpProfile.password = me.companySvc.company.ftpProfile.newPassword;
            }
            var isValid = me.companySvc.validationContext.isValid();
            var alert = {};
            if (isValid) {
                me.shouldExitAfterOperation = shouldExit;
                alert.type = "info";
                alert.message = "Saving...";
                uiAlertsService.addNewAlert(alert);

                if (me.isNewCompany)
                    persistCompany(true); // persistCompany(isNewCompany == true)
                else
                    persistCompany(false); // persistCompany(isNewCompany == false)
            } else {
                me.companySvc.validationContext.persistTabErrors = true;
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the tabs and fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        };

        me.saveCompany = function () {
            me.persistCompany(false);
        };

        me.saveCompanyandExit = function () {
            me.persistCompany(true);
        };
        me.exit = function () {
            window.location.href = "../../Dashboard/Index";
        };

        me.deleteCompany = function () {
            var promise = me.companyService.deleteCompany(me.companyService.company.Id);
            $confirm({ text: 'Deleting a company cannot be reversed. Continue?' }, { size: 'sm' }).then(function () {

            });

        };

        me.actionList = [
            {
                displayName: "SAVE",
                action: me.saveCompany,
                safeForReadOnly: false
            },
            {
                displayName: "SAVE & EXIT",
                action: me.saveCompanyandExit,
                safeForReadOnly: false
            },
            {
                displayName: "EXIT WITHOUT SAVING",
                action: me.exit
            }
        ];

        function persistCompany(isCreation) {
            var company = {};
            company = $.extend(true, {}, me.companySvc.company);
            //ppc labels hack as it is a string in the DB
            if (company.participantPortalConfiguration.participantPortalLabels != null) {
                company.participantPortalConfiguration.participantPortalLabels = JSON
                    .stringify(company.participantPortalConfiguration.participantPortalLabels);
            } else
                company.participantPortalConfiguration.participantPortalLabels = "";

            //merge company.options.companybrokers to company
            company.companybrokers = me.companySvc.options.companybrokers;

            company.participantPortalConfiguration.companyLogo = null;
            company.participantPortalConfiguration.companyLogoImg = null;


            var promise = isCreation ? me.companySvc.createCompany(company) : me.companySvc.updateCompany(company);

            promise.then(function result(response) {

                if (!response.successful) {
                    errorAlert(response.errors[0]);
                    return;
                }
                if (me.shouldExitAfterOperation) {
                    window.location.href = "../../Dashboard/Index";
                }

                var alert = {};
                if (isCreation) {
                    me.isNewCompany = false;
                    me.companySvc.companyId = response.companyId;
                }
                alert.type = "success";
                alert.message = !isCreation ? "Update successful" : "Company created successfully";
                uiAlertsService.addNewAlert(alert);
                me.profileState.reload();

                $scope.$broadcast("companySettings.save.success");
            });
            promise.catch(function (err) {
                errorAlert(err);
            });
            promise.finally(function () {
                for (var i = 0; i < uiAlertsService.alerts.length; i += 1) {
                    if (uiAlertsService.alerts[i].message === "Saving...") {
                        uiAlertsService.closeAlert(i);
                    }
                };
            });
        }

        function errorAlert(resp) {
            if (resp.status === 500) {
                var alert = {};
                alert.type = "danger";
                alert.message = "Error saving company";
                uiAlertsService.addNewAlert(alert);
            } else {
                if (angular.isDefined(resp.data)) {
                    resp.data.errors.forEach(function (item) {
                        var errAlert = {};
                        errAlert.type = "danger";
                        errAlert.message = item;
                        uiAlertsService.addNewAlert(errAlert);
                    });
                } else {
                    var errAlert = {};
                    errAlert.type = "danger";
                    errAlert.message = "Error saving company";
                    uiAlertsService.addNewAlert(errAlert);
                }

            }
        }

        function isNewCompany(companyId) {
            if (isNaN(companyId)) {
                return true;
            }
            else if (companyId >= 0) {
                return false;
            }
            return true;
        }
    }

})();
