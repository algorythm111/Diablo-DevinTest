namespace admin.documentManagement {

    @Inject("gatewaySvc", "$q")
    export class DocumentManagementGateway {
        constructor(private gatewaySvc: GatewayService, private $q: ng.IQService) { }

        public createPackage(packageId: number, docPackage): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages';
            const resource = this.gatewaySvc.createPostWithMultipleFiles(url);
            return resource.set(docPackage).$promise;
        }

        public updatePackage(packageId: number, docPackage): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages';
            const resource = this.gatewaySvc.createPutWithMultipleFiles(url);
            return resource.set(docPackage).$promise;
        }

        public getPackageTemplate(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/template";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedEquityHolders(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedEquityHolders";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedPlans(packageId): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedPlans";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedGrants(packageId): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedGrants";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedSecurities(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedSecurities";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedSecurityIssues(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedSecurityIssues";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedGrantPackageCodes(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedGrantPackageCodes";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getLinkedBeneficiaries(packageId: number): ng.IPromise<PaginatedDataResponse<LinkedBeneficiary>> {
            const url = "/em/api/documentmanagement/packages/:packageId/beneficiaries";
            const resourse = this.gatewaySvc.createResourceWithParams(url, { packageId });
            return resourse.query().$promise;
        }

        public getLinkedDistributionGroup(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedDistributionGroup";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getParticipantListPromise(pageSize: number, pageNum: number, asOfDate, filters): ng.IPromise<any> {
            const parsedDate = asOfDate.toJSON().slice(0, 10);
            const url = '/em/api/equityholders';
            const params = { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters };
            const resource = this.gatewaySvc.createResourceWithParams(url, params);
            const deferredValue = this.$q.defer();
            const promise = resource.query().$promise;
            promise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        }

        public getLinkedTransactions(packageId: number): ng.IPromise<any> {
            const url = "/em/api/documentmanagement/packages/" + packageId + "/packageLinkedTransactions";
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public validateLinkedGrantPackageCodes(packageId: number, packageType, grantCodes): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/:id/linkedGrantPackageCodes/Validate';
            const params = { id: packageId, type: packageType };
            return this.gatewaySvc.createResourceWithParams(url, params).set(grantCodes).$promise;
        }

        public validateLinkedPlans(packageId: number, packageType, plans): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/:id/linkedPlans/Validate';
            const params = { id: packageId, type: packageType };
            return this.gatewaySvc.createResourceWithParams(url, params).set(plans).$promise;
        }

        public validateLinkedSecurities(packageId: number, packageType, securities): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/:id/linkedSecurities/Validate';
            const params = { id: packageId, type: packageType };
            return this.gatewaySvc.createResourceWithParams(url, params).set(securities).$promise;
        }

        public validateLinkedSecurityIssues(packageId: number, packageType, securityIssues): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/:id/linkedSecurityIssues/Validate';
            const params = { id: packageId, type: packageType };
            return this.gatewaySvc.createResourceWithParams(url, params).set(securityIssues).$promise;
        }

        public getPptOptions(): ng.IPromise<any> {
            const url = '/EM/api/equityholder/options';
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public getPackageOptions(): ng.IPromise<DataResponse<any>> {
            const url = "/EM/api/documentmanagement/package/options";
            const resource = this.gatewaySvc.createResourceWithParams(url, null, false);
            return resource.query().$promise;
        }

        public getParticipantAddress(equityHolderId: number, asOfDate, addressType): ng.IPromise<any> {
            const parsedDate = asOfDate.toJSON().slice(0, 10);
            const url = '/EM/api/equityholder/:id/address';
            const params = { id: equityHolderId, asOfDate: parsedDate, addressType: addressType };
            const promise = this.gatewaySvc.createResourceWithParams(url, params);
            return promise.query().$promise;
        }

        public getSecurityList(): ng.IPromise<any> {
            const url = '/EM/api/securities';
            const resource = this.gatewaySvc.createResource(url);
            return resource.query().$promise;
        }

        public deleteDocument(id: number): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/document/' + id;
            return this.gatewaySvc.createResourceWithParams(url).delete().$promise;
        }

        public deleteRecipient(id: number, deleteAll: boolean): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/recipient/' + id;
            const params = { removeAll: deleteAll };
            return this.gatewaySvc.createResourceWithParams(url, params).delete().$promise;
        }

        public deleteLinks(ids: number[], deleteAll: boolean): ng.IPromise<any> {
            const url = '/em/api/documentmanagement/packages/link';
            const params = { removeAll: deleteAll };
            return this.gatewaySvc.createResourceWithParams(url, params).set(ids).$promise;
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .service('docMgmtGatewaySvc', DocumentManagementGateway);
    })();
}