namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactDetailController", [
            "contactService",
            "$q",
            "$timeout",
            "validationService",
            "$window",
            "uiAlertsService",
            "$localStorage",
            (contactService, $q, $timeout, validationService, $window, uiAlertsService, $localStorage) =>
                new CompanyContactDetailsController(contactService, $q, $timeout, validationService, $window, uiAlertsService, $localStorage)
        ]);

        interface IContact {
            firstName: string;
            lastName: string;
            company: string;
            email: string;
            phone: string;
            isActive: boolean;
            distributionGroups: ILookupValueDto[];
            title: ILookupValueDto;
            participant: IEquityHolderDto
        }

        class CompanyContactDetailsController implements ng.IController {
            vm: {
                contactForm: ng.IFormController;
                contact: IContact;
                participantFilterPromise: ng.IPromise<void>;
                fetchingParticipants: boolean;
                participants: IEquityHolderDto[];
                participantFilter: string;
                isopen: boolean;
                loading: boolean;
                actionList: any[];
                titles: ILookupValueDto[];
                distributionGroups: ILookupValueDto[];
                isNewContact: boolean;
                title: string;
            };
            actions: {
                save: () => ng.IPromise<any>;
                exit: () => void;
                filterParticipants: () => void;
                selectParticipant: (part: IEquityHolderDto) => void;
            }

            constructor(private contactService: ICompanyContactService,
                private $q: ng.IQService,
                private $timeout: ng.ITimeoutService,
                private validationService: any,
                private $window: ng.IWindowService,
                private uiAlertsService: any,
                $localStorage: any) {

                if ($localStorage.userProfileLocal.accessibleMenus.indexOf("SETTINGS.COMPANY.CONTACTS.DETAILS") < 0) {
                    $window.location.href = "/em/error/unauthorized";
                }

                this.vm = {
                    contact: this.createBlankContact(),
                    participants: [],
                    fetchingParticipants: false,
                    participantFilter: null,
                    loading: true,
                    isopen: false,
                    titles: [],
                    distributionGroups: [],
                    actionList: [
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
                    ],
                    contactForm: null,
                    participantFilterPromise: null,
                    isNewContact: true,
                    title: "New Company Contact"
                }

                this.actions = {
                    save: this.save.bind(this),
                    exit: this.exit.bind(this),
                    filterParticipants: this.filterParticipants.bind(this),
                    selectParticipant: this.selectParticipant.bind(this)
                }

                // Perform Data Fetches
                let jobTitlePromise = contactService.getJobTitles()
                    .then(results => this.vm.titles = results.data.lookupValues);
                let distributionGroupsPromise = contactService.getDistributionGroups()
                    .then(results => this.vm.distributionGroups = results.data.lookupValues);

                let contactId: number = parseInt($window.location.pathname.split('/').pop());
                let loadContactPromise: ng.IPromise<void> = null;
                if (!isNaN(contactId)) {
                    this.vm.isNewContact = contactId <= 0;
                    loadContactPromise = this.loadContact(contactId, jobTitlePromise, distributionGroupsPromise);
                } else {
                    this.vm.isNewContact = true;
                }

                $q.all([jobTitlePromise, distributionGroupsPromise, loadContactPromise])
                    .finally(() => this.vm.loading = false);
                this.uiAlertsService.clearAlerts();
            }

            save = (): ng.IPromise<any> => {
                this.uiAlertsService.clearAlerts();
                this.validationService.setFormDirty(this.vm.contactForm);
                if (this.vm.contactForm.$invalid) {
                    var defer = this.$q.defer<ICompanyContactDto>();
                    defer.reject();
                    return defer.promise;
                }
                this.uiAlertsService.addNewAlert({
                    type: "info",
                    message: "Saving..."
                });

                var contactDto: ICompanyContactDto = {
                    firstName: this.vm.contact.firstName,
                    lastName: this.vm.contact.lastName,
                    companyName: this.vm.contact.company,
                    email: this.vm.contact.email,
                    phone: this.vm.contact.phone,
                    active: this.vm.contact.isActive,
                    distributionGroupIds: this.vm.contact.distributionGroups.map(dg => dg.id),
                    equityHolderId: this.vm.contact.participant?.id,
                    equityHolderCode: null,
                    id: null,
                    jobTitleId: this.vm.contact.title?.id,
                    displayName: null,
                    lastModifiedDate: null
                };
                let contactPromise: ng.IPromise<ICompanyContactDto> | ng.IHttpPromise<ICompanyContactDto>;
                if (this.vm.isNewContact) {
                    contactPromise = this.contactService.createContact(contactDto);
                    contactPromise.then(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "success",
                            message: "Created Contact"
                        });
                    }).catch(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "danger",
                            message: "Failed to create contact"
                        });
                    });
                } else {
                    contactPromise = this.contactService.updateContact(contactDto);
                    contactPromise.then(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "success",
                            message: "Created Contact"
                        });
                    }).catch(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "danger",
                            message: "Failed to create contact"
                        });
                    });
                }

                return contactPromise;
            }

            exit = (): void => {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }

            filterParticipants = (): void => {
                if (this.vm.participantFilterPromise) {
                    this.$timeout.cancel(this.vm.participantFilterPromise);
                }

                this.vm.participantFilterPromise = this.$timeout(() => {
                    this.vm.fetchingParticipants = true;
                    this.contactService.getEquityHolders(this.vm.participantFilter)
                        .then(eqhs => {
                            this.vm.participantFilterPromise = null;
                            this.vm.participants = eqhs;
                        })
                        .finally(() => {
                            this.vm.fetchingParticipants = false;
                        });
                }, 1000);
            }

            selectParticipant = (part: IEquityHolderDto): void => {
                this.vm.contact = this.createBlankContact();
                this.vm.isopen = false;
                this.vm.loading = true;
                this.vm.contact.participant = part;
                this.vm.isopen = false;

                let company = this.contactService.getCompany(part.companyId)
                    .then((results => this.vm.contact.company = results.companyName));
                let equityHolderInfo = this.contactService.getEquityHolder(part.id)
                    .then(results => {
                        this.vm.contact.firstName = results.firstName;
                        this.vm.contact.lastName = results.lastName;
                        this.vm.contact.email = results.emailAddress;
                        this.vm.contact.phone = null; // TODO(JAH): Cell Phone currently is not returned.
                        this.vm.contact.title = this.vm.titles.find(t => t.value == results.equityHolderCompanyInfo.title);
                    });

                this.$q.all([company, equityHolderInfo])
                    .finally(() => this.vm.loading = false);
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

            private loadContact(id: number, jobTitlePromise: ng.IPromise<ILookupValueDto[]>, distGroupPromise: ng.IPromise<ILookupValueDto[]>): ng.IPromise<void> {
                return this.$q.all([jobTitlePromise, distGroupPromise])
                    .then(p => this.contactService.getContact(id)
                        .then(c => {
                            let eqPromise: ng.IPromise<IEquityHolderDto>;
                            if (c.data.equityHolderId > 0) {
                                eqPromise = this.contactService.getEquityHolder(c.data.equityHolderId);
                            }
                            else {
                                var defer = this.$q.defer<IEquityHolderDto>();
                                defer.resolve(null);
                                eqPromise = defer.promise;
                            }

                            return eqPromise.then(eqh => {
                                this.vm.title = c.data.lastName + ", " + c.data.firstName
                                this.vm.contact = {
                                    company: c.data.companyName,
                                    distributionGroups: c.data.distributionGroupIds.map(i => p[1].find(dg => dg.id === i)),
                                    email: c.data.email,
                                    firstName: c.data.firstName,
                                    isActive: c.data.active,
                                    lastName: c.data.lastName,
                                    participant: eqh,
                                    phone: c.data.phone,
                                    title: p[0].find(t => t.id === c.data.jobTitleId)
                                }
                            });

                        })
                    )
                    .catch(() => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.addNewAlert({
                            type: "danger",
                            message: "Failed to fetch contact"
                        });

                    });
            };
        }
    })();
}