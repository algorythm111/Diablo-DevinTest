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
                    controller: [
                        "$scope",
                        "settings.company.contacts.contactService",
                        "$q",
                        "$timeout",
                        "$window",
                        "admin.documentmanagement.contactinfo.enumDetailLookup",
                        ($scope, companyContactService, $q, $timeout, $window, enumDetailProvider) =>
                            new CompanyContactDetailsController($scope, companyContactService, $q, $timeout, $window, enumDetailProvider)
                    ],
                    controllerAs: "contactDetailControl"
                }
            });

        class CompanyContactDetailsController implements ng.IController {
            // Directive properties
            allowParticipant: uic.types.IBindable<boolean>;
            forceActive: uic.types.IBindable<boolean>;
            saving: uic.types.IBindable<boolean>;
            contactFormCallback: (form: ng.IFormController) => void = null;
            contact: IContact = null;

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
                filterParticipants: () => void;
                selectParticipant: (part: settings.company.dtos.IEquityHolderDto) => void;
                openParticipant: () => void;
                onTitleChange: () => void;
            };
            $onInit: () => void;

            constructor(
                $scope: ng.IScope,
                private companyContactService: settings.company.contacts.CompanyContactService,
                private $q: ng.IQService,
                private $timeout: ng.ITimeoutService,
                private $window: ng.IWindowService,
                private enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider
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
                    filterParticipants: this.filterParticipants.bind(this),
                    save: null,
                    selectParticipant: this.selectParticipant.bind(this),
                    openParticipant: this.openParticipant.bind(this),
                    onTitleChange: this.onTitleChange.bind(this)
                };

                // Perform Data Fetches
                let jobTitlePromise = companyContactService.getJobTitles()
                    .then(results => this.vm.titles = results.data.lookupValues);
                let distributionGroupsPromise = companyContactService.getDistributionGroups()
                    .then(results => this.vm.distributionGroups = results.data.lookupValues);

                this.$onInit = () => {
                    let listener: () => void;
                    listener = $scope.$watch(() => this.contactForm, () => {
                        this.contactFormCallback(this.contactForm);
                        listener();
                    });
                    $q.all([jobTitlePromise, distributionGroupsPromise])
                        .finally(() => {
                            this.vm.loading = false;
                            this.vm.titles.unshift({ id: 0, value: "" });
                        });
                };
            }

            filterParticipants = (): void => {
                if (this.vm.participantFilterPromise) {
                    this.$timeout.cancel(this.vm.participantFilterPromise);
                }

                this.vm.participantFilterPromise = this.$timeout(() => {
                    this.vm.fetchingParticipants = true;
                    this.companyContactService.getEquityHolders(this.vm.participantFilter)
                        .then(eqhs => {
                            this.vm.participantFilterPromise = null;
                            this.vm.participants = eqhs;
                        })
                        .finally(() => {
                            this.vm.fetchingParticipants = false;
                        });
                }, 1000);
            }

            selectParticipant = (part: settings.company.dtos.IEquityHolderDto): void => {
                this.contact = this.createBlankContact();
                this.vm.isopen = false;
                this.vm.loading = true;
                this.contact.participant = part;
                this.contact.authType = admin.documentManagement.recipients.AuthenticationType.Portal;

                let company = this.companyContactService.getCompany(part.companyId)
                    .then((results => this.contact.company = results.companyName));
                let equityHolderInfo = this.companyContactService.getEquityHolder(part.id)
                    .then(results => {
                        this.contact.firstName = results.firstName;
                        this.contact.lastName = results.lastName;
                        this.contact.email = results.emailAddress;
                        if (results.residentialAddress !== null) {
                            this.contact.phone = results.residentialAddress.cellPhone;
                        }
                        this.contact.title = this.vm.titles.find(t => t.value == results.equityHolderCompanyInfo.title);
                    });

                this.$q.all([company, equityHolderInfo])
                    .finally(() => {
                        this.vm.loading = false;
                        this.vm.isopen = false;
                    });
            }

            createBlankContact = (): IContact => {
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
                };
            }

            openParticipant(): void {
                if (this.contact.participant?.id > 0) {
                    this.$window.open("/em/Administration/Participants/Detail/" + this.contact.participant.id, "_blank");
                }
            }

            onTitleChange(): void {
                if (this.contact.title.id === 0) {
                    this.contact.title = null;
                }
            }
        }
    })();
}