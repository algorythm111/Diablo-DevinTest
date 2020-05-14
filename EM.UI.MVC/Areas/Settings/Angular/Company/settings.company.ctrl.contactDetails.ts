namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactDetailController", [
            "$window",
            "$localStorage",
            "settings.company.contacts.contactDetailControllerService",
            "uiAlertsService",
            "validationService",
            ($window, $localStorage, createContactControllerService, uiAlertsService, validationService) =>
                new CompanyContactDetailsController($window, $localStorage, createContactControllerService, uiAlertsService, validationService)
        ]);

        class CompanyContactDetailsController implements ng.IController {
            vm: {
                form: ng.IFormController;
                title: string;
                actionList: contacts.ICallbackAction[],
                allowParticipant: uic.interfaces.IBindable<boolean>
            }
            detailsVm: contacts.IContactDetailVM;
            actions: {
                contactFormFn: (form: ng.IFormController) => void;
            }

            constructor(private $window: ng.IWindowService,
                $localStorage: any,
                private contactDetailControllerService: settings.company.contacts.IContactDetailControllerService,
                private uiAlertsService: any,
                private validationService: any) {

                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.CONTACTS.DETAILS") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                this.vm = {
                    form: null,
                    title: null,
                    actionList: [
                        {
                            displayName: "SAVE",
                            action: this.save.bind(this),
                            disabled: false
                        },
                        {
                            displayName: "SAVE & EXIT",
                            action: () => this.saveAndExit.bind(this),
                            disabled: false
                        },
                        {
                            displayName: "EXIT WITHOUT SAVING",
                            action: this.exit.bind(this),
                            disabled: false
                        }
                    ],
                    allowParticipant: {
                        value: true
                    }
                };

                this.actions = {
                    contactFormFn: this.formCallback.bind(this)
                }

                let contactId: number = parseInt($window.location.pathname.split('/').pop());
                if (isNaN(contactId) || contactId <= 0) {
                    this.contactDetailControllerService.getBlankContactVm()
                        .then(detailVm => {
                            this.detailsVm = detailVm;
                            this.vm.title = "Create Company Contact";
                        });
                } else {
                    this.contactDetailControllerService.getExistingContactVm(contactId)
                        .then(detailVm => {
                            this.detailsVm = detailVm;
                            this.vm.title = detailVm.contact.lastName + ", " + detailVm.contact.firstName;
                        });
                }

                this.uiAlertsService.clearAlerts();
            }

            save() {
                this.contactDetailControllerService.save(this.detailsVm.contact, this.uiAlertsService, this.validationService, this.vm.form)
                    .then(dto => {
                        this.$window.location.href = "/em/Settings/Company/CompanyContactDetails/" + dto.id;
                    });
            }

            saveAndExit() {
                this.contactDetailControllerService.save(this.detailsVm.contact, this.uiAlertsService, this.validationService, this.vm.form)
                    .then(() => this.exit());
            }

            exit() {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }

            formCallback(form: ng.IFormController) {
                this.vm.form = form;
            }
        }
    })();
}