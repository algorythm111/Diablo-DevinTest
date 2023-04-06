namespace settings.company.contacts.directives {
    (() => {
        angular.module("settings.company.contacts")
            .directive("settingsCompanyContactsDirectivesContactDetails", () => {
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
                    },
                    controller: CompanyContactDetailsController,
                    controllerAs: "contactDetailControl"
                }
            });

        class CompanyContactDetailsController implements ng.IController {
            // Directive properties
            allowParticipant: uic.types.IBindable<boolean>;
            forceActive: uic.types.IBindable<boolean>;
            saving: uic.types.IBindable<boolean>;
            contactFormCallback: (form: ng.IFormController) => void;
            contact: ICompanyContact;
            equityHolderSearch;
            // Form
            contactForm: ng.IFormController;

            // View Model
            vm: {
                //contactDetailForm: ng.IFormController;
                allowParticipants: boolean;
                forceActive: boolean;
                participantFilterPromise: ng.IPromise<void>;
                fetchingParticipants: boolean;
                participants: settings.company.dtos.IEquityHolderDto[];
                participantFilter: string;
                isopen: boolean;
                loading: boolean;
                actionList: any[];
                titles: settings.utilities.lookups.services.ILookupValueDto[];
                distributionGroups: settings.utilities.lookups.services.ILookupValueDto[];
            };
            // Actions
            actions: {
                contactFormFn: (form: ng.IFormController) => void;
                save: () => ng.IPromise<settings.company.dtos.ICompanyContactDto>; // dead?
                exit: () => void; // dead?
            };

            static readonly $inject = [
                "$scope",
                "settings.company.contacts.contactService",
                "$q",
                "profileState",
                "uiAlertsService",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
            ];

            constructor(
                private readonly $scope: ng.IScope,
                private readonly companyContactService: settings.company.contacts.CompanyContactService,
                private readonly $q: ng.IQService,
                private readonly profileState: ProfileState,
                private readonly uiAlertsService: uic.UiAlertsService,
                public readonly enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider, // in html
            ) {
                this.vm = {
                    actionList: [],
                    allowParticipants: false,
                    forceActive: false,
                    distributionGroups: [],
                    fetchingParticipants: false,
                    isopen: false,
                    loading: true,
                    participantFilter: null,
                    participantFilterPromise: null,
                    participants: [],
                    titles: []
                };
                this.actions = {
                    contactFormFn: null,
                    exit: null,
                    save: null,
                };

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
                return this.allowParticipant.value
                    && this.contact
                    && (!this.contact.id || (!!this.contact.id && !!this.contact.equityHolderId));
            }

            public $onInit() {
                // Perform Data Fetches
                const jobTitlePromise = this.companyContactService.getJobTitles()
                    .then(results => {
                        this.vm.titles = results.data.lookupValues;
                        this.vm.titles.unshift({ id: 0, value: "" });
                    });
                const distributionGroupsPromise = this.companyContactService.getDistributionGroups()
                    .then(results => this.vm.distributionGroups = results.data.lookupValues);
                const profileStatePromise = this.profileState.reload(false);

                const listener = this.$scope.$watch(() => this.contactForm, () => {
                    if (angular.isFunction(this.contactFormCallback)) {
                        this.contactFormCallback(this.contactForm);
                    }
                    listener();
                });

                this.$q.all([jobTitlePromise, distributionGroupsPromise, profileStatePromise])
                    .finally(() => this.vm.loading = false);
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
                    jobTitle: this.vm.titles.find(t => t.value == $item.title),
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