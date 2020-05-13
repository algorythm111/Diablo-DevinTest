namespace settings.company.contacts {
    (function () {

        angular.module("settings.company.contacts")
            .service("settings.company.contacts.createContactControllerService", [
                "settings.company.contacts.contactService",
                "$q",
                (contactService, $q) => new CreateContactControllerService(contactService, $q)
            ]);

        class CreateContactControllerService implements ICreateContactControllerService {
            constructor(private companyContact: ICompanyContactService,
                private $q: ng.IQService) {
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

                var createContactPromise = this.companyContact.createContact(newContact);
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
        }
    })();
}
