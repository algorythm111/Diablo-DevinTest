namespace settings.company.contacts {
    (function () {

        angular.module("settings.company.contacts")
            .service("settings.company.contacts.contactDetailControllerService", [
                "settings.company.contacts.contactService",
                "$q",
                (contactService, $q) => new ContactDetailControllerService(contactService, $q)
            ]);

        class ContactDetailControllerService implements IContactDetailControllerService {
            nullPromise: ng.IPromise<any>;

            constructor(private companyContactService: ICompanyContactService,
                private $q: ng.IQService) {
                let nullDefer = $q.defer<any>();
                nullDefer.resolve(null);
                this.nullPromise = nullDefer.promise;

            }

            getBlankContactVm() {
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
                        title: null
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
                        return vm;
                    })
                    .finally(() => vm.loading = false);
            }

            getExistingContactVm(id: number) {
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
                        title: null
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
                        return vm;
                    }).finally(() => {
                        vm.loading = false;
                    });
            }

            save = (contact: settings.company.dtos.IContact,
                uiAlertsService: any,
                validationService: any,
                contactForm: ng.IFormController): ng.IPromise<settings.company.dtos.ICompanyContactDto> => {

                uiAlertsService.clearAlerts();
                validationService.setFormDirty(contactForm);
                if (contactForm.$invalid) {
                    var defer = this.$q.defer<settings.company.dtos.ICompanyContactDto>();
                    defer.reject();
                    return defer.promise;
                }
                uiAlertsService.addNewAlert({
                    type: "info",
                    message: "Saving..."
                });

                var newContact: settings.company.dtos.ICompanyContactDto = {
                    firstName: contact.firstName,
                    lastName: contact.lastName,
                    companyName: contact.company,
                    email: contact.email,
                    phone: contact.phone,
                    active: contact.isActive,
                    distributionGroupIds: contact.distributionGroups.map(dg => dg.id),
                    equityHolderId: contact.participant?.id,
                    equityHolderCode: null,
                    id: null,
                    jobTitleId: contact.title?.id,
                    displayName: null,
                    lastModifiedDate: null
                };

                var createContactPromise = this.companyContactService.createContact(newContact);
                createContactPromise.then(() => {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "success",
                        message: "Created Contact"
                    });
                }).catch(() => {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({
                        type: "danger",
                        message: "Failed to create contact"
                    });
                });

                return createContactPromise;
            }

            getContact(id: number, jobTitlesPromise: ng.IHttpPromise<dtos.ILookupCategory>, distributionGroupsPromise: ng.IHttpPromise<dtos.ILookupCategory>) {
                let contactPromise = this.companyContactService.getContact(id);

                return this.$q.all([contactPromise, jobTitlesPromise, distributionGroupsPromise,])
                    .then(p => this.getContactBase(p[0].data, p[1].data.lookupValues, p[2].data.lookupValues));
            }

            getContactBase(contactDto: dtos.ICompanyContactDto, jobTitles: dtos.ILookupValueDto[], distributionGroups: dtos.ILookupValueDto[]): ng.IPromise<IContact> {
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
                        title: jobTitles.find(jt => jt.id === contactDto.jobTitleId)
                    };

                    return contact;
                })
            }
        }
    })();
}
