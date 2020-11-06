namespace settings.utilities.lookups.services {
    (function () {
        angular.module("settings.utilities.lookups.services")
            .service("settings.utilities.lookups.services.lookupGateway", [
                "gatewaySvc",
                (gateway) => new LookupGateway(gateway)
            ]);

        class LookupGateway implements ILookupGateway {
            constructor(private gateway: any) { }

            // Duplication logic so that it can be injected into other modules safely.
            getlookupListByCategoryId(lookupCategoryId: number): angular.IHttpPromise<ILookupCategory> {
                var promise = this.gateway.createResourceWithParams("/em/api/lookup/category/:id", { id: lookupCategoryId });
                return promise.query().$promise;
            }

            saveLookupChanges(lookupCategoryValueDto: ILookupCategoryValueDto): angular.IPromise<ISaveResult> {
                var promise = this.gateway.createResource('/EM/api/lookup/detail');
                return promise.set(lookupCategoryValueDto).$promise;
            }
        }

    })();
}