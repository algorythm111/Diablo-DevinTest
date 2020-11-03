namespace admin.documentManagement {
    export interface IDocumentManagementGateway {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        updatePackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        getPackageTemplate: (packageId: number) => ng.IPromise<any>;
        getLinkedEquityHolders: (packageId: number) => ng.IPromise<any>;
        getLinkedPlans: (packageId: number) => ng.IPromise<any>;
        getLinkedGrants: (packageId: number) => ng.IPromise<any>;
        getLinkedGrantPackageCodes: (packageId: number) => ng.IPromise<any>;
        getLinkedDistributionGroup: (packageId: number) => ng.IPromise<any>;
        getLinkedSecurities: (packageId: number) => ng.IPromise<any>;
        getLinkedSecurityIssues: (packageId: number) => ng.IPromise<any>;
        getLinkedTransactions(packageId: number): ng.IHttpPromise<recipients.ILink[]>;
        getParticipantListPromise: (pageSize: any, pageNum: any, asOfDate: any, filters: any) => ng.IPromise<any>;
        getPptOptions: () => ng.IPromise<any>;
        getParticipantAddress: (equityHolderId: any, asOfDate: any, addressType: any) => ng.IPromise<any>;
        getDocumentOptionDefaults: () => ng.IPromise<any>;
        getSecurityList: () => ng.IPromise<any>;
        validateLinkedGrantPackageCodes: (packageId: number, packageType: string, grantCodes: any[]) => ng.IPromise<any>;
        validateLinkedPlans: (packageId: number, packageType: string, plans: any[]) => ng.IPromise<any>;
        validateLinkedSecurities: (packageId: number, packageType: string, securities: any[]) => ng.IPromise<any>;
        validateLinkedSecurityIssues: (packageId: number, packageType: string, securityIssues: any[]) => ng.IPromise<any>;
        deleteDocument: (id: number) => ng.IPromise<any>;
        deleteRecipient: (id: number, deleteAll: boolean) => ng.IPromise<any>;
        deleteLinks: (id: number[], deleteAll: boolean) => ng.IPromise<any>;
    }

    (function () {
        angular.module('admin.documentManagement')
            .service('docMgmtGatewaySvc', ["gatewaySvc", "$q", (gatewaySvc, $q) => new DocumentManagementGateway(gatewaySvc, $q)]);

        class DocumentManagementGateway implements IDocumentManagementGateway {
            constructor(private gatewaySvc: any, private $q: any) { }

            public createPackage(packageId, docPackage) {
                var apiResource = this.gatewaySvc.createPostWithMultipleFiles('/em/api/documentmanagement/packages');
                var postPromise = apiResource.set(docPackage).$promise;
                return postPromise;
            }

            public updatePackage(packageId, docPackage) {
                var apiResource = this.gatewaySvc.createPutWithMultipleFiles('/em/api/documentmanagement/packages');
                var postPromise = apiResource.set(docPackage).$promise;
                return postPromise;
            }

            public getPackageTemplate(packageId) {
                var getPackageTemplateResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/template");
                return getPackageTemplateResource.query().$promise;
            }

            public getLinkedEquityHolders(packageId) {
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

            public getLinkedSecurities(packageId) {
                var getLinkedSecuritiesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedSecurities");
                return getLinkedSecuritiesResource.query().$promise;
            }


            public getLinkedSecurityIssues(packageId) {
                var getLinkedSecuritiesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedSecurityIssues");
                return getLinkedSecuritiesResource.query().$promise;
            }

            public getLinkedGrantPackageCodes(packageId) {
                var getLinkedGrantPackageCodesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedGrantPackageCodes");
                return getLinkedGrantPackageCodesResource.query().$promise;
            }

            public getLinkedDistributionGroup(packageId) {
                var getLinkedGrantPackageCodesResource = this.gatewaySvc.createResource("/em/api/documentmanagement/packages/" + packageId + "/packageLinkedDistributionGroup");
                return getLinkedGrantPackageCodesResource.query().$promise;
            }

            public getParticipantListPromise(pageSize, pageNum, asOfDate, filters) {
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


            public validateLinkedGrantPackageCodes(packageId, packageType, grantCodes) {
                return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedGrantPackageCodes/Validate', { id: packageId, type: packageType }).set(grantCodes).$promise;
            }

            public validateLinkedPlans(packageId, packageType, plans) {
                return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedPlans/Validate', { id: packageId, type: packageType }).set(plans).$promise;
            }

            public validateLinkedSecurities(packageId, packageType, securities) {
                return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedSecurities/Validate', { id: packageId, type: packageType }).set(securities).$promise;
            }

            public validateLinkedSecurityIssues(packageId, packageType, securityIssues) {
                return this.gatewaySvc.createResourceWithParams('/em/api/documentmanagement/packages/:id/linkedSecurityIssues/Validate', { id: packageId, type: packageType }).set(securityIssues).$promise;
            }

            public getPptOptions() {
                var getOptionsResource = this.gatewaySvc.createResource('/EM/api/equityholder/options');
                return getOptionsResource.query().$promise;
            }

            public getDocumentOptionDefaults() {
                var getDocumentOptionDefaults = this.gatewaySvc.createResourceWithParams("/EM/api/documents/options", null, false);
                return getDocumentOptionDefaults.query().$promise;
            }

            public getParticipantAddress(equityHolderId, asOfDate, addressType) {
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

    })();
}