namespace settings.company.contacts.directives {
    (() => {
        angular.module("settings.company.contacts")
            .directive("companyContactDetails", () => {
                return {
                    restrict: 'E',
                    templateUrl: "/em/areas/settings/angular/company/contacts/settings.company.contacts.tmpl.contactDetails.html",
                    scope: true,
                    bindToController: {
                        allowParticipant: "=?",
                        forceActive: "=?",
                        saving: "=?",
                        contact: "=",
                        contactFormCallback: "=",
                        jobTitles: "=",
                        distributionGroups: "=",
                    },
                    controller: CompanyContactDetailsController,
                    controllerAs: "contactDetailControl"
                }
            });

        class CompanyContactDetailsController implements ng.IController {
            // Directive properties
            allowParticipant: boolean;
            forceActive: boolean;
            saving: uic.types.IBindable<boolean>;
            contactFormCallback: (form: ng.IFormController) => void;
            contact: ICompanyContact;
            jobTitles: settings.utilities.lookups.services.ILookupValueDto[];
            distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];

            // Form
            contactForm: ng.IFormController;

            public equityHolderSearch; // used in html

            static readonly $inject = [
                "$scope",
                "settings.company.contacts.contactService",
                "profileState",
                "uiAlertsService",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
            ];

            constructor(
                private readonly $scope: ng.IScope,
                private readonly companyContactService: settings.company.contacts.CompanyContactService,
                private readonly profileState: ProfileState,
                private readonly uiAlertsService: uic.UiAlertsService,
                public readonly enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider, // in html
            ) {
                ($scope as any).getEquityHolders = this.companyContactService.getEquityHolders.bind(this.companyContactService);
                ($scope as any).onSelectEquityHolder = this.onSelectEquityHolder.bind(this);
                ($scope as any).clearEquityHolder = this.clearEquityHolder.bind(this);
            }

            public get isNewContact() {
                return !this.contact?.id;
            }

            public get isEquityHolderContact() {
                return !!this.contact?.equityHolderId;
            }

            public get isExternalContact() {
                return this.contact && !this.isEquityHolderContact;
            }

            public get showEquityHolderPanel() {
                return this.allowParticipant
                    && (this.isNewContact || this.isEquityHolderContact);
            }

            public $onInit() {
                this.profileState.reload(false);

                const listener = this.$scope.$watch(() => this.contactForm, () => {
                    if (angular.isFunction(this.contactFormCallback)) {
                        this.contactFormCallback(this.contactForm);
                    }
                    listener();
                });
            }

            private onSelectEquityHolder($item: EquityHolderSlice, $model, $label, $event: Event) {
                this.uiAlertsService.clearAlerts();
                if ($item.isLinkedToCompanyContact) {
                    this.uiAlertsService.warning("Participant may not be linked to multiple company contacts.");
                }

                this.contact = {
                    isActive: true,
                    firstName: $item.firstName,
                    lastName: $item.lastName,
                    email: $item.emailAddress,
                    phone: $item.phone,
                    jobTitle: this.jobTitles.find(t => t.value == $item.title),
                    equityHolderId: $item.id,
                    authType: admin.documentManagement.recipients.AuthenticationType.Portal,
                    companyName: this.profileState.storage.companyName,
                    middleName: $item.middleName,
                    dateOfBirth: $item.dateOfBirth,
                } as ICompanyContact;
            }

            private clearEquityHolder() {
                this.equityHolderSearch = null;
                this.uiAlertsService.clearAlerts();
                this.contact = {
                    isActive: true,
                    jobTitle: { id: 0, value: "" },
                    authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
                } as ICompanyContact;
            }
        }
    })();
}