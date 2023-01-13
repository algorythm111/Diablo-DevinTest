namespace admin.documentManagement {

    @Inject("gatewaySvc", "$q")
    export class DocumentManagementGateway {
        constructor(private gatewaySvc: GatewayService, private $q: ng.IQService) { }

        public createPackage(packageId: number, docPackage) {
            var apiResource = this.gatewaySvc.createPostWithMultipleFiles('/em/api/documentmanagement/packages');
            var postPromise = apiResource.set(docPackage).$promise;
            return postPromise;
        }

        public updatePackage(packageId: number, docPackage) {
            var apiResource = this.gatewaySvc.createPutWithMultipleFiles('/em/api/documentmanagement/packages');
            var postPromise = apiResource.set(docPackage).$promise;
            return postPromise;
        }

        public getPackageTemplate(packageId: number) {
            var getPackageTemplateResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/template");
            return getPackageTemplateResource.query().$promise;
        }

        public getLinkedEquityHolders(packageId: number) {
            var getLinkedEquityHoldersResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedEquityHolders");
            return getLinkedEquityHoldersResource.query().$promise;
        }

        public getLinkedPlans(packageId) {
            var getLinkedPlansResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedPlans");
            return getLinkedPlansResource.query().$promise;
        }

        public getLinkedGrants(packageId) {
            var getLinkedGrantsResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedGrants");
            return getLinkedGrantsResource.query().$promise;
        }

        public getLinkedSecurities(packageId: number) {
            var getLinkedSecuritiesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedSecurities");
            return getLinkedSecuritiesResource.query().$promise;
        }

        public getLinkedSecurityIssues(packageId: number) {
            var getLinkedSecuritiesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedSecurityIssues");
            return getLinkedSecuritiesResource.query().$promise;
        }

        public getLinkedGrantPackageCodes(packageId: number) {
            var getLinkedGrantPackageCodesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedGrantPackageCodes");
            return getLinkedGrantPackageCodesResource.query().$promise;
        }

        public getLinkedBeneficiaries(packageId: number) {
            const url = "/em/api/documentmanagement/packages/:packageId/beneficiaries";
            const resourse = this.gatewaySvc.createResourceWithParams(url, { packageId });
            return resourse.query().$promise;
        }

        public getLinkedDistributionGroup(packageId: number) {
            var getLinkedGrantPackageCodesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedDistributionGroup");
            return getLinkedGrantPackageCodesResource.query().$promise;
        }

        public getParticipantListPromise(pageSize: number, pageNum: number, asOfDate, filters) {
            var parsedDate = asOfDate.toJSON().slice(0, 10);
            var participantListResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters });
            var deferredValue = this.$q.defer();
            var actualPromise = participantListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result); // not using .data as we want the metadata
            });
            return deferredValue.promise;
        }

        public getLinkedTransactions(packageId: number) {
            var getLinkedGrantPackageCodesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedTransactions");
            return getLinkedGrantPackageCodesResource.query().$promise;
        }

        public validateLinkedGrantPackageCodes(packageId: number, packageType, grantCodes) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedGrantPackageCodes/Validate', { id: packageId, type: packageType }).set(grantCodes).$promise;
        }

        public validateLinkedPlans(packageId: number, packageType, plans) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedPlans/Validate', { id: packageId, type: packageType }).set(plans).$promise;
        }

        public validateLinkedSecurities(packageId: number, packageType, securities) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedSecurities/Validate', { id: packageId, type: packageType }).set(securities).$promise;
        }

        public validateLinkedSecurityIssues(packageId: number, packageType, securityIssues) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedSecurityIssues/Validate', { id: packageId, type: packageType }).set(securityIssues).$promise;
        }

        public getPptOptions() {
            var getOptionsResource = this.gatewaySvc.createResource('/EM/api/equityholder/options');
            return getOptionsResource.query().$promise;
        }

        public getPackageOptions() {
            var resource = this.gatewaySvc.createResourceWithParams("/EM/api/documentmanagement/package/options", null, false);
            return resource.query().$promise;
        }

        public getParticipantAddress(equityHolderId: number, asOfDate, addressType) {
            var parsedDate = asOfDate.toJSON().slice(0, 10);
            var getParticipantAddressPromise = this.gatewaySvc.createResourceWithParams('/EM/api/equityholder/:id/address', { id: equityHolderId, asOfDate: parsedDate, addressType: addressType });
            return getParticipantAddressPromise.query().$promise;
        }

        public getSecurityList() {
            var securityListResource = this.gatewaySvc.createResource('/EM/api/securities');
            return securityListResource.query().$promise;
        };

        public deleteDocument(id: number) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/document/' + id).delete().$promise;
        }

        public deleteRecipient(id: number, deleteAll: boolean) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/recipient/' + id, { removeAll: deleteAll }).delete().$promise;
        }

        public deleteLinks(ids: number[], deleteAll: boolean) {
            return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/link', { removeAll: deleteAll }).set(ids).$promise;
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .service('docMgmtGatewaySvc', DocumentManagementGateway);
    })();
}