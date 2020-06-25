namespace admin.documentManagement {
    export interface IDocumentManagementGateway {
        createPackage: (packageId: number, docPackage: any) => ng.IPromise<any>;
        getParticipantListPromise: (pageSize: any, pageNum: any, asOfDate: any, filters: any) => ng.IPromise<any>;
        getPptOptions: () => ng.IPromise<any>;
        getParticipantAddress: (equityHolderId: any, asOfDate: any, addressType: any) => ng.IPromise<any>;
        getDocumentOptionDefaults: () => ng.IPromise<any>;
        getGrantPackageCodes: () => ng.IPromise<any>;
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

            public getParticipantListPromise(pageSize, pageNum, asOfDate, filters) {
                var parsedDate = asOfDate.toJSON().slice(0, 10);
                var participantListResource = this.gatewaySvc.createResourceWithParams('/em/api/equityholders', { asOfDate: parsedDate, page: pageNum, pageSize: pageSize, filters: filters });
                var deferredValue = this.$q.defer();
                var actualPromise = participantListResource.query().$promise;
                actualPromise.then(function (result) {
                    deferredValue.resolve(result); // not using .data as we want the metadata
                });
                return deferredValue.promise;
            };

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

            public getGrantPackageCodes() {
                return this.gatewaySvc
                    .createResourceWithParams("/em/api/lookup/category/36")
                    .query()
                    .$promise;
            }
        }

    })();
}