namespace settings.company.contacts {
    (function () {

        angular.module("settings.company.contacts")
            .service("settings.company.contacts.contactDetailControllerService", [
                "settings.company.contacts.contactService",
                "$q",
                "admin.documentmanagement.contactinfo.enumDetailLookup",
                (contactService, $q, enumDetailLookup) => new ContactDetailControllerService(contactService, $q, enumDetailLookup)
            ]);

        class ContactDetailControllerService implements IContactDetailControllerService {
            nullPromise: ng.IPromise<any>;

            constructor(private companyContactService: ICompanyContactService,
                private $q: ng.IQService,
                private enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider) {
                let nullDefer = $q.defer<any>();
                nullDefer.resolve(null);
                this.nullPromise = nullDefer.promise;

            }
            update(vm: IContactDetailVM, validationService: any, contactForm: angular.IFormController): angular.IPromise<IContact> {
                validationService.setFormDirty(contactForm);
                if (contactForm.$invalid) {
                    var defer = this.$q.defer<IContact>();
                    defer.reject(null);
                    return defer.promise;
                }

                return this.companyContactService.updateContact(this.mapContactToDto(vm.contact))
                    .then(dto => this.getContactBase(dto, vm.titles, vm.distributionGroups));
            }

            getBlankContactVm(): ng.IPromise<IContactDetailVM> {
                let vm: IContactDetailVM = {
                    contact: {
                        company: null,
                        distributionGroups: [],
                        email: null,
                        firstName: null,
                        id: null,
                        isActive: true,
                        lastName: null,
                        participant: null,
                        phone: null,
                        cellPhone: null,
                        title: null,
                        authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
                        isLinkedToPackageEnvelope: false
                    },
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
                let jobTitlePromise = this.companyContactService.getJobTitles();
                let distributionGroupsPromise = this.companyContactService.getDistributionGroups();

                return this.$q.all([jobTitlePromise, distributionGroupsPromise])
                    .then(jd => {
                        vm.titles = jd[0].data.lookupValues;
                        vm.distributionGroups = jd[1].data.lookupValues;
                        vm.titles.unshift({ id: 0, value: "" });
                        if (vm.contact.title === null || vm.contact.title === undefined) {
                            vm.contact.title = vm.titles.find(jt => jt.id === 0);
                        }
                        return vm;
                    })
                    .finally(() => vm.loading = false);
            }

            getExistingContactVm(id: number): ng.IPromise<IContactDetailVM> {
                let vm: IContactDetailVM = {
                    contact: {
                        company: null,
                        distributionGroups: [],
                        email: null,
                        firstName: null,
                        id: null,
                        isActive: false,
                        lastName: null,
                        participant: null,
                        phone: null,
                        cellPhone: null,
                        title: null,
                        authType: admin.documentManagement.recipients.AuthenticationType.EmailTwoFactor,
                        isLinkedToPackageEnvelope: false
                    },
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
                let jobTitlePromise = this.companyContactService.getJobTitles();
                let distributionGroupsPromise = this.companyContactService.getDistributionGroups();
                let loadContactPromise = this.getContact(id, jobTitlePromise, distributionGroupsPromise);

                return this.$q.all([jobTitlePromise, distributionGroupsPromise, loadContactPromise])
                    .then(jdc => {
                        vm.titles = jdc[0].data.lookupValues;
                        vm.distributionGroups = jdc[1].data.lookupValues;
                        vm.contact = jdc[2];
                        vm.titles.unshift({ id: 0, value: "" });
                        if (vm.contact.title === null || vm.contact.title === undefined) {
                            vm.contact.title = vm.titles.find(jt => jt.id === 0);
                        }
                        return vm;
                    }).finally(() => {
                        vm.loading = false;
                    });
            }

            save(vm: IContactDetailVM,
                validationService: any,
                contactForm: ng.IFormController): ng.IPromise<IContact> {

                validationService.setFormDirty(contactForm);
                if (contactForm.$invalid) {
                    var defer = this.$q.defer<IContact>();
                    defer.reject(null);
                    return defer.promise;
                }

                var newContact: dtos.ICompanyContactDto = this.mapContactToDto(vm.contact);

                return this.companyContactService.createContact(newContact)
                    .then(dto => this.getContactBase(dto, vm.titles, vm.distributionGroups));
            }

            getContact(id: number, jobTitlesPromise: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>, distributionGroupsPromise: ng.IHttpPromise<settings.utilities.lookups.services.ILookupCategory>) {
                let contactPromise = this.companyContactService.getContact(id);

                return this.$q.all([contactPromise, jobTitlesPromise, distributionGroupsPromise,])
                    .then(p => this.getContactBase(p[0].data, p[1].data.lookupValues, p[2].data.lookupValues));
            }

            getContactBase(contactDto: dtos.ICompanyContactDto, jobTitles: settings.utilities.lookups.services.ILookupValueDto[], distributionGroups: settings.utilities.lookups.services.ILookupValueDto[]): ng.IPromise<IContact> {
                let eqhPromise = contactDto.equityHolderId > 0 ? this.companyContactService.getEquityHolder(contactDto.equityHolderId) : this.nullPromise;

                return eqhPromise.then(eqh => {
                    let contact: IContact = {
                        company: contactDto.companyName,
                        distributionGroups: contactDto.distributionGroupIds.map(dgi => distributionGroups.find(dg => dg.id === dgi)),
                        email: contactDto.email,
                        firstName: contactDto.firstName,
                        id: contactDto.id,
                        isActive: contactDto.active,
                        lastName: contactDto.lastName,
                        participant: eqh,
                        phone: contactDto.phone,
                        cellPhone: contactDto.cellPhone,
                        title: jobTitles.find(jt => jt.id === contactDto.jobTitleId),
                        authType: this.enumDetailLookup.AuthenticationLookup[contactDto.authType].enum,
                        isLinkedToPackageEnvelope: contactDto.isLinkedToPackageEnvelope
                    };

                    return contact;
                })
            }

            mapContactToDto(contact: IContact): dtos.ICompanyContactDto {
                return {
                    firstName: contact.firstName,
                    lastName: contact.lastName,
                    companyName: contact.company,
                    email: contact.email,
                    phone: contact.phone,
                    cellPhone: contact.cellPhone,
                    active: contact.isActive,
                    distributionGroupIds: contact.distributionGroups.map(dg => dg.id),
                    equityHolderId: contact.participant?.id,
                    equityHolderCode: contact.participant?.equityHolderCode,
                    id: contact.id,
                    jobTitleId: contact.title?.id,
                    lastModifiedDate: null,
                    authType: contact.authType,
                    authTypeDetails: this.enumDetailLookup.AuthenticationLookup[contact.authType],
                    isLinkedToPackageEnvelope: null
                };
            }
        }
    })();
}
