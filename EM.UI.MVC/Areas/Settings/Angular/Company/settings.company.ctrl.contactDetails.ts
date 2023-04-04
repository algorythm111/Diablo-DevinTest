namespace settings.company {
    (() => {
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
            ];

            constructor(
                private $window: ng.IWindowService,
                $localStorage: LocalStorageService,
                private contactDetailControllerService: contacts.ContactDetailControllerService,
                private uiAlertsService: uic.UiAlertsService,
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

                const contactId = parseInt(this.$window.location.pathname.split('/').pop());
                this.initData(contactId);

                this.uiAlertsService.clearAlerts();
            }

            private initData(contactId?: number) {
                this.isLoading = true;
                return this.contactDetailControllerService.getContactDetailVM(contactId)
                    .then(vm => {
                        this.detailsVm = vm;
                        this.updateTitle();
                    }).finally(() => this.isLoading = false);
            }

            private save() {
                this.uiAlertsService.clearAndSaving();
                this.vm.saving.value = true;

                const promise = this.detailsVm.contact.id
                    ? this.contactDetailControllerService
                        .update(this.detailsVm, this.vm.form)
                        .then(result => {
                            if (!result.successful) throw result;
                            this.uiAlertsService.success("Company contact updated successfully.");
                            this.initData(this.detailsVm.contact.id);
                        })
                    : this.contactDetailControllerService
                        .save(this.detailsVm, this.vm.form)
                        .then(result => {
                            if (!result.successful) throw result;
                            const id = result.createdIds[0];
                            if (!id) throw result;
                            this.uiAlertsService.success("Company contact created successfully.");
                            this.$window.location.href = "/em/Settings/Company/CompanyContactDetails/" + id;
                        });

                promise.catch(err => {
                    if (err == null) {
                        this.uiAlertsService.danger("There are missing or invalid fields required for save. See the fields indicated below.");
                    } else {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    }
                }).finally(() => this.vm.saving.value = false);

                return promise;
            }

            private saveAndExit() {
                this.save().then(() => this.exit());
            }

            private exit() {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }

            private formCallback(form: ng.IFormController) {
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