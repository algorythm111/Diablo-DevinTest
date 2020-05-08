namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactDetailController", [
            "$scope",
            "settings.company.contacts.contactService",
            "$q",
            "$timeout",
            "validationService",
            "$window",
            "uiAlertsService",
            "$localStorage",
            ($scope, contactService, $q, $timeout, validationService, $window, uiAlertsService, $localStorage) =>
                new CompanyContactDetailsController($scope, contactService, $q, $timeout, validationService, $window, uiAlertsService, $localStorage)
        ]);

        interface ICompanyContactDetailsControllerScope extends ng.IScope {
            contactForm: ng.IFormController;
            contact: IContact;
            participantFilterPromise: ng.IPromise<void>;
            fetchingParticipants: boolean;
            participants: setttingscompanydtos.IEquityHolderDto[];
            participantFilter: string;
            isopen: boolean;
            loading: boolean;
            actionList: any[];
            titles: setttingscompanydtos.ILookupValueDto[];
            distributionGroups: setttingscompanydtos.ILookupValueDto[];
            save: () => ng.IPromise<setttingscompanydtos.ICompanyContactDto>;
            exit: () => void;
            filterParticipants: () => void;
            selectParticipant: (part: setttingscompanydtos.IEquityHolderDto) => void;
        }

        interface IContact {
            firstName: string;
            lastName: string;
            company: string;
            email: string;
            phone: string;
            isActive: boolean;
            distributionGroups: setttingscompanydtos.ILookupValueDto[];
            title: setttingscompanydtos.ILookupValueDto;
            participant: setttingscompanydtos.IEquityHolderDto
        }

        class CompanyContactDetailsController implements ng.IController {

            constructor(private $scope: ICompanyContactDetailsControllerScope,
                private contactService: settings.company.contacts.ICompanyContactService,
                private $q: ng.IQService,
                private $timeout: ng.ITimeoutService,
                private validationService: any,
                private $window: ng.IWindowService,
                private uiAlertsService: any,
                $localStorage: any) {

                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.CONTACTS.DETAILS") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                this.$scope.contact = this.createBlankContact();
                this.$scope.participants = [];
                this.$scope.fetchingParticipants = false;
                this.$scope.participantFilter = null;
                this.$scope.loading = true;
                this.$scope.isopen = false;
                this.$scope.titles = [];
                this.$scope.distributionGroups = [];
                this.$scope.actionList = [
                    {
                        displayName: "SAVE",
                        action: this.save,
                        disabled: false
                    },
                    {
                        displayName: "SAVE & EXIT",
                        action: () => this.save().then(this.exit),
                        disabled: false
                    },
                    {
                        displayName: "EXIT WITHOUT SAVING",
                        action: this.exit,
                        disabled: false
                    }
                ];

                // Perform Data Fetches
                let jobTitlePromise = contactService.getJobTitles()
                    .then(results => this.$scope.titles = results.data.lookupValues);
                let distributionGroupsPromise = contactService.getDistributionGroups()
                    .then(results => this.$scope.distributionGroups = results.data.lookupValues);

                $q.all([jobTitlePromise, distributionGroupsPromise])
                    .finally(() => this.$scope.loading = false);
                this.uiAlertsService.clearAlerts();

                this.$scope.save = this.save.bind(this);
                this.$scope.exit = this.exit.bind(this);
                this.$scope.filterParticipants = this.filterParticipants.bind(this);
                this.$scope.selectParticipant = this.selectParticipant.bind(this);
            }

            save = (): ng.IPromise<setttingscompanydtos.ICompanyContactDto> => {
                this.uiAlertsService.clearAlerts();
                this.validationService.setFormDirty(this.$scope.contactForm);
                if (this.$scope.contactForm.$invalid) {
                    var defer = this.$q.defer<setttingscompanydtos.ICompanyContactDto>();
                    defer.reject();
                    return defer.promise;
                }
                this.uiAlertsService.addNewAlert({
                    type: "info",
                    message: "Saving..."
                });

                var newContact: setttingscompanydtos.ICompanyContactDto = {
                    firstName: this.$scope.contact.firstName,
                    lastName: this.$scope.contact.lastName,
                    companyName: this.$scope.contact.company,
                    email: this.$scope.contact.email,
                    phone: this.$scope.contact.phone,
                    active: this.$scope.contact.isActive,
                    distributionGroupIds: this.$scope.contact.distributionGroups.map(dg => dg.id),
                    equityHolderId: this.$scope.contact.participant?.id,
                    equityHolderCode: null,
                    id: null,
                    jobTitleId: this.$scope.contact.title?.id,
                    displayName: null,
                    lastModifiedDate: null
                };

                var createContactPromise = this.contactService.createContact(newContact);
                createContactPromise.then(() => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.addNewAlert({
                        type: "success",
                        message: "Created Contact"
                    });
                })
                    .catch(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "danger",
                            message: "Failed to create contact"
                        });
                    });
                return createContactPromise;
            }

            exit = (): void => {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }

            filterParticipants = (): void => {
                if (this.$scope.participantFilterPromise) {
                    this.$timeout.cancel(this.$scope.participantFilterPromise);
                }

                this.$scope.participantFilterPromise = this.$timeout(() => {
                    this.$scope.fetchingParticipants = true;
                    this.contactService.getEquityHolders(this.$scope.participantFilter)
                        .then(eqhs => {
                            this.$scope.participantFilterPromise = null;
                            this.$scope.participants = eqhs;
                        })
                        .finally(() => {
                            this.$scope.fetchingParticipants = false;
                        });
                }, 1000);
            }

            selectParticipant = (part: setttingscompanydtos.IEquityHolderDto): void => {
                this.$scope.contact = this.createBlankContact();
                this.$scope.isopen = false;
                this.$scope.loading = true;
                this.$scope.contact.participant = part;

                let company = this.contactService.getCompany(part.companyId)
                    .then((results => this.$scope.contact.company = results.companyName));
                let equityHolderInfo = this.contactService.getEquityHolder(part.id)
                    .then(results => {
                        this.$scope.contact.firstName = results.firstName;
                        this.$scope.contact.lastName = results.lastName;
                        this.$scope.contact.email = results.emailAddress;
                        if (results.residentialAddress !== null) {
                            this.$scope.contact.phone = results.residentialAddress.phone;
                        }
                        this.$scope.contact.title = this.$scope.titles.find(t => t.value == results.equityHolderCompanyInfo.title);
                    });

                this.$q.all([company, equityHolderInfo])
                    .finally(() => this.$scope.loading = false);
            }

            createBlankContact = (): IContact => {
                return {
                    firstName: null,
                    lastName: null,
                    company: null,
                    email: null,
                    phone: null,
                    isActive: false,
                    distributionGroups: [],
                    title: null,
                    participant: null
                }
            }
        }
    })();
}