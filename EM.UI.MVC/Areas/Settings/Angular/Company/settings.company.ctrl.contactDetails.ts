namespace settings.company {
    (function () {
        class CompanyContactDetailsController implements ng.IController {

            private isLoading: boolean;

            vm: {
                form: ng.IFormController;
                title: string;
                actionList: uic.types.ICallbackAction[],
                saving: uic.types.IBindable<boolean>
            }
            detailsVm: contacts.IContactDetailVM;
            actions: {
                contactFormFn: (form: ng.IFormController) => void;
            }

            static readonly $inject = [
                "$window",
                "$localStorage",
                "settings.company.contacts.contactDetailControllerService",
                "uiAlertsService",
                "validationService",
            ];

            constructor(
                private $window: ng.IWindowService,
                $localStorage: any,
                private contactDetailControllerService: contacts.ContactDetailControllerService,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: any
            ) {
                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.COMPANYCONTACTDETAILS.GENERAL") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }
                this.vm = {
                    form: null,
                    title: null,
                    actionList: [
                        {
                            displayName: "SAVE",
                            action: this.save.bind(this),
                            disabled: () => this.isLoading || this.vm.saving.value || this.detailsVm?.loading,
                            safeForReadOnly: false,
                        },
                        {
                            displayName: "SAVE & EXIT",
                            action: this.saveAndExit.bind(this),
                            disabled: () => this.isLoading || this.vm.saving.value || this.detailsVm?.loading,
                            safeForReadOnly: false,
                        },
                        {
                            displayName: "EXIT WITHOUT SAVING",
                            action: this.exit.bind(this),
                            disabled: false
                        }
                    ],
                    saving: { value: false }
                };

                this.actions = {
                    contactFormFn: this.formCallback.bind(this)
                }

                const contactId: number = parseInt($window.location.pathname.split('/').pop());
                this.isLoading = true;
                if (isNaN(contactId) || contactId <= 0) {
                    this.contactDetailControllerService.getBlankContactVm()
                        .then(detailVm => {
                            this.detailsVm = detailVm;
                            this.updateTitle();
                        }).finally(() => this.isLoading = false);
                } else {
                    this.contactDetailControllerService.getExistingContactVm(contactId)
                        .then(detailVm => {
                            this.detailsVm = detailVm;
                            this.updateTitle();
                        }).finally(() => this.isLoading = false);
                }

                this.uiAlertsService.clearAlerts();
            }

            save() {
                this.uiAlertsService.clearAndSaving();
                this.vm.saving.value = true;
                if (this.detailsVm.contact.id > 0) {
                    return this.contactDetailControllerService
                        .update(this.detailsVm, this.validationService, this.vm.form)
                        .then(contact => {
                            this.uiAlertsService.success("Updated Contact");
                            this.detailsVm.contact = contact;
                            this.updateTitle();
                            if (this.detailsVm.contact.title === null || this.detailsVm.contact.title === undefined) {
                                this.detailsVm.contact.title = this.detailsVm.titles.find(jt => jt.id === 0);
                            }
                        }).catch(invalid => { // invalid here represents the response from server
                            if (invalid) {
                                if (invalid.data && invalid.data.messages) {
                                    this.uiAlertsService.clearAndErrors(null, invalid.data.messages);
                                } else {
                                    this.uiAlertsService.danger("Failed to update contact");
                                }
                            } else {
                                this.uiAlertsService.danger("There are missing or invalid fields required for save. See the fields indicated below.");
                            }
                        }).finally(() => this.vm.saving.value = false);
                } else {
                    return this.contactDetailControllerService
                        .save(this.detailsVm, this.validationService, this.vm.form)
                        .then(contact => {
                            this.uiAlertsService.success("Created Contact");
                            this.detailsVm.contact = contact;
                            if (this.detailsVm.contact.title === null || this.detailsVm.contact.title === undefined) {
                                this.detailsVm.contact.title = this.detailsVm.titles.find(jt => jt.id === 0);
                            }
                            this.$window.location.href = "/em/Settings/Company/CompanyContactDetails/" + contact.id;
                        }).catch(invalid => { // invalid here represents the response from server
                            if (invalid) {
                                if (invalid.data && invalid.data.messages) {
                                    this.uiAlertsService.clearAndErrors(null, invalid.data.messages);
                                } else {
                                    this.uiAlertsService.danger("Failed to create contact");
                                }
                            } else {
                                this.uiAlertsService.danger("There are missing or invalid fields required for save. See the fields indicated below.");
                            }
                        }).finally(() => this.vm.saving.value = false);
                }
            }

            saveAndExit() {
                this.save().then(() => this.exit());
            }

            exit() {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }

            formCallback(form: ng.IFormController) {
                this.vm.form = form;
            }

            private updateTitle() {
                this.vm.title = (this.detailsVm?.contact?.id)
                    ? this.detailsVm.contact.lastName + ", " + this.detailsVm.contact.firstName
                    : "Create Company Contact";
            }
        }

        angular.module("settings.company")
            .controller("settingsCompanyContactDetailController", CompanyContactDetailsController);
    })();
}