namespace settings.company.contacts.directives {
    (function () {

        angular.module("settings.company.contacts")
            .directive("settingsCompanyContactsDirectivesContactDetails", () => {
                return {
                    restrict: 'E',
                    templateUrl: "/em/areas/settings/angular/company/contacts/settings.company.contacts.tmpl.createContact.html",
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
            contact: IContact;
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
                save: () => ng.IPromise<settings.company.dtos.ICompanyContactDto>;
                exit: () => void;
                openParticipant: () => void;
                onTitleChange: () => void;
            };

            private isExistingContact: boolean;
            private equityHoldersResource: ng.resource.IResourceArray<ng.resource.IResource<any>>;

            static readonly $inject = [
                "$scope",
                "settings.company.contacts.contactService",
                "$q",
                "$timeout",
                "$window",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                "profileState",
            ];

            constructor(
                private $scope: ng.IScope,
                private companyContactService: settings.company.contacts.CompanyContactService,
                private $q: ng.IQService,
                private $timeout: ng.ITimeoutService,
                private $window: ng.IWindowService,
                private enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider,
                private profileState: ProfileState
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
                    openParticipant: this.openParticipant.bind(this),
                    onTitleChange: this.onTitleChange.bind(this)
                };


                ($scope as any).getEquityHolders = this.getEquityHolders.bind(this);
                ($scope as any).onSelectEquityHolder = this.onSelectEquityHolder.bind(this);
                ($scope as any).clearEquityHolder = this.clearEquityHolder.bind(this);
            }

            public get isEquityHolderContact() {
                return this.contact?.participant !== null
            }

            public $onInit() {
                this.isExistingContact = !!this.contact;

                // Perform Data Fetches
                const jobTitlePromise = this.companyContactService.getJobTitles()
                    .then(results => this.vm.titles = results.data.lookupValues);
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
                    .finally(() => {
                        this.vm.loading = false;
                        this.vm.titles.unshift({ id: 0, value: "" });
                    });
            }

            private createBlankContact() {
                return {
                    firstName: null,
                    lastName: null,
                    company: null,
                    email: null,
                    phone: null,
                    cellPhone: null,
                    isActive: true,
                    distributionGroups: [],
                    title: null,
                    participant: null,
                    id: null,
                    authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
                    isLinkedToPackageEnvelope: false
                } as IContact;
            }

            public openParticipant(): void {
                if (this.contact.participant?.id > 0) {
                    this.$window.open("/em/Administration/Participants/Detail/" + this.contact.participant.id, "_blank");
                }
            }

            onTitleChange(): void {
                if (this.contact.title.id === 0) {
                    this.contact.title = null;
                }
            }

            private getEquityHolders(searchTerm: string) {
                this.equityHoldersResource?.$cancelRequest();
                this.equityHoldersResource = this.companyContactService.getEquityHolders(searchTerm, 10).query();
                return this.equityHoldersResource.$promise;
            }

            private onSelectEquityHolder($item: EquityHolderSlice, $model, $label, $event: Event) {
                this.contact = this.createBlankContact();

                this.contact.firstName = $item.firstName;
                this.contact.lastName = $item.lastName;
                this.contact.email = $item.emailAddress;
                this.contact.phone = $item.phone;
                this.contact.title = this.vm.titles.find(t => t.value == $item.title);
                this.contact.participant = { id: $item.id } as dtos.IEquityHolderDto;
                this.contact.authType = admin.documentManagement.recipients.AuthenticationType.Portal;
                this.contact.company = this.profileState.storage.companyName;
            }

            private clearEquityHolder() {
                this.contact = this.createBlankContact();
                this.contact.authType = null;
                this.equityHolderSearch = null;
            }
        }
    })();
}