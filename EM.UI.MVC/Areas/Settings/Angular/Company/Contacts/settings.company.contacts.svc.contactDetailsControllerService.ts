namespace settings.company.contacts {

    export class ContactDetailControllerService {
        nullPromise: ng.IPromise<any>;

        static readonly $inject = [
            "settings.company.contacts.contactService",
            "$q",
            "validationService",
        ];

        constructor(
            private companyContactService: CompanyContactService,
            private $q: ng.IQService,
            private validationService: ValidationService
        ) {
            const nullDefer = $q.defer<any>();
            nullDefer.resolve(null);
            this.nullPromise = nullDefer.promise;
        }

        save(vm: IContactDetailVM, contactForm: ng.IFormController) {
            this.validationService.setFormDirty(contactForm);
            if (contactForm.$invalid) {
                var defer = this.$q.defer<ISaveResult>();
                defer.reject(null);
                return defer.promise;
            }

            return this.companyContactService.createContact(vm.contact);
        }

        update(vm: IContactDetailVM, contactForm: angular.IFormController) {
            this.validationService.setFormDirty(contactForm);
            if (contactForm.$invalid) {
                var defer = this.$q.defer<ISaveResult>();
                defer.reject(null);
                return defer.promise;
            }

            return this.companyContactService.updateContact(vm.contact);
        }

        getContactDetailVM(id?: number): ng.IPromise<IContactDetailVM> {
            const vm: IContactDetailVM = {
                contact: {
                    isActive: true,
                    distributionGroups: [],
                    authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
                } as ICompanyContact,
                distributionGroups: [],
                fetchingParticipants: false,
                isNewContact: true,
                isopen: false,
                loading: true,
                participantFilter: null,
                participantFilterPromise: null,
                participants: [],
                titles: [],
                contactForm: null
            };

            const promises = [
                this.companyContactService.getJobTitles(),
                this.companyContactService.getDistributionGroups(),
            ];

            if (id) {
                promises.push(this.companyContactService.getContact(id));
            }

            return this.$q.all(promises).then(jdc => {
                vm.titles = jdc[0].data.lookupValues;
                vm.titles.unshift({ id: 0, value: "" });
                if (!vm.contact.jobTitle) {
                    vm.contact.jobTitle = vm.titles.find(jt => jt.id === 0);
                }
                vm.distributionGroups = jdc[1].data.lookupValues;
                if (id) vm.contact = jdc[2];
                return vm;
            }).finally(() => vm.loading = false);
        }
    }

    (() => {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.contactDetailControllerService", ContactDetailControllerService);
    })();
}
