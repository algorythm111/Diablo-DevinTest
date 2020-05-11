namespace settings.company.contacts.directives {
    (function () {

        angular.module("settings.company.contacts")
            .directive("settingsCompanyContactsDirectivesCreateContact", [
                () => new createContactDirective()
            ]);


        interface ICompanyContactDetailsControllerScope extends ng.IScope {
            allowParticipants: boolean;
            forceActive: boolean;
            contactFormFn: (form: ng.IFormController) => void;
            contact: settings.company.dtos.IContact;

            contactDetailForm: ng.IFormController;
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

        class createContactDirective implements ng.IDirective {
            restrict = 'E';
            templateUrl = "/em/areas/settings/angular/company/contacts/settings.company.contacts.tmpl.createContact.html";
            scope = {
                allowParticipant: "=",
                forceActive: "=",
                contactFormFn: "=",
                contact: "="
            };
            controller = ["$scope",
                "settings.company.contacts.contactService",
                "$q",
                "$timeout",
                ($scope, companyContactService, $q, $timeout) =>
                    new CompanyContactDetailsController($scope, companyContactService, $q, $timeout)
            ];
        }

        class CompanyContactDetailsController implements ng.IController {

            constructor(private $scope: ICompanyContactDetailsControllerScope,
                private companyContact: settings.company.contacts.ICompanyContactService,
                private $q: ng.IQService,
                private $timeout: ng.ITimeoutService) {

                this.$scope.contact = this.createBlankContact();
                this.$scope.participants = [];
                this.$scope.fetchingParticipants = false;
                this.$scope.participantFilter = null;
                this.$scope.loading = true;
                this.$scope.isopen = false;
                this.$scope.titles = [];
                this.$scope.distributionGroups = [];

                // Perform Data Fetches
                let jobTitlePromise = companyContact.getJobTitles()
                    .then(results => this.$scope.titles = results.data.lookupValues);
                let distributionGroupsPromise = companyContact.getDistributionGroups()
                    .then(results => this.$scope.distributionGroups = results.data.lookupValues);

                $q.all([jobTitlePromise, distributionGroupsPromise])
                    .finally(() => this.$scope.loading = false);

                this.$scope.filterParticipants = this.filterParticipants.bind(this);
                this.$scope.selectParticipant = this.selectParticipant.bind(this);

                // 1 millisecond delay as form is not bound until after this is called
                $timeout(() => this.$scope.contactFormFn(this.$scope.contactDetailForm), 1);
            }

            filterParticipants = (): void => {
                if (this.$scope.participantFilterPromise) {
                    this.$timeout.cancel(this.$scope.participantFilterPromise);
                }

                this.$scope.participantFilterPromise = this.$timeout(() => {
                    this.$scope.fetchingParticipants = true;
                    this.companyContact.getEquityHolders(this.$scope.participantFilter)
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

                let company = this.companyContact.getCompany(part.companyId)
                    .then((results => this.$scope.contact.company = results.companyName));
                let equityHolderInfo = this.companyContact.getEquityHolder(part.id)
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

            createBlankContact = (): settings.company.dtos.IContact => {
                return {
                    firstName: null,
                    lastName: null,
                    company: null,
                    email: null,
                    phone: null,
                    isActive: this.$scope.forceActive,
                    distributionGroups: [],
                    title: null,
                    participant: null
                }
            }
        }
    })();
}