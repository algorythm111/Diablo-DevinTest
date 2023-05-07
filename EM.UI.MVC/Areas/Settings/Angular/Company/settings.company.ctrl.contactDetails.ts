namespace settings.company {
    (() => {
        class CompanyContactDetailsController implements ng.IController {

            public title: string;
            public saving: uic.types.IBindable<boolean> = { value: false };
            public contactFormFn = this.formCallback.bind(this);
            public contact: settings.company.contacts.ICompanyContact;
            public jobTitles: settings.utilities.lookups.services.ILookupValueDto[];
            public distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];

            public actionList: uic.types.ICallbackAction[] = [
                {
                    displayName: "SAVE",
                    action: this.save.bind(this),
                    disabled: () => this.saving.value,
                    safeForReadOnly: false,
                },
                {
                    displayName: "SAVE & EXIT",
                    action: this.saveAndExit.bind(this),
                    disabled: () => this.saving.value,
                    safeForReadOnly: false,
                },
                {
                    displayName: "EXIT WITHOUT SAVING",
                    action: this.exit.bind(this),
                    disabled: false
                }
            ];

            private form: ng.IFormController;

            static readonly $inject = [
                "$window",
                "$q",
                "$localStorage",
                "uiAlertsService",
                "validationService",
                "settings.company.contacts.contactService",
            ];

            constructor(
                private readonly $window: ng.IWindowService,
                private readonly $q: ng.IQService,
                $localStorage: LocalStorageService,
                private readonly uiAlertsService: uic.UiAlertsService,
                private readonly validationService: ValidationService,
                private readonly companyContactService: contacts.CompanyContactService,
            ) {
                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.COMPANYCONTACTDETAILS.GENERAL") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                this.uiAlertsService.clearAlerts();
                const idFromUrl = parseInt(this.$window.location.pathname.split('/').pop());

                const promises = [];
                promises.push(this.companyContactService.getJobTitles());
                promises.push(this.companyContactService.getDistributionGroups());
                if (idFromUrl) promises.push(this.companyContactService.getContact(idFromUrl));

                this.saving.value = true;
                this.$q.all(promises)
                    .finally(() => this.saving.value = false)
                    .then(x => {
                        this.jobTitles = x[0];
                        this.distributionGroups = x[1];
                        if (x[2]) {
                            // init existing contact
                            this.contact = x[2];
                        } else {
                            // init new contact
                            this.contact = {
                                isActive: true,
                                authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
                            } as settings.company.contacts.ICompanyContact;
                        }
                        this.updateTitle();
                    });
            }

            private save() {
                this.validationService.setFormDirty(this.form);
                if (this.form.$invalid) {
                    this.uiAlertsService.danger("There are missing or invalid fields required for save. See the fields indicated below.");
                    return;
                }

                this.uiAlertsService.clearAndSaving();
                this.saving.value = true;
                const promise = this.contact.id
                    ? this.companyContactService.updateContact(this.contact)
                        .then(result => {
                            if (!result.successful) throw result;
                            this.uiAlertsService.success("Company contact updated successfully.");
                            this.companyContactService.getContact(this.contact.id).then(x => {
                                this.contact = x;
                                this.updateTitle();
                            });
                        })
                    : this.companyContactService.createContact(this.contact)
                        .then(result => {
                            if (!result.successful) throw result;
                            const id = result.createdIds[0];
                            if (!id) throw result;
                            this.uiAlertsService.success("Company contact created successfully.");
                            this.$window.location.href = "/em/Settings/Company/CompanyContactDetails/" + id;
                        });

                promise.catch(err => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => this.saving.value = false);

                return promise;
            }

            private saveAndExit() {
                this.save().then(() => this.exit());
            }

            private exit() {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }

            private formCallback(form: ng.IFormController) {
                this.form = form;
            }

            private updateTitle() {
                this.title = (this.contact?.id)
                    ? this.contact.lastName + ", " + this.contact.firstName
                    : "Create Company Contact";
            }
        }

        angular.module("settings.company")
            .controller("settingsCompanyContactDetailController", CompanyContactDetailsController);
    })();
}