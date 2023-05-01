namespace settings.company.contacts {

    export class CompanyContactService {

        static readonly $inject = [
            "settings.company.contacts.companyContactGatewaySvc"
        ];

        constructor(
            private companyContactGatewaySvc: CompanyContactGateway
        ) { }

        public getCompanyContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort): ng.IPromise<DataResponse<any[]>> {
            return this.companyContactGatewaySvc.getCompanyContacts(pageSize, pageNum, filters, sort);
        }

        public getContact(id: number) {
            return this.companyContactGatewaySvc.getContact(id);
        }

        public createContact(contact: ICompanyContact) {
            if (!contact.jobTitle?.id) contact.jobTitle = null;
            return this.companyContactGatewaySvc.createContact(contact);
        }

        public updateContact(contact: ICompanyContact) {
            if (!contact.jobTitle?.id) contact.jobTitle = null;
            return this.companyContactGatewaySvc.updateContact(contact);
        }

        public getJobTitles(): ng.IPromise<settings.utilities.lookups.services.ILookupValueDto[]> {
            return this.companyContactGatewaySvc.getLookupValue(7).then(x => x.data.lookupValues);
        }

        public getDistributionGroups(): ng.IPromise<settings.utilities.lookups.services.ILookupValueDto[]> {
            return this.companyContactGatewaySvc.getLookupValue(36).then(x => x.data.lookupValues);
        }

        public getEquityHolders(searchTerm: string) {
            return this.companyContactGatewaySvc.getEquityHolders(searchTerm);
        }

        public deleteContact(id: number) {
            return this.companyContactGatewaySvc.deleteContact(id);
        }
    }

    (() => {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.contactService", CompanyContactService);
    })();
}