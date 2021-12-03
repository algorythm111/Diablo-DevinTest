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
                actionList: uic.types.ICallbackAction[],
                saving: uic.types.IBindable<boolean>
            }
            detailsVm: contacts.IContactDetailVM;
            actions: {
                contactFormFn: (form: ng.IFormController) => void;
            }

            constructor(private $window: ng.IWindowService,
                $localStorage: any,
                private contactDetailControllerService: settings.company.contacts.IContactDetailControllerService,
                private uiAlertsService: uic.UiAlertsService,
                private validationService: any) {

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
                            disabled: false
                        },
                        {
                            displayName: "SAVE & EXIT",
                            action: this.saveAndExit.bind(this),
                            disabled: false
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
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.addNewAlert({
                    type: "info",
                    message: "Saving..."
                });
                this.vm.saving.value = true;
                if (this.detailsVm.contact.id > 0) {
                    let innerPromise = this.contactDetailControllerService.update(this.detailsVm, this.validationService, this.vm.form);
                    innerPromise.then(contact => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "success",
                            message: "Updated Contact"
                        });
                        this.detailsVm.contact = contact;
                        if (this.detailsVm.contact.title === null || this.detailsVm.contact.title === undefined) {
                            this.detailsVm.contact.title = this.detailsVm.titles.find(jt => jt.id === 0);
                        }
                    }).catch(invalid => { // invalid here represents the response from server
                        this.uiAlertsService.clearAlerts();
                        if (invalid) {
                            if (invalid.data && invalid.data.messages) {
                                this.uiAlertsService.clearAndErrors(null, invalid.data.messages);
                            } else {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "Failed to update contact"
                                });
                            }
                        } else {
                            this.uiAlertsService.addNewAlert({
                                type: "danger",
                                message: "There are missing or invalid fields required for save. See the fields indicated below."
                            });
                        }
                    }).finally(() => this.vm.saving.value = false);
                    return innerPromise;
                } else {
                    let innerPromise = this.contactDetailControllerService.save(this.detailsVm, this.validationService, this.vm.form);
                    innerPromise.then(contact => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "success",
                            message: "Created Contact"
                        });
                        this.detailsVm.contact = contact;
                        if (this.detailsVm.contact.title === null || this.detailsVm.contact.title === undefined) {
                            this.detailsVm.contact.title = this.detailsVm.titles.find(jt => jt.id === 0);
                        }
                        this.$window.location.href = "/em/Settings/Company/CompanyContactDetails/" + contact.id;
                    }).catch(invalid => { // invalid here represents the response from server
                        this.uiAlertsService.clearAlerts();
                        if (invalid) {
                            if (invalid.data && invalid.data.messages) {
                                this.uiAlertsService.clearAndErrors(null, invalid.data.messages);
                            } else {
                                this.uiAlertsService.addNewAlert({
                                    type: "danger",
                                    message: "Failed to create contact"
                                });
                            }
                        } else {
                            this.uiAlertsService.addNewAlert({
                                type: "danger",
                                message: "There are missing or invalid fields required for save. See the fields indicated below."
                            });
                        }
                    }).finally(() => this.vm.saving.value = false);
                    return innerPromise;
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
        }
    })();
}