namespace settings.company.contacts {

    export class CompanyContactService {

        static readonly $inject = [
            "settings.company.contacts.companyContactGatewaySvc"
        ];

        constructor(
            private companyContactGatewaySvc: CompanyContactGateway
        ) { }

        public getCompanyContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
            return this.companyContactGatewaySvc.getCompanyContacts(pageSize, pageNum, filters, sort);
        }

        public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<dtos.ICompanyContactDto> {
            return this.companyContactGatewaySvc.updateContact(contactDto)
                .then(dto => dto.value);
        }

        public getContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
            return this.companyContactGatewaySvc.getContacts(pageSize, pageNum, filters, sort);
        }

        public getJobTitles() {
            return this.companyContactGatewaySvc.getJobTitles();
        }

        public getDistributionGroups() {
            return this.companyContactGatewaySvc.getDistributionGroups();
        }

        public getEquityHolders() {
            return this.companyContactGatewaySvc.getEquityHolders();
        }

        public getEquityHolder(id: number) {
            return this.companyContactGatewaySvc.getEquityHolder(id)
                .then(eqh => {
                    eqh.displayNameAndEquityHolderCode = eqh.displayName + " (" + eqh.equityHolderCode + ")";
                    return eqh;
                });
        }

        public getCompany(id: number) {
            return this.companyContactGatewaySvc.getCompany(id);
        }

        public createContact(contact: settings.company.dtos.ICompanyContactDto) {
            return this.companyContactGatewaySvc.createContact(contact)
                .then(c => c.value);
        }

        public deleteContact(id: number) {
            return this.companyContactGatewaySvc.deleteContact(id);
        }

        public getContact(id: number) {
            return this.companyContactGatewaySvc.getContact(id);
        }
    }

    (function () {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.contactService", CompanyContactService);
    })();
}