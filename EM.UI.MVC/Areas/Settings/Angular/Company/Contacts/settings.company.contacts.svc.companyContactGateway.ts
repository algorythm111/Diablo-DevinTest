namespace settings.company.contacts {
    export class CompanyContactGateway {

        static readonly $inject = [
            "gatewaySvc",
            '$resource',
        ];

        constructor(
            private gatewaySvc: GatewayService,
            private $resource: ng.resource.IResourceService,
        ) { }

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

        public getContact(id: number): ng.IPromise<ICompanyContact> {
            const url = "/em/api/companycontacts/:id";
            const resourse = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resourse.query().$promise;
        }

        public createContact(contact: ICompanyContact): ng.IPromise<ISaveResult> {
            const url = "/em/api/companycontacts";
            const resourse = this.gatewaySvc.createResourceWithParams(url);
            return resourse.set(contact).$promise;
        }

        public deleteContact(id: number): ng.IPromise<ISaveResult> {
            const url = "/em/api/companycontacts/:id";
            const resource = this.gatewaySvc.createResourceWithParams(url, { id: id });
            return resource.delete().$promise;
        }

        public updateContact(contact: ICompanyContact): ng.IPromise<ISaveResult> {
            const url = "/em/api/companycontacts/:id";
            const resourse = this.gatewaySvc.createResourceWithParams(url, { id: contact.id });
            return resourse.update(contact).$promise;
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

        public getEquityHolders() {
            const url = '/em/api/companycontacts/equityholders';
            var action = this.gatewaySvc.defaultAction();
            action.cancellable = true;
            action.isArray = true;
            return this.$resource(url, {}, { query: action });
        }
    }

    (function () {
        angular.module("settings.company.contacts")
            .service("settings.company.contacts.companyContactGatewaySvc", CompanyContactGateway);
    })();
}