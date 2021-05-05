namespace settings.company {

    class SettingsCompanyHeaderController implements ng.IController {

        public saveFormAsOf: Date;
        public EnableLongShares: boolean;
        public utxEnabled: boolean;
        public actionList: any;

        public accessibleMenus: string[];
        public currentContext: any;


        public static $inject = [
            "$localStorage",
            "$scope",
            "companySvc",
            "profileState",
            "roleEnum",
            "uiAlertsService",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope,
            private companySvc,
            private profileState: any,
            private roleEnum: RoleEnum,
            private uiAlertsService: IUiAlertsService,
        ) {
            this.companySvc.initializeData();
            this.saveFormAsOf = new Date();
            this.uiAlertsService.clearAlerts();
            currentContext.set("SETTINGS.COMPANY");

            this.EnableLongShares = this.$localStorage.userProfileLocal.enableLongShares === true;
            this.utxEnabled = this.$localStorage.userProfileLocal.utxEnabled === true;
            this.accessibleMenus = this.$localStorage.userProfileLocal.accessibleMenus;
            this.currentContext = currentContext;

            this.actionList = [
                {
                    displayName: "SAVE",
                    action: this.saveCompany.bind(this),
                    safeForReadOnly: false
                },
                {
                    displayName: "SAVE & EXIT",
                    action: this.saveCompanyAndExit.bind(this),
                    safeForReadOnly: false
                },
                {
                    displayName: "EXIT WITHOUT SAVING",
                    action: this.exit.bind(this)
                }
            ];
        }

        public displayConfigurePptTab() {
            return this.$localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.CONFIGUREPARTICIPANTPORTAL") > 0
        }

        public isNewAdvisorRole() {
            return this.$localStorage.userProfileLocal.roleId === this.roleEnum.NewAdvisor;
        }

        public isSOA() {
            return this.$localStorage.userProfileLocal.roleId === this.roleEnum.Stock_Option_Admin;
        }

        private saveCompany() {
            this.validateAndUpdateCompany(false);
        }

        private saveCompanyAndExit() {
            this.validateAndUpdateCompany(true);
        }

        private exit() {
            window.location.href = "../../Dashboard/Index";
        }

        private validateAndUpdateCompany(shouldExit: boolean) {
            this.uiAlertsService.clearAlerts();
            if (angular.isDefined(this.companySvc.company.ftpProfile.newPassword) &&
                this.companySvc.company.ftpProfile.newPassword.length > 0) {
                this.companySvc.company.ftpProfile.password = this.companySvc.company.ftpProfile.newPassword;
            }
            var isValid = this.companySvc.validationContext.isValid();
            if (isValid) {
                this.uiAlertsService.addNewAlert({ type: "info", message: "Saving..." });
                this.updateCompany(shouldExit);
            } else {
                this.companySvc.validationContext.persistTabErrors = true;
                this.uiAlertsService.addNewAlert({
                    type: "danger",
                    message: "There are missing fields required for save. See the tabs and fields indicated below."
                });
                this.$scope.$broadcast("manualValidation", true);
            }
        }

        private updateCompany(shouldExit: boolean) {
            var company = {} as any;
            company = $.extend(true, {}, this.companySvc.company);

            //ppc labels hack as it is a string in the DB
            if (company.participantPortalConfiguration.participantPortalLabels != null) {
                company.participantPortalConfiguration.participantPortalLabels =
                    JSON.stringify(company.participantPortalConfiguration.participantPortalLabels);
            } else {
                company.participantPortalConfiguration.participantPortalLabels = "";
            }

            //merge company.options.companybrokers to company
            company.companybrokers = this.companySvc.options.companybrokers;

            company.participantPortalConfiguration.companyLogo = null;
            company.participantPortalConfiguration.companyLogoImg = null;

            var promise = this.companySvc.updateCompany(company);
            promise.then((response) => {
                if (!response.successful) {
                    this.errorAlert(response.errors[0]);
                    return;
                }

                this.profileState.reload(true).then(() => {
                    if (shouldExit) {
                        window.location.href = "../../Dashboard/Index";
                    }
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({ type: "success", message: "Update successful" });
                    this.$scope.$broadcast("companySettings.save.success");
                }).catch(err => {
                    this.uiAlertsService.clearAlerts();
                    this.errorAlert(err);
                });
            }).catch(err => {
                this.uiAlertsService.clearAlerts();
                this.errorAlert(err);
            });
        }

        private errorAlert(resp) {
            if (resp.status === 500) {
                var alert = {} as any;
                alert.type = "danger";
                alert.message = "Error saving company";
                this.uiAlertsService.addNewAlert(alert);
            } else {
                if (angular.isDefined(resp.data)) {
                    resp.data.errors.forEach(function (item) {
                        var errAlert = {} as any;
                        errAlert.type = "danger";
                        errAlert.message = item;
                        this.uiAlertsService.addNewAlert(errAlert);
                    });
                } else {
                    var errAlert = {} as any;
                    errAlert.type = "danger";
                    errAlert.message = "Error saving company";
                    this.uiAlertsService.addNewAlert(errAlert);
                }
            }
        }
    }

    angular.module("settings.company").controller("settingsCompanyHeaderController", SettingsCompanyHeaderController);
}
