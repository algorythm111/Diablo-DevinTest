namespace settings.company.contacts {

    export class CompanyContactGateway {

        static readonly $inject = ["gatewaySvc"];

        constructor(private gatewaySvc: GatewayService) { }

        public getCompanyContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
            const url = "/em/api/companycontacts";
            const params = {
                pageSize: pageSize,
                page: pageNum,
                filters: filters,
                sort: sort
            };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            return resource.query().$promise;
        }

        public updateContact(contactDto: dtos.ICompanyContactDto): angular.IPromise<ISaveResultOfT<dtos.ICompanyContactDto>> {
            return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                .update(contactDto)
                .$promise;
        }

        /**
         * @deprecated Use CompanyContactGateway.getCompanyContacts
         * @param pageSize
         * @param pageNum
         * @param filters
         * @param sort
         */
        public getContacts(pageSize: number, pageNum: number, filters: uic.types.IFilters, sort: uic.types.ISort) {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/companycontacts/contacts", {
                    pageSize: pageSize,
                    page: pageNum,
                    filters: filters,
                    sort: sort
                })
                .query()
                .$promise;
        }

        public getJobTitles() {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/lookup/category/7")
                .query()
                .$promise;
        }

        public getDistributionGroups() {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/lookup/category/36")
                .query()
                .$promise;

        }

        public getEquityHolders(filters: settings.company.dtos.IEquityHolderFilter, pageSize: number) {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/companycontacts/participants", { filters: filters, pageSize: pageSize })
                .query()
                .$promise;

        }

        public getEquityHolder(id: number) {
            return this.gatewaySvc.createResourceWithParams("/em/api/equityHolder/" + id, { asOfDate: new Date() })
                .query()
                .$promise;
        }

        public getCompany(id: number) {
            return this.gatewaySvc.createResourceWithParams("/em/api/company/" + id)
                .query()
                .$promise;
        }

        public createContact(contact: settings.company.dtos.ICompanyContactDto) {
            return this.gatewaySvc.createResourceWithParams("/em/api/companycontacts/contacts")
                .set(contact)
                .$promise;
        }

        public deleteContact(id: number): ng.IPromise<ISaveResult> {
            const url = "/em/api/companycontacts/:id";
            const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resource.delete().$promise;
        }

        public getContact(id: number) {
            return this.gatewaySvc
                .createResourceWithParams("/em/api/companycontacts/contacts/" + id)
                .query()
                .$promise;
        }
    }

    (function () {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.companyContactGatewaySvc", CompanyContactGateway);
    })();
}