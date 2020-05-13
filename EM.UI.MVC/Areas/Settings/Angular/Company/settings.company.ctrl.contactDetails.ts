namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactDetailController", [
            "$scope",
            "$window",
            "$localStorage",
            "settings.company.contacts.createContactControllerService",
            "uiAlertsService",
            "validationService",
            ($scope, $window, $localStorage, createContactControllerService, uiAlertsService, validationService) =>
                new CompanyContactDetailsController($scope, $window, $localStorage, createContactControllerService, uiAlertsService, validationService)
        ]);

        interface ICompanyContactDetailsControllerScope extends ng.IScope {
            actions: settings.company.contacts.IListAction[];
            contact: settings.company.dtos.IContact;
            contactFormFn: (form: ng.IFormController) => void;
            contactForm: ng.IFormController;
        }

        class CompanyContactDetailsController implements ng.IController {
            constructor(private $scope: ICompanyContactDetailsControllerScope,
                private $window: ng.IWindowService,
                $localStorage: any,
                private createContactControllerService: settings.company.contacts.ICreateContactControllerService,
                private uiAlertsService: any,
                private validationService: any) {

                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.CONTACTS.DETAILS") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                $scope.actions = [
                    {
                        action: this.save.bind(this),
                        displayName: "SAVE",
                        disabled: false
                    },
                    {
                        action: this.saveAndExit.bind(this),
                        displayName: "SAVE & EXIT",
                        disabled: false
                    },
                    {
                        action: this.exit.bind(this),
                        displayName: "EXIT WITHOUT SAVING",
                        disabled: false
                    }
                ];
                $scope.contactFormFn = this.bindForm.bind(this);
            }

            bindForm(form: ng.IFormController) {
                this.$scope.contactForm = form;
            }

            save() {
                this.createContactControllerService.save(this.$scope.contact, this.uiAlertsService, this.validationService, this.$scope.contactForm)
            }

            saveAndExit() {
                this.createContactControllerService.save(this.$scope.contact, this.uiAlertsService, this.validationService, this.$scope.contactForm)
                    .then(() => this.exit());
            }

            exit() {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }
        }
    })();
}