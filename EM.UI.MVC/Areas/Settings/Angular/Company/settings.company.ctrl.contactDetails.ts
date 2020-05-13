namespace settings.company {
    (function () {
        angular.module("settings.company").controller("settingsCompanyContactDetailController", [
            "$scope",
            "$window",
            "$localStorage",
            "settings.company.contacts.createContactControllerService",
            "uiAlertsService",
            "validationService",
            ($scope, $window, $localStorage, createContactControllerService, uiAlertsService, validationService) =>
                new CompanyContactDetailsController($scope, $window, $localStorage, createContactControllerService, uiAlertsService, validationService)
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
            participant: IEquityHolderDto,
            id: number;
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
                $localStorage: any,
                private createContactControllerService: settings.company.contacts.ICreateContactControllerService,
                private uiAlertsService: any,
                private validationService: any) {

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

            save() {
                this.createContactControllerService.save(this.$scope.contact, this.uiAlertsService, this.validationService, this.$scope.contactForm)
            }

            saveAndExit() {
                this.createContactControllerService.save(this.$scope.contact, this.uiAlertsService, this.validationService, this.$scope.contactForm)
                    .then(() => this.exit());
            }

            exit() {
                this.$window.location.href = '/em/Settings/Company/Index#/Contacts/ContactList';
            }
        }
    })();
}